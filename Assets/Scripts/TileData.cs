using UnityEngine;

[CreateAssetMenu(fileName = "NewTile", menuName = "Number Battle/Tile Data")]
public class TileData : ScriptableObject
{
    public int number;          // 1 to 5
    public bool connectNorth;
    public bool connectSouth;
    public bool connectEast;
    public bool connectWest;
}
