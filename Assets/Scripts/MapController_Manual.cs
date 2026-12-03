using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MapController_Manual : MonoBehaviour
{
    public static MapController_Manual Instance { get; private set; }
    public GameObject mapParent;
    public Color highlightColor = Color.yellow; // Color to highlight the map
    public Color dimmedColor = new Color(1f, 1f, 1f, 0.5f); // Color to dim the map

    List<Image> mapImages;
    public RectTransform playerIconTransform;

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

        mapImages = mapParent.GetComponentsInChildren<Image>(true).ToList();
    }

    public void HighLightArea(string areaName)
    {
        foreach (Image ares in mapImages)
        {            
            ares.color = dimmedColor;            
        }

        Image currArea = mapImages.Find(x => x.name == areaName);
        if (currArea != null)
        {
            currArea.color = highlightColor;       
            playerIconTransform.position = currArea.GetComponent<RectTransform>().position;
        }
    }
}
