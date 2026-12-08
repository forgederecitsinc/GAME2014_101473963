using System.Collections;
using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.Platforms
{
    /// <summary>
    /// Platform that shakes as a warning when stepped on, collapses after a delay,
    /// and respawns back at its starting position.
    /// </summary>
    public class CollapsingPlatform : MonoBehaviour
    {
        [Header("Timing")]
        [SerializeField] private float collapseDelay = 0.6f;
        [SerializeField] private float respawnDelay = 3f;
        [SerializeField] private float shakeIntensity = 0.08f;

        [Header("Visuals")]
        [SerializeField] private string colorHex = "#94A3B8";

        private Vector3 startPos;
        private Collider2D platformCollider;
        private SpriteRenderer spriteRenderer;
        private bool isCollapsing;

        private void Awake()
        {
            startPos = transform.position;
            platformCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            ApplyColorHex();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (isCollapsing) return;
            if (!collision.gameObject.CompareTag("Player")) return;
            if (collision.transform.position.y <= transform.position.y) return;

            StartCoroutine(CollapseRoutine());
        }

        private IEnumerator CollapseRoutine()
        {
            isCollapsing = true;
            float elapsed = 0f;

            // Shake visually to warn the player
            while (elapsed < collapseDelay)
            {
                float offsetX = Random.Range(-shakeIntensity, shakeIntensity);
                transform.position = startPos + new Vector3(offsetX, 0f, 0f);
                elapsed += Time.deltaTime;
                yield return null;
            }

            // Collapse by disabling collider and renderer
            transform.position = startPos;
            SoundManager.Instance?.PlayCollapse();
            if (platformCollider != null) platformCollider.enabled = false;
            if (spriteRenderer != null) spriteRenderer.enabled = false;

            yield return new WaitForSeconds(respawnDelay);

            // Respawn the platform
            if (platformCollider != null) platformCollider.enabled = true;
            if (spriteRenderer != null) spriteRenderer.enabled = true;
            isCollapsing = false;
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
