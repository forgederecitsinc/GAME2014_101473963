using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    /// <summary>
    /// Controls the GameOver screen when the player dies: displays final score,
    /// statistics, achievements, Play Again (same level), and Main Menu.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [Header("UI Text")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text achievementsText;

        private void Start()
        {
            if (titleText != null)
            {
                titleText.text = "GAME OVER";
                titleText.color = new Color(0.95f, 0.3f, 0.3f);
            }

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
                if (statsText != null) statsText.text = "Final Score: 0\nEnemies Defeated: 0\nLoot Collected: 0";
                if (achievementsText != null) achievementsText.text = "Achievements: First Attempt";
            }
        }

        public void OnPlayAgainClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartCurrentLevel();
            }
        }

        public void OnMainMenuClicked()
        {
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
