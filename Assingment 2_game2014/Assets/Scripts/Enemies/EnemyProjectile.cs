using UnityEngine;
using CyberBotEscape.Player;

namespace CyberBotEscape.Enemies
{
    /// <summary>
    /// Projectile fired by enemies that damages the player on contact.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 8f;
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private int damage = 10;

        private Rigidbody2D rb;
        private GameObject owner;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        private void Start()
        {
            Destroy(gameObject, lifetime);
        }

        public void Initialize(Vector2 direction, GameObject shooter)
        {
            owner = shooter;
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            rb.velocity = direction.normalized * speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject == owner || other.isTrigger)
            {
                return;
            }

            if (other.CompareTag("Player"))
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.TakeDamage(damage, transform.position);
                }
            }

            Destroy(gameObject);
        }
    }
}
