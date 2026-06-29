using UnityEngine;

public class SlotClick : MonoBehaviour
{
    private DropSlot dropSlot;

    void Start()
    {
        dropSlot = GetComponent<DropSlot>();
    }

    void OnMouseDown()
    {
        PlacementManager.Instance.PlaceItem(dropSlot);

        PlacementPreview.instance.ClearPreview();
    }
}