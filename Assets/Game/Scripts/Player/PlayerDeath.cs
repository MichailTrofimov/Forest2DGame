using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [Header("Out Of Bounds")]
    [SerializeField] private float leftBoundary = -18f;
    [SerializeField] private float rightBoundary = 150f;
    [SerializeField] private float fallBoundary = -12f;
    [SerializeField] private float outOfBoundsGraceSeconds = 5f;

    private bool dead;
    private bool ignoreFallBoundary;
    private float outOfBoundsTimer;
    private DeathOverlayUI deathOverlay;

    private void Awake()
    {
        // The first two levels contain playable caves below the surface.
        // Falling through that vertical opening is intentional there;
        // horizontal world limits and all hazard deaths remain active.
        string sceneName = SceneManager.GetActiveScene().name;
        ignoreFallBoundary = sceneName == "ForestLevel" || sceneName == "ForestLevel2";

        var overlays = FindObjectsByType<DeathOverlayUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        deathOverlay = overlays.Length > 0 ? overlays[0] : null;
        if (deathOverlay != null) deathOverlay.SetVisible(false);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void YG_ShowDeathInterstitial();
#endif

    private void Update()
    {
        if (dead)
            return;

        Vector3 position = transform.position;
        bool outside = position.x < leftBoundary || position.x > rightBoundary ||
                       (!ignoreFallBoundary && position.y < fallBoundary);

        if (!outside)
        {
            outOfBoundsTimer = 0f;
            return;
        }

        outOfBoundsTimer += Time.deltaTime;
        if (outOfBoundsTimer >= outOfBoundsGraceSeconds)
            Die();
    }

    public void Die()
    {
        if (dead) return;
        dead = true;

        PlayerController2D controller = GetComponent<PlayerController2D>();
        if (controller != null) controller.enabled = false;
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null) body.linearVelocity = Vector2.zero;

        GameAudio.PlayDeath();
        Time.timeScale = 0f;
        if (deathOverlay != null) deathOverlay.SetVisible(true);
        ShowDeathAdvertisement();
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private static void ShowDeathAdvertisement()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YG_ShowDeathInterstitial();
#else
        Debug.Log("[Yandex Ads] Fullscreen advertisement requested after player death (Editor simulation). ");
#endif
    }

}
