using UnityEngine;

namespace CyberBotEscape.Player
{
    /// <summary>
    /// Moves a fired projectile in a straight line and destroys it on impact or timeout.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float lifetime = 2.5f;
        [SerializeField] private int damage = 1;

        private Rigidbody2D rb;
        private GameObject owner;

        public int Damage => damage;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
        }

        private void Start()
        {
            Destroy(gameObject, lifetime);
        }

        /// <summary>
        /// Launches the projectile in the given direction while ignoring its shooter.
        /// </summary>
        public void Initialize(Vector2 direction, GameObject shooter)
        {
            owner = shooter;
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            rb.velocity = direction.normalized * speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Ignore the object that fired this projectile and other triggers
            if (other.gameObject == owner || other.isTrigger)
            {
                return;
            }

            Destroy(gameObject);
        }
    }
}
