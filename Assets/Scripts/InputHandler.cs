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
        yield return new WaitForSeconds(0.8f); // brief pause so it feels natural

        // Pick a random tile from AI hand
        if (player2Hand.hand.Count == 0) { playerTurn = true; yield break; }
        TileData aiTile = player2Hand.hand[Random.Range(0, player2Hand.hand.Count)];

        // Find a random empty cell
        List<Vector2Int> emptyCells = board.GetEmptyCells();
        if (emptyCells.Count == 0) { playerTurn = true; yield break; }

        Vector2Int cell = emptyCells[Random.Range(0, emptyCells.Count)];
        board.PlaceTile(aiTile, cell.x, cell.y, 2);
        player2Hand.RemoveTile(aiTile);
        player2Hand.DrawToFull();

        playerTurn = true;
    }
}