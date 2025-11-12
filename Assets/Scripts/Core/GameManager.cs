using UnityEngine;
using IdleFishing.Managers;
using IdleFishing.Systems;
using IdleFishing.Config;

namespace IdleFishing.Core
{
    /// <summary>
    /// Main game manager that initializes and coordinates all systems.
    /// Entry point for the game. Ensures proper initialization order.
    /// Singleton pattern for easy access across the game.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private GameConfig gameConfig;

        [Header("Manager References")]
        [SerializeField] private SaveLoadManager saveLoadManager;
        [SerializeField] private CurrencyManager currencyManager;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private IdleManager idleManager;
        [SerializeField] private FishingMiniGame fishingMiniGame;

        // Singleton instance
        public static GameManager Instance { get; private set; }

        // Properties for easy access
        public GameConfig Config => gameConfig;
        public SaveLoadManager SaveLoad => saveLoadManager;
        public CurrencyManager Currency => currencyManager;
        public UpgradeManager Upgrades => upgradeManager;
        public IdleManager Idle => idleManager;
        public FishingMiniGame MiniGame => fishingMiniGame;

        private bool isInitialized = false;

        #region Initialization

        private void Awake()
        {
            // Singleton setup
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Find managers if not assigned
            FindManagers();

            // Validate setup
            ValidateSetup();
        }

        private void Start()
        {
            // Initialize game
            InitializeGame();
        }

        private void OnApplicationQuit()
        {
            // Cleanup
            CleanupGame();
        }

        private void FindManagers()
        {
            if (saveLoadManager == null)
                saveLoadManager = FindObjectOfType<SaveLoadManager>();
            if (currencyManager == null)
                currencyManager = FindObjectOfType<CurrencyManager>();
            if (upgradeManager == null)
                upgradeManager = FindObjectOfType<UpgradeManager>();
            if (idleManager == null)
                idleManager = FindObjectOfType<IdleManager>();
            if (fishingMiniGame == null)
                fishingMiniGame = FindObjectOfType<FishingMiniGame>();
        }

        private void ValidateSetup()
        {
            if (gameConfig == null)
            {
                Debug.LogError("[GameManager] GameConfig not assigned! Please assign it in the inspector.");
            }

            if (saveLoadManager == null)
                Debug.LogWarning("[GameManager] SaveLoadManager not found in scene!");
            if (currencyManager == null)
                Debug.LogWarning("[GameManager] CurrencyManager not found in scene!");
            if (upgradeManager == null)
                Debug.LogWarning("[GameManager] UpgradeManager not found in scene!");
            if (idleManager == null)
                Debug.LogWarning("[GameManager] IdleManager not found in scene!");
        }

        #endregion

        #region Game Lifecycle

        /// <summary>
        /// Initializes all game systems in proper order
        /// </summary>
        private void InitializeGame()
        {
            if (isInitialized)
                return;

            Debug.Log("[GameManager] Initializing game...");

            // 1. Save/Load is already initialized in its Awake()
            // 2. Game data is loaded automatically
            // 3. Idle manager will calculate offline earnings when data is loaded
            // 4. UI will update based on events

            // Start auto-save coroutine
            if (gameConfig != null)
            {
                StartCoroutine(AutoSaveCoroutine());
            }

            isInitialized = true;

            Debug.Log("[GameManager] Game initialized successfully");
        }

        /// <summary>
        /// Cleanup before quit
        /// </summary>
        private void CleanupGame()
        {
            Debug.Log("[GameManager] Cleaning up...");

            // Save game one final time
            if (saveLoadManager != null)
            {
                saveLoadManager.SaveGame();
            }

            // Clear events to prevent memory leaks
            GameEvents.ClearAllEvents();
        }

        #endregion

        #region Auto-Save

        /// <summary>
        /// Auto-save coroutine
        /// </summary>
        private System.Collections.IEnumerator AutoSaveCoroutine()
        {
            if (gameConfig == null || saveLoadManager == null)
                yield break;

            float interval = gameConfig.autoSaveInterval;

            while (true)
            {
                yield return new WaitForSeconds(interval);

                saveLoadManager.SaveGame();
                Debug.Log("[GameManager] Auto-save completed");
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Manually triggers a save
        /// </summary>
        public void SaveGame()
        {
            if (saveLoadManager != null)
            {
                saveLoadManager.SaveGame();
            }
        }

        /// <summary>
        /// Resets the game (for testing or prestige)
        /// </summary>
        public void ResetGame()
        {
            if (saveLoadManager != null)
            {
                saveLoadManager.DeleteSaveData();
            }
        }

        /// <summary>
        /// Gets the current game data
        /// </summary>
        public Data.GameData GetGameData()
        {
            return saveLoadManager?.GetGameData();
        }

        /// <summary>
        /// Pauses the game
        /// </summary>
        public void PauseGame()
        {
            Time.timeScale = 0f;
            Debug.Log("[GameManager] Game paused");
        }

        /// <summary>
        /// Resumes the game
        /// </summary>
        public void ResumeGame()
        {
            Time.timeScale = 1f;
            Debug.Log("[GameManager] Game resumed");
        }

        #endregion

        #region Debug

        [ContextMenu("Save Game")]
        private void DebugSaveGame()
        {
            SaveGame();
        }

        [ContextMenu("Reset Game")]
        private void DebugResetGame()
        {
            ResetGame();
        }

        [ContextMenu("Print Game State")]
        private void DebugPrintGameState()
        {
            var data = GetGameData();
            if (data != null)
            {
                Debug.Log($"=== GAME STATE ===\n" +
                         $"Fish Coins: {data.fishCoins:F2}\n" +
                         $"Player Level: {data.playerLevel}\n" +
                         $"Fisherman Level: {data.fishermanLevel}\n" +
                         $"Boat Level: {data.boatLevel}\n" +
                         $"Net Level: {data.netLevel}\n" +
                         $"Prestige Points: {data.prestigePoints}\n" +
                         $"Total Playtime: {data.totalPlayTime:F0}s\n" +
                         $"Total Coins Earned: {data.totalCoinsEarned:F2}");
            }
        }

        [ContextMenu("Add 10000 Coins")]
        private void DebugAddCoins()
        {
            if (currencyManager != null)
            {
                currencyManager.AddFishCoins(10000);
            }
        }

        #endregion
    }
}
