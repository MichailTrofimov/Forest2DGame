using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ShapeForestLevel
{
    private const string ScenePath = "Assets/Game/Scenes/Levels/ForestLevel.unity";

    [MenuItem("Tools/Level/Shape Forest Level")]
    public static void Shape()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        SpriteRenderer earthTemplate = FindSprite("RightSlope_Earth");
        SpriteRenderer grassTemplate = FindSprite("Rise_01");
        if (earthTemplate == null || grassTemplate == null)
        {
            Debug.LogError("Terrain templates were not found in ForestLevel.");
            return;
        }

        DeepenPlatforms();
        CreateEarthFill(earthTemplate);
        CreateUnevenEarth(earthTemplate);
        PushMountainsBehindTerrain();

        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("ForestLevel terrain was shaped and saved to the scene.");
    }

    private static void DeepenPlatforms()
    {
        string[] names = {
            "Rise_01", "Rise_02_LeftCorner", "Rest_01", "Rest_01_LeftCorner",
            "Rest_01_RightCorner", "Rest_02", "Rest_02_LeftCorner", "Bridge_02",
            "Bridge_02_LeftCorner", "Bridge_02_RightCorner", "High_01", "High_01_LeftCorner",
            "High_02", "High_03", "RightMiddle_GrassTop", "RightMiddle_Earth",
            "LeftSlope_Earth", "RightSlope_Earth", "FinalRise", "FinalRise_LeftCorner",
            "FinalRise_RightCorner", "Finish_RightCorner"
        };

        foreach (SpriteRenderer renderer in Object.FindObjectsOfType<SpriteRenderer>(true))
        {
            if (renderer == null || !MatchesTerrainName(renderer.name, names) || renderer.drawMode != SpriteDrawMode.Tiled)
                continue;
            float oldHeight = renderer.size.y;
            if (oldHeight > 1.5f)
                continue;

            float newHeight = 2.5f;
            renderer.transform.position += Vector3.down * ((newHeight - oldHeight) * 0.5f);
            renderer.size = new Vector2(renderer.size.x, newHeight);

            BoxCollider2D collider = renderer.GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                collider.offset += Vector2.down * ((newHeight - oldHeight) * 0.5f);
                collider.size = new Vector2(collider.size.x, newHeight);
            }
        }
    }

    private static void CreateEarthFill(SpriteRenderer template)
    {
        if (GameObject.Find("TerrainArt_DeepEarth") != null)
            return;

        GameObject fill = Object.Instantiate(template.gameObject);
        fill.name = "TerrainArt_DeepEarth";
        Undo.RegisterCreatedObjectUndo(fill, "Create deep earth fill");
        fill.transform.SetParent(template.transform.parent, true);
        fill.transform.position = new Vector3(66f, -5.55f, 0.15f);
        SpriteRenderer renderer = fill.GetComponent<SpriteRenderer>();
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(180f, 8f);
        renderer.sortingOrder = -1;
        BoxCollider2D collider = fill.GetComponent<BoxCollider2D>();
        if (collider != null)
        {
            collider.offset = Vector2.zero;
            collider.size = new Vector2(180f, 8f);
        }
    }

    private static void CreateUnevenEarth(SpriteRenderer template)
    {
        float[] positions = {-9f, 15f, 40f, 66f, 93f, 121f, 145f};
        float[] widths = {18f, 13f, 21f, 16f, 24f, 15f, 12f};
        for (int i = 0; i < positions.Length; i++)
        {
            string name = "TerrainArt_EarthStep_" + i;
            if (GameObject.Find(name) != null)
                continue;

            GameObject step = Object.Instantiate(template.gameObject);
            step.name = name;
            Undo.RegisterCreatedObjectUndo(step, "Create uneven earth");
            step.transform.SetParent(template.transform.parent, true);
            step.transform.position = new Vector3(positions[i], -2.0f - (i % 3) * 0.28f, 0.12f);
            SpriteRenderer renderer = step.GetComponent<SpriteRenderer>();
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = new Vector2(widths[i], 2.0f + (i % 2) * 0.7f);
            renderer.sortingOrder = -1;
            BoxCollider2D collider = step.GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                collider.offset = Vector2.zero;
                collider.size = renderer.size;
            }
        }
    }

    private static void PushMountainsBehindTerrain()
    {
        GameObject root = GameObject.Find("BoundaryMountains");
        if (root == null)
            return;
        foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
            renderer.sortingOrder = -2;
    }

    private static SpriteRenderer FindSprite(string objectName)
    {
        foreach (SpriteRenderer renderer in Object.FindObjectsOfType<SpriteRenderer>(true))
            if (renderer != null && renderer.name == objectName)
                return renderer;
        return null;
    }

    private static bool MatchesTerrainName(string name, string[] names)
    {
        for (int i = 0; i < names.Length; i++)
            if (name == names[i])
                return true;
        return false;
    }
}
