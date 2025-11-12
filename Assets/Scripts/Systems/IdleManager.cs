using System;
using UnityEngine;
using IdleFishing.Core;
using IdleFishing.Data;
using IdleFishing.Config;
using IdleFishing.Managers;

namespace IdleFishing.Systems
{
    /// <summary>
    /// Manages idle earnings calculation and offline earnings.
    /// Calculates coins per second based on upgrades and multipliers.
    /// Handles offline earnings when player returns to the game.
    /// </summary>
    public class IdleManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private SaveLoadManager saveLoadManager;
        [SerializeField] private CurrencyManager currencyManager;

        [Header("Settings")]
        [SerializeField] private float tickRate = 0.5f; // How often to calculate earnings

        private GameData gameData;
        private double currentCoinsPerSecond = 0;
        private float tickTimer = 0f;
        private bool isCalculatingEarnings = false;

        #region Initialization

        private void Awake()
        {
            // Find managers if not assigned
            if (saveLoadManager == null)
                saveLoadManager = FindObjectOfType<SaveLoadManager>();
            if (currencyManager == null)
                currencyManager = FindObjectOfType<CurrencyManager>();

            if (gameConfig == null)
            {
                Debug.LogError("[IdleManager] GameConfig not assigned!");
            }
        }

        private void Start()
        {
            // Subscribe to events
            GameEvents.OnGameLoaded += OnGameLoaded;
            GameEvents.OnUpgradePurchased += OnUpgradePurchased;

            // Get initial game data
            if (saveLoadManager != null)
            {
                gameData = saveLoadManager.GetGameData();
                CalculateCoinsPerSecond();
            }
        }

        private void OnDestroy()
        {
            GameEvents.OnGameLoaded -= OnGameLoaded;
            GameEvents.OnUpgradePurchased -= OnUpgradePurchased;
        }

        #endregion

        #region Update Loop

        private void Update()
        {
            if (!isCalculatingEarnings || gameData == null)
                return;

            // Tick-based earnings calculation to reduce CPU usage
            tickTimer += Time.deltaTime;

            if (tickTimer >= tickRate)
            {
                float elapsedTime = tickTimer;
                tickTimer = 0f;

                // Calculate earnings for this tick
                double coinsEarned = currentCoinsPerSecond * elapsedTime;

                if (coinsEarned > 0)
                {
                    // Add coins
                    currencyManager.AddFishCoins(coinsEarned);

                    // Add experience (coins earn exp)
                    double expGained = coinsEarned * (gameConfig?.coinsPerExp ?? 0.1);
                    currencyManager.AddExperience(expGained);

                    // Update playtime
                    gameData.totalPlayTime += elapsedTime;

                    // Fire idle earnings event
                    GameEvents.TriggerIdleEarningsUpdate(coinsEarned, currentCoinsPerSecond);
                }
            }
        }

        #endregion

        #region Earnings Calculation

        /// <summary>
        /// Calculates current coins per second based on all upgrades and multipliers
        /// Formula: (baseCoinsPerSecond * fishermanMultiplier^fishermanLevel + netLevel * netBonusPerLevel)
        ///          * (1 + boatLevel * boatBonusPerLevel) * (1 + prestigePoints * prestigeMultiplierPerPoint)
        /// </summary>
        public void CalculateCoinsPerSecond()
        {
            if (gameData == null || gameConfig == null)
            {
                currentCoinsPerSecond = 0;
                return;
            }

            // Use GameConfig's calculation method
            currentCoinsPerSecond = gameConfig.CalculateCoinsPerSecond(
                gameData.fishermanLevel,
                gameData.boatLevel,
                gameData.netLevel,
                gameData.prestigePoints
            );

            Debug.Log($"[IdleManager] Coins per second: {currentCoinsPerSecond:F2}");
        }

        /// <summary>
        /// Gets the current coins per second rate
        /// </summary>
        public double GetCoinsPerSecond()
        {
            return currentCoinsPerSecond;
        }

        /// <summary>
        /// Starts calculating idle earnings
        /// </summary>
        public void StartIdleEarnings()
        {
            isCalculatingEarnings = true;
            CalculateCoinsPerSecond();
            Debug.Log("[IdleManager] Idle earnings started");
        }

        /// <summary>
        /// Stops calculating idle earnings
        /// </summary>
        public void StopIdleEarnings()
        {
            isCalculatingEarnings = false;
            Debug.Log("[IdleManager] Idle earnings stopped");
        }

        #endregion

        #region Offline Earnings

