using System;
using UnityEngine;

namespace IdleFishing.Data
{
    /// <summary>
    /// Core game data structure that holds all player progress.
    /// This is serialized for save/load operations.
    /// </summary>
    [Serializable]
    public class GameData
    {
        // Currency
        [Header("Currency")]
        [Tooltip("Current fish coins amount")]
        public double fishCoins = 100.0;

        [Tooltip("Premium currency for special purchases")]
        public int premiumCurrency = 0;

        // Player Level and Experience
        [Header("Player Progress")]
        [Tooltip("Player's current level")]
        public int playerLevel = 1;

        [Tooltip("Current experience points")]
        public double currentExp = 0;

        [Tooltip("Experience required for next level")]
        public double expToNextLevel = 100;

        // Upgrades
        [Header("Upgrade Levels")]
        [Tooltip("Fisherman upgrade level - increases base earnings")]
        public int fishermanLevel = 1;

        [Tooltip("Boat upgrade level - adds multiplier to earnings")]
        public int boatLevel = 0;

        [Tooltip("Net upgrade level - adds flat bonus to earnings")]
        public int netLevel = 0;

        // Prestige
        [Header("Prestige")]
        [Tooltip("Number of times player has prestiged")]
        public int prestigeCount = 0;

        [Tooltip("Prestige points earned (used for permanent multiplier)")]
        public int prestigePoints = 0;

        // Timestamps
        [Header("Time Tracking")]
        [Tooltip("Last save timestamp in Ticks")]
        public long lastSaveTimeTicks = 0;

        [Tooltip("Total playtime in seconds")]
        public double totalPlayTime = 0;

        // Statistics
        [Header("Statistics")]
        [Tooltip("Total coins earned (lifetime)")]
        public double totalCoinsEarned = 0;

        [Tooltip("Total fish caught")]
        public int totalFishCaught = 0;

        [Tooltip("Total mini-games completed")]
        public int totalMiniGamesCompleted = 0;

        [Tooltip("Successful mini-game catches")]
        public int successfulCatches = 0;

        /// <summary>
        /// Constructor with default values
        /// </summary>
        public GameData()
        {
            fishCoins = 100.0;
            premiumCurrency = 0;
            playerLevel = 1;
            currentExp = 0;
            expToNextLevel = 100;
            fishermanLevel = 1;
            boatLevel = 0;
            netLevel = 0;
            prestigeCount = 0;
            prestigePoints = 0;
            lastSaveTimeTicks = DateTime.Now.Ticks;
            totalPlayTime = 0;
            totalCoinsEarned = 0;
            totalFishCaught = 0;
            totalMiniGamesCompleted = 0;
            successfulCatches = 0;
        }

        /// <summary>
        /// Creates a deep copy of the game data
        /// </summary>
        public GameData Clone()
        {
            return (GameData)this.MemberwiseClone();
        }

        /// <summary>
        /// Gets the last save time as DateTime
        /// </summary>
        public DateTime GetLastSaveTime()
        {
            return new DateTime(lastSaveTimeTicks);
        }

        /// <summary>
        /// Sets the last save time to now
        /// </summary>
        public void UpdateSaveTime()
        {
            lastSaveTimeTicks = DateTime.Now.Ticks;
        }
    }
}
