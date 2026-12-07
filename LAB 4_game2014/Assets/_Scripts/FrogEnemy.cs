using UnityEngine;

// Makes the frog enemy jump while patrolling or chasing the player.
public class FrogEnemy : EnemyBase
{
    [Header("Frog Hop Settings")]
    // Controls how high and how often the frog jumps.
    public float hopForce = 7.5f;
    public float patrolHopInterval = 1.6f;
    public float chaseHopInterval = 0.9f;

    // The frog moves faster and checks for ground closer to the player when chasing.
    public float chaseSpeedMultiplier = 1.4f;
    public float groundedCheckDistance = 0.8f;

    // Used to check if the player is nearby and track time between hops.
    private PlayerDetection detection;
    private float hopTimer;
    private bool isGrounded;

    // Set up the player detector and start the patrol hop timer.
    protected override void Awake()
    {
        base.Awake();
        detection = GetComponent<PlayerDetection>();
        hopTimer = patrolHopInterval;
    }

    // Run the frog's patrol and jumping behavior during physics updates.
    protected override void FixedUpdate()
    {
        Patrol();
    }

    // Check if the frog is on the ground, then choose its direction and jump.
    protected override void Patrol()
    {
        if (rb == null) return;

        // Check for ground below the frog and make sure it is not still moving vertically.
        RaycastHit2D underHit = Physics2D.Raycast(transform.position, Vector2.down, groundedCheckDistance, groundLayer);
        isGrounded = underHit.collider != null && Mathf.Abs(rb.velocity.y) < 0.1f;

        // Tell the animator whether the frog is in the air.
        if (animator != null)
        {
            animator.SetBool("IsJumping", !isGrounded);
        }

        if (!isGrounded) return;

        // Stop the frog from sliding while it waits for its next hop.
        rb.velocity = new Vector2(0f, rb.velocity.y);

        // Use a shorter wait between jumps while the frog is chasing the player.
        bool chasing = detection != null && detection.PlayerDetected && detection.TargetPlayer != null;
        float interval = chasing ? chaseHopInterval : patrolHopInterval;

        hopTimer -= Time.fixedDeltaTime;
        if (hopTimer > 0f) return;

        // Reset the timer before starting the next hop.
        hopTimer = interval;

        // Face the player when chasing; otherwise keep patrolling in the current direction.
        if (chasing)
        {
            bool playerIsRight = detection.TargetPlayer.position.x > transform.position.x;
            if (playerIsRight != movingRight)
            {
                Flip();
            }
        }

        // Turn around before reaching a ledge or walking into a wall.
        if (!HasGroundAhead() || HitWall())
        {
            Flip();
        }

        // Set horizontal and vertical speed to make the frog hop forward.
        float dir = movingRight ? 1f : -1f;
        float speed = chasing ? moveSpeed * chaseSpeedMultiplier : moveSpeed;
        rb.velocity = new Vector2(dir * speed, hopForce);
    }

    // Check whether there is ground in front of the frog.
    private bool HasGroundAhead()
    {
        if (groundCheck == null) return true;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    // Check whether a wall is in the frog's current direction.
    private bool HitWall()
    {
        if (wallCheck == null) return false;
        Vector2 wallDir = movingRight ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, wallDir, wallCheckDistance, groundLayer);
        return hit.collider != null;
    }
}
