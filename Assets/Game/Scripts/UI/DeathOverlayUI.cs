using UnityEngine;

public sealed class DeathOverlayUI : MonoBehaviour
{
    private PlayerDeath death;
    void Awake() => death = FindFirstObjectByType<PlayerDeath>();
    public void SetVisible(bool visible) => gameObject.SetActive(visible);
    public void Retry()
    {
        if (death == null) death = FindFirstObjectByType<PlayerDeath>();
        if (death != null) death.Retry();
    }
}
