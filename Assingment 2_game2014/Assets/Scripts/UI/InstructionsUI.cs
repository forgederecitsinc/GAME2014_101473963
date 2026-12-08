using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    // This script controls the back button on the instructions screen
    public class InstructionsUI : MonoBehaviour
    {
        // This method runs when the player clicks the Back button
        public void OnBackClicked()
        {
            SoundManager.Instance?.PlayClick();
            // Make sure the GameManager exists before changing scenes
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadMainMenu();
            }
        }
    }
}
