using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class PauseMenuController : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "MainMenu";

    private bool paused;
    private PauseOverlayUI overlay;

    private void Awake()
    {
        Time.timeScale = 1f;
        var overlays = FindObjectsByType<PauseOverlayUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        overlay = overlays.Length > 0 ? overlays[0] : null;
        if (overlay != null) overlay.SetVisible(false);
    }

    public void TogglePause()
    {
        GameAudio.PlayUiClick();
        if (paused) Resume(); else Pause();
    }

    private void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
        if (overlay != null) overlay.SetVisible(true);
    }

    private void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        if (overlay != null) overlay.SetVisible(false);
    }

    private void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    public void ReturnToMenuFromUI()
    {
        GameAudio.PlayUiConfirm();
        BackToMenu();
    }
}
