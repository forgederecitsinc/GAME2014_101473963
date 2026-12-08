using System.Collections;
using UnityEngine;
using CyberBotEscape.Core;
using CyberBotEscape.Player;

namespace CyberBotEscape.Enemies
{
    // This script controls the Chaser Bot enemy
    // It patrols left and right and chases the player when spotted
    public class ChaserBot : MonoBehaviour, IDamageable
    {
        [Header("Movement & Steering")]
        // How fast the bot moves while patrolling
        [SerializeField] private float patrolSpeed = 2f;
        // How far from the starting spot the bot patrols
        [SerializeField] private float patrolDistance = 2.5f;
        // How fast the bot chases the player
        [SerializeField] private float chaseSpeed = 4.2f;

        [Header("Detection & Line of Sight")]
        // How far away the bot can spot the player
        [SerializeField] private float detectionRadius = 7f;
        // Which layers the line-of-sight raycast checks
        [SerializeField] private LayerMask lineOfSightMask = ~0;

        [Header("Combat & Animation")]
        // How many hits it takes to defeat this bot
        [SerializeField] private int maxHealth = 3;
        // How much health the player loses when touching this bot
        [SerializeField] private int contactDamage = 15;
        // Points added to the score when this bot is defeated
        [SerializeField] private int scoreReward = 250;
        // Speed and size of the pulsing animation
        [SerializeField] private float pulseSpeed = 5f;
        [SerializeField] private float pulseAmount = 0.1f;

        // Stores starting position, health, and references
        private Vector2 startPosition;
        private int patrolDirection = 1;
        private int currentHealth;
        private Transform playerTransform;
        private SpriteRenderer spriteRenderer;
        private Color baseColor = Color.white;
        // Brighter purple color when chasing the player
        private Color chaseColor = new Color(0.85f, 0.2f, 1f);
        private Vector3 baseScale;
        private bool isChasing;

        private void Awake()
        {
            // Save the starting color and scale so we can reset them later
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }
            baseScale = transform.localScale;
        }

        private void Start()
        {
            // Remember where the bot started and set full health
            startPosition = transform.position;
            currentHealth = maxHealth;

            // Find the player in the scene by tag
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            // Check if we can see the player
            isChasing = HasLineOfSightToPlayer();

            // Change color when chasing so the player can tell
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isChasing ? chaseColor : baseColor;
            }

            // Either chase the player, or patrol back and forth
            if (isChasing)
            {
                ChasePlayer();
            }
            else
            {
                Patrol();
            }

            AnimatePulse();
        }

        // Check if the player is inside the detection radius and nothing is blocking the view
        private bool HasLineOfSightToPlayer()
        {
            if (playerTransform == null) return false;

            Vector2 origin = transform.position;
            Vector2 toPlayer = (Vector2)playerTransform.position - origin;
            float distance = toPlayer.magnitude;

            // Too far away or overlapping
            if (distance > detectionRadius || distance < 0.01f)
            {
                return false;
            }

            // Cast a ray toward the player, starting slightly outside our own collider
            Vector2 dir = toPlayer / distance;
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin + dir * 0.6f, dir, distance, lineOfSightMask);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D col = hits[i].collider;
                // Ignore self and trigger colliders
                if (col.gameObject == gameObject || col.isTrigger) continue;

                // Return true only if the first solid thing hit is the Player
                return col.CompareTag("Player");
            }

            return false;
        }

        // Move back and forth between the left and right patrol limits
        private void Patrol()
        {
            Vector3 pos = transform.position;
            pos.x += patrolDirection * patrolSpeed * Time.deltaTime;

            float minX = startPosition.x - patrolDistance;
            float maxX = startPosition.x + patrolDistance;

            // Turn around at the edges of the patrol range
            if (pos.x >= maxX)
            {
                pos.x = maxX;
                patrolDirection = -1;
            }
            else if (pos.x <= minX)
            {
                pos.x = minX;
                patrolDirection = 1;
            }

            transform.position = pos;
        }

        // Move horizontally toward the player's position
        private void ChasePlayer()
        {
            if (playerTransform == null) return;

            float dirX = Mathf.Sign(playerTransform.position.x - transform.position.x);
            Vector3 pos = transform.position;
            pos.x += dirX * chaseSpeed * Time.deltaTime;
            transform.position = pos;

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = dirX < 0;
            }
        }

        // Simple squash-and-stretch pulse animation (faster when chasing)
        private void AnimatePulse()
        {
            float speed = isChasing ? pulseSpeed * 2f : pulseSpeed;
            float offset = Mathf.Sin(Time.time * speed) * pulseAmount;
            transform.localScale = new Vector3(baseScale.x + offset, baseScale.y - offset, baseScale.z);
        }

        // Called when a player projectile hits this bot
        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;

            currentHealth -= amount;
            SoundManager.Instance?.PlayHit();
            if (spriteRenderer != null)
            {
                StopAllCoroutines();
                StartCoroutine(FlashHit());
            }

            // Destroy the bot and give score if health reaches 0
            if (currentHealth <= 0)
            {
                SoundManager.Instance?.PlayExplosion();
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegisterEnemyDefeated(scoreReward);
                }
                Destroy(gameObject);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryDamagePlayer(collision.gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryDamagePlayer(other.gameObject);
        }

        // Deal contact damage if the object we touched is the player
        private void TryDamagePlayer(GameObject target)
        {
            if (!target.CompareTag("Player")) return;

            PlayerController player = target.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(contactDamage, transform.position);
            }
        }

        // Briefly flash white when hit by a projectile
        private IEnumerator FlashHit()
        {
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isChasing ? chaseColor : baseColor;
            }
        }

        // Draw patrol range and detection radius in the Scene view
        private void OnDrawGizmosSelected()
        {
            Vector3 origin = Application.isPlaying ? (Vector3)startPosition : transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin + Vector3.left * patrolDistance, origin + Vector3.right * patrolDistance);

            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}