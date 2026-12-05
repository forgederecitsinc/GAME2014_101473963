using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.Player
{
    // This script controls a projectile that moves through the level
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        // How fast the projectile moves
        [SerializeField] private float speed = 12f;
        // How many seconds the projectile stays alive
        [SerializeField] private float lifetime = 2.5f;
        // How much damage the projectile deals
        [SerializeField] private int damage = 1;

        // The Rigidbody is used to move the projectile
        private Rigidbody2D rb;
        // The owner is the object that fired the projectile
        private GameObject owner;

        // Other scripts can read the projectile damage from here
        public int Damage => damage;

        private void Awake()
        {
            // Get the Rigidbody2D on this projectile
            rb = GetComponent<Rigidbody2D>();
            // Turn off gravity so the projectile flies straight
            rb.gravityScale = 0f;
        }

        private void Start()
        {
            // Destroy the projectile after it has existed for the lifetime
            Destroy(gameObject, lifetime);
        }

        // Set the direction and remember which object fired this projectile
        public void Initialize(Vector2 direction, GameObject shooter)
        {
            owner = shooter;
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            // Normalized makes the direction a set length, then speed controls the speed
            rb.velocity = direction.normalized * speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Do not hit the shooter or any trigger collider
            if (other.gameObject == owner || other.isTrigger)
            {
                return;
            }

            IDamageable target = other.GetComponent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
