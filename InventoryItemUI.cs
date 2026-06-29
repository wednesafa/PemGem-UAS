using UnityEngine;

public class InventoryItemUI : MonoBehaviour
{
    public string itemID;

    public void SelectItem()
    {
        // CLICK SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        // POSISI ICON UI
        Vector3 spawnPosition =
            transform.position;

        // CONVERT UI TO WORLD
        spawnPosition =
            Camera.main.ScreenToWorldPoint(
                new Vector3(
                    spawnPosition.x,
                    spawnPosition.y,
                    5f
                )
            );

        // SPAWN GHOST
        PlacementPreview.instance.SelectItem(
            itemID,
            spawnPosition
        );

        // SELECT ITEM
        PlacementManager.Instance.SelectItem(itemID);

        Debug.Log(itemID + " selected");
    }
}