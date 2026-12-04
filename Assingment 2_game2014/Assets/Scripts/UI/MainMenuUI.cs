using UnityEngine;
using CyberBotEscape.Core;

namespace CyberBotEscape.UI
{
    // This script controls the buttons and panels on the main menu
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Panels")]
        // The main menu buttons are stored in this panel
        [SerializeField] private GameObject mainPanel;
        // The level selection buttons are stored in this panel
        [SerializeField] private GameObject levelSelectPanel;

        private void Start()
        {
            // Show the main menu when the scene starts
            ShowMainPanel();
        }

        // Show the level selection panel after the Play button is clicked
        public void OnPlayClicked()
        {
            // Hide the main panel and show the level selection panel
            if (mainPanel != null) mainPanel.SetActive(false);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
        }

        // Return to the main menu from the level selection panel
        public void OnBackFromLevelSelectClicked()
        {
            ShowMainPanel();
        }

        // Open the instructions scene when the Instructions button is clicked
        public void OnInstructionsClicked()
        {
            // Check that the GameManager exists before loading the scene
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadInstructions();
            }
        }

        // Start the level chosen by the player
        public void OnSelectLevelClicked(int levelIndex)
        {
            // Send the selected level number to the GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartLevel(levelIndex);
            }
        }

        // Show the main panel and hide the level selection panel
        private void ShowMainPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        }
    }
}
