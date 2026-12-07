using UnityEngine;
using CyberBotEscape.Player;

namespace CyberBotEscape.Gameplay
{
    /// <summary>
    /// Laser barrier hazard that pulses visually and deals periodic damage
    /// (25 HP every 1 second) while the player remains inside the beam.
    /// </summary>
    public class LaserBarrier : MonoBehaviour
    {
        [Header("Damage")]
        [SerializeField] private int damageAmount = 25;
        [SerializeField] private float damageInterval = 1f;

        [Header("Pulse Animation")]
        [SerializeField] private float pulseSpeed = 6f;
        [SerializeField] private float minAlpha = 0.45f;
        [SerializeField] private float maxAlpha = 1f;

        private SpriteRenderer spriteRenderer;
        private Color baseColor = Color.white;
        private float nextDamageTime;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }
        }

        private void Update()
        {
            if (spriteRenderer != null)
            {
                float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
                Color c = baseColor;
                c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
                spriteRenderer.color = c;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            // Deal initial tick on entry and start the 1-second interval
            nextDamageTime = Time.time + damageInterval;
            DealTickDamage(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            if (Time.time >= nextDamageTime)
            {
                nextDamageTime = Time.time + damageInterval;
                DealTickDamage(other);
            }
        }

        private void DealTickDamage(Collider2D playerCollider)
        {
            PlayerController player = playerCollider.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damageAmount, transform.position, applyKnockback: false, ignoreInvulnerability: true);
            }
        }
    }
}
