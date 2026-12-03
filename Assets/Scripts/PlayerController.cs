using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float invicibleDuration = 1f; // Duration of invincibility after taking damage
    public float invincibleTimer = 0f; // Timer to track invincibility
    bool isInvincible = false; // Flag to indicate if the player is currently invincible

    public event Action<int> OnHealthChanged;

    public int playerHealth { get; private set; } = 5;

    [Header("Damage Blink Effect")]
    [SerializeField] private float blinkDuration = 0.6f;
    [SerializeField] private float blinkInterval = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Coroutine blinkCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer <= 0f)
            {
                isInvincible = false;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if(isInvincible) return;

        isInvincible = true;
        invincibleTimer = invicibleDuration;

        if (damage <= 0 || playerHealth <= 0) return;

        playerHealth = Mathf.Max(0, playerHealth - damage);
        OnHealthChanged?.Invoke(playerHealth);

        TriggerBlink();

        if (playerHealth <= 0)
        {
            //Die();
        }
    }

    private void TriggerBlink()
    {
        if (spriteRenderer == null) return;

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }
        blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        float elapsed = 0f;
        while (elapsed < blinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        spriteRenderer.enabled = true;
        blinkCoroutine = null;
    }
}
