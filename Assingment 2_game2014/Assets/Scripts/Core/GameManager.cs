using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CyberBotEscape.Core
{
    // This script keeps track of the game while the player moves through the scenes
    public class GameManager : MonoBehaviour
    {
        // There should only be one GameManager in the game
        public static GameManager Instance { get; private set; }

        // These names must match the scene names in Unity Build Settings
        public const string SceneMainMenu = "MainMenu";
        public const string SceneInstructions = "Instructions";
        public const string SceneGameOver = "GameOver";
        public const string SceneGameWin = "GameWin";
        public const string SceneTestLevel = "TestLevel";
        public const int TotalLevels = 3;

        public string LastPlayedSceneName { get; private set; }

        [Header("Player Defaults")]
        // The player's health is set to this value at the start of a run
        [SerializeField] private int maxHealth = 100;

        // Variables used to keep track of the player's current progress
        public int CurrentLevelIndex { get; private set; } = 1;
        public int Score { get; private set; }
        public int PlayerHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public int EnemiesDefeated { get; private set; }
        public int LootCollected { get; private set; }
        public bool DidWin { get; private set; }

        // These events let UI scripts know when the score or health changes
        public event Action<int> OnScoreChanged;
        public event Action<int, int> OnHealthChanged;

        // Create a GameManager automatically if we start a level scene directly
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureInstance()
        {
            if (Instance == null)
            {
                var obj = new GameObject("GameManager");
                obj.AddComponent<GameManager>();
            }
        }

        private void Awake()
        {
            // If another GameManager already exists, remove this extra copy
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            // Keep this object alive when a new Unity scene is loaded
            DontDestroyOnLoad(gameObject);
            PlayerHealth = maxHealth;
        }

        // Start a level and reset all values for the new run
        public void StartLevel(int levelIndex)
        {
            // Mathf.Clamp keeps the level number between 1 and 3
            CurrentLevelIndex = Mathf.Clamp(levelIndex, 1, TotalLevels);
            ResetRunStats();

            string targetScene = $"Level{CurrentLevelIndex}";
            if (Application.CanStreamedLevelBeLoaded(targetScene))
            {
                LastPlayedSceneName = targetScene;
                SceneManager.LoadScene(targetScene);
            }
            else if (Application.CanStreamedLevelBeLoaded(SceneTestLevel))
            {
                LastPlayedSceneName = SceneTestLevel;
                SceneManager.LoadScene(SceneTestLevel);
            }
        }

        // Reload the level that the player is currently playing
        public void RestartCurrentLevel()
        {
            if (!string.IsNullOrEmpty(LastPlayedSceneName) && Application.CanStreamedLevelBeLoaded(LastPlayedSceneName))
            {
                ResetRunStats();
                SceneManager.LoadScene(LastPlayedSceneName);
                return;
            }

            StartLevel(CurrentLevelIndex);
        }

        // Move to the next level, or go back to the menu after the last level
        public void LoadNextLevel()
        {
            if (HasNextLevel())
            {
                StartLevel(CurrentLevelIndex + 1);
            }
            else
            {
                LoadMainMenu();
            }
        }

        public bool HasNextLevel() => CurrentLevelIndex < TotalLevels; //check if there is a next level to load

        // Load the main menu scene
        public void LoadMainMenu()
        {
            SceneManager.LoadScene(SceneMainMenu);
        }

        // Load the instructions scene
        public void LoadInstructions()
        {
            SceneManager.LoadScene(SceneInstructions);
        }

        // Save whether the level was won and show the GameWin or GameOver scene
        public void EndLevel(bool won)
        {
            LastPlayedSceneName = SceneManager.GetActiveScene().name;
            DidWin = won;
            SceneManager.LoadScene(won ? SceneGameWin : SceneGameOver);
        }

        // Add points to the player's score, but only if the amount is positive
        public void AddScore(int amount)
        {
            if (amount <= 0) return;
            Score += amount;
            // Tell the UI to update the score display
            OnScoreChanged?.Invoke(Score);
        }

        // Increase the enemy count and add points for defeating an enemy
        public void RegisterEnemyDefeated(int scoreReward = 150)
        {
            EnemiesDefeated++;
            AddScore(scoreReward);
        }

        // Increase the loot count and add points for collecting loot
        public void RegisterLootCollected(int scoreReward = 100)
        {
            LootCollected++;
            AddScore(scoreReward);
        }

        // Remove health from the player and end the level at zero health
        public void DamagePlayer(int amount)
        {
            if (amount <= 0 || PlayerHealth <= 0) return;

            // Mathf.Max prevents the health value from going below zero
            PlayerHealth = Mathf.Max(0, PlayerHealth - amount);
            OnHealthChanged?.Invoke(PlayerHealth, maxHealth);

            // If health reaches zero, the player lost the level
            if (PlayerHealth == 0)
            {
                EndLevel(false);
            }
        }

        // Add health without allowing it to go above the maximum
        public void HealPlayer(int amount)
        {
            if (amount <= 0) return;
            PlayerHealth = Mathf.Min(maxHealth, PlayerHealth + amount);
            OnHealthChanged?.Invoke(PlayerHealth, maxHealth);
        }

        // Check the run statistics and create a list of earned achievements
        public List<string> GetUnlockedAchievements()
        {
            var achievements = new List<string>();

            // Add an achievement if the player completed this sector
            if (DidWin)
                achievements.Add($"Sector {CurrentLevelIndex} Escapist");

            // Add an achievement if at least three enemies were defeated
            if (EnemiesDefeated >= 3)
                achievements.Add("Drone Hunter");

            // Add an achievement if at least three loot items were collected
            if (LootCollected >= 3)
                achievements.Add("Energy Scavenger");

            // Add an achievement if the player won without taking damage
            if (DidWin && PlayerHealth == maxHealth)
                achievements.Add("Untouchable Bot");

            // Give a default achievement if the player unlocked no others
            if (achievements.Count == 0)
                achievements.Add("First Attempt");

            return achievements;
        }

        // Reset the statistics when starting or restarting a level
        private void ResetRunStats()
        {
            Score = 0;
            PlayerHealth = maxHealth;
            EnemiesDefeated = 0;
            LootCollected = 0;
            DidWin = false;

            OnScoreChanged?.Invoke(Score);
            OnHealthChanged?.Invoke(PlayerHealth, maxHealth);
        }
    }
}
