using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class LevelExitSign : MonoBehaviour
{
    [SerializeField] private int currentLevelIndex = 1;
    [SerializeField] private float interactionDistance = 2.4f;
    [SerializeField] private Vector2 bubbleOffset = new Vector2(0f, 2.15f);
    [SerializeField] private string promptText = "Для перехода нужны цветочки";

    private Transform player;
    private Camera mainCamera;
    private bool transitionInProgress;
    private Font browserFont;

    private void Awake()
    {
        mainCamera = Camera.main;
        // The scene name is the source of truth. This prevents copied signs
        // from retaining level 1 in their serialized field.
        int sceneLevelIndex = LevelProgression.GetLevelIndex(SceneManager.GetActiveScene().name);
        if (sceneLevelIndex > 0)
            currentLevelIndex = sceneLevelIndex;

        Debug.Log($"[LevelExitSign] Awake scene={SceneManager.GetActiveScene().name}, currentLevelIndex={currentLevelIndex}, savedMax={LevelProgression.GetHighestUnlockedLevelForDebug()}");
        LevelProgression.UnlockLevelsUpTo(currentLevelIndex);
        RefreshPromptText();
    }

    private void OnEnable()
    {
        GameLocalization.Changed += RefreshPromptText;
    }

    private void OnDisable()
    {
        GameLocalization.Changed -= RefreshPromptText;
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
                playerObject = GameObject.Find("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (!IsPlayerNear() || transitionInProgress)
            return;

        bool mobileInteract = player != null && player.GetComponent<PlayerController2D>() != null &&
                              player.GetComponent<PlayerController2D>().ConsumeMobileInteract();
        if (mobileInteract || (Keyboard.current != null && (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.backquoteKey.wasPressedThisFrame)))
        {
            TryAdvance();
        }
    }

    private void OnGUI()
    {
        if (browserFont == null)
            browserFont = Resources.Load<Font>("Fonts/Roboto-Regular");
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || !IsPlayerNear())
            return;

        Vector2 screen = WorldToGuiPoint((Vector2)transform.position + bubbleOffset);
        float scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 1.35f);
        float width = 460f * scale;

        GUIStyle bubble = new GUIStyle(GUI.skin.box)
        {
            padding = new RectOffset(18, 18, 12, 12),
            fontSize = Mathf.RoundToInt(20f * scale),
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            alignment = TextAnchor.MiddleCenter
        };
        bubble.font = browserFont;
        bubble.normal.textColor = Color.white;

        float contentWidth = width - 36f * scale;
        float contentHeight = bubble.CalcHeight(new GUIContent(promptText), contentWidth);
        float height = Mathf.Max(92f * scale, contentHeight + 28f * scale);

        Rect rect = new Rect(
            Mathf.Clamp(screen.x - width * 0.5f, 20f, Screen.width - width - 20f),
            Mathf.Clamp(screen.y - height, 20f, Screen.height - height - 20f),
            width,
            height);

        Color previous = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, 0.96f);
        GUI.Box(rect, promptText, bubble);
        GUI.color = previous;
    }

    private bool IsPlayerNear()
    {
        return player != null && Vector2.Distance(player.position, transform.position) <= interactionDistance;
    }

    private void TryAdvance()
    {
        Debug.Log($"[LevelExitSign] TryAdvance scene={SceneManager.GetActiveScene().name}, currentLevelIndex={currentLevelIndex}, flowers={FlowerWallet.Flowers}");
        if (!LevelProgression.TryGetNextLevelInfo(LevelProgression.GetSceneName(currentLevelIndex), out string calculatedNextSceneName, out int requiredFlowers))
        {
            Debug.LogWarning($"[LevelExitSign] No next level for index={currentLevelIndex}");
            return;
        }

        if (!FlowerWallet.TrySpend(requiredFlowers))
        {
            Debug.LogWarning($"[LevelExitSign] Not enough flowers. required={requiredFlowers}, actual={FlowerWallet.Flowers}");
            GameAudio.PlayUiClick();
            promptText = "Недостаточно цветочков";
            return;
        }

        int nextLevelIndex = currentLevelIndex + 1;
        LevelProgression.UnlockLevelsUpTo(nextLevelIndex);
        Debug.Log($"[LevelExitSign] UNLOCKED next level={nextLevelIndex}; loading scene={calculatedNextSceneName}; savedMax={LevelProgression.GetHighestUnlockedLevelForDebug()}");
        promptText = "Переход...";
        GameAudio.PlayUiConfirm();
        Vector3 flyerTarget = transform.position + new Vector3(bubbleOffset.x, bubbleOffset.y, 0f);
        FlowerSpendFlyer.FlyFromHudToWorld(flyerTarget, requiredFlowers);
        StartCoroutine(LoadNextLevelAfterDelay(calculatedNextSceneName));
    }

    private void RefreshPromptText()
    {
        if (LevelProgression.TryGetNextLevelInfo(LevelProgression.GetSceneName(currentLevelIndex), out _, out int requiredFlowers))
            promptText = GameLocalization.T(
                "LevelExitPrompt",
                $"Для перехода нужно {requiredFlowers} цветочков\nНажмите E",
                $"Need {requiredFlowers} flowers to continue\nPress E");
        else
            promptText = string.Empty;
    }

    private System.Collections.IEnumerator LoadNextLevelAfterDelay(string nextSceneName)
    {
        transitionInProgress = true;
        yield return new WaitForSecondsRealtime(0.75f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    private Vector2 WorldToGuiPoint(Vector2 world)
    {
        Vector3 screen = mainCamera.WorldToScreenPoint(world);
        return new Vector2(screen.x, Screen.height - screen.y);
    }
}
