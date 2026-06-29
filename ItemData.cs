using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ItemData
{
    public string itemID;

    public GameObject prefab;

    public Button inventoryButton;

    [HideInInspector]
    public GameObject spawnedObject;

    [HideInInspector]
    public DropSlot currentSlot;
}