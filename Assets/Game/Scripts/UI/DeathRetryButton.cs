using UnityEngine;
using UnityEngine.EventSystems;

public sealed class DeathRetryButton : MonoBehaviour, IPointerDownHandler
{
    private DeathOverlayUI overlay;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (overlay == null) overlay = GetComponentInParent<DeathOverlayUI>(true);
        if (overlay != null) overlay.Retry();
    }
}
