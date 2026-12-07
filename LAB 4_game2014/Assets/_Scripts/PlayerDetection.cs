using UnityEngine;

// Checks whether the player is nearby and visible to this object.
public class PlayerDetection : MonoBehaviour
{
    [Header("Sensing Settings")]
    // How far this object can sense and the optional point to sense from.
    public float sensingRadius = 6f;
    public Transform eyePoint;

    [Header("Line of Sight")]
    // Layers that can block the view between this object and the player.
    public LayerMask obstacleLayer;

    // These values let other scripts check the player's detection state.
    public bool PlayerInRange { get; private set; }
    public bool HasLOS { get; private set; }
    public bool PlayerDetected => PlayerInRange && HasLOS;
    public Transform TargetPlayer { get; private set; }

    // Used to tell when the detection state changes.
    private bool wasDetected;

    // Use the eye point when set, or the object's position as a fallback.
    private Vector2 Origin => eyePoint != null ? (Vector2)eyePoint.position : (Vector2)transform.position;

    // Check for the player every frame.
    private void Update()
    {
        DetectPlayer();
    }

    // Find a nearby player and check whether anything blocks the view.
    private void DetectPlayer()
    {
        // Clear the previous result before checking again.
        PlayerInRange = false;
        HasLOS = false;
        TargetPlayer = null;

        // Look for colliders inside the sensing radius and find the player.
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
            // Save the player and check for obstacles between the two positions.
            PlayerInRange = true;
            TargetPlayer = playerCol.transform;

            RaycastHit2D losHit = Physics2D.Linecast(Origin, playerCol.bounds.center, obstacleLayer);
            HasLOS = losHit.collider == null;

            // Draw the line in the Scene view to show whether the player is visible.
            Debug.DrawLine(Origin, playerCol.bounds.center, HasLOS ? Color.green : Color.red);
        }

        // Play a sound and log a message when detection starts or ends.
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

    // Show the sensing radius and current line of sight when selected in the editor.
    private void OnDrawGizmosSelected()
    {
        // Use a different color for detected, nearby, and out-of-range states.
        Gizmos.color = PlayerDetected ? Color.red : (PlayerInRange ? Color.yellow : Color.cyan);
        Gizmos.DrawWireSphere(Origin, sensingRadius);

        // Draw a line to the player when a target is available.
        if (TargetPlayer != null)
        {
            Gizmos.color = HasLOS ? Color.green : Color.red;
            Gizmos.DrawLine(Origin, TargetPlayer.position);
        }
    }
}
