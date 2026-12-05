using UnityEngine;

// Activates a checkpoint when the player enters its trigger.
public class Checkpoint : MonoBehaviour
{
    [Header("Visuals")]
    // Sprite shown after the checkpoint has been activated.
    public Sprite activatedSprite;

    // Tracks whether this checkpoint has already been reached.
    private bool isActivated = false;
    // Cached reference used to update the checkpoint's appearance.
    private SpriteRenderer spriteRenderer;

    // Cache the sprite renderer so it can be updated when activated.
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Set this as the player's respawn point the first time they enter.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignore further entries after this checkpoint has been activated.
        if (isActivated) return;

        // Only the player can activate a checkpoint.
        if (collision.CompareTag("Player"))
        {
            // The player must have a respawn component to save this checkpoint.
            PlayerRespawn respawn = collision.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                isActivated = true;
                // Place the respawn point slightly above the checkpoint.
                respawn.SetCheckpoint(transform.position + Vector3.up * 0.5f);

                // Change the sprite when both the renderer and new sprite exist.
                if (spriteRenderer != null && activatedSprite != null)
                {
                    spriteRenderer.sprite = activatedSprite;
                }

                // Play the checkpoint sound when a sound manager is available.
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayCheckpoint();
                }
            }
        }
    }
}
