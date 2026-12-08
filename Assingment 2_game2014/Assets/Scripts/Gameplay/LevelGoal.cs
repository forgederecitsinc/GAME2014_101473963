using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.Gameplay
{
    // This script controls the exit portal at the end of each level
    public class LevelGoal : MonoBehaviour
    {
        [Header("Animation")]
        // How fast the portal spins and pulses
        [SerializeField] private float spinSpeed = 90f;
        [SerializeField] private float pulseSpeed = 3f;
        [SerializeField] private float pulseAmount = 0.08f;

        private Vector3 baseScale;
        // Prevents triggering the win screen more than once
        private bool triggered;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        private void Update()
        {
            // Rotate and pulse the portal so it stands out
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
            float offset = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = new Vector3(baseScale.x + offset, baseScale.y + offset, baseScale.z);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Only trigger once when the player touches the portal
            if (triggered || !other.CompareTag("Player")) return;

            triggered = true;
            SoundManager.Instance?.PlayWin();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndLevel(true);
            }
        }
    }
}
