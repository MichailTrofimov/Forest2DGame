using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class BakeMainMenuText
{
    private const string ScenePath = "Assets/Game/Scenes/Menu/MainMenu.unity";

    [MenuItem("Tools/UI/Bake Main Menu Text")]
    public static void Bake()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts/WebGL/Roboto-Cyrillic-WebGL2");
        if (font == null)
        {
            Debug.LogError("Static WebGL font was not found.");
            return;
        }

        ConvertUnder("MainMenuPanel", font);
        ConvertUnder("LevelSelectPanel", font);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Main menu text baked into the scene.");
    }

    private static void ConvertUnder(string rootName, TMP_FontAsset font)
    {
        GameObject root = GameObject.Find(rootName);
        if (root == null)
        {
            GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].scene.IsValid() && all[i].name == rootName)
                {
                    root = all[i];
                    break;
                }
            }
        }
        if (root == null)
            return;

        Text[] texts = root.GetComponentsInChildren<Text>(true);
        foreach (Text legacy in texts)
        {
            if (legacy == null || !legacy.enabled || IsLevelNumber(legacy.transform))
                continue;
            if (legacy.GetComponentInChildren<TextMeshProUGUI>(true) != null)
            {
                legacy.enabled = false;
                continue;
            }

            GameObject child = new GameObject(legacy.gameObject.name + "_TMP");
            child.transform.SetParent(legacy.transform, false);
            child.transform.SetAsFirstSibling();
            TextMeshProUGUI tmp = child.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = legacy.text;
            tmp.fontSize = legacy.fontSize;
            tmp.color = legacy.color;
            tmp.alignment = ToAlignment(legacy.alignment);
            tmp.enableWordWrapping = legacy.horizontalOverflow != HorizontalWrapMode.Overflow;
            tmp.raycastTarget = legacy.raycastTarget;
            tmp.richText = legacy.supportRichText;
            RectTransform from = legacy.rectTransform;
            RectTransform to = tmp.rectTransform;
            to.anchorMin = from.anchorMin;
            to.anchorMax = from.anchorMax;
            to.anchoredPosition = from.anchoredPosition;
            to.sizeDelta = from.sizeDelta;
            to.pivot = from.pivot;
            to.localScale = from.localScale;
            legacy.enabled = false;
        }
    }

    private static bool IsLevelNumber(Transform child)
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

    private static TextAlignmentOptions ToAlignment(TextAnchor anchor)
    {
        switch (anchor)
        {
            case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
            case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
            case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
            case TextAnchor.MiddleLeft: return TextAlignmentOptions.Left;
            case TextAnchor.MiddleRight: return TextAlignmentOptions.Right;
            case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
            case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
            case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
            default: return TextAlignmentOptions.Center;
        }
    }
}
