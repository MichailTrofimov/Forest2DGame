using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class AddMobileControlsToLevels
{
    static readonly string[] Levels = {
        "Assets/Game/Scenes/Levels/ForestLevel.unity",
        "Assets/Game/Scenes/Levels/ForestLevel2.unity",
        "Assets/Game/Scenes/Levels/ForestLevel3.unity",
        "Assets/Game/Scenes/Levels/ForestLevel4.unity",
        "Assets/Game/Scenes/Levels/ForestLevel5.unity"
    };

    [MenuItem("Tools/Forest Quest/Add Mobile Controls To Levels")]
    public static void AddToLevels()
    {
        foreach (var path in Levels)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (GameObject.Find("MobileControlsCanvas") != null) continue;

            var canvasObject = new GameObject("MobileControlsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(MobileControlsCanvas));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            CreateButton(canvasObject.transform, "MobileLeft", "◀", MobileHoldButton.ActionType.MoveLeft, new Vector2(120, 105), new Vector2(120, 95), new Vector2(0, 0));
            CreateButton(canvasObject.transform, "MobileRight", "▶", MobileHoldButton.ActionType.MoveRight, new Vector2(260, 105), new Vector2(120, 95), new Vector2(0, 0));
            CreateButton(canvasObject.transform, "MobileJump", "▲", MobileHoldButton.ActionType.Jump, new Vector2(-120, 105), new Vector2(120, 95), new Vector2(1, 0));

            if (Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        Debug.Log("[Forest Quest] Mobile controls added to all five levels.");
    }

    static void CreateButton(Transform parent, string name, string glyph, MobileHoldButton.ActionType action, Vector2 anchored, Vector2 size, Vector2 anchor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(MobileHoldButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = anchored;
        rect.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.color = new Color(0.04f, 0.08f, 0.10f, 0.68f);
        image.raycastTarget = true;
        var button = go.AddComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock { normalColor = image.color, highlightedColor = new Color(0.25f, 0.55f, 0.45f, 0.8f), pressedColor = new Color(0.65f, 0.9f, 0.7f, 0.9f), selectedColor = image.color, disabledColor = image.color, colorMultiplier = 1f, fadeDuration = 0.05f };
        var label = new GameObject("Glyph", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(go.transform, false);
        var text = label.GetComponent<Text>();
        text.text = glyph;
        text.fontSize = 52;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        var labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero; labelRect.offsetMax = Vector2.zero;
        go.GetComponent<MobileHoldButton>().Configure(action);
    }
}
