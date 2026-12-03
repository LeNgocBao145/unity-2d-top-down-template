using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;
    public float minDropDistance = 2f; // Minimum distance to consider the item dropped outside the inventory
    public float maxDropDistance = 3f; // Maximum distance to consider the item dropped outside the inventory

    InventoryController inventoryController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        inventoryController = InventoryController.Instance;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        canvasGroup.alpha = 0.6f; // Optional: make the item semi-transparent while dragging
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1.0f; // Optional: restore the item's opacity after dragging

        Slot dropSlot = eventData.pointerEnter?.transform.GetComponentInParent<Slot>();
        Slot originalSlot = originalParent.GetComponent<Slot>();

        if (dropSlot == originalSlot)
        {
            transform.SetParent(originalParent);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            return;
        }

        if(dropSlot != null)
        {
            if (dropSlot.currentItem != null)
            {
                Item draggedItem = GetComponent<Item>();
                Item targetItem = dropSlot.currentItem.GetComponent<Item>();

                if(draggedItem.id == targetItem.id)
                {
                    // If the items are of the same type, stack them
                    targetItem.AddToStack(draggedItem.quantity);
                    originalSlot.currentItem = null; // Clear the original slot's current item reference
                    Destroy(gameObject);
                    return;
                }
                else
                {
                    // If the item is dropped on a valid empty slot, set it as the current item of that slot
                    dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                    originalSlot.currentItem = dropSlot.currentItem;
                    dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                    dropSlot.currentItem = gameObject;
                    transform.SetParent(dropSlot.transform);
                    
                    GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                }

            }else
            {
                originalSlot.currentItem = null; // Clear the original slot's current item reference

                dropSlot.currentItem = gameObject;
                transform.SetParent(dropSlot.transform);
                
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }            
            
        }
        else
        {
            if(!IsWithInInventoryPanel(eventData.position))
            {
                dropItem(originalSlot);
            }
            else
            {
                // If the item is not dropped on a valid slot, return it to its original slot
                transform.SetParent(originalParent);
            }
        }        
    }

    bool IsWithInInventoryPanel(Vector2 position)
    {
        RectTransform inventoryRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, position);
    }

    void dropItem(Slot originalSlot)
    {
        // The dragged object is a UI instance (and may have been moved to the
        // canvas root). Spawn the registered item prefab instead so the world
        // copy starts from its authored prefab state.
        Item item = GetComponent<Item>();
        if (item == null)
        {
            Debug.LogError("The dragged object does not have an Item component.", this);
            return;
        }

        int quantity = item.quantity;

        if(quantity > 1)
        {
            item.RemoveFromStack();

            transform.SetParent(originalSlot.transform);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            quantity = 1; // Only drop one item from the stack
        }
        else
        {
            originalSlot.currentItem = null; // Clear the original slot's current item reference
        }

        ItemDictionary itemDictionary = FindAnyObjectByType<ItemDictionary>();
        GameObject worldItemPrefab = item != null && itemDictionary != null
            ? itemDictionary.GetItemPrefabById(item.id)
            : null;

        if (worldItemPrefab == null)
        {
            Debug.LogError("Could not find a world item prefab for the dropped item.", this);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Could not drop the item because no object with the Player tag was found.", this);
            return;
        }

        Transform playerTransform = player.transform;
        Vector2 dropOffset = Random.insideUnitCircle.normalized * Random.Range(minDropDistance, maxDropDistance);
        Vector2 dropPos = (Vector2) playerTransform.position + dropOffset;

        GameObject worldItem = Instantiate(worldItemPrefab, dropPos, Quaternion.identity);  
        Item droppedItem = worldItem.GetComponent<Item>();
        if (droppedItem != null)
        {
            droppedItem.quantity = 1;            
        }

        BounceEffect bounceEffect = worldItem.GetComponent<BounceEffect>();
        if (bounceEffect != null)
        {
            bounceEffect.StartBounce();
        }

        if (quantity <= 1 && originalSlot.currentItem == null)
        {
            Destroy(gameObject);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Right)
        {
            Item item = GetComponent<Item>();
            if (item != null)
            {
                SplitStack();
            }
        }
    }

    private void SplitStack()
    {
        Item item = GetComponent<Item>();
        if (item == null || item.quantity <= 1) return;
        
        int splitQuantity = item.quantity / 2;
        if(splitQuantity <= 0) return;

        item.RemoveFromStack(splitQuantity);

        GameObject splitItemObj = item.CloneItem(splitQuantity);

        if (inventoryController == null || splitItemObj == null) return; 

        foreach(Transform slotTransform in inventoryController.inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                splitItemObj.transform.SetParent(slot.transform);
                splitItemObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = splitItemObj;
                return;
            }
        }
        
        item.AddToStack(splitQuantity);
        Destroy(splitItemObj);
    }
}
