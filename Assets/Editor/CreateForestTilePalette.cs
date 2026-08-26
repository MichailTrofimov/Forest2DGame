using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Creates a real Unity Tile Palette from the existing Plains tiles.
/// It never rewrites the level's current artwork; the empty paint grid is only
/// a separate place for future tilemap painting.
/// </summary>
public static class CreateForestTilePalette
{
    const string PaletteFolder = "Assets/Game/Art/TilePalettes";
    const string PalettePath = PaletteFolder + "/ForestTerrainPalette.prefab";
    const string LevelPath = "Assets/Game/Scenes/Levels/ForestLevel.unity";
    const string TileFolder = "Assets/Game/ThirdParty/2D Pixel Art Platformer Biome - Plains/Tilemap";

    [MenuItem("Tools/Forest Quest/Create Forest Tile Palette")]
    public static void Create()
    {
        EnsureFolder(PaletteFolder);

        var tilePaths = new List<string>();
        AddTiles(tilePaths, "TileGround");
        AddTiles(tilePaths, "TilePlant");
        AddTiles(tilePaths, "TileFence");
        AddTiles(tilePaths, "TileSpikes");
        AddTiles(tilePaths, "TileBackGround");

        var palette = GridPaletteUtility.CreateNewPalette(
            PaletteFolder, "ForestTerrainPalette", GridLayout.CellLayout.Rectangle,
            GridPalette.CellSizing.Manual, Vector3.one, GridLayout.CellSwizzle.XYZ);
        if (palette == null) throw new InvalidOperationException("Не удалось создать Tile Palette.");

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(palette);
        var tilemap = instance.GetComponentInChildren<Tilemap>();
        if (tilemap == null) throw new InvalidOperationException("В палитре отсутствует Tilemap.");

        int x = 0, y = 0;
        foreach (var path in tilePaths)
        {
            var tile = AssetDatabase.LoadAssetAtPath<TileBase>(path);
            if (tile == null) continue;
            tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            x++;
            if (x >= 8) { x = 0; y--; }
        }

        PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction);
        UnityEngine.Object.DestroyImmediate(instance);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        CreateEmptyPaintGrid();
        Debug.Log("[Forest Quest] Tile Palette создана: " + PalettePath);
    }

    static void AddTiles(List<string> paths, string prefix)
    {
        var found = Directory.GetFiles(Path.Combine(Application.dataPath, "Game/ThirdParty/2D Pixel Art Platformer Biome - Plains/Tilemap"), prefix + "*.asset");
        Array.Sort(found, StringComparer.OrdinalIgnoreCase);
        foreach (var full in found)
            paths.Add("Assets" + full.Substring(Application.dataPath.Length).Replace('\\', '/'));
    }

    static void EnsureFolder(string path)
    {
        var parts = path.Split('/');
        var current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            var next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    static void CreateEmptyPaintGrid()
    {
        var scene = EditorSceneManager.OpenScene(LevelPath, OpenSceneMode.Single);
        var existing = GameObject.Find("ForestPaintGrid");
        if (existing == null)
        {
            var root = new GameObject("ForestPaintGrid");
            root.transform.position = Vector3.zero;
            var grid = root.AddComponent<Grid>();
            grid.cellSize = Vector3.one;
            var map = new GameObject("TerrainTilemap");
            map.transform.SetParent(root.transform, false);
            map.AddComponent<Tilemap>();
            map.AddComponent<TilemapRenderer>();
            var collider = map.AddComponent<TilemapCollider2D>();
            collider.enabled = true; // painted tiles should be solid for the player and creatures
            root.tag = "Untagged";
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
