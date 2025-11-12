using UnityEngine;

namespace IdleFishing.Config
{
    /// <summary>
    /// ScriptableObject that defines upgrade parameters.
    /// Create instances via Assets > Create > IdleFishing > Upgrade Config
    /// </summary>
    [CreateAssetMenu(fileName = "New Upgrade Config", menuName = "IdleFishing/Upgrade Config", order = 1)]
    public class UpgradeConfig : ScriptableObject
    {
        [Header("Upgrade Identity")]
        [Tooltip("Name of the upgrade (e.g., Fisherman, Boat, Net)")]
        public string upgradeName = "Upgrade";

        [Tooltip("Type of upgrade")]
        public UpgradeType upgradeType = UpgradeType.Fisherman;

        [Header("Cost Formula")]
        [Tooltip("Base cost of the first upgrade")]
        public double baseCost = 50.0;

        [Tooltip("Cost growth factor (exponential)")]
        public double costGrowth = 1.15;

        [Header("Effect Formula")]
        [Tooltip("How this upgrade affects earnings")]
        public UpgradeEffectType effectType = UpgradeEffectType.BaseMultiplier;

        [Tooltip("Effect value per level")]
        public double effectPerLevel = 1.15;

        [Tooltip("Flat bonus per level (for additive upgrades)")]
        public double flatBonusPerLevel = 0.5;

        [Header("Display")]
        [Tooltip("Icon sprite for this upgrade")]
        public Sprite icon;

        [Tooltip("Description template (use {0} for level, {1} for cost, {2} for effect)")]
        [TextArea(2, 4)]
        public string descriptionTemplate = "Level {0}\nCost: {1}\nEffect: +{2}%";

        [Tooltip("Short description of what this upgrade does")]
        [TextArea(2, 3)]
        public string upgradeDescription = "Increases fishing efficiency";

        /// <summary>
        /// Calculates the cost for a specific level
        /// Formula: baseCost * (costGrowth ^ level)
        /// </summary>
        public double GetCostForLevel(int level)
        {
            return baseCost * Mathf.Pow((float)costGrowth, level);
        }

        /// <summary>
        /// Gets formatted description for current level
        /// </summary>
        public string GetFormattedDescription(int currentLevel, double cost, double effect)
        {
            return string.Format(descriptionTemplate, currentLevel, FormatNumber(cost), FormatNumber(effect));
        }

        /// <summary>
        /// Formats large numbers with K, M, B suffixes
        /// </summary>
        private string FormatNumber(double number)
        {
            if (number >= 1000000000)
                return (number / 1000000000).ToString("F2") + "B";
            if (number >= 1000000)
                return (number / 1000000).ToString("F2") + "M";
            if (number >= 1000)
                return (number / 1000).ToString("F2") + "K";
            return number.ToString("F0");
        }
    }

    /// <summary>
    /// Types of upgrades available in the game
    /// </summary>
    public enum UpgradeType
    {
        Fisherman,  // Base earnings multiplier
        Boat,       // Percentage multiplier
        Net,        // Flat bonus
        Rod,        // Future expansion
        Bait        // Future expansion
    }

    /// <summary>
    /// How the upgrade affects earnings calculation
    /// </summary>
    public enum UpgradeEffectType
    {
        BaseMultiplier,      // Multiplies base earnings (e.g., 1.15^level)
        PercentageBonus,     // Adds percentage bonus (e.g., level * 10%)
        FlatBonus,           // Adds flat amount (e.g., level * 0.5)
        SpecialEffect        // Custom logic needed
    }
}
