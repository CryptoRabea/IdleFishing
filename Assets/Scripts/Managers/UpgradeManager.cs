using UnityEngine;
using IdleFishing.Core;
using IdleFishing.Data;
using IdleFishing.Config;

namespace IdleFishing.Managers
{
    /// <summary>
    /// Manages all upgrade purchases and logic.
    /// Handles cost calculation, purchase validation, and upgrade application.
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        [Header("Upgrade Configurations")]
        [SerializeField] private UpgradeConfig fishermanUpgrade;
        [SerializeField] private UpgradeConfig boatUpgrade;
        [SerializeField] private UpgradeConfig netUpgrade;

        [Header("Manager References")]
        [SerializeField] private SaveLoadManager saveLoadManager;
        [SerializeField] private CurrencyManager currencyManager;

        private GameData gameData;

        #region Initialization

        private void Awake()
        {
            // Find managers if not assigned
            if (saveLoadManager == null)
                saveLoadManager = FindObjectOfType<SaveLoadManager>();
            if (currencyManager == null)
                currencyManager = FindObjectOfType<CurrencyManager>();

            ValidateConfigurations();
        }

        private void Start()
        {
            // Get game data reference
            if (saveLoadManager != null)
            {
                gameData = saveLoadManager.GetGameData();
            }

            // Subscribe to game loaded event
            GameEvents.OnGameLoaded += OnGameLoaded;
        }

        private void OnDestroy()
        {
            GameEvents.OnGameLoaded -= OnGameLoaded;
        }

        private void ValidateConfigurations()
        {
            if (fishermanUpgrade == null)
                Debug.LogWarning("[UpgradeManager] Fisherman upgrade config not assigned!");
            if (boatUpgrade == null)
                Debug.LogWarning("[UpgradeManager] Boat upgrade config not assigned!");
            if (netUpgrade == null)
                Debug.LogWarning("[UpgradeManager] Net upgrade config not assigned!");
        }

        private void OnGameLoaded(GameData data)
        {
            gameData = data;
        }

        #endregion

        #region Purchase Methods

        /// <summary>
        /// Attempts to purchase a fisherman upgrade
        /// </summary>
        public bool PurchaseFishermanUpgrade()
        {
            if (gameData == null || fishermanUpgrade == null)
                return false;

            double cost = fishermanUpgrade.GetCostForLevel(gameData.fishermanLevel);

            if (currencyManager.CanAffordFishCoins(cost))
            {
                if (currencyManager.RemoveFishCoins(cost))
                {
                    gameData.fishermanLevel++;
                    GameEvents.TriggerFishermanUpgraded(gameData.fishermanLevel);
                    GameEvents.TriggerUpgradePurchased("Fisherman", gameData.fishermanLevel);
                    GameEvents.TriggerPlaySound("upgrade_purchased");

                    Debug.Log($"[UpgradeManager] Fisherman upgraded to level {gameData.fishermanLevel}");

                    // Auto-save after purchase
                    saveLoadManager?.SaveGame();
                    return true;
                }
            }
            else
            {
                Debug.Log("[UpgradeManager] Cannot afford Fisherman upgrade");
                GameEvents.TriggerPlaySound("cannot_afford");
            }

            return false;
        }

        /// <summary>
        /// Attempts to purchase a boat upgrade
        /// </summary>
        public bool PurchaseBoatUpgrade()
        {
            if (gameData == null || boatUpgrade == null)
                return false;

            double cost = boatUpgrade.GetCostForLevel(gameData.boatLevel);

            if (currencyManager.CanAffordFishCoins(cost))
            {
                if (currencyManager.RemoveFishCoins(cost))
                {
                    gameData.boatLevel++;
                    GameEvents.TriggerBoatUpgraded(gameData.boatLevel);
                    GameEvents.TriggerUpgradePurchased("Boat", gameData.boatLevel);
                    GameEvents.TriggerPlaySound("upgrade_purchased");

                    Debug.Log($"[UpgradeManager] Boat upgraded to level {gameData.boatLevel}");

                    saveLoadManager?.SaveGame();
                    return true;
                }
            }
            else
            {
                Debug.Log("[UpgradeManager] Cannot afford Boat upgrade");
                GameEvents.TriggerPlaySound("cannot_afford");
            }

            return false;
        }

        /// <summary>
        /// Attempts to purchase a net upgrade
        /// </summary>
        public bool PurchaseNetUpgrade()
        {
            if (gameData == null || netUpgrade == null)
                return false;

            double cost = netUpgrade.GetCostForLevel(gameData.netLevel);

            if (currencyManager.CanAffordFishCoins(cost))
            {
                if (currencyManager.RemoveFishCoins(cost))
                {
                    gameData.netLevel++;
                    GameEvents.TriggerNetUpgraded(gameData.netLevel);
                    GameEvents.TriggerUpgradePurchased("Net", gameData.netLevel);
                    GameEvents.TriggerPlaySound("upgrade_purchased");

                    Debug.Log($"[UpgradeManager] Net upgraded to level {gameData.netLevel}");

                    saveLoadManager?.SaveGame();
                    return true;
                }
            }
            else
            {
                Debug.Log("[UpgradeManager] Cannot afford Net upgrade");
                GameEvents.TriggerPlaySound("cannot_afford");
            }

            return false;
        }

        #endregion

        #region Cost Queries

