using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using TMPro;
using System.IO;

public static class GenerateWebGLUIFont
{
    private const string SourcePath = "Assets/PluginYourGames/Example/Content/Font/Roboto-Regular.ttf";
    private const string Folder = "Assets/Game/Resources/Fonts/WebGL";
    private const string AssetPath = Folder + "/Roboto-Cyrillic-WebGL2.asset";

    [MenuItem("Tools/Fonts/Generate WebGL Cyrillic Font")]
    public static void Generate()
    {
        Font source = AssetDatabase.LoadAssetAtPath<Font>(SourcePath);
        if (source == null)
        {
            Debug.LogError("WebGL font source not found: " + SourcePath);
            return;
        }

        EnsureFolder("Assets/Game");
        EnsureFolder("Assets/Game/Resources");
        EnsureFolder("Assets/Game/Resources/Fonts");
        EnsureFolder(Folder);

        TMP_FontAsset asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetPath);
        if (asset == null)
        {
            asset = TMP_FontAsset.CreateFontAsset(
                source,
                72,
                8,
                GlyphRenderMode.SDFAA,
                2048,
                2048,
                AtlasPopulationMode.Dynamic,
                true);
            if (asset == null)
            {
                Debug.LogError("Could not create TMP font asset.");
                return;
            }
            asset.name = "Roboto-Cyrillic SDF";
            AssetDatabase.CreateAsset(asset, AssetPath);
            AssetDatabase.SaveAssets();
        }

        string[] characters = {
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~",
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ",
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя",
            ".,!?-–—:;()[]/%№«»"
        };
        string chars = string.Concat(characters);
        uint[] unicodeArray = new uint[chars.Length];
        for (int i = 0; i < chars.Length; i++)
            unicodeArray[i] = chars[i];
        asset.TryAddCharacters(unicodeArray, out uint[] missing);
        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        if (asset.atlasTexture != null)
            AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        if (asset.material != null)
            AssetDatabase.AddObjectToAsset(asset.material, asset);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated WebGL TMP font with Cyrillic. Missing glyphs: " + (missing == null ? 0 : missing.Length));
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
