using UnityEngine;
using System.Collections.Generic;

public class TilePool : MonoBehaviour
{
    public TileData[] allTiles;
    private List<TileData> pool = new List<TileData>();

    void Awake()
    {
        Shuffle();
    }

    public void Shuffle()
    {
        pool.Clear();
        foreach (var tile in allTiles)
            pool.Add(tile);

        // Fisher-Yates shuffle
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            var temp = pool[i];
            pool[i] = pool[j];
            pool[j] = temp;
        }
    }

    public TileData Draw()
    {
        if (pool.Count == 0) return null;
        TileData tile = pool[0];
        pool.RemoveAt(0);
        return tile;
    }

    public int Remaining => pool.Count;
}