        /// <summary>
        /// Calculates and applies offline earnings based on time away
        /// </summary>
        public void CalculateOfflineEarnings()
        {
            if (gameData == null || gameConfig == null || saveLoadManager == null)
                return;

            // Get offline time
            TimeSpan offlineTime = saveLoadManager.GetOfflineTime();

            // Don't calculate if offline time is less than 1 minute
            if (offlineTime.TotalMinutes < 1)
            {
                Debug.Log("[IdleManager] Offline time too short, skipping offline earnings");
                StartIdleEarnings();
                return;
            }

            // Cap offline time to max hours
            double offlineSeconds = offlineTime.TotalSeconds;
            double maxOfflineSeconds = gameConfig.maxOfflineHours * 3600;

            if (offlineSeconds > maxOfflineSeconds)
            {
                offlineSeconds = maxOfflineSeconds;
                offlineTime = TimeSpan.FromSeconds(maxOfflineSeconds);
            }

            // Calculate offline earnings (with multiplier, usually less than online)
            CalculateCoinsPerSecond();
            double offlineCoins = currentCoinsPerSecond * offlineSeconds * gameConfig.offlineMultiplier;

            if (offlineCoins > 0)
            {
                // Add offline earnings
                currencyManager.AddFishCoins(offlineCoins);

                // Fire offline earnings event
                GameEvents.TriggerOfflineEarningsCalculated(offlineCoins, offlineTime);

                Debug.Log($"[IdleManager] Offline earnings calculated: {offlineCoins:F2} coins for {offlineTime.TotalHours:F2} hours");
            }

            // Start normal idle earnings
            StartIdleEarnings();
        }

        /// <summary>
        /// Gets estimated offline earnings for a given time duration
        /// </summary>
        public double GetEstimatedOfflineEarnings(TimeSpan duration)
        {
            if (gameConfig == null)
                return 0;

            double seconds = duration.TotalSeconds;
            double maxSeconds = gameConfig.maxOfflineHours * 3600;

            if (seconds > maxSeconds)
                seconds = maxSeconds;

            return currentCoinsPerSecond * seconds * gameConfig.offlineMultiplier;
        }

        #endregion

        #region Event Handlers

        private void OnGameLoaded(GameData data)
        {
            gameData = data;
            CalculateCoinsPerSecond();

            // Calculate offline earnings
            CalculateOfflineEarnings();
        }

        private void OnUpgradePurchased(string upgradeType, int newLevel)
        {
            // Recalculate earnings when upgrades change
            CalculateCoinsPerSecond();
        }

        #endregion

        #region Utility

        /// <summary>
        /// Gets a breakdown of the earnings calculation for debugging/UI display
        /// </summary>
        public string GetEarningsBreakdown()
        {
            if (gameData == null || gameConfig == null)
                return "No data available";

            double baseEarnings = gameConfig.baseCoinsPerSecond * Mathf.Pow((float)gameConfig.fishermanMultiplier, gameData.fishermanLevel);
            double netBonus = gameData.netLevel * gameConfig.netBonusPerLevel;
            double boatMultiplier = 1.0 + (gameData.boatLevel * gameConfig.boatBonusPerLevel);
            double prestigeMultiplier = 1.0 + (gameData.prestigePoints * gameConfig.prestigeMultiplierPerPoint);

            return $"Breakdown:\n" +
                   $"Base (Fisherman): {baseEarnings:F2}/s\n" +
                   $"Net Bonus: +{netBonus:F2}/s\n" +
                   $"Boat Multiplier: x{boatMultiplier:F2}\n" +
                   $"Prestige Multiplier: x{prestigeMultiplier:F2}\n" +
                   $"Total: {currentCoinsPerSecond:F2}/s";
        }

        #endregion

        #region Debug

        [ContextMenu("Calculate Earnings")]
        private void DebugCalculateEarnings()
        {
            CalculateCoinsPerSecond();
            Debug.Log($"Current coins per second: {currentCoinsPerSecond}");
        }

        [ContextMenu("Print Earnings Breakdown")]
        private void DebugPrintBreakdown()
        {
            Debug.Log(GetEarningsBreakdown());
        }

        [ContextMenu("Simulate 1 Hour Offline")]
        private void DebugSimulateOffline()
        {
            TimeSpan oneHour = TimeSpan.FromHours(1);
            double earnings = GetEstimatedOfflineEarnings(oneHour);
            Debug.Log($"Estimated earnings for 1 hour offline: {earnings:F2} coins");
        }

        #endregion
    }
}
