using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    /// <summary>
    /// Controls the GameWin screen: displays level complete banner, final score,
    /// statistics, achievements, Next Level, Play Again, and Main Menu.
    /// </summary>
    public class GameWinUI : MonoBehaviour
    {
        [Header("UI Text")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text achievementsText;

        [Header("Buttons")]
        [SerializeField] private GameObject nextLevelButton;

        private void Start()
        {
            if (titleText != null)
            {
                titleText.text = "LEVEL COMPLETE";
                titleText.color = new Color(0.25f, 0.9f, 0.55f);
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

                if (nextLevelButton != null)
                {
                    nextLevelButton.SetActive(GameManager.Instance.HasNextLevel());
                }
            }
            else
            {
                if (statsText != null) statsText.text = "Final Score: 0\nEnemies Defeated: 0\nLoot Collected: 0";
                if (achievementsText != null) achievementsText.text = "Achievements: First Attempt";
                if (nextLevelButton != null) nextLevelButton.SetActive(false);
            }
        }

        public void OnNextLevelClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadNextLevel();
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
