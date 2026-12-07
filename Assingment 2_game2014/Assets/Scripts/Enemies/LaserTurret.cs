using System.Collections;
using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.Enemies
{
    /// <summary>
    /// Stationary turret enemy: uses detection radius and 2D raycast line-of-sight
    /// to spot the player and fire projectiles on a cooldown.
    /// </summary>
    public class LaserTurret : MonoBehaviour, IDamageable
    {
        [Header("Detection & Line of Sight")]
        [SerializeField] private float detectionRadius = 8f;
        [SerializeField] private LayerMask lineOfSightMask = ~0;

        [Header("Shooting")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float fireCooldown = 1.6f;
        [SerializeField] private float spawnOffset = 0.7f;

        [Header("Combat & Animation")]
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private int scoreReward = 200;
        [SerializeField] private float recoilScale = 0.8f;

        private int currentHealth;
        private float nextFireTime;
        private Transform playerTransform;
        private SpriteRenderer spriteRenderer;
        private Color baseColor = Color.white;
        private Vector3 baseScale;
        private bool hasLineOfSight;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }
            baseScale = transform.localScale;
        }

        private void Start()
        {
            currentHealth = maxHealth;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            hasLineOfSight = CheckLineOfSight();

            if (hasLineOfSight && Time.time >= nextFireTime)
            {
                FireAtPlayer();
            }

            // Smoothly return to normal scale after firing recoil
            transform.localScale = Vector3.Lerp(transform.localScale, baseScale, Time.deltaTime * 10f);
        }

        private bool CheckLineOfSight()
        {
            if (playerTransform == null) return false;

            Vector2 origin = transform.position;
            Vector2 toPlayer = (Vector2)playerTransform.position - origin;
            float distance = toPlayer.magnitude;

            if (distance > detectionRadius || distance < 0.01f)
            {
                return false;
            }

            Vector2 dir = toPlayer / distance;
            // Start ray slightly outside turret's own collider
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin + dir * 0.6f, dir, distance, lineOfSightMask);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D col = hits[i].collider;
                if (col.gameObject == gameObject || col.isTrigger) continue;

                // First solid object hit: only clear if it is the Player
                return col.CompareTag("Player");
            }

            return false;
        }

        private void FireAtPlayer()
        {
            if (projectilePrefab == null || playerTransform == null) return;

            nextFireTime = Time.time + fireCooldown;
            Vector2 dir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            Vector3 spawnPos = transform.position + (Vector3)(dir * spawnOffset);

            GameObject obj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            EnemyProjectile proj = obj.GetComponent<EnemyProjectile>();
            if (proj != null)
            {
                proj.Initialize(dir, gameObject);
            }

            // Simple recoil squash animation
            transform.localScale = new Vector3(baseScale.x * recoilScale, baseScale.y * 1.15f, baseScale.z);
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;

            currentHealth -= amount;
            if (spriteRenderer != null)
            {
                StopAllCoroutines();
                StartCoroutine(FlashHit());
            }

            if (currentHealth <= 0)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegisterEnemyDefeated(scoreReward);
                }
                Destroy(gameObject);
            }
        }

        private IEnumerator FlashHit()
        {
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = baseColor;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}
