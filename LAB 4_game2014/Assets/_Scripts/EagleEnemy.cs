using UnityEngine;

public class EagleEnemy : EnemyBase
{
    [Header("Eagle Patrol Settings")]
    public float patrolRange = 4f;
    public float chaseSpeed = 4.5f;
    public float bobAmplitude = 0.4f;
    public float bobFrequency = 2.5f;

    private PlayerDetection detection;
    private Vector2 startPosition;

    protected override void Awake()
    {
        base.Awake();
        detection = GetComponent<PlayerDetection>();
        startPosition = transform.position;

        if (rb != null)
        {
            rb.gravityScale = 0f;
        }
    }

    protected override void FixedUpdate()
    {
        Patrol();
    }

    protected override void Patrol()
    {
        if (rb == null) return;

        if (detection != null && detection.PlayerDetected && detection.TargetPlayer != null)
        {
            Vector2 toPlayer = ((Vector2)detection.TargetPlayer.position - (Vector2)transform.position).normalized;
            rb.velocity = toPlayer * chaseSpeed;

            bool playerIsRight = detection.TargetPlayer.position.x > transform.position.x;
            if (playerIsRight != movingRight)
            {
                Flip();
            }
            return;
        }

        // Patrol horizontally within [startPosition.x - patrolRange, startPosition.x + patrolRange]
        float dir = movingRight ? 1f : -1f;
        float targetY = startPosition.y + Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        float vy = (targetY - transform.position.y) * 3f;
        rb.velocity = new Vector2(dir * moveSpeed, vy);

        bool outOfBounds = (movingRight && transform.position.x >= startPosition.x + patrolRange) ||
                           (!movingRight && transform.position.x <= startPosition.x - patrolRange);

        bool hitWall = false;
        if (wallCheck != null)
        {
            Vector2 wallDir = movingRight ? Vector2.right : Vector2.left;
            RaycastHit2D wallHit = Physics2D.Raycast(wallCheck.position, wallDir, wallCheckDistance, groundLayer);
            hitWall = wallHit.collider != null;
        }

        if (outOfBounds || hitWall)
        {
            Flip();
        }
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        Vector3 center = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(center + Vector3.left * patrolRange, center + Vector3.right * patrolRange);
    }
}
