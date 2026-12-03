using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapController_Dynamic : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform mapParent;
    public GameObject areaPrefab;
    public RectTransform playerIcon;

    [Header("Colors")]
    public Color defaultColor = Color.grey;
    public Color currAreaColor = Color.green;

    [Header("Map Settings")]
    public GameObject MapBounds; // Parent of ares colliders
    public PolygonCollider2D initArea;
    public float mapScale = 10f;

    private PolygonCollider2D[] mapAreas;
    private Dictionary<string, RectTransform> uiAreas = new Dictionary<string, RectTransform>();

    public static MapController_Dynamic Instance { get; set; }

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
        mapAreas = MapBounds.GetComponentsInChildren<PolygonCollider2D>();        
    }

    //Generate the map dynamically based on the colliders in the scene
    public void GenerateMap(PolygonCollider2D newCurrArea)
    {
        PolygonCollider2D currArea = newCurrArea != null ? newCurrArea : initArea;

        //Clear Map
        ClearMap();

        foreach (PolygonCollider2D area in mapAreas)
        {
            CreateAreaUI(area, area == currArea);
        }

        //Move the player icon to the current area
        MovePlayerIcon(currArea.name);
    }

    //Clear map areas and generate new ones based on the colliders in the scene
    private void ClearMap()
    {
        foreach (Transform child in mapParent)
        {
            Destroy(child.gameObject);
        }
        uiAreas.Clear();
    }

    private void CreateAreaUI(PolygonCollider2D area, bool isCurrent)
    {
        // Instantiate the area prefab
        GameObject areaImage = Instantiate(areaPrefab, mapParent);
        RectTransform rectTransform = areaImage.GetComponent<RectTransform>();

        //Get the bounds of the collider to position the UI element
        Bounds bounds = area.bounds;

        //Set the position and scale of the UI element based on the collider bounds
        rectTransform.sizeDelta = new Vector2(bounds.size.x * mapScale, bounds.size.y * mapScale);
        rectTransform.anchoredPosition = bounds.center * mapScale;

        //Set the color of the UI element based on whether it's the current area
        areaImage.GetComponent<Image>().color = isCurrent ? currAreaColor : defaultColor;

        //Add the area to the dictionary for future reference
        uiAreas.Add(area.name, rectTransform);
    }

    //Update curret area based on player position
    public void UpdateCurrentArea(string newCurrArea)
    {
        foreach (KeyValuePair<string, RectTransform> area in uiAreas)
        {
            //Reset all areas to default color
            area.Value.GetComponent<Image>().color = area.Key == newCurrArea ? currAreaColor : defaultColor;
        }
        
        MovePlayerIcon(newCurrArea);
    }

    //Move the player icon to the current area
    private void MovePlayerIcon(string newCurrArea)
    {
        if (uiAreas.TryGetValue(newCurrArea, out RectTransform rectTransform))
        {
            playerIcon.anchoredPosition = rectTransform.anchoredPosition;
        }
    }
}