using UnityEngine;

public class RetroCharacterAnimation : MonoBehaviour
{
    [SerializeField] private float runFramesPerSecond = 8f;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite[] walkSprites;
    [SerializeField] private Sprite jumpSprite;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D body;
    private float runAnimationTime;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float speed = body == null ? 0f : Mathf.Abs(body.linearVelocity.x);
        bool inAir = body != null && Mathf.Abs(body.linearVelocity.y) > 0.1f;
        if (spriteRenderer != null && inAir && jumpSprite != null)
        {
            runAnimationTime = 0f;
            spriteRenderer.sprite = jumpSprite;
            if (body != null && Mathf.Abs(body.linearVelocity.x) > 0.05f)
                spriteRenderer.flipX = body.linearVelocity.x < 0f;
        }
        else if (spriteRenderer != null && body != null && Mathf.Abs(body.linearVelocity.x) > 0.05f)
        {
            spriteRenderer.flipX = body.linearVelocity.x < 0f;
            if (walkSprites != null && walkSprites.Length > 0)
            {
                runAnimationTime += Time.deltaTime * Mathf.Clamp(speed / 4f, 0.75f, 1.5f);
                int frame = Mathf.FloorToInt(runAnimationTime * runFramesPerSecond) % walkSprites.Length;
                spriteRenderer.sprite = walkSprites[frame];
            }
        }
        else if (spriteRenderer != null && idleSprite != null)
        {
            runAnimationTime = 0f;
            spriteRenderer.sprite = idleSprite;
        }
    }
}
