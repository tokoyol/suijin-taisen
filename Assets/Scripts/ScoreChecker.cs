using UnityEngine;
using System.Collections.Generic;

public class ScoreChecker
{
    private Tile[,] tiles;
    private int width;
    private int height;

    public ScoreChecker(Tile[,] tiles, int width, int height)
    {
        this.tiles = tiles;
        this.width = width;
        this.height = height;
    }

    // Sequential: connected adjacent tiles form a run of consecutive numbers
    int CheckSequenceJoin(int x, int y)
    {
        Tile tile = tiles[x, y];
        if (tile == null) return 0;

        // Build the full connected chain via BFS
        var visited = new HashSet<Vector2Int>();
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(new Vector2Int(x, y));
        visited.Add(new Vector2Int(x, y));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var n in GetConnectedNeighborPositions(current.x, current.y))
            {
                if (!visited.Contains(n))
                {
                    visited.Add(n);
                    queue.Enqueue(n);
                }
            }
        }

        // Collect all numbers in the chain
        var numbers = new List<int>();
        foreach (var pos in visited)
            numbers.Add(tiles[pos.x, pos.y].data.number);

        numbers.Sort();

        // Find longest consecutive sequence
        int best = 1;
        int streak = 1;
        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] == numbers[i - 1] + 1) { streak++; best = Mathf.Max(best, streak); }
            else streak = 1;
        }

        Debug.Log("Chain numbers: " + string.Join(",", numbers) + " best streak: " + best);

        return best >= 2 ? best * 10 : 0;
    }
    // Matched: connected adjacent tiles share the same number
    int CheckSameNumberJoin(int x, int y)
    {
        Tile tile = tiles[x, y];
        if (tile == null) return 0;

        int matches = 0;
        var connected = GetConnectedNeighbors(x, y);
        foreach (var n in connected)
            if (n.data.number == tile.data.number) matches++;

        return matches * 15;
    }

    // Get neighbors that are actually connected via matching connectors
    List<Tile> GetConnectedNeighbors(int x, int y)
    {
        var result = new List<Tile>();
        Tile tile = tiles[x, y];
        if (tile == null) return result;

        // North
        if (tile.data.connectNorth && IsInBounds(x, y + 1) && tiles[x, y + 1] != null
            && tiles[x, y + 1].data.connectSouth)
            result.Add(tiles[x, y + 1]);
        // South
        if (tile.data.connectSouth && IsInBounds(x, y - 1) && tiles[x, y - 1] != null
            && tiles[x, y - 1].data.connectNorth)
            result.Add(tiles[x, y - 1]);
        // East
        if (tile.data.connectEast && IsInBounds(x + 1, y) && tiles[x + 1, y] != null
            && tiles[x + 1, y].data.connectWest)
            result.Add(tiles[x + 1, y]);
        // West
        if (tile.data.connectWest && IsInBounds(x - 1, y) && tiles[x - 1, y] != null
            && tiles[x - 1, y].data.connectEast)
            result.Add(tiles[x - 1, y]);

        return result;
    }

    public int CheckAllHands(int x, int y)
    {
        int score = 0;
        score += CheckSequenceJoin(x, y);
        score += CheckSameNumberJoin(x, y);
        score += CheckLoopJoin(x, y);
        score += CheckCompleteJoin(x, y);
        return score;
    }

    // Loop: connected tiles form a closed cycle
    int CheckLoopJoin(int x, int y)
    {
        Tile start = tiles[x, y];
        if (start == null) return 0;

        // BFS to find if we can return to start through connections
        var visited = new HashSet<Vector2Int>();
        var queue = new Queue<Vector2Int>();
        var startPos = new Vector2Int(x, y);

        var neighbors = GetConnectedNeighborPositions(x, y);
        foreach (var n in neighbors)
            queue.Enqueue(n);

        visited.Add(startPos);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (visited.Contains(current)) continue;
            visited.Add(current);

            var nextNeighbors = GetConnectedNeighborPositions(current.x, current.y);
            foreach (var n in nextNeighbors)
            {
                if (n == startPos && visited.Count >= 3)
                    return visited.Count * 10; // loop found
                if (!visited.Contains(n))
                    queue.Enqueue(n);
            }
        }
        return 0;
    }

    // Complete: a path where both ends are one-way (dead ends)
    int CheckCompleteJoin(int x, int y)
    {
        Tile tile = tiles[x, y];
        if (tile == null) return 0;

        // Count how many connectors this tile has
        int connectorCount = 0;
        if (tile.data.connectNorth) connectorCount++;
        if (tile.data.connectSouth) connectorCount++;
        if (tile.data.connectEast) connectorCount++;
        if (tile.data.connectWest) connectorCount++;

        // One-way tile (single connector) that connects to another one-way tile
        if (connectorCount == 1)
        {
            var connected = GetConnectedNeighbors(x, y);
            foreach (var n in connected)
            {
                int nConnectors = 0;
                if (n.data.connectNorth) nConnectors++;
                if (n.data.connectSouth) nConnectors++;
                if (n.data.connectEast) nConnectors++;
                if (n.data.connectWest) nConnectors++;
                if (nConnectors == 1)
                    return 20; // two dead ends connected
            }
        }
        return 0;
    }

    // Returns grid positions of connected neighbors
    List<Vector2Int> GetConnectedNeighborPositions(int x, int y)
    {
        var result = new List<Vector2Int>();
        Tile tile = tiles[x, y];
        if (tile == null) return result;

        if (tile.data.connectNorth && IsInBounds(x, y + 1) && tiles[x, y + 1] != null
            && tiles[x, y + 1].data.connectSouth)
            result.Add(new Vector2Int(x, y + 1));
        if (tile.data.connectSouth && IsInBounds(x, y - 1) && tiles[x, y - 1] != null
            && tiles[x, y - 1].data.connectNorth)
            result.Add(new Vector2Int(x, y - 1));
        if (tile.data.connectEast && IsInBounds(x + 1, y) && tiles[x + 1, y] != null
            && tiles[x + 1, y].data.connectWest)
            result.Add(new Vector2Int(x + 1, y));
        if (tile.data.connectWest && IsInBounds(x - 1, y) && tiles[x - 1, y] != null
            && tiles[x - 1, y].data.connectEast)
            result.Add(new Vector2Int(x - 1, y));

        return result;
    }

    bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }
}