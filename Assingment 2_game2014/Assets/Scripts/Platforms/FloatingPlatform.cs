using UnityEngine;

namespace CyberBotEscape.Platforms
{
    /// <summary>
    /// Hovering platform that bobs vertically using a sine wave
    /// and carries the player when standing on top.
    /// </summary>
    public class FloatingPlatform : MonoBehaviour
    {
        [Header("Floating Motion")]
        [SerializeField] private float floatAmplitude = 0.45f;
        [SerializeField] private float floatFrequency = 2f;

        [Header("Visuals")]
        [SerializeField] private string colorHex = "#14B8A6";

        private Vector3 startPos;
        private Transform rider;

        private void Awake()
        {
            ApplyColorHex();
        }

        private void Start()
        {
            startPos = transform.position;
        }

        private void FixedUpdate()
        {
            Vector3 previousPos = transform.position;
            float offsetY = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
            Vector3 nextPos = new Vector3(startPos.x, startPos.y + offsetY, startPos.z);
            transform.position = nextPos;

            if (rider != null)
            {
                rider.position += nextPos - previousPos;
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
    }
}