        /// <summary>
        /// Gets the cost for the next fisherman upgrade
        /// </summary>
        public double GetFishermanUpgradeCost()
        {
            if (gameData == null || fishermanUpgrade == null)
                return 0;

            return fishermanUpgrade.GetCostForLevel(gameData.fishermanLevel);
        }

        /// <summary>
        /// Gets the cost for the next boat upgrade
        /// </summary>
        public double GetBoatUpgradeCost()
        {
            if (gameData == null || boatUpgrade == null)
                return 0;

            return boatUpgrade.GetCostForLevel(gameData.boatLevel);
        }

        /// <summary>
        /// Gets the cost for the next net upgrade
        /// </summary>
        public double GetNetUpgradeCost()
        {
            if (gameData == null || netUpgrade == null)
                return 0;

            return netUpgrade.GetCostForLevel(gameData.netLevel);
        }

        #endregion

        #region Level Queries

        /// <summary>
        /// Gets the current fisherman level
        /// </summary>
        public int GetFishermanLevel()
        {
            return gameData?.fishermanLevel ?? 0;
        }

        /// <summary>
        /// Gets the current boat level
        /// </summary>
        public int GetBoatLevel()
        {
            return gameData?.boatLevel ?? 0;
        }

        /// <summary>
        /// Gets the current net level
        /// </summary>
        public int GetNetLevel()
        {
            return gameData?.netLevel ?? 0;
        }

        #endregion

        #region Configuration Access

        /// <summary>
        /// Gets the fisherman upgrade configuration
        /// </summary>
        public UpgradeConfig GetFishermanConfig()
        {
            return fishermanUpgrade;
        }

        /// <summary>
        /// Gets the boat upgrade configuration
        /// </summary>
        public UpgradeConfig GetBoatConfig()
        {
            return boatUpgrade;
        }

        /// <summary>
        /// Gets the net upgrade configuration
        /// </summary>
        public UpgradeConfig GetNetConfig()
        {
            return netUpgrade;
        }

        #endregion

        #region Can Afford Checks

        /// <summary>
        /// Checks if player can afford fisherman upgrade
        /// </summary>
        public bool CanAffordFishermanUpgrade()
        {
            double cost = GetFishermanUpgradeCost();
            return currencyManager.CanAffordFishCoins(cost);
        }

        /// <summary>
        /// Checks if player can afford boat upgrade
        /// </summary>
        public bool CanAffordBoatUpgrade()
        {
            double cost = GetBoatUpgradeCost();
            return currencyManager.CanAffordFishCoins(cost);
        }

        /// <summary>
        /// Checks if player can afford net upgrade
        /// </summary>
        public bool CanAffordNetUpgrade()
        {
            double cost = GetNetUpgradeCost();
            return currencyManager.CanAffordFishCoins(cost);
        }

        #endregion

        #region Prestige

        /// <summary>
        /// Checks if player can prestige
        /// </summary>
        public bool CanPrestige(GameConfig config)
        {
            if (gameData == null || config == null)
                return false;

            return gameData.totalCoinsEarned >= config.prestigeRequirement;
        }

        /// <summary>
        /// Performs prestige reset
        /// </summary>
        public void Prestige(GameConfig config)
        {
            if (gameData == null || config == null)
                return;

            if (!CanPrestige(config))
            {
                Debug.LogWarning("[UpgradeManager] Cannot prestige yet!");
                return;
            }

            // Calculate prestige points
            int prestigePointsGained = config.CalculatePrestigePoints(gameData.totalCoinsEarned);

            // Store old values for comparison
            int oldPrestigePoints = gameData.prestigePoints;

            // Reset progress
            gameData.fishCoins = 100;
            gameData.fishermanLevel = 1;
            gameData.boatLevel = 0;
            gameData.netLevel = 0;
            gameData.playerLevel = 1;
            gameData.currentExp = 0;
            gameData.expToNextLevel = 100;
            gameData.totalCoinsEarned = 0;

            // Add prestige points
            gameData.prestigePoints += prestigePointsGained;
            gameData.prestigeCount++;

            // Fire events
            GameEvents.TriggerPrestige(prestigePointsGained, gameData.prestigePoints);
            GameEvents.TriggerPlaySound("prestige");

            // Save game
            saveLoadManager?.SaveGame();

            Debug.Log($"[UpgradeManager] Prestiged! Gained {prestigePointsGained} points. Total: {gameData.prestigePoints}");
        }

        #endregion

        #region Debug

        [ContextMenu("Buy Fisherman")]
        private void DebugBuyFisherman()
        {
            PurchaseFishermanUpgrade();
        }

        [ContextMenu("Buy Boat")]
        private void DebugBuyBoat()
        {
            PurchaseBoatUpgrade();
        }

        [ContextMenu("Buy Net")]
        private void DebugBuyNet()
        {
            PurchaseNetUpgrade();
        }

        [ContextMenu("Print Upgrade Costs")]
        private void DebugPrintCosts()
        {
            Debug.Log($"Fisherman: {GetFishermanUpgradeCost():F2} (Level {GetFishermanLevel()})");
            Debug.Log($"Boat: {GetBoatUpgradeCost():F2} (Level {GetBoatLevel()})");
            Debug.Log($"Net: {GetNetUpgradeCost():F2} (Level {GetNetLevel()})");
        }

        #endregion
    }
}
