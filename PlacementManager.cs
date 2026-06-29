using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    public static PlacementManager Instance;

    [Header("Items")]
    public ItemData[] items;

    [Header("Parent")]
    public Transform spawnedParent;

    [Header("UI")]
    public GameObject confirmButton;
    public GameObject restartButton;

    private ItemData selectedItem;

    void Awake()
    {
        Instance = this;
    }

    // =========================
    // PILIH ITEM DARI INVENTORY
    // =========================
    public void SelectItem(string itemID)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].itemID == itemID)
            {
                selectedItem = items[i];

                Debug.Log("Selected: " + itemID);

                break;
            }
        }
    }

    // =========================
    // PICKUP ITEM
    // =========================
    public void PickUpItem(ItemData item)
    {
        selectedItem = item;

        if (item.currentSlot != null)
        {
            item.currentSlot.placedItem = null;
        }

        Debug.Log("Pickup: " + item.itemID);
    }

    // =========================
    // KLIK OBJECT = SWAP
    // =========================
    public void OnItemClicked(ItemData clickedItem)
    {
        // BELUM ADA ITEM DIPILIH
        if (selectedItem == null)
        {
            selectedItem = clickedItem;

            Debug.Log("Selected: " + clickedItem.itemID);

            return;
        }

        // KLIK ITEM SAMA
        if (selectedItem == clickedItem)
        {
            selectedItem = null;

            Debug.Log("Cancel Selection");

            return;
        }

        // SLOT
        DropSlot slotA = selectedItem.currentSlot;
        DropSlot slotB = clickedItem.currentSlot;

        // CEGAH NULL
        if (slotA == null || slotB == null)
        {
            return;
        }

        // TUKAR SLOT
        slotA.placedItem = clickedItem;
        slotB.placedItem = selectedItem;

        // UPDATE SLOT
        selectedItem.currentSlot = slotB;
        clickedItem.currentSlot = slotA;

        // PINDAH OBJECT
        selectedItem.spawnedObject.transform
            .SetPositionAndRotation(
                slotB.transform.position,
                slotB.transform.rotation
            );

        clickedItem.spawnedObject.transform
            .SetPositionAndRotation(
                slotA.transform.position,
                slotA.transform.rotation
            );

        // SWAP SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.placeItem
        );

        Debug.Log("SWAP SUCCESS");

        selectedItem = null;
    }

    // =========================
    // TARUH ITEM KE SLOT
    // =========================
    public void PlaceItem(DropSlot newSlot)
    {
        if (selectedItem == null)
            return;

        DropSlot oldSlot = selectedItem.currentSlot;

        // ITEM DI SLOT TUJUAN
        ItemData targetItem = newSlot.placedItem;

        // SLOT SUDAH ADA ISI
        if (targetItem != null)
        {
            // ITEM SAMA
            if (targetItem == selectedItem)
            {
                return;
            }

            DropSlot selectedOldSlot =
                selectedItem.currentSlot;

            // ITEM SUDAH PUNYA SLOT
            if (selectedOldSlot != null)
            {
                // PINDAH TARGET KE SLOT LAMA
                targetItem.currentSlot =
                    selectedOldSlot;

                selectedOldSlot.placedItem =
                    targetItem;

                targetItem.spawnedObject.transform
                    .SetPositionAndRotation(
                        selectedOldSlot.transform.position,
                        selectedOldSlot.transform.rotation
                    );
            }
            else
            {
                // KEMBALIKAN KE INVENTORY
                targetItem.currentSlot = null;

                if (targetItem.inventoryButton != null)
                {
                    targetItem.inventoryButton.gameObject
                        .SetActive(true);
                }

                if (targetItem.spawnedObject != null)
                {
                    targetItem.spawnedObject.SetActive(false);
                }
            }
        }
        else
        {
            // SLOT BARU KOSONG
            if (oldSlot != null)
            {
                oldSlot.placedItem = null;
            }
        }

        // SPAWN OBJECT
        if (selectedItem.spawnedObject == null)
        {
            selectedItem.spawnedObject =
                Instantiate(
                    selectedItem.prefab,
                    spawnedParent
                );

            PlacedItem placed =
                selectedItem.spawnedObject
                .AddComponent<PlacedItem>();

            placed.itemData = selectedItem;
        }

        // AKTIFKAN OBJECT
        selectedItem.spawnedObject.SetActive(true);

        // PINDAH OBJECT
        selectedItem.spawnedObject.transform
            .SetPositionAndRotation(
                newSlot.transform.position,
                newSlot.transform.rotation
            );

        // BOUNCE EFFECT
        BounceEffect bounce =
            selectedItem.spawnedObject
            .GetComponent<BounceEffect>();

        if (bounce == null)
        {
            bounce =
                selectedItem.spawnedObject
                .AddComponent<BounceEffect>();
        }

        bounce.PlayBounce();

        // PLACE SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.placeItem
        );

        // UPDATE SLOT
        newSlot.placedItem = selectedItem;

        selectedItem.currentSlot = newSlot;

        // HIDE INVENTORY
        if (selectedItem.inventoryButton != null)
        {
            selectedItem.inventoryButton.gameObject
                .SetActive(false);
        }

        // HILANGKAN GHOST
        if (PlacementPreview.instance != null)
        {
            PlacementPreview.instance.ClearPreview();
        }

        // CEK ITEM
        CheckAllPlaced();

        selectedItem = null;
    }

    // =========================
    // RESTART
    // =========================
    public void RestartPlacement()
    {
        for (int i = 0; i < items.Length; i++)
        {
            // KOSONGKAN SLOT
            if (items[i].currentSlot != null)
            {
                items[i].currentSlot.placedItem = null;
                items[i].currentSlot = null;
            }

            // HIDE OBJECT
            if (items[i].spawnedObject != null)
            {
                items[i].spawnedObject.SetActive(false);
            }

            // SHOW INVENTORY
            if (items[i].inventoryButton != null)
            {
                items[i].inventoryButton.gameObject
                    .SetActive(true);
            }
        }

        // HIDE CONFIRM
        if (confirmButton != null)
        {
            confirmButton.SetActive(false);
        }

        // HIDE RESTART
        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        // CLEAR GHOST
        if (PlacementPreview.instance != null)
        {
            PlacementPreview.instance.ClearPreview();
        }

        selectedItem = null;

        Debug.Log("RESTART");
    }

    // =========================
    // CHECK ALL PLACED
    // =========================
    void CheckAllPlaced()
    {
        bool allPlaced = true;

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].currentSlot == null)
            {
                allPlaced = false;
            }
        }

        // SHOW CONFIRM
        if (confirmButton != null)
        {
            confirmButton.SetActive(allPlaced);
        }

        // SHOW RESTART
        if (restartButton != null)
        {
            restartButton.SetActive(allPlaced);
        }
    }
}

