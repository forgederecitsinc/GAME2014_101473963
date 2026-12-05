using UnityEngine;

// Respawns the player when they enter the out-of-bounds trigger.
public class DeadPlane : MonoBehaviour
{
    // Check whether the object entering the trigger is the player.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Request a respawn when the player has a respawn component.
            PlayerRespawn respawn = collision.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.Respawn();
            }
        }
    }
}
