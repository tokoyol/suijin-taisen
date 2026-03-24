using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InputHandler : MonoBehaviour
{
    public Board board;
    public HandUI handUI;
    public PlayerHand player1Hand;
    public PlayerHand player2Hand;
    private bool playerTurn = true;

    void Start()
    {
        player1Hand.DrawToFull();
        player2Hand.DrawToFull();
        handUI.hand = player1Hand;
        handUI.Refresh();
    }

    void Update()
    {
        if (!playerTurn) return;

        if (Input.GetMouseButtonDown(0))
        {
            TileData selected = handUI.SelectedTile;
            if (selected == null) return;

            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int gridPos = board.WorldToGrid(worldPos);

            bool placed = board.PlaceTile(selected, gridPos.x, gridPos.y, 1);
            if (placed)
            {
                player1Hand.RemoveTile(selected);
                player1Hand.DrawToFull();
                handUI.Refresh();
                playerTurn = false;
                StartCoroutine(AITurn());
            }
        }
    }

    IEnumerator AITurn()
    {
        yield return new WaitForSeconds(0.8f);

        if (player2Hand.hand.Count == 0) { playerTurn = true; yield break; }

        List<Vector2Int> emptyCells = board.GetEmptyCells();
        if (emptyCells.Count == 0) { playerTurn = true; yield break; }

        // Find the best tile + cell combination
        TileData bestTile = null;
        Vector2Int bestCell = Vector2Int.zero;
        int bestScore = -1;

        foreach (TileData tile in player2Hand.hand)
        {
            foreach (Vector2Int cell in emptyCells)
            {
                // Temporarily place the tile to check score
                board.PlaceTileTemp(tile, cell.x, cell.y, 2);
                ScoreChecker checker = new ScoreChecker(board.GetPlacedTiles(), board.width, board.height);
                int score = checker.CheckAllHands(cell.x, cell.y);
                board.RemoveTileTemp(cell.x, cell.y);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestTile = tile;
                    bestCell = cell;
                }
            }
        }

        board.PlaceTile(bestTile, bestCell.x, bestCell.y, 2);
        player2Hand.RemoveTile(bestTile);
        player2Hand.DrawToFull();

        playerTurn = true;
    }
}