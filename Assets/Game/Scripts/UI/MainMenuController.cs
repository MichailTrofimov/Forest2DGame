using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button levelOneButton;
    [SerializeField] private Button levelTwoButton;
    [SerializeField] private Button levelThreeButton;
    [SerializeField] private Button levelFourButton;
    [SerializeField] private Button levelFiveButton;
    [SerializeField] private Button levelSixButton;
    [SerializeField] private Button levelSevenButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button languageButton;

    private bool initialized;
    private TextMeshProUGUI coinsValueLabel;
    private TMP_FontAsset uiFontAsset;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapStartMenu()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.name == "ForestLevel")
            return;

        if (activeScene.name != "MainMenu")
            return;

        if (FindAnyObjectByType<MainMenuController>() != null)
            return;

        GameObject controller = new GameObject("MainMenuController");
        DontDestroyOnLoad(controller);
        controller.AddComponent<MainMenuController>();
    }

    private void Awake()
    {
        uiFontAsset = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL2");
        if (uiFontAsset == null)
            uiFontAsset = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL");
        if (uiFontAsset == null)
            uiFontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF - Fallback");
        if (uiFontAsset == null)
            uiFontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (uiFontAsset == null)
            uiFontAsset = TMP_Settings.defaultFontAsset;

        ResolveSceneReferences();
        CreateLocalizedTexts();
        ApplyUIFontToScene();

        WireButton(playButton, ShowLevelSelect);
        WireLevelButton(levelOneButton, 1);
        WireLevelButton(levelTwoButton, 2);
        WireLevelButton(levelThreeButton, 3);
        WireLevelButton(levelFourButton, 4);
        WireLevelButton(levelFiveButton, 5);
        WireButton(backButton, ShowMainMenu);
        WireButton(settingsButton, ToggleSettingsLabel);
        WireButton(languageButton, ToggleLanguageLabel);

        RefreshLevelButtons();
        SetButtonVisible(levelSixButton, false);
        SetButtonVisible(levelSevenButton, false);
        SetPanel(mainMenuPanel, true);
        SetPanel(levelSelectPanel, false);
        initialized = true;
    }

    private void OnEnable()
    {
        RefreshLevelButtons();
    }

    private void ResolveSceneReferences()
    {
        if (mainMenuPanel == null)
            mainMenuPanel = FindSceneObject("MainMenuPanel");
        if (levelSelectPanel == null)
            levelSelectPanel = FindSceneObject("LevelSelectPanel");
        if (playButton == null)
            playButton = FindButton("PlayButton");
        if (levelOneButton == null)
            levelOneButton = FindButton("Level01Button");
        if (levelTwoButton == null)
            levelTwoButton = FindButton("Level02Button");
        if (levelThreeButton == null)
            levelThreeButton = FindButton("Level03Button");
        if (levelFourButton == null)
            levelFourButton = FindButton("Level04Button");
        if (levelFiveButton == null)
            levelFiveButton = FindButton("Level05Button");
        if (levelSixButton == null)
            levelSixButton = FindButton("Level06Button");
        if (levelSevenButton == null)
            levelSevenButton = FindButton("Level07Button");
        if (backButton == null)
            backButton = FindButton("BackButton");
        if (settingsButton == null)
            settingsButton = FindButton("SettingsButton");
        if (languageButton == null)
            languageButton = FindButton("LanguageButton");
    }

    private static GameObject FindSceneObject(string name)
    {
        GameObject obj = GameObject.Find(name);
        if (obj != null)
            return obj;

        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = 0; i < objects.Length; i++)
        {
            GameObject candidate = objects[i];
            if (candidate != null && candidate.name == name && candidate.scene.IsValid())
                return candidate;
        }

        return null;
    }

    public void ShowMainMenu()
    {
        if (initialized)
            GameAudio.PlayUiClick();

        SetPanel(mainMenuPanel, true);
        SetPanel(levelSelectPanel, false);
        RefreshLevelButtons();
    }

    public void ShowLevelSelect()
    {
        GameAudio.PlayUiConfirm();
        SetPanel(mainMenuPanel, false);
        SetPanel(levelSelectPanel, true);
        // Refresh after enabling the panel so Unity's UI hierarchy is live.
        RefreshLevelButtons();
    }

    private void StartLevel(int levelIndex)
    {
        GameAudio.PlayUiConfirm();
        Time.timeScale = 1f;
        LevelProgression.UnlockLevelsUpTo(levelIndex);
        Destroy(gameObject);
        SceneManager.LoadScene(LevelProgression.GetSceneName(levelIndex));
    }

    private static void SetPanel(GameObject panel, bool visible)
    {
        if (panel != null)
            panel.SetActive(visible);
    }

    private static void SetButtonVisible(Button button, bool visible)
    {
        if (button != null)
            button.gameObject.SetActive(visible);
    }

    private void CreateLocalizedTexts()
    {
        CreateOrAttachTMP(mainMenuPanel, "PlayButton/Label", "PlayButton_TMP");
        CreateOrAttachTMP(mainMenuPanel, "SettingsButton/Label", "SettingsButton_TMP");
        CreateOrAttachTMP(mainMenuPanel, "LanguageButton/Label", "LanguageButton_TMP");
        CreateOrAttachTMP(levelSelectPanel, "BackButton/Label", "BackButton_TMP");
        CreateOrAttachTMP(levelSelectPanel, "LevelTitlePlaque/LevelTitle", "LevelTitle_TMP");
        CreateOrAttachTMP(mainMenuPanel, "TitlePlaque/Title", "Title_TMP");

        // Some menu versions use different child names. Convert every remaining
        // legacy UI.Text in-place, preserving its RectTransform exactly.
        ConvertLegacyTexts(mainMenuPanel);
        ConvertLegacyTexts(levelSelectPanel);

        BindCoinsLabel();
    }

    private void BindCoinsLabel()
    {
        if (coinsValueLabel != null)
            return;

        Transform panelTransform = mainMenuPanel != null ? mainMenuPanel.transform : null;
        if (panelTransform == null)
        {
            GameObject panelObject = FindSceneObject("MainMenuPanel");
            if (panelObject != null)
                panelTransform = panelObject.transform;
        }

        Transform hud = FindDeepChild(panelTransform, "CoinsHUD");

        if (hud == null)
            return;

        coinsValueLabel = hud.GetComponentInChildren<TextMeshProUGUI>(true);

        if (coinsValueLabel == null)
            return;

        coinsValueLabel.font = TMP_Settings.defaultFontAsset;
        if (uiFontAsset != null)
            coinsValueLabel.font = uiFontAsset;
        coinsValueLabel.fontStyle = FontStyles.Bold;
        coinsValueLabel.enableWordWrapping = false;
        coinsValueLabel.raycastTarget = false;
    }

    private static void CreateOrAttachTMP(GameObject root, string objectName, string tmpName)
    {
        if (root == null)
            return;

        Transform target = FindDeepChild(root.transform, objectName);
        if (target == null)
            return;

        Text legacy = target.GetComponent<Text>();
        if (legacy == null)
            return;

        if (target.GetComponentInChildren<TextMeshProUGUI>(true) != null)
        {
            legacy.enabled = false;
            return;
        }

        ConvertLegacyText(legacy, tmpName);
    }

    private static void ConvertLegacyTexts(GameObject root)
    {
        if (root == null)
            return;

        Text[] legacyTexts = root.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < legacyTexts.Length; i++)
        {
            Text legacy = legacyTexts[i];
            if (legacy == null || !legacy.enabled)
                continue;
            // Keep the hand-placed level-number labels untouched; their
            // locked/unlocked tint is managed separately below.
            if (IsUnderLevelButton(legacy.transform))
                continue;
            if (legacy.GetComponentInChildren<TextMeshProUGUI>(true) != null)
            {
                legacy.enabled = false;
                continue;
            }

            ConvertLegacyText(legacy, legacy.gameObject.name + "_TMP");
        }
    }

    private static bool IsUnderLevelButton(Transform child)
    {
        Transform current = child;
        while (current != null)
        {
            if (current.name.StartsWith("Level0") && current.name.EndsWith("Button"))
                return true;
            current = current.parent;
        }
        return false;
    }

    private static void ConvertLegacyText(Text legacy, string tmpName)
    {
        if (legacy == null)
            return;

        GameObject tmpObject = new GameObject(tmpName);
        tmpObject.transform.SetParent(legacy.transform, false);
        tmpObject.transform.SetAsFirstSibling();

        TextMeshProUGUI tmp = tmpObject.AddComponent<TextMeshProUGUI>();
        tmp.text = legacy.text;
        tmp.font = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL2");
        if (tmp.font == null)
            tmp.font = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL");
        if (tmp.font == null)
            tmp.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF - Fallback");
        if (tmp.font == null)
            tmp.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (tmp.font == null)
            tmp.font = TMP_Settings.defaultFontAsset;
        tmp.fontSize = legacy.fontSize;
        tmp.color = legacy.color;
        tmp.alignment = ConvertAlignment(legacy.alignment);
        tmp.enableWordWrapping = legacy.horizontalOverflow != HorizontalWrapMode.Overflow;
        tmp.raycastTarget = legacy.raycastTarget;
        tmp.richText = legacy.supportRichText;
        tmp.overflowMode = legacy.verticalOverflow == VerticalWrapMode.Truncate
            ? TextOverflowModes.Truncate
            : TextOverflowModes.Overflow;
        tmp.margin = Vector4.zero;
        tmp.rectTransform.anchorMin = legacy.rectTransform.anchorMin;
        tmp.rectTransform.anchorMax = legacy.rectTransform.anchorMax;
        tmp.rectTransform.anchoredPosition = legacy.rectTransform.anchoredPosition;
        tmp.rectTransform.sizeDelta = legacy.rectTransform.sizeDelta;
        tmp.rectTransform.pivot = legacy.rectTransform.pivot;
        tmp.rectTransform.localScale = legacy.rectTransform.localScale;
        legacy.enabled = false;
    }

    private void ApplyUIFontToScene()
    {
        if (uiFontAsset == null)
            return;

        if (mainMenuPanel != null)
        {
            TMP_Text[] texts = mainMenuPanel.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] != null)
                    texts[i].font = uiFontAsset;
            }
        }

        if (levelSelectPanel != null)
        {
            TMP_Text[] texts = levelSelectPanel.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] != null)
                    texts[i].font = uiFontAsset;
            }
        }

        if (coinsValueLabel != null)
            coinsValueLabel.font = uiFontAsset;

        // Labels are visual-only. They must never sit above a Button and steal
        // pointer/touch events from its full clickable rectangle.
        DisableTextRaycasts(playButton);
        DisableTextRaycasts(settingsButton);
        DisableTextRaycasts(languageButton);
        DisableTextRaycasts(backButton);
        DisableTextRaycasts(levelOneButton);
        DisableTextRaycasts(levelTwoButton);
        DisableTextRaycasts(levelThreeButton);
        DisableTextRaycasts(levelFourButton);
        DisableTextRaycasts(levelFiveButton);
    }

    private static void DisableTextRaycasts(Button button)
    {
        if (button == null)
            return;
        foreach (TMP_Text text in button.GetComponentsInChildren<TMP_Text>(true))
            if (text != null) text.raycastTarget = false;
        foreach (Text text in button.GetComponentsInChildren<Text>(true))
            if (text != null) text.raycastTarget = false;
    }

    private static Transform FindDeepChild(Transform parent, string childName)
    {
        if (parent == null)
            return null;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == childName)
                return child;

            Transform nested = FindDeepChild(child, childName);
            if (nested != null)
                return nested;
        }

        return null;
    }

    private static TextAlignmentOptions ConvertAlignment(TextAnchor anchor)
    {
        switch (anchor)
        {
            case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
            case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
            case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
            case TextAnchor.MiddleLeft: return TextAlignmentOptions.Left;
            case TextAnchor.MiddleCenter: return TextAlignmentOptions.Center;
            case TextAnchor.MiddleRight: return TextAlignmentOptions.Right;
            case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
            case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
            case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
            default: return TextAlignmentOptions.Center;
        }
    }

    private void RefreshLevelButtons()
    {
        int activeSceneLevel = LevelProgression.GetLevelIndex(SceneManager.GetActiveScene().name);
        int savedMax = LevelProgression.GetHighestUnlockedLevelForDebug();
        Debug.Log($"[MainMenuController] Refresh menu scene={SceneManager.GetActiveScene().name}, activeSceneLevel={activeSceneLevel}, savedMaxUnlocked={savedMax}");
        LevelProgression.UnlockLevelsUpTo(activeSceneLevel);
        Sprite openButtonSprite = levelOneButton != null ? levelOneButton.GetComponent<Image>()?.sprite : null;
        SetLevelButtonState(levelOneButton, 1, openButtonSprite);
        SetLevelButtonState(levelTwoButton, 2, openButtonSprite);
        SetLevelButtonState(levelThreeButton, 3, openButtonSprite);
        SetLevelButtonState(levelFourButton, 4, openButtonSprite);
        SetLevelButtonState(levelFiveButton, 5, openButtonSprite);
    }

    private static void SetLevelButtonState(Button button, int levelIndex, Sprite openButtonSprite)
    {
        if (button == null)
            return;

        bool unlocked = LevelProgression.IsLevelUnlocked(levelIndex);
        button.gameObject.SetActive(true);
        button.enabled = true;
        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            Sprite openSprite = openButtonSprite != null ? openButtonSprite : Resources.Load<Sprite>("UI/forest_level_hd");
            Sprite lockedSprite = Resources.Load<Sprite>("UI/forest_level_locked_hd");
            Sprite chosen = unlocked ? openSprite : lockedSprite;
            if (chosen != null)
                image.sprite = chosen;
        }
        button.interactable = unlocked;
        if (unlocked)
            button.interactable = true;
        if (unlocked)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.selectedColor = Color.white;
            colors.pressedColor = Color.white;
            colors.disabledColor = Color.white;
            button.colors = colors;
        }
        ApplyButtonTint(button, unlocked);
        SetLockOverlay(button, !unlocked);

        Text[] labels = button.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < labels.Length; i++)
        {
            if (labels[i].gameObject.name == "LockOverlay")
                continue;
            labels[i].color = unlocked ? Color.white : new Color(0.55f, 0.55f, 0.55f, 1f);
        }

        Debug.Log($"[MainMenuController] Button {button.name} level={levelIndex}: unlocked={unlocked}, interactable={button.interactable}, sprite={(image != null && image.sprite != null ? image.sprite.name : "null")}");

        CanvasGroup group = button.GetComponent<CanvasGroup>();
        if (group != null)
        {
            // Locked buttons remain fully opaque; only their artwork is dimmed.
            group.alpha = 1f;
            group.interactable = unlocked;
            group.blocksRaycasts = unlocked;
        }
    }

    private static void ApplyButtonTint(Button button, bool unlocked)
    {
        Graphic graphic = button.targetGraphic;
        if (graphic == null)
            graphic = button.GetComponent<Graphic>();

        if (graphic != null)
            // Use one consistent locked appearance for every level.
            graphic.color = Color.white;
    }

    private static void SetLockOverlay(Button button, bool locked)
    {
        Transform overlay = button.transform.Find("LockImage");
        if (overlay == null)
            overlay = button.transform.Find("LockOverlay");

        if (overlay != null)
            overlay.gameObject.SetActive(locked);
    }

    private static void WireButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null)
            return;

        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private void WireLevelButton(Button button, int levelIndex)
    {
        if (button == null)
            return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => StartLevel(levelIndex));
    }

    private static void ToggleSettingsLabel()
    {
        GameAudio.PlayUiClick();
        Debug.Log("Settings button pressed. Settings screen is reserved for the next update.");
    }

    private static void ToggleLanguageLabel()
    {
        GameAudio.PlayUiClick();
        Debug.Log("Language button pressed. Language selection is reserved for the next update.");
    }

    private void OnGUI()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
            return;

        if (coinsValueLabel != null)
            coinsValueLabel.text = CoinWallet.SavedCoins.ToString();
    }

    private static Button FindButton(string name)
    {
        GameObject obj = GameObject.Find(name);
        if (obj != null)
            return obj.GetComponent<Button>();

        // Level buttons live under an initially inactive panel, so GameObject.Find
        // cannot see them during Awake. Include inactive scene objects explicitly.
        Button[] allButtons = Resources.FindObjectsOfTypeAll<Button>();
        for (int i = 0; i < allButtons.Length; i++)
        {
            Button candidate = allButtons[i];
            if (candidate == null || candidate.name != name)
                continue;
            if (candidate.gameObject.scene.IsValid())
                return candidate;
        }

        return null;
    }
}
