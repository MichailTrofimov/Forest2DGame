using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ForestCreature : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private string creatureId;

    [Header("Visuals")]
    [SerializeField] private GameObject stoneVisual;
    [SerializeField] private GameObject livingVisual;
    [SerializeField] private SpriteRenderer livingRenderer;
    [SerializeField] private SpriteRenderer capRenderer;
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private Sprite rescuedSprite;
    [SerializeField] private Sprite[] runSprites;
    [SerializeField] private Sprite jumpSprite;
    [SerializeField] private Color[] livingColors =
    {
        new Color(0.35f, 1.00f, 0.25f),
        new Color(1.00f, 0.25f, 0.90f),
        new Color(1.00f, 0.85f, 0.10f),
        new Color(0.20f, 0.95f, 1.00f),
        new Color(0.95f, 0.30f, 0.15f)
    };

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 1.75f;
    [SerializeField] private int minFlowerReward = 1;
    [SerializeField] private int maxFlowerReward = 1;
    [SerializeField] private ParticleSystem reviveParticles;
    [SerializeField] private AudioClip reviveSound;

    [Header("Silly Life After Rescue")]
    [SerializeField] private bool wanderAfterRescue = true;
    [SerializeField] private float wanderSpeed = 1.35f;
    [SerializeField] private float runFramesPerSecond = 8f;
    [SerializeField] private float jumpVelocity = 5.4f;
    [SerializeField] private float gravity = 8.5f;
    [SerializeField] private float groundCheckDistance = 1.0f;
    [SerializeField] private float landingSnapDistance = 0.16f;
    [SerializeField] private float wallCheckDistance = 0.45f;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private Vector2 groundCheckOffset = new Vector2(0f, -0.45f);
    [SerializeField] private Vector2 wallCheckOffset = new Vector2(0f, -0.1f);
    [SerializeField] private float minDecisionTime = 1.8f;
    [SerializeField] private float maxDecisionTime = 4.2f;
    [SerializeField] private float jumpChancePerDecision = 0.28f;

    private Transform player;
    private PlayerController2D playerController;
    // Read-only at runtime: designer-tuned collider size/offset must stay exactly
    // as it is set in the scene Inspector. Do not resize or recenter it from code.
    private BoxCollider2D bodyCollider;
    private AudioSource audioSource;
    private bool rescued;
    private bool reviving;
    private float verticalVelocity;
    private float moveDirection = 1f;
    private float nextDecisionTime;
    private float animationTime;
    private float initialY;

    private string StableId
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(creatureId))
                return creatureId;

            return gameObject.name;
        }
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        bodyCollider = GetComponent<BoxCollider2D>();
        initialY = transform.position.y;
        moveDirection = Random.value < 0.5f ? -1f : 1f;
        ScheduleNextDecision();
        rescued = false;
        ApplyState(false, -1);
    }

    private void Update()
    {
        if (rescued && !reviving)
        {
            UpdateSillyWander();
            return;
        }

        if (rescued || reviving)
            return;

        EnsurePlayer();
        if (player == null || Vector2.Distance(player.position, transform.position) > interactionDistance)
            return;

        if (WasInteractPressed())
            StartCoroutine(ReviveRoutine());
    }

    private bool WasInteractPressed()
    {
        if (playerController != null && playerController.ConsumeMobileInteract())
            return true;

        if (Keyboard.current == null)
            return false;

        // Ё on a Russian layout is the physical backquote/tilde key.
        return Keyboard.current.backquoteKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame;
    }

    private IEnumerator ReviveRoutine()
    {
        reviving = true;
        if (playerController != null)
            playerController.SetInputLocked(true);

        if (reviveParticles != null)
            reviveParticles.Play();

        if (reviveSound != null)
        {
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.PlayOneShot(reviveSound, 0.75f);
        }
        else
        {
            GameAudio.PlayElderTalk();
        }

        yield return new WaitForSeconds(0.35f);
        int colorIndex = GetStableUniqueColorIndex();
        rescued = true;

        ApplyState(true, colorIndex);
        ScheduleNextDecision();
        int reward = Random.Range(minFlowerReward, maxFlowerReward + 1);
        FlowerRewardFlyer.FlyFromWorld(transform.position + Vector3.up * 0.6f, reward);
        GameAudio.PlayCoin();

        if (playerController != null)
            playerController.SetInputLocked(false);

        reviving = false;
    }

    private void ApplyState(bool isRescued, int colorIndex)
    {
        // Каменный гриб — декоративный и проходимый. После спасения он
        // становится полноценным живым препятствием.
        if (bodyCollider != null)
            bodyCollider.enabled = isRescued;

        if (stoneVisual != null)
            stoneVisual.SetActive(!isRescued);

        if (livingVisual != null)
            livingVisual.SetActive(isRescued);

        if (livingRenderer != null)
        {
            if (isRescued && rescuedSprite != null)
                livingRenderer.sprite = rescuedSprite;
            else if (!isRescued && inactiveSprite != null)
                livingRenderer.sprite = inactiveSprite;

            livingRenderer.color = isRescued ? Color.white : new Color(0.55f, 0.55f, 0.55f, 1f);
        }

        if (capRenderer != null)
        {
            capRenderer.gameObject.SetActive(false);
            capRenderer.color = colorIndex >= 0 && colorIndex < livingColors.Length
                ? livingColors[colorIndex]
                : Color.white;
        }
    }

    private void UpdateSillyWander()
    {
        if (!wanderAfterRescue || livingRenderer == null)
            return;

        bool grounded = IsGrounded(out RaycastHit2D groundHit);
        if (grounded && verticalVelocity <= 0f)
        {
            float stepDistance = Mathf.Abs(verticalVelocity * Time.deltaTime) + landingSnapDistance;
            if (groundHit.distance <= stepDistance)
            {
                verticalVelocity = 0f;
            }
            else
            {
                verticalVelocity -= gravity * Time.deltaTime;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        if (Time.time >= nextDecisionTime)
        {
            moveDirection = Random.value < 0.5f ? -1f : 1f;
            if (grounded && Random.value < jumpChancePerDecision)
                verticalVelocity = jumpVelocity;

            ScheduleNextDecision();
        }

        if (IsBlocked(moveDirection))
            moveDirection *= -1f;

        Vector3 delta = new Vector3(moveDirection * wanderSpeed * Time.deltaTime, verticalVelocity * Time.deltaTime, 0f);
        transform.position += delta;

        livingRenderer.flipX = moveDirection < 0f;
        AnimateLivingSprite(grounded);
    }

    private void AnimateLivingSprite(bool grounded)
    {
        if (!grounded && jumpSprite != null)
        {
            livingRenderer.sprite = jumpSprite;
            return;
        }

        if (runSprites != null && runSprites.Length > 0)
        {
            animationTime += Time.deltaTime;
            int frame = Mathf.FloorToInt(animationTime * runFramesPerSecond) % runSprites.Length;
            if (runSprites[frame] != null)
                livingRenderer.sprite = runSprites[frame];
        }
        else if (rescuedSprite != null)
        {
            livingRenderer.sprite = rescuedSprite;
        }
    }

    private bool IsGrounded(out RaycastHit2D hit)
    {
        Vector2 origin = GetGroundCheckOrigin();
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, groundCheckDistance, groundMask);
        for (int i = 0; i < hits.Length; i++)
        {
            if (IsUsableWorldHit(hits[i]))
            {
                hit = hits[i];
                return true;
            }
        }

        hit = default;
        return false;
    }

    private Vector2 GetGroundCheckOrigin()
    {
        if (bodyCollider == null)
            return (Vector2)transform.position + groundCheckOffset;

        return new Vector2(bodyCollider.bounds.center.x, bodyCollider.bounds.min.y + 0.08f);
    }

    private float GetColliderBottomY()
    {
        if (bodyCollider == null)
            return transform.position.y + groundCheckOffset.y;

        return bodyCollider.bounds.min.y;
    }

    private bool IsBlocked(float direction)
    {
        Vector2 origin = (Vector2)transform.position + wallCheckOffset;
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.right * Mathf.Sign(direction), wallCheckDistance, groundMask);
        for (int i = 0; i < hits.Length; i++)
        {
            if (IsBlockerHit(hits[i]))
                return true;
        }

        return false;
    }

    private bool IsBlockerHit(RaycastHit2D hit)
    {
        if (hit.collider == null)
            return false;

        if (hit.collider.isTrigger && hit.collider.GetComponentInParent<SpikeHazard>() == null)
            return false;

        return IsUsableWorldHit(hit, allowTrigger: true);
    }

    private bool IsUsableWorldHit(RaycastHit2D hit, bool allowTrigger = false)
    {
        if (hit.collider == null || (!allowTrigger && hit.collider.isTrigger))
            return false;

        Transform hitTransform = hit.collider.transform;
        if (hitTransform == transform || hitTransform.IsChildOf(transform))
            return false;

        if (hit.collider.GetComponentInParent<PlayerController2D>() != null)
            return false;

        if (hit.collider.GetComponentInParent<ForestCreature>() != null)
            return false;

        return true;
    }

    private void ScheduleNextDecision()
    {
        nextDecisionTime = Time.time + Random.Range(minDecisionTime, maxDecisionTime);
    }

    private int GetStableUniqueColorIndex()
    {
        if (livingColors == null || livingColors.Length == 0)
            return -1;

        int digits = 0;
        bool hasDigit = false;
        for (int i = 0; i < StableId.Length; i++)
        {
            char c = StableId[i];
            if (c >= '0' && c <= '9')
            {
                hasDigit = true;
                digits = digits * 10 + (c - '0');
            }
        }

        if (hasDigit)
            return Mathf.Abs(digits - 1) % livingColors.Length;

        return Mathf.Abs(StableId.GetHashCode()) % livingColors.Length;
    }

    private void EnsurePlayer()
    {
        if (player != null)
            return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
            playerObject = GameObject.Find("Player");

        if (playerObject == null)
            return;

        player = playerObject.transform;
        playerController = playerObject.GetComponent<PlayerController2D>();
    }

    private void OnGUI()
    {
        if (rescued || reviving)
            return;

        EnsurePlayer();
        if (player == null || Vector2.Distance(player.position, transform.position) > interactionDistance)
            return;

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
            return;

        Vector3 screen = mainCamera.WorldToScreenPoint(transform.position + Vector3.up * 1.25f);
        if (screen.z < 0f)
            return;

        float scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 1.4f);
        Rect rect = new Rect(screen.x - 95f * scale, Screen.height - screen.y - 34f * scale, 190f * scale, 34f * scale);
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.RoundToInt(18f * scale),
            fontStyle = FontStyle.Bold
        };
        style.font = Resources.Load<Font>("Fonts/Roboto-Regular");
        style.normal.textColor = Color.white;
        GUI.Box(rect, "Нажмите E", style);
    }
}
