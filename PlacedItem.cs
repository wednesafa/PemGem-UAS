using UnityEngine;

public class PlacedItem : MonoBehaviour
{
    public ItemData itemData;

    void OnMouseDown()
    {
        PlacementManager.Instance.OnItemClicked(itemData);
    }
}