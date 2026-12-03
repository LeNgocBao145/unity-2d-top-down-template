using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthbarController : MonoBehaviour
{
    public GameObject healthIconPrefab;
    private PlayerController player;
    private readonly List<GameObject> healthIcons = new List<GameObject>();

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerController>();
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnHealthChanged += UpdateHealthUI;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnHealthChanged -= UpdateHealthUI;
        }
    }

    private void Start()
    {
        if (player != null)
        {
            UpdateHealthUI(player.playerHealth);
        }
    }

    private void UpdateHealthUI(int currentHealth)
    {
        if (healthIconPrefab == null) return;

        while (healthIcons.Count < currentHealth)
        {
            GameObject icon = Instantiate(healthIconPrefab, transform);
            healthIcons.Add(icon);
        }

        for (int i = 0; i < healthIcons.Count; i++)
        {
            healthIcons[i].gameObject.SetActive(i < currentHealth);
        }
    }
}
