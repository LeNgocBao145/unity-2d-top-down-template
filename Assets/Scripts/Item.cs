using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int id;
    public string itemName;
    public int quantity = 1;

    private TMP_Text quantityText;

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        UpdateQuantityText();
    }

    public void UpdateQuantityText()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : string.Empty;
        }
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        UpdateQuantityText();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Math.Min(amount, quantity);
        quantity -= removed;
        UpdateQuantityText();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        if (cloneItem != null)
        {
            cloneItem.quantity = newQuantity;
        }
        cloneItem.UpdateQuantityText();
        return clone;
    }

    public virtual void OnPickup()
    {        
        Sprite itemIcon = GetComponent<Image>().sprite;
        if(ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPopup(itemName, itemIcon);
        }
    }

    public virtual void UseItem()
    {
        Debug.Log($"Using item: {itemName}");
        // Implement item usage logic here
    }
}
