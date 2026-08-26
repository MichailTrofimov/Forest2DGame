using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Assigns a static TMP atlas containing Latin and Cyrillic glyphs to every
/// scene text. Static glyphs are required for WebGL/Yandex builds because
/// dynamic font atlas population is not reliable in the browser.
/// </summary>
public static class WebGLTextFontBootstrap
{
    private static TMP_FontAsset font;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        font = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL2");
        if (font == null)
            font = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL");
        if (font == null)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Apply();
    }

    public static void Apply()
    {
        if (font == null)
            return;

        TMP_Text[] texts = Resources.FindObjectsOfTypeAll<TMP_Text>();
        for (int i = 0; i < texts.Length; i++)
        {
            TMP_Text text = texts[i];
            if (text == null || !text.gameObject.scene.IsValid())
                continue;
            text.font = font;
        }

        // Pause/death overlays and older scene UI still contain legacy
        // UI.Text components. Legacy fonts often lose Cyrillic glyphs in
        // WebGL, so mirror them into TMP objects using the static WebGL font.
        Text[] legacy = Resources.FindObjectsOfTypeAll<Text>();
        for (int i = 0; i < legacy.Length; i++)
        {
            Text source = legacy[i];
            if (source == null || !source.gameObject.scene.IsValid() || !source.enabled)
                continue;
            if (source.GetComponentInChildren<TMP_Text>(true) != null)
                continue;

            GameObject mirror = new GameObject(source.gameObject.name + "_TMP", typeof(RectTransform), typeof(TextMeshProUGUI));
            mirror.transform.SetParent(source.transform, false);
            RectTransform rect = (RectTransform)mirror.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = mirror.GetComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = source.text;
            tmp.fontSize = source.fontSize;
            tmp.fontStyle = source.fontStyle == FontStyle.Bold ? FontStyles.Bold : FontStyles.Normal;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = source.color;
            tmp.raycastTarget = false;
            source.enabled = false;
        }
    }
}
