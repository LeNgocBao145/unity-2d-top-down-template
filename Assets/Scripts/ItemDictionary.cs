using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefabs;
    private Dictionary<int, GameObject> itemDictionary;
    private void Awake()
    {
        itemDictionary = new Dictionary<int, GameObject>();
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            if (itemPrefabs[i] != null)
            {                            
                itemPrefabs[i].id = i + 1;                
            }
        }

        foreach (var item in itemPrefabs)
        {
            if (item != null)
            {
                itemDictionary.Add(item.id, item.gameObject);
            }
        }
    }

    public GameObject GetItemPrefabById(int id)
    {
        itemDictionary.TryGetValue(id, out GameObject prefab);

        if (prefab == null){
            Debug.LogWarning($"Item with ID {id} not found in the dictionary.");
        }

        return prefab;
    }
}
