using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public Board board;
    public HandUI handUI;
    public PlayerHand player1Hand;
    public PlayerHand player2Hand;
    private int currentPlayer = 1;

    void Start()
    {
        player1Hand.DrawToFull();
        player2Hand.DrawToFull();
        handUI.hand = player1Hand;
        handUI.Refresh();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TileData selected = handUI.SelectedTile;
            if (selected == null) return;

            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int gridPos = board.WorldToGrid(worldPos);

            bool placed = board.PlaceTile(selected, gridPos.x, gridPos.y, currentPlayer);
            if (placed)
            {
                PlayerHand currentHand = currentPlayer == 1 ? player1Hand : player2Hand;
                currentHand.RemoveTile(selected);
                currentHand.DrawToFull();

                currentPlayer = currentPlayer == 1 ? 2 : 1;

                handUI.hand = currentPlayer == 1 ? player1Hand : player2Hand;
                handUI.Refresh();
            }
        }
    }
}