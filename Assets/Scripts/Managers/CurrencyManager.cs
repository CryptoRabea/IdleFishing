using UnityEngine;
using IdleFishing.Core;
using IdleFishing.Data;

namespace IdleFishing.Managers
{
    /// <summary>
    /// Manages all currency operations (fish coins and premium currency).
    /// Provides methods to add, remove, and check currency amounts.
    /// Fires events when currency changes.
    /// </summary>
    public class CurrencyManager : MonoBehaviour
    {
        private GameData gameData;
        private SaveLoadManager saveLoadManager;

        #region Initialization

        private void Awake()
        {
            saveLoadManager = FindObjectOfType<SaveLoadManager>();

            if (saveLoadManager == null)
            {
                Debug.LogError("[CurrencyManager] SaveLoadManager not found!");
            }
        }

        private void Start()
        {
            // Get reference to game data
            if (saveLoadManager != null)
            {
                gameData = saveLoadManager.GetGameData();
            }

            // Subscribe to load event to refresh data reference
            GameEvents.OnGameLoaded += OnGameLoaded;
        }

        private void OnDestroy()
        {
            GameEvents.OnGameLoaded -= OnGameLoaded;
        }

        private void OnGameLoaded(GameData data)
        {
            gameData = data;
            // Trigger initial currency events to update UI
            GameEvents.TriggerFishCoinsChanged(gameData.fishCoins, 0);
            GameEvents.TriggerPremiumCurrencyChanged(gameData.premiumCurrency, 0);
        }

        #endregion

        #region Fish Coins

        /// <summary>
        /// Adds fish coins to the player's balance
        /// </summary>
        /// <param name="amount">Amount to add (must be positive)</param>
        public void AddFishCoins(double amount)
        {
            if (gameData == null || amount <= 0)
                return;

            double previousAmount = gameData.fishCoins;
            gameData.fishCoins += amount;
            gameData.totalCoinsEarned += amount;

            // Trigger event
            GameEvents.TriggerFishCoinsChanged(gameData.fishCoins, amount);

            Debug.Log($"[CurrencyManager] Added {amount:F2} fish coins. New balance: {gameData.fishCoins:F2}");
        }

        /// <summary>
        /// Removes fish coins from the player's balance
        /// </summary>
        /// <param name="amount">Amount to remove (must be positive)</param>
        /// <returns>True if successful, false if insufficient funds</returns>
        public bool RemoveFishCoins(double amount)
        {
            if (gameData == null || amount <= 0)
                return false;

            // Check if player has enough coins
            if (gameData.fishCoins < amount)
            {
                Debug.LogWarning($"[CurrencyManager] Insufficient fish coins. Required: {amount:F2}, Available: {gameData.fishCoins:F2}");
                return false;
            }

            double previousAmount = gameData.fishCoins;
            gameData.fishCoins -= amount;

            // Trigger event with negative delta
            GameEvents.TriggerFishCoinsChanged(gameData.fishCoins, -amount);

            Debug.Log($"[CurrencyManager] Removed {amount:F2} fish coins. New balance: {gameData.fishCoins:F2}");
            return true;
        }

        /// <summary>
        /// Checks if player can afford a certain amount
        /// </summary>
        public bool CanAffordFishCoins(double amount)
        {
            if (gameData == null)
                return false;

            return gameData.fishCoins >= amount;
        }

        /// <summary>
        /// Gets current fish coins balance
        /// </summary>
        public double GetFishCoins()
        {
            return gameData?.fishCoins ?? 0;
        }

        /// <summary>
        /// Sets fish coins to a specific value (use with caution, mainly for debugging)
        /// </summary>
        public void SetFishCoins(double amount)
        {
            if (gameData == null)
                return;

            double delta = amount - gameData.fishCoins;
            gameData.fishCoins = amount;

            GameEvents.TriggerFishCoinsChanged(gameData.fishCoins, delta);
            Debug.Log($"[CurrencyManager] Fish coins set to {amount:F2}");
        }

        #endregion

        #region Premium Currency

        /// <summary>
        /// Adds premium currency to the player's balance
        /// </summary>
        public void AddPremiumCurrency(int amount)
        {
            if (gameData == null || amount <= 0)
                return;

            int previousAmount = gameData.premiumCurrency;
            gameData.premiumCurrency += amount;

            GameEvents.TriggerPremiumCurrencyChanged(gameData.premiumCurrency, amount);
            Debug.Log($"[CurrencyManager] Added {amount} premium currency. New balance: {gameData.premiumCurrency}");
        }

