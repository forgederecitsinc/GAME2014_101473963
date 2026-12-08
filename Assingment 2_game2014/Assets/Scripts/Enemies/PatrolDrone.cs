using System.Collections;
using UnityEngine;
using CyberBotEscape.Core;
using CyberBotEscape.Player;

namespace CyberBotEscape.Enemies
{
    // This script controls an enemy drone that patrols and follows nearby players
    public class PatrolDrone : MonoBehaviour, IDamageable
    {
        [Header("Patrol & Detection")]
        // Normal speed used while the drone is patrolling
        [SerializeField] private float patrolSpeed = 2.5f;
        // How far left and right the drone moves from its starting point
        [SerializeField] private float patrolDistance = 3f;
        // Distance the drone can detect the player
        [SerializeField] private float detectionRadius = 5f;
        // Speed multiplier used after the drone detects the player
        [SerializeField] private float alertSpeedMultiplier = 1.75f;

        [Header("Hover Animation")]
        // How high and low the drone moves while hovering
        [SerializeField] private float hoverAmplitude = 0.15f;
        // How quickly the hover movement repeats
        [SerializeField] private float hoverFrequency = 3f;

        [Header("Combat")]
        // How much damage the drone can take before it is destroyed
        [SerializeField] private int maxHealth = 2;
        // Damage dealt when the drone touches the player
        [SerializeField] private int contactDamage = 1;
        // Points awarded when the drone is defeated
        [SerializeField] private int scoreReward = 150;

        // The drone's starting position is used for patrol limits and hovering
        private Vector2 startPosition;
        private float currentX;
        // One means move right and minus one means move left
        private int moveDirection = 1;
        private int currentHealth;
        private Transform playerTransform;
        private SpriteRenderer spriteRenderer;
        // Store the drone's normal and alert colors
        private Color baseColor = Color.white;
        private Color alertColor = new Color(0.95f, 0.15f, 0.30f);
        // True while the player is inside the detection radius
        private bool isAlert;

        private void Awake()
        {
            // Get the sprite so the drone color and facing direction can change
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }
        }

        private void Start()
        {
            // Save the starting position and set the drone's starting health
            startPosition = transform.position;
            currentX = startPosition.x;
            currentHealth = maxHealth;

            // Find the player so the drone can check the distance to it
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            CheckDetection();
            MoveAndHover();
        }

        private void CheckDetection()
        {
            // Stop checking if the player cannot be found
            if (playerTransform == null)
            {
                isAlert = false;
                return;
            }

            // Become alert when the player is close enough
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            isAlert = dist <= detectionRadius;

            // Change the drone color to show when it is alert
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isAlert ? alertColor : baseColor;
            }
        }

        private void MoveAndHover()
        {
            // Move faster while the drone is alert
            float speed = isAlert ? patrolSpeed * alertSpeedMultiplier : patrolSpeed;
            currentX += moveDirection * speed * Time.deltaTime;

            // Calculate the left and right patrol limits
            float minX = startPosition.x - patrolDistance;
            float maxX = startPosition.x + patrolDistance;

            // Turn around when the drone reaches the right patrol limit
            if (currentX >= maxX)
            {
                currentX = maxX;
                moveDirection = -1;
            }
            // Turn around when the drone reaches the left patrol limit
            else if (currentX <= minX)
            {
                currentX = minX;
                moveDirection = 1;
            }

            // Flip the sprite to face the current patrol direction
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = moveDirection < 0;
            }

            // Use a sine wave to make the drone hover up and down
            float hoverY = startPosition.y + Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
            transform.position = new Vector3(currentX, hoverY, transform.position.z);
        }

        public void TakeDamage(int amount)
        {
            // Ignore damage when the amount is not positive
            if (amount <= 0) return;

            currentHealth -= amount;
            SoundManager.Instance?.PlayHit();
            // Briefly show a hit color on the drone
            if (spriteRenderer != null)
            {
                StopAllCoroutines();
                StartCoroutine(FlashHit());
            }

            // Destroy the drone when all of its health is gone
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
            // Check for damage if the player physically collides with the drone
            TryDamagePlayer(collision.gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check for damage if the player enters the drone trigger
            TryDamagePlayer(other.gameObject);
        }

        private void TryDamagePlayer(GameObject target)
        {
            // Only damage the object tagged as Player
            if (!target.CompareTag("Player")) return;

            PlayerController player = target.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(contactDamage, transform.position);
            }
        }

        private IEnumerator FlashHit()
        {
            // Show a brief white flash after the drone is hit
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = isAlert ? alertColor : baseColor;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = Application.isPlaying ? (Vector3)startPosition : transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin + Vector3.left * patrolDistance, origin + Vector3.right * patrolDistance);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}
