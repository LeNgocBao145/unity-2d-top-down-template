using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickupUIController : MonoBehaviour
{
    public static ItemPickupUIController Instance { get; private set; }

    public GameObject itemPopupPrefab;
    public int maxPopups = 3; // Maximum number of popups to show at once
    public float popupDuration = 2f; // Duration for which the popup is visible

    private Queue<GameObject> activePopups = new();
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;            
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowItemPopup(string itemName, Sprite itemIcon)
    {
        GameObject popup = Instantiate(itemPopupPrefab, transform);
        popup.GetComponentInChildren<TMP_Text>().text = itemName;
        Image iconImage = popup.transform.Find("ItemIcon").GetComponent<Image>();
        if (iconImage != null)
        {
            iconImage.sprite = itemIcon;
        }

        if(activePopups.Count >= maxPopups)
        {
            GameObject oldestPopup = activePopups.Dequeue();
            Destroy(oldestPopup);
        }
        activePopups.Enqueue(popup);

        StartCoroutine(FadedOutAndDestroy(popup, popupDuration));
    }

    private IEnumerator FadedOutAndDestroy(GameObject popup, float duration)
    {
        yield return new WaitForSeconds(duration);
        if(popup == null) yield break; // Check if the popup has already been destroyed

        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();
        for (float t = 0; t < 1; t += Time.deltaTime / 0.5f) // Fade out over 0.5 seconds
        {
            if(popup == null) yield break; // Check if the popup has already been destroyed
            canvasGroup.alpha = 1 - t;
            yield return null;
        }
        Destroy(popup);
    }
}
