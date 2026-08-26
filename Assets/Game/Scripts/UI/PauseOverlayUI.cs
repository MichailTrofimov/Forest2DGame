using UnityEngine;

public sealed class PauseOverlayUI : MonoBehaviour
{
    private PauseMenuController controller;
    void Awake() => controller = FindFirstObjectByType<PauseMenuController>();
    public void SetVisible(bool visible) => gameObject.SetActive(visible);
    public void ContinueGame()
    {
        if (controller == null) controller = FindFirstObjectByType<PauseMenuController>();
        if (controller != null) controller.TogglePause();
    }
    public void ReturnToMenu()
    {
        if (controller == null) controller = FindFirstObjectByType<PauseMenuController>();
        if (controller != null) controller.ReturnToMenuFromUI();
    }
}
