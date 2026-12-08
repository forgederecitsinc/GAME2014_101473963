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
        // The testing controls panel shows keyboard and mobile controls
        [SerializeField] private GameObject testingControlsPanel;

        private void Start()
        {
            // Show the main menu when the scene starts
            ShowMainPanel();
        }

        // Show the level selection panel after the Play button is clicked
        public void OnPlayClicked()
        {
            SoundManager.Instance?.PlayClick();
            // Hide the main panel and show the level selection panel
            if (mainPanel != null) mainPanel.SetActive(false);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
        }

        // Return to the main menu from the level selection panel
        public void OnBackFromLevelSelectClicked()
        {
            SoundManager.Instance?.PlayClick();
            ShowMainPanel();
        }

        // Show the testing controls panel
        public void OnTestingControlsClicked()
        {
            SoundManager.Instance?.PlayClick();
            if (mainPanel != null) mainPanel.SetActive(false);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (testingControlsPanel != null) testingControlsPanel.SetActive(true);
        }

        // Return to the main menu from the testing controls panel
        public void OnBackFromControlsClicked()
        {
            SoundManager.Instance?.PlayClick();
            ShowMainPanel();
        }

        // Quit the application (also stops Play mode in the Unity Editor)
        public void OnExitGameClicked()
        {
            SoundManager.Instance?.PlayClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Open the instructions scene when the Instructions button is clicked
        public void OnInstructionsClicked()
        {
            SoundManager.Instance?.PlayClick();
            // Check that the GameManager exists before loading the scene
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadInstructions();
            }
        }

        // Start the level chosen by the player
        public void OnSelectLevelClicked(int levelIndex)
        {
            SoundManager.Instance?.PlayClick();
            // Send the selected level number to the GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartLevel(levelIndex);
            }
        }

        // Show the main panel and hide the other panels
        private void ShowMainPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (testingControlsPanel != null) testingControlsPanel.SetActive(false);
        }
    }
}
