using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public enum MovementType
    {
        Horizontal,
        Vertical,
        Diagonal,
        Custom
    }

    [Header("Movement Settings")]
    public MovementType movementType = MovementType.Horizontal;
    public float moveSpeed = 2.5f;
    public float moveDistance = 3f;
    public Vector2 diagonalDirection = new Vector2(1f, 1f);

    [Header("Custom Waypoints (Offsets from Start)")]
    public Vector2[] customWaypoints = new Vector2[]
    {
        new Vector2(0f, 0f),
        new Vector2(3f, 0f),
        new Vector2(3f, 2f),
        new Vector2(0f, 2f)
    };

    private Vector2 startPos;
    private Vector2 targetPos;
    private bool movingForward = true;
    private int customIndex = 0;

    private void Start()
    {
        startPos = transform.position;
        UpdateTarget();
    }

    private void FixedUpdate()
    {
        Vector2 current = transform.position;
        Vector2 next = Vector2.MoveTowards(current, targetPos, moveSpeed * Time.fixedDeltaTime);
        transform.position = new Vector3(next.x, next.y, transform.position.z);

        if (Vector2.Distance(next, targetPos) < 0.02f)
        {
            AdvanceWaypoint();
        }
    }

    private void AdvanceWaypoint()
    {
        if (movementType == MovementType.Custom && customWaypoints != null && customWaypoints.Length > 0)
        {
            customIndex = (customIndex + 1) % customWaypoints.Length;
        }
        else
        {
            movingForward = !movingForward;
        }

        UpdateTarget();
    }

    private void UpdateTarget()
    {
        switch (movementType)
        {
            case MovementType.Horizontal:
                targetPos = movingForward ? startPos + Vector2.right * moveDistance : startPos;
                break;

            case MovementType.Vertical:
                targetPos = movingForward ? startPos + Vector2.up * moveDistance : startPos;
                break;

            case MovementType.Diagonal:
                Vector2 dir = diagonalDirection.sqrMagnitude > 0.001f ? diagonalDirection.normalized : new Vector2(1f, 1f).normalized;
                targetPos = movingForward ? startPos + dir * moveDistance : startPos;
                break;

            case MovementType.Custom:
                if (customWaypoints != null && customWaypoints.Length > 0)
                {
                    targetPos = startPos + customWaypoints[customIndex];
                }
                else
                {
                    targetPos = startPos;
                }
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.collider.bounds.min.y >= transform.position.y - 0.1f)
            {
                collision.transform.SetParent(transform);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.transform.parent == transform)
            {
                collision.transform.SetParent(null);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.color = Color.green;

        switch (movementType)
        {
            case MovementType.Horizontal:
                Gizmos.DrawLine(origin, origin + Vector3.right * moveDistance);
                break;
            case MovementType.Vertical:
                Gizmos.DrawLine(origin, origin + Vector3.up * moveDistance);
                break;
            case MovementType.Diagonal:
                Vector3 dir = diagonalDirection.sqrMagnitude > 0.001f ? (Vector3)diagonalDirection.normalized : new Vector3(1f, 1f, 0f).normalized;
                Gizmos.DrawLine(origin, origin + dir * moveDistance);
                break;
            case MovementType.Custom:
                if (customWaypoints != null && customWaypoints.Length > 1)
                {
                    for (int i = 0; i < customWaypoints.Length; i++)
                    {
                        Vector3 a = origin + (Vector3)customWaypoints[i];
                        Vector3 b = origin + (Vector3)customWaypoints[(i + 1) % customWaypoints.Length];
                        Gizmos.DrawLine(a, b);
                    }
                }
                break;
        }
    }
}
