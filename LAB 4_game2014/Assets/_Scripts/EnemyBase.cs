using UnityEngine;

// Provides shared patrol movement, obstacle detection, and player damage for enemies.
public class EnemyBase : MonoBehaviour
{
    [Header("Enemy Stats")]
    // Movement speed and damage dealt when the enemy collides with the player.
    public float moveSpeed = 2.5f;
    public int damage = 1;

    [Header("Patrol Detection")]
    // Probe locations and distances used to detect ledges and walls.
    public Transform groundCheck;
    public float groundCheckDistance = 0.6f;
    public Transform wallCheck;
    public float wallCheckDistance = 0.25f;
    public LayerMask groundLayer;

    // Determines which horizontal direction the enemy is moving.
    [SerializeField] protected bool movingRight = false;

    // Cached components used for movement and visual updates.
    protected Rigidbody2D rb;
    protected Animator animator;
    protected SpriteRenderer spriteRenderer;

    // Cache components used by the base enemy behavior.
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Run patrol logic on the physics update interval.
    protected virtual void FixedUpdate()
    {
        Patrol();
    }

    // Move in the current direction and turn around at walls or ledges.
    protected virtual void Patrol()
    {
        if (rb == null) return;

        float direction = movingRight ? 1f : -1f;
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);

        // Treat the path as clear unless a ground probe is configured and finds no ground.
        bool hasGroundAhead = true;
        if (groundCheck != null)
        {
            RaycastHit2D groundHit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
            hasGroundAhead = groundHit.collider != null;
        }

        // Check for a wall in front of the enemy when a wall probe is configured.
        bool hitWall = false;
        if (wallCheck != null)
        {
            Vector2 wallDir = movingRight ? Vector2.right : Vector2.left;
            RaycastHit2D wallHit = Physics2D.Raycast(wallCheck.position, wallDir, wallCheckDistance, groundLayer);
            hitWall = wallHit.collider != null;
        }

        // Turn around before walking off an edge or into a wall.
        if (!hasGroundAhead || hitWall)
        {
            Flip();
        }
    }

    // Reverse the patrol direction and flip the enemy's horizontal scale.
    protected virtual void Flip()
    {
        movingRight = !movingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    // Notify the enemy behavior when it collides with the player.
    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnHitPlayer(collision.gameObject);
        }
    }

    // Apply this enemy's damage value to the player's health component.
    protected virtual void OnHitPlayer(GameObject playerObj)
    {
        PlayerHealth health = playerObj.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage, transform.position);
        }
    }

    // Draw the patrol detection probes in the Scene view for this selected enemy.
    protected virtual void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            // Yellow line marks the ground probe below the enemy.
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
        }

        if (wallCheck != null)
        {
            // Red line marks the wall probe in the current patrol direction.
            Gizmos.color = Color.red;
            Vector3 dir = movingRight ? Vector3.right : Vector3.left;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + dir * wallCheckDistance);
        }
    }
}
