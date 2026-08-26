using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float groundCheckDistance = 0.08f;
    [SerializeField, Range(0f, 1f)] private float minGroundNormalY = 0.6f;

    private Rigidbody2D _rigidbody2D;
    private Collider2D _collider2D;
    private float _moveInput;
    private bool _jumpPressed;
    private float _footstepTimer;
    private int _footstepIndex;
    private bool _wasGrounded;
    private float _airborneFallSpeed;
    private bool _inputLocked;
    private float _mobileMoveInput;
    private bool _mobileJumpPressed;
    private bool _mobileInteractPressed;

    // A zero-friction material prevents the player's sides from grabbing
    // vertical walls while the player is airborne. It is created at runtime
    // so no scene objects or serialized layout are changed.
    private static PhysicsMaterial2D _noWallStickMaterial;

    private readonly RaycastHit2D[] _groundHits = new RaycastHit2D[8];

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collider2D = GetComponent<Collider2D>();

        // Keep old scenes playable even when their serialized components were lost.
        if (_rigidbody2D == null)
        {
            _rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
        }
        if (_collider2D == null)
        {
            BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.75f, 1.5f);
            _collider2D = box;
        }

        // Keep the designer's collider size and offset intact, but slightly
        // round a BoxCollider's corners at runtime.  A perfectly sharp lower
        // corner can catch on a one-pixel tile/step and make the character
        // pop upward while walking.  This is runtime-only and is never saved
        // back into the scene.
        if (_collider2D is BoxCollider2D playerBox && playerBox.edgeRadius <= 0f)
        {
            playerBox.edgeRadius = Mathf.Min(0.025f, Mathf.Min(playerBox.size.x, playerBox.size.y) * 0.1f);
        }

        if (_noWallStickMaterial == null)
        {
            _noWallStickMaterial = new PhysicsMaterial2D("PlayerNoWallStick");
            _noWallStickMaterial.friction = 0f;
            _noWallStickMaterial.bounciness = 0f;
        }
        _collider2D.sharedMaterial = _noWallStickMaterial;

        _rigidbody2D.freezeRotation = true;
        _rigidbody2D.gravityScale = 3f;
        _rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // The editor scene remains untouched; painted TerrainTilemap becomes
        // solid only while playing so the player can stand on palette tiles.
        GameObject paintedTerrain = GameObject.Find("TerrainTilemap");
        if (paintedTerrain != null)
        {
            TilemapCollider2D paintedCollider = paintedTerrain.GetComponent<TilemapCollider2D>();
            if (paintedCollider != null)
            {
                paintedCollider.enabled = true;
                ConfigureTerrainComposite(paintedTerrain, paintedCollider);
            }
        }
        _wasGrounded = IsGrounded();
    }

    /// <summary>
    /// TilemapCollider2D otherwise keeps a separate collider edge for every
    /// painted cell.  A box-shaped player can catch those one-pixel seams as
    /// tiny steps while walking.  Merge the terrain into one outline at
    /// runtime; no scene objects, tile positions, or player collider values
    /// are changed or serialized by this.
    /// </summary>
    private static void ConfigureTerrainComposite(GameObject terrain, TilemapCollider2D tilemapCollider)
    {
        Rigidbody2D terrainBody = terrain.GetComponent<Rigidbody2D>();
        if (terrainBody == null)
            terrainBody = terrain.AddComponent<Rigidbody2D>();

        terrainBody.bodyType = RigidbodyType2D.Static;
        terrainBody.simulated = true;

        CompositeCollider2D composite = terrain.GetComponent<CompositeCollider2D>();
        if (composite == null)
            composite = terrain.AddComponent<CompositeCollider2D>();

        composite.geometryType = CompositeCollider2D.GeometryType.Outlines;
        composite.generationType = CompositeCollider2D.GenerationType.Synchronous;
        // Unity 6 exposes the composite relationship through this operation;
        // Merge removes internal cell seams while preserving the tilemap's
        // exact outline and its serialized scene placement.
        tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
    }

    private void Update()
    {
        _moveInput = _mobileMoveInput;

        if (_inputLocked)
        {
            _jumpPressed = false;
            return;
        }

        if (Keyboard.current != null && Keyboard.current.aKey.isPressed)
        {
            _moveInput -= 1f;
        }

        if (Keyboard.current != null && Keyboard.current.dKey.isPressed)
        {
            _moveInput += 1f;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _jumpPressed = true;
        }

        if (_mobileJumpPressed)
        {
            _jumpPressed = true;
            _mobileJumpPressed = false;
        }
    }

    private void FixedUpdate()
    {
        bool groundedBeforeMove = IsGrounded();
        Vector2 velocity = _rigidbody2D.linearVelocity;
        velocity.x = _moveInput * moveSpeed;
        _rigidbody2D.linearVelocity = velocity;

        if (_jumpPressed && groundedBeforeMove)
        {
            velocity = _rigidbody2D.linearVelocity;
            velocity.y = jumpForce;
            _rigidbody2D.linearVelocity = velocity;
            GameAudio.PlayJump();
            groundedBeforeMove = false;
        }

        TrackLanding(groundedBeforeMove);
        PlayFootsteps();
        _jumpPressed = false;
    }

    public void SetInputLocked(bool locked)
    {
        _inputLocked = locked;
        if (locked)
        {
            _moveInput = 0f;
            _jumpPressed = false;
        }
    }

    public void SetMobileMove(float value)
    {
        _mobileMoveInput = Mathf.Clamp(value, -1f, 1f);
    }

    public void PressMobileJump()
    {
        _mobileJumpPressed = true;
    }

    public void PressMobileInteract()
    {
        _mobileInteractPressed = true;
    }

    public bool ConsumeMobileInteract()
    {
        bool pressed = _mobileInteractPressed;
        _mobileInteractPressed = false;
        return pressed;
    }

    private bool IsGrounded()
    {
        int hitCount = _collider2D.Cast(Vector2.down, _groundHits, groundCheckDistance);

        for (int i = 0; i < hitCount; i++)
        {
            if (_groundHits[i].normal.y >= minGroundNormalY)
            {
                return true;
            }
        }

        return false;
    } 

    private void PlayFootsteps()
    {
        bool walking = Mathf.Abs(_moveInput) > 0.05f && IsGrounded() && Mathf.Abs(_rigidbody2D.linearVelocity.x) > 0.1f;
        if (!walking)
        {
            _footstepTimer = 0f;
            return;
        }

        _footstepTimer -= Time.fixedDeltaTime;
        if (_footstepTimer > 0f)
            return;

        GameAudio.PlayFootstep(_footstepIndex++);
        _footstepTimer = 0.26f;
    }

    private void TrackLanding(bool grounded)
    {
        float verticalSpeed = _rigidbody2D.linearVelocity.y;

        if (!grounded)
        {
            _airborneFallSpeed = Mathf.Min(_airborneFallSpeed, verticalSpeed);
            _wasGrounded = false;
            return;
        }

        if (!_wasGrounded)
            GameAudio.PlayLanding(_airborneFallSpeed);

        _airborneFallSpeed = 0f;
        _wasGrounded = true;
    }
}
