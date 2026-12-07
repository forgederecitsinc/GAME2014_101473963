using UnityEngine;
using CyberBotEscape.Player;

namespace CyberBotEscape.Gameplay
{
    public class SpikeHazard : MonoBehaviour
    {
        [Header("Pulse Animation")]
        // Controls how quickly the spikes move up and down
        [SerializeField] private float pulseSpeed = 4f;
        // Controls how much the spikes grow and shrink
        [SerializeField] private float pulseAmount = 0.08f;

        // Store the original scale so the pulsing animation starts in the right size
        private Vector3 baseScale;

        private void Awake()
        {
            // Save the spike size before the animation changes it
            baseScale = transform.localScale;
        }

        private void Update()
        {
            // Sin creates a smooth repeating value for the pulse effect
            float offset = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = new Vector3(baseScale.x, baseScale.y + offset, baseScale.z);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // This is used when the spike collider is set as a trigger
            TryKillPlayer(other.gameObject);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // This is used when the spike collider is a solid object
            TryKillPlayer(collision.gameObject);
        }

        private void TryKillPlayer(GameObject target)
        {
            // Only the player should be affected by this hazard
            if (!target.CompareTag("Player")) return;

            PlayerController player = target.GetComponent<PlayerController>();
            if (player != null)
            {
                player.Kill();
            }
        }
    }
}
