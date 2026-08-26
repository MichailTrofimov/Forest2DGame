using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public static class CreateMobileControlsPrefab
{
    const string Folder = "Assets/Game/Art/UI";
    const string Path = Folder + "/MobileControls.prefab";

    [MenuItem("Tools/Forest Quest/Create Mobile Controls Prefab")]
    public static void Create()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Game/Art")) AssetDatabase.CreateFolder("Assets/Game", "Art");
            AssetDatabase.CreateFolder("Assets/Game/Art", "UI");
        }

        var root = new GameObject("MobileControls", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(EventSystem), typeof(InputSystemUIInputModule));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;

        Make(root.transform, "Left", "◀", new Vector2(120, 105), new Vector2(120, 95), new Vector2(0, 0), MobileHoldButton.ActionType.MoveLeft);
        Make(root.transform, "Right", "▶", new Vector2(260, 105), new Vector2(120, 95), new Vector2(0, 0), MobileHoldButton.ActionType.MoveRight);
        Make(root.transform, "Jump", "▲", new Vector2(-120, 105), new Vector2(120, 95), new Vector2(1, 0), MobileHoldButton.ActionType.Jump);
        MakeStop(root.transform);
        MakePauseOverlay(root.transform);
        MakeDeathOverlay(root.transform);

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, Path);
        Object.DestroyImmediate(root);
        Selection.activeObject = prefab;
        AssetDatabase.SaveAssets();
        Debug.Log("MobileControls prefab created: " + Path);
    }

    static void MakeStop(Transform parent)
    {
        var go = new GameObject("Stop", typeof(RectTransform), typeof(Image), typeof(Button), typeof(MobileStopButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(1, 1); rect.pivot = new Vector2(1, 1); rect.anchoredPosition = new Vector2(-22, -22); rect.sizeDelta = new Vector2(82, 58);
        var image = go.GetComponent<Image>(); image.color = new Color(0.06f, 0.1f, 0.12f, 0.72f); image.raycastTarget = true;
        var button = go.GetComponent<Button>(); button.transition = Selectable.Transition.ColorTint;
        var label = new GameObject("Glyph", typeof(RectTransform), typeof(Text)); label.transform.SetParent(go.transform, false);
        var text = label.GetComponent<Text>(); text.text = "STOP"; text.fontSize = 23; text.fontStyle = FontStyle.Bold; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false;
        var lr = label.GetComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
    }

    static void MakePauseOverlay(Transform parent)
    {
        var panel = new GameObject("PauseOverlay", typeof(RectTransform), typeof(Image), typeof(PauseOverlayUI));
        panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(.5f,.5f); rect.anchorMax = new Vector2(.5f,.5f); rect.pivot = new Vector2(.5f,.5f); rect.anchoredPosition = Vector2.zero; rect.sizeDelta = new Vector2(560, 350);
        panel.GetComponent<Image>().color = new Color(.04f,.07f,.08f,.94f);
        var overlay = panel.GetComponent<PauseOverlayUI>();
        MakePauseButton(panel.transform, "Continue", "Продолжить", new Vector2(0, 25), overlay, true);
        MakePauseButton(panel.transform, "Menu", "В меню", new Vector2(0, -90), overlay, false);
        panel.SetActive(false);
    }

    static void MakePauseButton(Transform parent, string name, string labelText, Vector2 position, PauseOverlayUI overlay, bool cont)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(PauseActionButton)); go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f); rect.pivot = new Vector2(.5f,.5f); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(360, 72);
        go.GetComponent<Image>().color = new Color(.15f,.3f,.22f,.95f);
        var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text)); textGo.transform.SetParent(go.transform, false); var text = textGo.GetComponent<Text>(); text.text = labelText; text.fontSize = 28; text.fontStyle = FontStyle.Bold; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false; var tr = textGo.GetComponent<RectTransform>(); tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one; tr.offsetMin=Vector2.zero; tr.offsetMax=Vector2.zero;
        go.GetComponent<PauseActionButton>().Configure(cont ? PauseActionButton.ActionType.Continue : PauseActionButton.ActionType.Menu);
    }

    static void MakeDeathOverlay(Transform parent)
    {
        var panel = new GameObject("DeathOverlay", typeof(RectTransform), typeof(Image), typeof(DeathOverlayUI)); panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f); rect.pivot=new Vector2(.5f,.5f); rect.anchoredPosition=Vector2.zero; rect.sizeDelta=new Vector2(760,360);
        panel.GetComponent<Image>().color = new Color(.04f,.04f,.05f,.94f);
        var title = new GameObject("Title", typeof(RectTransform), typeof(Text)); title.transform.SetParent(panel.transform,false); var tt=title.GetComponent<Text>(); tt.text="ВЫ ПОГИБЛИ"; tt.fontSize=48; tt.fontStyle=FontStyle.Bold; tt.alignment=TextAnchor.MiddleCenter; tt.color=Color.white; tt.raycastTarget=false; var tr=title.GetComponent<RectTransform>(); tr.anchorMin=tr.anchorMax=new Vector2(.5f,.5f); tr.anchoredPosition=new Vector2(0,95); tr.sizeDelta=new Vector2(680,90);
        var button = new GameObject("Retry", typeof(RectTransform), typeof(Image), typeof(Button), typeof(DeathRetryButton)); button.transform.SetParent(panel.transform,false); var br=button.GetComponent<RectTransform>(); br.anchorMin=br.anchorMax=new Vector2(.5f,.5f); br.anchoredPosition=new Vector2(0,-75); br.sizeDelta=new Vector2(460,92); button.GetComponent<Image>().color=new Color(.15f,.3f,.22f,.98f);
        var label=new GameObject("Label",typeof(RectTransform),typeof(Text)); label.transform.SetParent(button.transform,false); var tx=label.GetComponent<Text>(); tx.text="Попробовать снова"; tx.fontSize=30; tx.fontStyle=FontStyle.Bold; tx.alignment=TextAnchor.MiddleCenter; tx.color=Color.white; tx.raycastTarget=false; var lr=label.GetComponent<RectTransform>(); lr.anchorMin=Vector2.zero; lr.anchorMax=Vector2.one; lr.offsetMin=Vector2.zero; lr.offsetMax=Vector2.zero;
        panel.SetActive(false);
    }

    static void Make(Transform parent, string name, string glyph, Vector2 pos, Vector2 size, Vector2 anchor, MobileHoldButton.ActionType action)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(MobileHoldButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = pos; rect.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.color = new Color(0.06f, 0.1f, 0.12f, 0.72f);
        image.raycastTarget = true;
        var button = go.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = image.color; colors.highlightedColor = new Color(0.3f, 0.65f, 0.5f, 0.85f); colors.pressedColor = new Color(0.75f, 1f, 0.8f, 0.95f);
        button.colors = colors;
        var label = new GameObject("Glyph", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(go.transform, false);
        var text = label.GetComponent<Text>();
        text.text = glyph; text.fontSize = 52; text.fontStyle = FontStyle.Bold; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false;
        var lr = label.GetComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        go.GetComponent<MobileHoldButton>().Configure(action);
    }
}
