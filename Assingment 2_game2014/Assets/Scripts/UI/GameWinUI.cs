using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    // This script controls the Game Win screen when the player finishes a level
    public class GameWinUI : MonoBehaviour
    {
        [Header("UI Text")]
        // Text fields for the win title, run stats, and achievements
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text achievementsText;

        [Header("Buttons")]
        // Hidden if there is no next level left
        [SerializeField] private GameObject nextLevelButton;

        private void Start()
        {
            // Set the win header text and green color
            if (titleText != null)
            {
                titleText.text = "LEVEL COMPLETE";
                titleText.color = new Color(0.25f, 0.9f, 0.55f);
            }

            // Show the player's score, enemies defeated, loot, and unlocked achievements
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

                // Only show Next Level if another level exists
                if (nextLevelButton != null)
                {
                    nextLevelButton.SetActive(GameManager.Instance.HasNextLevel());
                }
            }
            else
            {
                // Fallback values if the scene is tested standalone
                if (statsText != null) statsText.text = "Final Score: 0\nEnemies Defeated: 0\nLoot Collected: 0";
                if (achievementsText != null) achievementsText.text = "Achievements: First Attempt";
                if (nextLevelButton != null) nextLevelButton.SetActive(false);
            }
        }

        // Load the next level
        public void OnNextLevelClicked()
        {
            SoundManager.Instance?.PlayClick();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadNextLevel();
            }
        }

        // Replay the same level again
        public void OnPlayAgainClicked()
        {
            SoundManager.Instance?.PlayClick();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartCurrentLevel();
            }
        }

        // Return to the main menu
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
