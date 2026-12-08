using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.Platforms
{
    /// <summary>
    /// Spring pad platform that launches the player upward on landing
    /// with a squash-and-stretch visual animation.
    /// </summary>
    public class BouncePlatform : MonoBehaviour
    {
        [Header("Bounce")]
        [SerializeField] private float bounceForce = 18f;

        [Header("Visuals")]
        [SerializeField] private string colorHex = "#22C55E";
        [SerializeField] private float squashFactor = 0.55f;

        private Vector3 baseScale;

        private void Awake()
        {
            baseScale = transform.localScale;
            ApplyColorHex();
        }

        private void Update()
        {
            // Smoothly recover from the bounce squash animation
            transform.localScale = Vector3.Lerp(transform.localScale, baseScale, Time.deltaTime * 10f);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Player")) return;
            if (collision.transform.position.y <= transform.position.y) return;

            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(rb.velocity.x, bounceForce);
                transform.localScale = new Vector3(baseScale.x * 1.15f, baseScale.y * squashFactor, baseScale.z);
                SoundManager.Instance?.PlayBounce();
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
