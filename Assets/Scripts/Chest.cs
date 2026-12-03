using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool isOpen { get; private set; }
    public string ChestID { get; private set; }
    public GameObject itemPrefab; //Item that chest drops when opened
    public Sprite openedChestSprite;

    private void Awake()
    {
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }
    
    public bool CanInteract()
    {
        return !isOpen;
    }

    public void Interact()
    {
        if(!CanInteract()) return;

        // Open the chest
        OpenChest();
    }

    private void OpenChest()
    {       
        SetOpened(true);
        SoundEffectManager.Play("Chest");

        // Drop the item
        if (itemPrefab != null)
        {
            GameObject item = Instantiate(itemPrefab, transform.position + Vector3.down + Vector3.left, Quaternion.identity);
            BounceEffect bounceEffect = item.GetComponent<BounceEffect>();
            if (bounceEffect != null)
            {
                bounceEffect.StartBounce();
            }
        }
    }

    public void SetOpened(bool opened)
    {        
        if (isOpen = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedChestSprite;
        }
    }
}
