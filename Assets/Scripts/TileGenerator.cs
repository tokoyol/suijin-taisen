using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class TileGenerator
{
    [MenuItem("Number Battle/Generate All Tiles")]
    public static void GenerateAllTiles()
    {
        var patterns = new List<(string name, bool n, bool s, bool e, bool w)>
        {
            ("N",    true,  false, false, false),
            ("S",    false, true,  false, false),
            ("E",    false, false, true,  false),
            ("W",    false, false, false, true),
            ("NS",   true,  true,  false, false),
            ("EW",   false, false, true,  true),
            ("NE",   true,  false, true,  false),
            ("NW",   true,  false, false, true),
            ("SE",   false, true,  true,  false),
            ("SW",   false, true,  false, true),
            ("NSE",  true,  true,  true,  false),
            ("NSW",  true,  true,  false, true),
            ("NEW",  true,  false, true,  true),
            ("SEW",  false, true,  true,  true),
            ("NSEW", true,  true,  true,  true),
        };

        for (int number = 1; number <= 5; number++)
        {
            foreach (var p in patterns)
            {
                string assetName = $"Tile_{number}_{p.name}";
                string path = $"Assets/ScriptableObjects/{assetName}.asset";

                // skip if already exists
                if (AssetDatabase.LoadAssetAtPath<TileData>(path) != null) continue;

                TileData tile = ScriptableObject.CreateInstance<TileData>();
                tile.number = number;
                tile.connectNorth = p.n;
                tile.connectSouth = p.s;
                tile.connectEast = p.e;
                tile.connectWest = p.w;

                AssetDatabase.CreateAsset(tile, path);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Generated all tiles!");
    }

    [MenuItem("Number Battle/Assign Tiles To Pool")]
    public static void AssignTilesToPool()
    {
        // Find the TilePool in the scene
        TilePool pool = Object.FindFirstObjectByType<TilePool>();
        if (pool == null)
        {
            Debug.LogError("No TilePool found in scene!");
            return;
        }

        // Load all TileData assets from ScriptableObjects folder
        string[] guids = AssetDatabase.FindAssets("t:TileData", new[] { "Assets/ScriptableObjects" });
        TileData[] tiles = new TileData[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            tiles[i] = AssetDatabase.LoadAssetAtPath<TileData>(path);
        }

        pool.allTiles = tiles;
        UnityEditor.EditorUtility.SetDirty(pool);
        Debug.Log($"Assigned {tiles.Length} tiles to TilePool!");
    }
}