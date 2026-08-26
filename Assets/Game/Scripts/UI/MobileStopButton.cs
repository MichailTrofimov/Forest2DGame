using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileStopButton : MonoBehaviour, IPointerDownHandler
{
    private PauseMenuController pause;

    void Awake() => pause = FindFirstObjectByType<PauseMenuController>();

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pause == null) pause = FindFirstObjectByType<PauseMenuController>();
        if (pause != null) pause.TogglePause();
    }
}
