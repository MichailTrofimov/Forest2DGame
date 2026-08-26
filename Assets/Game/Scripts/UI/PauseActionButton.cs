using UnityEngine;
using UnityEngine.EventSystems;

public sealed class PauseActionButton : MonoBehaviour, IPointerDownHandler
{
    public enum ActionType { Continue, Menu }
    [SerializeField] private ActionType action;
    private PauseOverlayUI overlay;
    public void Configure(ActionType value) => action = value;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (overlay == null) overlay = GetComponentInParent<PauseOverlayUI>(true);
        if (overlay == null) return;
        if (action == ActionType.Continue) overlay.ContinueGame(); else overlay.ReturnToMenu();
    }
}
