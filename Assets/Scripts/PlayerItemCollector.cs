using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;
    private ItemPickupUIController itemPickupUIController;

    private void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
        itemPickupUIController = FindAnyObjectByType<ItemPickupUIController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();

            if (item != null)
            {
                bool itemAdded = inventoryController.AddItemToInventory(item.gameObject);

                if (itemAdded)
                {
                    item.OnPickup(); // Call the OnPickup method of the item
                    Destroy(collision.gameObject); // Remove the item from the scene
                }
            }
        }
    }
}
