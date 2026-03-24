using UnityEngine;

public class TileVisual : MonoBehaviour
{
    public TextMesh numberText;
    public GameObject connectorNorth;
    public GameObject connectorSouth;
    public GameObject connectorEast;
    public GameObject connectorWest;

    public void Render(TileData data)
    {
        numberText.text = data.number.ToString();
        connectorNorth.SetActive(data.connectNorth);
        connectorSouth.SetActive(data.connectSouth);
        connectorEast.SetActive(data.connectEast);
        connectorWest.SetActive(data.connectWest);
    }
}