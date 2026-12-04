using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    // This script updates the player's health bar
    public class HealthBarUI : MonoBehaviour
    {
        // The Image is filled based on the player's health
        [SerializeField] private Image fillImage;

        private void OnEnable()
        {
            // Connect this UI to the GameManager when it is available
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHealthChanged += UpdateHealth;
                // Show the current health immediately when the UI becomes active
                UpdateHealth(GameManager.Instance.PlayerHealth, GameManager.Instance.MaxHealth);
            }
            else
            {
                // Use a default full health value if no GameManager exists
                UpdateHealth(3, 3);
            }
        }

        private void OnDisable()
        {
            // Unsubscribe so this UI does not receive events while disabled
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHealthChanged -= UpdateHealth;
            }
        }

        // Update the health bar with the new health values
        public void UpdateHealth(int current, int max)
        {
            // Convert the health values to a number between zero and one
            float ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;

            // Change how much of the fill Image is visible
            if (fillImage != null)
            {
                fillImage.fillAmount = ratio;
            }
        }
    }
}
