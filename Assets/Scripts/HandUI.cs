using UnityEngine;
using UnityEngine.UI;

public class HandUI : MonoBehaviour
{
    public PlayerHand hand;
    public GameObject handTilePrefab;
    public Transform handContainer;

    private int selectedIndex = -1;
    public TileData SelectedTile => selectedIndex >= 0 && selectedIndex < hand.hand.Count
        ? hand.hand[selectedIndex] : null;

    public void Refresh()
    {
        foreach (Transform child in handContainer)
            Destroy(child.gameObject);

        selectedIndex = -1;

        for (int i = 0; i < hand.hand.Count; i++)
        {
            int idx = i;
            TileData tile = hand.hand[i];

            GameObject btn = Instantiate(handTilePrefab, handContainer);
            Text txt = btn.GetComponentInChildren<Text>();
            if (txt != null) txt.text = tile.number.ToString();

            // Set connector dots
            Transform dotN = btn.transform.Find("Dot_North");
            Transform dotS = btn.transform.Find("Dot_South");
            Transform dotE = btn.transform.Find("Dot_East");
            Transform dotW = btn.transform.Find("Dot_West");

            if (dotN != null) dotN.gameObject.SetActive(tile.connectNorth);
            if (dotS != null) dotS.gameObject.SetActive(tile.connectSouth);
            if (dotE != null) dotE.gameObject.SetActive(tile.connectEast);
            if (dotW != null) dotW.gameObject.SetActive(tile.connectWest);

            Button b = btn.GetComponent<Button>();
            b.onClick.AddListener(() =>
            {
                selectedIndex = idx;
                HighlightSelected();
            });
        }
    }

    void HighlightSelected()
    {
        int i = 0;
        foreach (Transform child in handContainer)
        {
            Image img = child.GetComponent<Image>();
            img.color = (i == selectedIndex)
                ? new Color(1f, 0.85f, 0.2f) // yellow highlight
                : Color.white;
            i++;
        }
    }
}