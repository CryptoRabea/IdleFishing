using UnityEngine;

namespace IdleFishing.Config
{
    /// <summary>
    /// Main game configuration ScriptableObject.
    /// Holds all game balance parameters and settings.
    /// Create via Assets > Create > IdleFishing > Game Config
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "IdleFishing/Game Config", order = 0)]
    public class GameConfig : ScriptableObject
    {
        [Header("Idle Earnings")]
        [Tooltip("Base fish coins earned per second at level 1")]
        public double baseCoinsPerSecond = 1.0;

        [Tooltip("Fisherman level multiplier exponent")]
        public double fishermanMultiplier = 1.15;

        [Tooltip("Boat percentage bonus per level (0.1 = 10%)")]
        public double boatBonusPerLevel = 0.1;

        [Tooltip("Net flat bonus per level")]
        public double netBonusPerLevel = 0.5;

        [Tooltip("Prestige multiplier per point (0.05 = 5%)")]
        public double prestigeMultiplierPerPoint = 0.05;

        [Header("Offline Earnings")]
        [Tooltip("Maximum offline time in hours")]
        public float maxOfflineHours = 24f;

        [Tooltip("Offline earnings multiplier (0.5 = 50% of online rate)")]
        public float offlineMultiplier = 0.75f;

        [Header("Fishing Mini-Game")]
        [Tooltip("Base reward multiplier for perfect catch")]
        public float perfectCatchMultiplier = 5.0f;

        [Tooltip("Good catch multiplier")]
        public float goodCatchMultiplier = 3.0f;

        [Tooltip("Okay catch multiplier")]
        public float okayCatchMultiplier = 1.5f;

        [Tooltip("Mini-game duration in seconds")]
        public float miniGameDuration = 5.0f;

        [Tooltip("Target zone size (0.0-1.0)")]
        public float targetZoneSize = 0.15f;

        [Tooltip("Perfect zone size (0.0-1.0)")]
        public float perfectZoneSize = 0.05f;

        [Tooltip("Indicator speed")]
        public float indicatorSpeed = 0.5f;

        [Tooltip("Cooldown between mini-games in seconds")]
        public float miniGameCooldown = 10.0f;

        [Header("Player Progression")]
        [Tooltip("Base experience for level 2")]
        public double baseExpRequirement = 100.0;

        [Tooltip("Experience growth per level")]
        public double expGrowth = 1.5;

        [Tooltip("Coins per experience point")]
        public double coinsPerExp = 0.1;

        [Header("Prestige")]
        [Tooltip("Minimum total earnings required to prestige")]
        public double prestigeRequirement = 1000000.0;

        [Tooltip("Prestige points formula: sqrt(totalEarnings / prestigeRequirement)")]
        public bool useSquareRootFormula = true;

        [Header("Save Settings")]
        [Tooltip("Auto-save interval in seconds")]
        public float autoSaveInterval = 60.0f;

        [Tooltip("Use PlayerPrefs (true) or JSON file (false)")]
        public bool usePlayerPrefs = true;

        [Header("UI Settings")]
        [Tooltip("Currency update smoothing speed")]
        public float currencyUpdateSpeed = 2.0f;

        [Tooltip("Show thousands separators in numbers")]
        public bool useThousandsSeparators = true;

        [Header("Performance")]
        [Tooltip("Idle calculation tick rate in seconds")]
        public float idleTickRate = 0.5f;

        /// <summary>
        /// Calculates coins per second based on current upgrades
        /// Formula: (baseCoinsPerSecond * fishermanMultiplier^fishermanLevel + netLevel * netBonusPerLevel)
        ///          * (1 + boatLevel * boatBonusPerLevel) * (1 + prestigePoints * prestigeMultiplierPerPoint)
        /// </summary>
        public double CalculateCoinsPerSecond(int fishermanLevel, int boatLevel, int netLevel, int prestigePoints)
        {
            // Base earnings from fisherman
            double baseEarnings = baseCoinsPerSecond * Mathf.Pow((float)fishermanMultiplier, fishermanLevel);

            // Add net flat bonus
            double withNetBonus = baseEarnings + (netLevel * netBonusPerLevel);

            // Apply boat multiplier
            double boatMultiplier = 1.0 + (boatLevel * boatBonusPerLevel);
            double withBoatBonus = withNetBonus * boatMultiplier;

            // Apply prestige multiplier
            double prestigeMultiplier = 1.0 + (prestigePoints * prestigeMultiplierPerPoint);
            double finalEarnings = withBoatBonus * prestigeMultiplier;

            return finalEarnings;
        }

        /// <summary>
        /// Calculates experience required for a specific level
        /// </summary>
        public double GetExpRequirementForLevel(int level)
        {
            return baseExpRequirement * Mathf.Pow((float)expGrowth, level - 1);
        }

        /// <summary>
        /// Calculates prestige points based on total earnings
        /// </summary>
        public int CalculatePrestigePoints(double totalEarnings)
        {
            if (totalEarnings < prestigeRequirement)
                return 0;

            if (useSquareRootFormula)
            {
                return Mathf.FloorToInt(Mathf.Sqrt((float)(totalEarnings / prestigeRequirement)));
            }
            else
            {
                return Mathf.FloorToInt((float)(totalEarnings / prestigeRequirement));
            }
        }
    }
}
