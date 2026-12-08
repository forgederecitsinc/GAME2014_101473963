using UnityEngine;
using UnityEngine.UI;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    // This script updates the score text on the screen when the score changes
    public class ScoreUI : MonoBehaviour
    {
        // The UI Text object that shows the score
        [SerializeField] private Text scoreText;

        private void OnEnable()
        {
            // Listen for score changes from the GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += UpdateScore;
                UpdateScore(GameManager.Instance.Score);
            }
            else
            {
                UpdateScore(0);
            }
        }

        private void OnDisable()
        {
            // Stop listening when this UI is disabled
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged -= UpdateScore;
            }
        }

        // Update the text to show the new score
        private void UpdateScore(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }
        }
    }
}