        /// <summary>
        /// Removes premium currency from the player's balance
        /// </summary>
        public bool RemovePremiumCurrency(int amount)
        {
            if (gameData == null || amount <= 0)
                return false;

            if (gameData.premiumCurrency < amount)
            {
                Debug.LogWarning($"[CurrencyManager] Insufficient premium currency. Required: {amount}, Available: {gameData.premiumCurrency}");
                return false;
            }

            int previousAmount = gameData.premiumCurrency;
            gameData.premiumCurrency -= amount;

            GameEvents.TriggerPremiumCurrencyChanged(gameData.premiumCurrency, -amount);
            Debug.Log($"[CurrencyManager] Removed {amount} premium currency. New balance: {gameData.premiumCurrency}");
            return true;
        }

        /// <summary>
        /// Checks if player can afford premium currency amount
        /// </summary>
        public bool CanAffordPremiumCurrency(int amount)
        {
            if (gameData == null)
                return false;

            return gameData.premiumCurrency >= amount;
        }

        /// <summary>
        /// Gets current premium currency balance
        /// </summary>
        public int GetPremiumCurrency()
        {
            return gameData?.premiumCurrency ?? 0;
        }

        /// <summary>
        /// Sets premium currency to a specific value (use with caution)
        /// </summary>
        public void SetPremiumCurrency(int amount)
        {
            if (gameData == null)
                return;

            int delta = amount - gameData.premiumCurrency;
            gameData.premiumCurrency = amount;

            GameEvents.TriggerPremiumCurrencyChanged(gameData.premiumCurrency, delta);
            Debug.Log($"[CurrencyManager] Premium currency set to {amount}");
        }

        #endregion

        #region Experience

        /// <summary>
        /// Adds experience points to the player
        /// </summary>
        public void AddExperience(double amount)
        {
            if (gameData == null || amount <= 0)
                return;

            gameData.currentExp += amount;

            // Check for level up
            while (gameData.currentExp >= gameData.expToNextLevel)
            {
                LevelUp();
            }

            GameEvents.TriggerExperienceGained(gameData.currentExp, gameData.expToNextLevel);
            Debug.Log($"[CurrencyManager] Added {amount:F2} experience. Current: {gameData.currentExp:F2}/{gameData.expToNextLevel:F2}");
        }

        /// <summary>
        /// Handles player level up
        /// </summary>
        private void LevelUp()
        {
            if (gameData == null)
                return;

            // Subtract required exp
            gameData.currentExp -= gameData.expToNextLevel;

            // Increase level
            gameData.playerLevel++;

            // Calculate new exp requirement (using formula from GameConfig)
            // This is a simplified version; ideally use GameConfig reference
            gameData.expToNextLevel *= 1.5;

            GameEvents.TriggerPlayerLevelUp(gameData.playerLevel);
            Debug.Log($"[CurrencyManager] Level up! New level: {gameData.playerLevel}");
        }

        #endregion

        #region Utility

        /// <summary>
        /// Formats currency for display with K, M, B suffixes
        /// </summary>
        public static string FormatCurrency(double amount)
        {
            if (amount >= 1_000_000_000_000) // Trillion
                return $"{(amount / 1_000_000_000_000):F2}T";
            if (amount >= 1_000_000_000) // Billion
                return $"{(amount / 1_000_000_000):F2}B";
            if (amount >= 1_000_000) // Million
                return $"{(amount / 1_000_000):F2}M";
            if (amount >= 1_000) // Thousand
                return $"{(amount / 1_000):F2}K";

            return $"{amount:F0}";
        }

        /// <summary>
        /// Formats currency with full precision
        /// </summary>
        public static string FormatCurrencyExact(double amount)
        {
            return amount.ToString("N0"); // With thousands separators
        }

        #endregion

        #region Debug

        [ContextMenu("Add 1000 Fish Coins")]
        private void DebugAddCoins()
        {
            AddFishCoins(1000);
        }

        [ContextMenu("Add 100 Premium Currency")]
        private void DebugAddPremium()
        {
            AddPremiumCurrency(100);
        }

        [ContextMenu("Add 500 Experience")]
        private void DebugAddExp()
        {
            AddExperience(500);
        }

        #endregion
    }
}
