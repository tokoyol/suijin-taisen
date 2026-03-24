using UnityEngine;

public class Tile : MonoBehaviour
{
    public TileData data;
    public Vector2Int gridPosition;
    public int ownerIndex;

    private SpriteRenderer sr;
    private TileVisual visual;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        visual = GetComponent<TileVisual>();
    }

    public void Setup(TileData tileData, int owner)
    {
        data = tileData;
        SetOwner(owner);
        visual.Render(tileData);
    }

    public void SetOwner(int owner)
    {
        ownerIndex = owner;
        switch (owner)
        {
            case 1: sr.color = new Color(0.4f, 0.6f, 1f); break;
            case 2: sr.color = new Color(1f, 0.4f, 0.4f); break;
            default: sr.color = Color.white; break;
        }
    }
}