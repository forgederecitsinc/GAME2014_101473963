using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    [Header("Sensing Settings")]
    public float sensingRadius = 6f;
    public Transform eyePoint;

    [Header("Line of Sight")]
    public LayerMask obstacleLayer;

    public bool PlayerInRange { get; private set; }
    public bool HasLOS { get; private set; }
    public bool PlayerDetected => PlayerInRange && HasLOS;
    public Transform TargetPlayer { get; private set; }

    private bool wasDetected;

    private Vector2 Origin => eyePoint != null ? (Vector2)eyePoint.position : (Vector2)transform.position;

    private void Update()
    {
        DetectPlayer();
    }

    private void DetectPlayer()
    {
        PlayerInRange = false;
        HasLOS = false;
        TargetPlayer = null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(Origin, sensingRadius);
        Collider2D playerCol = null;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag("Player"))
            {
                playerCol = hits[i];
                break;
            }
        }

        if (playerCol != null)
        {
            PlayerInRange = true;
            TargetPlayer = playerCol.transform;

            RaycastHit2D losHit = Physics2D.Linecast(Origin, playerCol.bounds.center, obstacleLayer);
            HasLOS = losHit.collider == null;

            Debug.DrawLine(Origin, playerCol.bounds.center, HasLOS ? Color.green : Color.red);
        }

        bool detectedNow = PlayerDetected;
        if (detectedNow && !wasDetected)
        {
            Debug.Log($"[PlayerDetection] {gameObject.name} detected Player with LOS!");
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayDetect();
            }
        }
        else if (!detectedNow && wasDetected)
        {
            Debug.Log($"[PlayerDetection] {gameObject.name} lost Player.");
        }

        wasDetected = detectedNow;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = PlayerDetected ? Color.red : (PlayerInRange ? Color.yellow : Color.cyan);
        Gizmos.DrawWireSphere(Origin, sensingRadius);

        if (TargetPlayer != null)
        {
            Gizmos.color = HasLOS ? Color.green : Color.red;
            Gizmos.DrawLine(Origin, TargetPlayer.position);
        }
    }
}
