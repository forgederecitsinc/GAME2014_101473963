using UnityEngine;

namespace CyberBotEscape.Gameplay
{
    // This script makes the camera follow the player
    public class CameraFollow2D : MonoBehaviour
    {
        [Header("Target")]
        // The player transform is the object that the camera follows
        [SerializeField] private Transform target;
        // The camera position is moved by this offset from the player
        [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);
        // Higher values make the camera follow faster
        [SerializeField] private float smoothSpeed = 6f;

        [Header("Level Bounds (Optional)")]
        // Enable this to keep the camera inside a level area
        [SerializeField] private bool useBounds = false;
        // The closest allowed camera position on each axis
        [SerializeField] private Vector2 minBounds = new Vector2(-10f, -5f);
        // The farthest allowed camera position on each axis
        [SerializeField] private Vector2 maxBounds = new Vector2(50f, 15f);

        private void Start()
        {
            // Find the Player automatically if no target was assigned
            if (target == null)
            {
                // Look for an object with the Player tag
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    // Set the player transform as the camera target
                    target = player.transform;
                }
            }
        }

        private void LateUpdate()
        {
            // Do nothing if the target has not been found
            if (target == null) return;

            // Calculate the position where the camera should move
            Vector3 desiredPos = target.position + offset;

            if (useBounds)
            {
                // Keep the camera inside the minimum and maximum boundaries
                desiredPos.x = Mathf.Clamp(desiredPos.x, minBounds.x, maxBounds.x);
                desiredPos.y = Mathf.Clamp(desiredPos.y, minBounds.y, maxBounds.y);
            }

            // Keep the camera's Z position at the value from the offset
            desiredPos.z = offset.z;
            // Move smoothly toward the desired camera position
            transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
        }
    }
}
