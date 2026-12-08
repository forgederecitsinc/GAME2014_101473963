using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    /// <summary>
    /// Controls the GameOver screen: displays win/loss title, final score,
    /// run statistics, unlocked achievements, and navigation buttons.
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        [Header("UI Text")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text achievementsText;

        [Header("Buttons")]
        [SerializeField] private GameObject nextLevelButton;

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                bool won = GameManager.Instance.DidWin;
                if (titleText != null)
                {
                    titleText.text = won ? "LEVEL COMPLETE" : "GAME OVER";
                    titleText.color = won ? new Color(0.25f, 0.9f, 0.55f) : new Color(0.95f, 0.3f, 0.3f);
                }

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
                    nextLevelButton.SetActive(won && GameManager.Instance.HasNextLevel());
                }
            }
            else
            {
                if (titleText != null) titleText.text = "GAME OVER";
                if (statsText != null) statsText.text = "Final Score: 0\nEnemies Defeated: 0\nLoot Collected: 0";
                if (achievementsText != null) achievementsText.text = "Achievements: First Attempt";
                if (nextLevelButton != null) nextLevelButton.SetActive(false);
            }
        }

        public void OnPlayAgainClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartCurrentLevel();
            }
        }

        public void OnNextLevelClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadNextLevel();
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
