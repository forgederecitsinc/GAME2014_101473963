using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Tracks player health and handles damage, knockback, and temporary invulnerability.
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    // Maximum health, time protected after damage, and the resulting knockback strength.
    public int maxHealth = 10;
    public float invulnerabilityTime = 1f;
    public float knockbackForce = 7f;

    [Header("UI")]
    // Optional slider that displays the player's current health.
    public Slider healthSlider;

    // Read-only health values and a notification for UI or other listeners.
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public event Action<int, int> OnHealthChanged;

    // Internal state used while processing damage and invulnerability.
    private int currentHealth;
    private bool isInvulnerable = false;

    // Cached components used for knockback, flashing, and respawning.
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private PlayerRespawn playerRespawn;

    // Initialize health, cache components, and update health listeners.
    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerRespawn = GetComponent<PlayerRespawn>();
        UpdateHealthUI();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Reduce health and apply damage feedback unless currently invulnerable.
    public void TakeDamage(int damage, Vector2 hitSourcePosition)
    {
        if (isInvulnerable) return;

        // Subtract the incoming damage from the player's current health.
        currentHealth -= damage;

        // Add camera shake and a hurt sound when their managers are available.
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayHurt();
        }

        // Push the player away from the source of the hit.
        if (rb != null)
        {
            float knockDir = transform.position.x >= hitSourcePosition.x ? 1f : -1f;
            rb.velocity = new Vector2(knockDir * knockbackForce, knockbackForce * 0.6f);
        }

        if (currentHealth <= 0)
        {
            // Restore health before respawning the player.
            currentHealth = maxHealth;
            if (playerRespawn != null)
            {
                playerRespawn.Respawn();
            }
        }
        else
        {
            // Prevent repeated damage while the player is recovering.
            StartCoroutine(InvulnerabilityRoutine());
        }

        // Refresh the slider and notify any listeners of the new health values.
        UpdateHealthUI();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Keep the optional health slider in sync with the current values.
    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    // Temporarily protect the player and flash the sprite as damage feedback.
    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;

        if (spriteRenderer != null)
        {
            // Toggle visibility in short intervals for the duration of protection.
            for (int i = 0; i < 5; i++)
            {
                spriteRenderer.enabled = false;
                yield return new WaitForSeconds(invulnerabilityTime / 10f);
                spriteRenderer.enabled = true;
                yield return new WaitForSeconds(invulnerabilityTime / 10f);
            }
        }
        else
        {
            // Keep the protection duration even when no sprite renderer is present.
            yield return new WaitForSeconds(invulnerabilityTime);
        }

        isInvulnerable = false;
    }
}
