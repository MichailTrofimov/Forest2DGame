using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public sealed class CoinPickup : MonoBehaviour
{
    [SerializeField] private Sprite[] animationFrames;
    [SerializeField, Min(1f)] private float framesPerSecond = 12f;
    [SerializeField, Min(1)] private int value = 1;

    private SpriteRenderer spriteRenderer;
    private float animationTime;
    private bool collected;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (animationFrames == null || animationFrames.Length == 0)
            return;

        animationTime += Time.deltaTime * framesPerSecond;
        int frame = Mathf.FloorToInt(animationTime) % animationFrames.Length;
        spriteRenderer.sprite = animationFrames[frame];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        CoinWallet wallet = other.GetComponent<CoinWallet>();
        if (wallet == null)
            return;

        collected = true;
        wallet.AddCoin(value);
        GameAudio.PlayCoin();
        Destroy(gameObject);
    }
}
