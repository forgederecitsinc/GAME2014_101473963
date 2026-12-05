using System.Collections;
using UnityEngine;

// Stores the player's spawn point and restores the player after a delay.
public class PlayerRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    // Time to wait before moving the player back to the saved spawn point.
    public float respawnDelay = 1f;

    // Saved spawn location and cached components used during respawning.
    private Vector3 spawnPosition;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private PlayerController playerController;
    // Prevents multiple respawn routines from running at the same time.
    private bool isRespawning = false;

    // Cache components and use the starting position as the initial checkpoint.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerController = GetComponent<PlayerController>();
        spawnPosition = transform.position;
    }

    // Save a new location for the player's next respawn.
    public void SetCheckpoint(Vector3 newSpawnPosition)
    {
        spawnPosition = newSpawnPosition;
    }

    // Begin a respawn only if one is not already in progress.
    public void Respawn()
    {
        if (!isRespawning)
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    // Temporarily disable the player, move them to the saved point, then restore them.
    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        // Disable player control while the respawn is underway.
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Stop physics simulation so the player remains still during the delay.
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        // Hide the player during the respawn delay.
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        yield return new WaitForSeconds(respawnDelay);

        // Move the player to the last saved spawn point.
        transform.position = spawnPosition;

        // Resume physics with no leftover movement.
        if (rb != null)
        {
            rb.simulated = true;
            rb.velocity = Vector2.zero;
        }

        // Restore the player's visuals and movement controls.
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        if (playerController != null)
        {
            playerController.enabled = true;
        }

        // Allow future respawn requests.
        isRespawning = false;
    }
}
