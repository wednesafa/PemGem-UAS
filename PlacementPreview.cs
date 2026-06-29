using UnityEngine;

public class PlacementPreview : MonoBehaviour
{
    public static PlacementPreview instance;

    [Header("ALL GHOST DATA")]
    public GhostData[] ghostItems;

    private GameObject currentGhost;

    private string currentItemID;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (currentGhost == null)
            return;

        FollowMouse();
    }

    void FollowMouse()
    {
        Ray ray =
            Camera.main.ScreenPointToRay(
                Input.mousePosition
            );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Vector3 targetPosition =
                hit.point;

            // BIAR TIDAK MELAYANG
            targetPosition.y += 0.02f;

            // CEK SLOT
            DropSlot slot =
                hit.collider.GetComponent<DropSlot>();

            // SNAP KE SLOT
            if (slot != null)
            {
                float distance =
                    Vector3.Distance(
                        hit.point,
                        slot.transform.position
                    );

                if (distance < 0.7f)
                {
                    targetPosition =
                        slot.transform.position;

                    currentGhost.transform.rotation =
                        slot.transform.rotation;

                    currentGhost.transform.localScale =
                        Vector3.one;
                }
                else
                {
                    currentGhost.transform.rotation =
                        Quaternion.identity;
                }
            }

            // PINDAHKAN GHOST
            currentGhost.transform.position =
                targetPosition;
        }
    }

    // PILIH ITEM
    public void SelectItem(
        string itemID,
        Vector3 startPosition
    )
    {
        currentItemID = itemID;

        // HAPUS GHOST LAMA
        if (currentGhost != null)
        {
            Destroy(currentGhost);
        }

        // CARI GHOST SESUAI ITEM ID
        for (int i = 0; i < ghostItems.Length; i++)
        {
            if (ghostItems[i].itemID == itemID)
            {
                currentGhost =
                    Instantiate(
                        ghostItems[i].ghostPrefab,
                        startPosition,
                        Quaternion.identity
                    );

                break;
            }
        }
    }

    // HILANGKAN GHOST
    public void ClearPreview()
    {
        if (currentGhost != null)
        {
            Destroy(currentGhost);
        }
    }

    public string GetCurrentItem()
    {
        return currentItemID;
    }
}