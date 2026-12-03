using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    public static bool skipNextLoad = false;

    [SerializeField] private PolygonCollider2D defaultBoundary;

    private InventoryController inventoryController;
    private HotbarController hotbarController;
    private string saveLocation;
    private List<Chest> chests;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitComponent();

        if (skipNextLoad)
        {
            skipNextLoad = false;
            ResetToDefaultBoundary();
            return;
        }

        LoadGame();
    }

    private void ResetToDefaultBoundary()
    {
        if (defaultBoundary == null) return;

        CinemachineConfiner2D confiner = FindAnyObjectByType<CinemachineConfiner2D>();
        if (confiner != null)
        {
            confiner.BoundingShape2D = defaultBoundary;
            confiner.InvalidateBoundingShapeCache();
        }
    }

    void InitComponent()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "save.json");
        inventoryController = FindAnyObjectByType<InventoryController>();
        hotbarController = FindAnyObjectByType<HotbarController>();
        chests = FindObjectsByType<Chest>().ToList();
    }

    // Update is called once per frame
    public void SaveGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        CinemachineConfiner2D confiner = FindAnyObjectByType<CinemachineConfiner2D>();
        if (player == null || confiner == null || confiner.BoundingShape2D == null || inventoryController == null || hotbarController == null)
        {
            Debug.LogError("Unable to save the game because a required save dependency is missing.", this);
            return;
        }

        SaveData saveData = new SaveData
        {
            playerPosition = player.transform.position,
            mapBoundary = confiner.BoundingShape2D.gameObject.name,
            inventorySaveData = inventoryController.GetInventoryItems(),
            hotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestSaveData()
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    List<ChestSaveData> GetChestSaveData()
    {
        List<ChestSaveData> chestSaveDataList = new List<ChestSaveData>();
        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID,
                isOpened = chest.isOpen
            };
            chestSaveDataList.Add(chestSaveData);
        }
        return chestSaveDataList;
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            if (saveData == null)
            {
                Debug.LogError("Unable to load the save file because its contents are invalid.", this);
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            CinemachineConfiner2D confiner = FindAnyObjectByType<CinemachineConfiner2D>();
            GameObject savedBoundary = GameObject.Find(saveData.mapBoundary);
            if (player == null || confiner == null || savedBoundary == null)
            {
                Debug.LogError("Unable to load the game because the saved Player or map boundary could not be found.", this);
                return;
            }

            PolygonCollider2D mapBoundary = savedBoundary.GetComponent<PolygonCollider2D>();
            if (mapBoundary == null)
            {
                Debug.LogError("Unable to load the game because the saved map boundary is not a PolygonCollider2D.", this);
                return;
            }

            player.transform.position = saveData.playerPosition;
            confiner.BoundingShape2D = mapBoundary;
            inventoryController?.LoadInventoryItems(saveData.inventorySaveData ?? new List<InventorySaveData>());
            hotbarController?.LoadHotbarItems(saveData.hotbarSaveData ?? new List<InventorySaveData>());
            LoadChestStates(saveData.chestSaveData ?? new List<ChestSaveData>());

            MapController_Manual.Instance?.HighLightArea(saveData.mapBoundary);
            MapController_Dynamic.Instance?.GenerateMap(mapBoundary);
        }
        else
        {
            SaveGame();
        }
    }

    void LoadChestStates(List<ChestSaveData> chestSaveDataList)
    {
        foreach (ChestSaveData chestSaveData in chestSaveDataList)
        {
            Chest chest = chests.Find(c => c.ChestID == chestSaveData.chestID);
            if (chest != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }
}
