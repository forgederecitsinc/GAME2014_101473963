using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.Gameplay
{
    /// <summary>
    /// Escape portal at the end of a level that transitions to GameWin when touched.
    /// </summary>
    public class LevelGoal : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private float spinSpeed = 90f;
        [SerializeField] private float pulseSpeed = 3f;
        [SerializeField] private float pulseAmount = 0.08f;

        private Vector3 baseScale;
        private bool triggered;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        private void Update()
        {
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
            float offset = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = new Vector3(baseScale.x + offset, baseScale.y + offset, baseScale.z);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggered || !other.CompareTag("Player")) return;

            triggered = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndLevel(true);
            }
        }
    }
}
