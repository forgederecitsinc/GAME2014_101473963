using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    // This script controls the Game Over screen when the player loses
    public class GameOverUI : MonoBehaviour
    {
        [Header("UI Text")]
        // Text fields for the title, run stats, and achievements
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text achievementsText;

        private void Start()
        {
            // Set the Game Over header text and red color
            if (titleText != null)
            {
                titleText.text = "GAME OVER";
                titleText.color = new Color(0.95f, 0.3f, 0.3f);
            }

            // Show the final stats and achievements from GameManager if it exists
            if (GameManager.Instance != null)
            {
                if (statsText != null)
                {
                    statsText.text =
                        $"Final Score: {GameManager.Instance.Score}\n" +
                        $"Enemies Defeated: {GameManager.Instance.EnemiesDefeated}\n" +
                        $"Loot Collected: {GameManager.Instance.LootCollected}";
                }

                if (achievementsText != null)
                {
                    List<string> unlocked = GameManager.Instance.GetUnlockedAchievements();
                    achievementsText.text = "Achievements: " + string.Join(", ", unlocked);
                }
            }
            else
            {
                // Fallback text if the GameOver scene is opened directly
                if (statsText != null) statsText.text = "Final Score: 0\nEnemies Defeated: 0\nLoot Collected: 0";
                if (achievementsText != null) achievementsText.text = "Achievements: First Attempt";
            }
        }

        // Restart the level the player just lost on
        public void OnPlayAgainClicked()
        {
            SoundManager.Instance?.PlayClick();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartCurrentLevel();
            }
        }

        // Go back to the main menu
        public void OnMainMenuClicked()
        {
            SoundManager.Instance?.PlayClick();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadMainMenu();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(GameManager.SceneMainMenu);
            }
        }
    }
}
