using UnityEngine;
using System.Collections.Generic;

public class PlayerHand : MonoBehaviour
{
    public int playerIndex;
    public TilePool pool;
    public List<TileData> hand = new List<TileData>();
    public int handSize = 5;

    public void DrawToFull()
    {
        while (hand.Count < handSize)
        {
            TileData drawn = pool.Draw();
            if (drawn == null) break;
            hand.Add(drawn);
        }
    }

    public void RemoveTile(TileData tile)
    {
        hand.Remove(tile);
    }
}