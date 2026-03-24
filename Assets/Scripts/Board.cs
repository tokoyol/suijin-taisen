using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public int width = 7;
    public int height = 7;
    public float cellSize = 1.2f;
    public GameObject cellPrefab;
    public GameObject tilePrefab;

    private GameObject[,] cells;
    private Tile[,] placedTiles;
    public ScoreManager scoreManager;


    void Start()
    {
        cells = new GameObject[width, height];
        placedTiles = new Tile[width, height];
        DrawGrid();
    }

    void DrawGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = GridToWorld(x, y);
                GameObject cell = Instantiate(cellPrefab, pos, Quaternion.identity);
                cell.transform.parent = transform;
                cell.name = $"Cell_{x}_{y}";
                cells[x, y] = cell;
            }
        }
    }

    public bool PlaceTile(TileData data, int x, int y, int owner)
    {
        if (!IsInBounds(x, y) || placedTiles[x, y] != null) return false;

        Vector3 pos = GridToWorld(x, y);
        GameObject tileObj = Instantiate(tilePrefab, pos, Quaternion.identity);
        tileObj.transform.parent = transform;

        Tile tile = tileObj.GetComponent<Tile>();
        tile.gridPosition = new Vector2Int(x, y);
        tile.Setup(data, owner);

        placedTiles[x, y] = tile;

        ScoreChecker checker = new ScoreChecker(placedTiles, width, height);
        int points = checker.CheckAllHands(x, y);
        if (points > 0)
        {
            Debug.Log($"Player {owner} scored {points} points!");
            if (scoreManager != null) scoreManager.AddScore(owner, points);
        }
        return true;
    }

    public bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(x * cellSize, y * cellSize, 0);
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int y = Mathf.RoundToInt(worldPos.y / cellSize);
        return new Vector2Int(x, y);
    }

    public List<Vector2Int> GetEmptyCells()
    {
        var result = new List<Vector2Int>();
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (placedTiles[x, y] == null)
                    result.Add(new Vector2Int(x, y));
        return result;
    }

    public void PlaceTileTemp(TileData data, int x, int y, int owner)
    {
        if (!IsInBounds(x, y) || placedTiles[x, y] != null) return;
        GameObject tileObj = Instantiate(tilePrefab, GridToWorld(x, y), Quaternion.identity);
        tileObj.transform.parent = transform;
        Tile tile = tileObj.GetComponent<Tile>();
        tile.gridPosition = new Vector2Int(x, y);
        tile.Setup(data, owner);
        placedTiles[x, y] = tile;
    }

    public void RemoveTileTemp(int x, int y)
    {
        if (!IsInBounds(x, y) || placedTiles[x, y] == null) return;
        Destroy(placedTiles[x, y].gameObject);
        placedTiles[x, y] = null;
    }

    public Tile[,] GetPlacedTiles()
    {
        return placedTiles;
    }
}