using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameFailedController : MonoBehaviour
{
    [SerializeField] private GameObject gameFailedPanel;
    [SerializeField] private Button tryAgainButton;
    [SerializeField] private float showDelay = 0.5f;
    [SerializeField] private bool pauseOnFail = true;

    private PlayerController player;
    private Coroutine showPanelCoroutine;

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerController>();
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnHealthChanged += HandleHealthChanged;
        }

        if (tryAgainButton != null)
        {
            tryAgainButton.onClick.AddListener(TryAgain);
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnHealthChanged -= HandleHealthChanged;
        }

        if (tryAgainButton != null)
        {
            tryAgainButton.onClick.RemoveListener(TryAgain);
        }
    }

    private void Start()
    {
        if (gameFailedPanel != null)
        {
            gameFailedPanel.SetActive(false);
        }
    }

    private void HandleHealthChanged(int currentHealth)
    {
        if (currentHealth > 0 || showPanelCoroutine != null) return;

        showPanelCoroutine = StartCoroutine(ShowGameFailedRoutine());
    }

    private IEnumerator ShowGameFailedRoutine()
    {
        if (showDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(showDelay);
        }

        if (gameFailedPanel != null)
        {
            gameFailedPanel.SetActive(true);
        }

        if (pauseOnFail)
        {
            Time.timeScale = 0f;
        }
    }

    public void TryAgain()
    {
        Time.timeScale = 1f;
        SaveController.skipNextLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

