using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;

    public static InventoryController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            itemDictionary = FindAnyObjectByType<ItemDictionary>();

            // Create slots in the inventory panel
            for (int i = 0; i < slotCount; i++)
            {
                Instantiate(slotPrefab, inventoryPanel.transform);
            }
        }
        else
        {
            Destroy(gameObject);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    itemDictionary = FindAnyObjectByType<ItemDictionary>();

    //    //for (int i = 0; i < slotCount; i++)
    //    //{
    //    //    Slot slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<Slot>();
    //    //    if(i < itemPrefabs.Length)
    //    //    {
    //    //        GameObject item = Instantiate(itemPrefabs[i], slot.transform);
    //    //        item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    //    //        slot.currentItem = item;
    //    //    }
    //    //}
    //}

    public bool AddItemToInventory(GameObject itemPrefab)
    {
        Item itemToAdd = itemPrefab.GetComponent<Item>();
        if(itemToAdd == null)
        {
            Debug.LogWarning("The provided prefab does not have an Item component.");
            return false;
        }

        foreach (Transform child in inventoryPanel.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                if(item != null && item.id == itemToAdd.id)
                {
                    item.AddToStack();
                    Debug.Log("Item collected: " + itemPrefab.name + ". New quantity: " + item.quantity);
                    return true; // Item added successfully
                }
            }
        }

        foreach (Transform child in inventoryPanel.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject item = Instantiate(itemPrefab, slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;

                Debug.Log("Item collected: " + itemPrefab.name);
                return true; // Item added successfully
            }
        }

        Debug.Log("Inventory is full. Cannot add item: " + itemPrefab.name);
        return false; // Inventory full
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> saveDataList = new List<InventorySaveData>();
        foreach (Transform child in inventoryPanel.transform)
        {
            Slot slot = child.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                InventorySaveData saveData = new InventorySaveData
                {
                    itemID = item.id,
                    slotIndex = child.GetSiblingIndex(),
                    quantity = item.quantity
                };
                saveDataList.Add(saveData);
            }
        }
        return saveDataList;
    }

    public void LoadInventoryItems(List<InventorySaveData> saveDataList)
    {
        foreach (Transform slotTransform in inventoryPanel.transform)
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
            if (saveData.slotIndex < slotCount)
            {
                Slot slot = inventoryPanel.transform.GetChild(saveData.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefabById(saveData.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    Item itemComponent = item.GetComponent<Item>();
                    if (itemComponent != null)
                    {
                        itemComponent.quantity = saveData.quantity;
                        itemComponent.UpdateQuantityText();
                    }

                    slot.currentItem = item;
                }
            }
        }
    }
}
