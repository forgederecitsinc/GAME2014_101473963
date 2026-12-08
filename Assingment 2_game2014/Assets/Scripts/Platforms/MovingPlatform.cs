using UnityEngine;

namespace CyberBotEscape.Platforms
{
    /// <summary>
    /// Platform that moves horizontally or vertically up to a stop distance
    /// before returning to its starting position, carrying the player on top.
    /// </summary>
    public class MovingPlatform : MonoBehaviour
    {
        public enum MoveAxis
        {
            Horizontal,
            Vertical
        }

        [Header("Movement")]
        [SerializeField] private MoveAxis axis = MoveAxis.Horizontal;
        [SerializeField] private int startDirection = 1;
        [SerializeField] private float stopDistance = 4f;
        [SerializeField] private float moveSpeed = 3f;

        [Header("Visuals")]
        [SerializeField] private string colorHex = "#38BDF8";

        private Vector3 startPos;
        private Vector3 targetPos;
        private bool movingToTarget = true;
        private Transform rider;

        private void Awake()
        {
            ApplyColorHex();
        }

        private void Start()
        {
            startPos = transform.position;
            float dir = startDirection >= 0 ? 1f : -1f;
            Vector3 offset = axis == MoveAxis.Horizontal
                ? Vector3.right * (stopDistance * dir)
                : Vector3.up * (stopDistance * dir);

            targetPos = startPos + offset;
        }

        private void FixedUpdate()
        {
            Vector3 previousPos = transform.position;
            Vector3 destination = movingToTarget ? targetPos : startPos;
            transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.fixedDeltaTime);

            if (rider != null)
            {
                rider.position += transform.position - previousPos;
            }

            if (Vector3.Distance(transform.position, destination) <= 0.01f)
            {
                movingToTarget = !movingToTarget;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y)
            {
                rider = collision.transform;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && collision.transform == rider)
            {
                rider = null;
            }
        }

        private void OnValidate()
        {
            ApplyColorHex();
        }

        private void ApplyColorHex()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null || string.IsNullOrEmpty(colorHex)) return;

            string hex = colorHex.StartsWith("#") ? colorHex : "#" + colorHex;
            if (ColorUtility.TryParseHtmlString(hex, out Color parsed))
            {
                sr.color = parsed;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = Application.isPlaying ? startPos : transform.position;
            float dir = startDirection >= 0 ? 1f : -1f;
            Vector3 offset = axis == MoveAxis.Horizontal
                ? Vector3.right * (stopDistance * dir)
                : Vector3.up * (stopDistance * dir);

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin, origin + offset);
            Gizmos.DrawWireCube(origin + offset, transform.localScale);
        }
    }
}
