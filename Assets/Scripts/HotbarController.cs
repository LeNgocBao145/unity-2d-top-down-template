using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject hotbarSlotPrefab;
    public int numOfSlots = 10;

    private ItemDictionary itemDictionary;
    private Key[] hotbarKeys;

    private void Awake() {
        itemDictionary = FindAnyObjectByType<ItemDictionary>();

        // Initialize hotbar keys (1-0)
        hotbarKeys = new Key[numOfSlots];
        for (int i = 0; i < numOfSlots; i++)
        {
            hotbarKeys[i] = i < 9 ? (Key)(i + Key.Digit1) : Key.Digit0; // Keys 1-9 and 0
        }

        // Create hotbar slots
        for (int i = 0; i < numOfSlots; i++)
        {
            Instantiate(hotbarSlotPrefab, hotbarPanel.transform);            
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < hotbarKeys.Length; i++)
        {
            if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {
                // Handle hotbar slot selection
                Debug.Log($"Hotbar slot {i + 1} selected.");
                // Use item in slot
                UseItemInSlot(i);
            }
        }
    }

    void UseItemInSlot(int index)
    {
        Slot slot = hotbarPanel.transform.GetChild(index).GetComponent<Slot>();
        if (slot != null)
        {
            if(slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if (item != null)
                {
                    item.UseItem();
                }
            }
        }
    }

    public List<InventorySaveData> GetHotbarItems()
    {
        List<InventorySaveData> saveDataList = new List<InventorySaveData>();
        foreach (Transform child in hotbarPanel.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                InventorySaveData saveData = new InventorySaveData
                {
                    itemID = slot.currentItem.GetComponent<Item>().id,
                    slotIndex = child.GetSiblingIndex()
                };
                saveDataList.Add(saveData);
            }
        }
        return saveDataList;
    }

    public void LoadHotbarItems(List<InventorySaveData> saveDataList)
    {
        foreach (Transform slotTransform in hotbarPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Destroy(slot.currentItem);
                slot.currentItem = null;
            }
        }

        foreach (InventorySaveData saveData in saveDataList)
        {
            if (saveData.slotIndex < numOfSlots)
            {
                Slot slot = hotbarPanel.transform.GetChild(saveData.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefabById(saveData.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem = item;
                }
            }
        }
    }
}
