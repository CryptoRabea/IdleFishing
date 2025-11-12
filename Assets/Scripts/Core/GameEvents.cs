using System;
using UnityEngine;

namespace IdleFishing.Core
{
    /// <summary>
    /// Centralized event system for game-wide events.
    /// Uses C# events and delegates for loose coupling between systems.
    /// </summary>
    public static class GameEvents
    {
        // Currency Events
        /// <summary>Fired when fish coins change. Parameters: (newAmount, delta)</summary>
        public static event Action<double, double> OnFishCoinsChanged;

        /// <summary>Fired when premium currency changes. Parameters: (newAmount, delta)</summary>
        public static event Action<int, int> OnPremiumCurrencyChanged;

        // Upgrade Events
        /// <summary>Fired when any upgrade is purchased. Parameters: (upgradeType, newLevel)</summary>
        public static event Action<string, int> OnUpgradePurchased;

        /// <summary>Fired when fisherman is upgraded. Parameters: (newLevel)</summary>
        public static event Action<int> OnFishermanUpgraded;

        /// <summary>Fired when boat is upgraded. Parameters: (newLevel)</summary>
        public static event Action<int> OnBoatUpgraded;

        /// <summary>Fired when net is upgraded. Parameters: (newLevel)</summary>
        public static event Action<int> OnNetUpgraded;

        // Player Progress Events
        /// <summary>Fired when player gains experience. Parameters: (currentExp, expToNext)</summary>
        public static event Action<double, double> OnExperienceGained;

        /// <summary>Fired when player levels up. Parameters: (newLevel)</summary>
        public static event Action<int> OnPlayerLevelUp;

        // Idle Earnings Events
        /// <summary>Fired every idle tick. Parameters: (coinsEarned, coinsPerSecond)</summary>
        public static event Action<double, double> OnIdleEarningsUpdate;

        /// <summary>Fired when offline earnings are calculated. Parameters: (offlineCoins, offlineTime)</summary>
        public static event Action<double, TimeSpan> OnOfflineEarningsCalculated;

        // Mini-Game Events
        /// <summary>Fired when mini-game starts</summary>
        public static event Action OnMiniGameStarted;

        /// <summary>Fired when mini-game completes. Parameters: (success, reward, accuracy)</summary>
        public static event Action<bool, double, float> OnMiniGameCompleted;

        /// <summary>Fired when mini-game is cancelled</summary>
        public static event Action OnMiniGameCancelled;

        // Save/Load Events
        /// <summary>Fired when game is saved</summary>
        public static event Action OnGameSaved;

        /// <summary>Fired when game is loaded. Parameters: (gameData)</summary>
        public static event Action<Data.GameData> OnGameLoaded;

        // Prestige Events
        /// <summary>Fired when player prestiges. Parameters: (prestigePoints, newTotal)</summary>
        public static event Action<int, int> OnPrestige;

        // UI Events
        /// <summary>Fired when a UI panel should be shown. Parameters: (panelName)</summary>
        public static event Action<string> OnShowPanel;

        /// <summary>Fired when a UI panel should be hidden. Parameters: (panelName)</summary>
        public static event Action<string> OnHidePanel;

        // Audio Events
        /// <summary>Fired when a sound effect should play. Parameters: (soundName)</summary>
        public static event Action<string> OnPlaySound;

        /// <summary>Fired when music should change. Parameters: (trackName)</summary>
        public static event Action<string> OnMusicChange;

        // ===== TRIGGER METHODS =====
        // These methods safely invoke events with null-checking

        public static void TriggerFishCoinsChanged(double newAmount, double delta)
        {
            OnFishCoinsChanged?.Invoke(newAmount, delta);
        }

        public static void TriggerPremiumCurrencyChanged(int newAmount, int delta)
        {
            OnPremiumCurrencyChanged?.Invoke(newAmount, delta);
        }

        public static void TriggerUpgradePurchased(string upgradeType, int newLevel)
        {
            OnUpgradePurchased?.Invoke(upgradeType, newLevel);
        }

        public static void TriggerFishermanUpgraded(int newLevel)
        {
            OnFishermanUpgraded?.Invoke(newLevel);
        }

        public static void TriggerBoatUpgraded(int newLevel)
        {
            OnBoatUpgraded?.Invoke(newLevel);
        }

        public static void TriggerNetUpgraded(int newLevel)
        {
            OnNetUpgraded?.Invoke(newLevel);
        }

        public static void TriggerExperienceGained(double currentExp, double expToNext)
        {
            OnExperienceGained?.Invoke(currentExp, expToNext);
        }

        public static void TriggerPlayerLevelUp(int newLevel)
        {
            OnPlayerLevelUp?.Invoke(newLevel);
        }

        public static void TriggerIdleEarningsUpdate(double coinsEarned, double coinsPerSecond)
        {
            OnIdleEarningsUpdate?.Invoke(coinsEarned, coinsPerSecond);
        }

        public static void TriggerOfflineEarningsCalculated(double offlineCoins, TimeSpan offlineTime)
        {
            OnOfflineEarningsCalculated?.Invoke(offlineCoins, offlineTime);
        }

        public static void TriggerMiniGameStarted()
        {
            OnMiniGameStarted?.Invoke();
        }

        public static void TriggerMiniGameCompleted(bool success, double reward, float accuracy)
        {
            OnMiniGameCompleted?.Invoke(success, reward, accuracy);
        }

        public static void TriggerMiniGameCancelled()
        {
            OnMiniGameCancelled?.Invoke();
        }

        public static void TriggerGameSaved()
        {
            OnGameSaved?.Invoke();
        }

        public static void TriggerGameLoaded(Data.GameData gameData)
        {
            OnGameLoaded?.Invoke(gameData);
        }

        public static void TriggerPrestige(int prestigePoints, int newTotal)
        {
            OnPrestige?.Invoke(prestigePoints, newTotal);
        }

        public static void TriggerShowPanel(string panelName)
        {
            OnShowPanel?.Invoke(panelName);
        }

        public static void TriggerHidePanel(string panelName)
        {
            OnHidePanel?.Invoke(panelName);
        }

        public static void TriggerPlaySound(string soundName)
        {
            OnPlaySound?.Invoke(soundName);
        }

        public static void TriggerMusicChange(string trackName)
        {
            OnMusicChange?.Invoke(trackName);
        }

        /// <summary>
        /// Clears all event subscriptions. Call this on scene unload to prevent memory leaks.
        /// </summary>
        public static void ClearAllEvents()
        {
            OnFishCoinsChanged = null;
            OnPremiumCurrencyChanged = null;
            OnUpgradePurchased = null;
            OnFishermanUpgraded = null;
            OnBoatUpgraded = null;
            OnNetUpgraded = null;
            OnExperienceGained = null;
            OnPlayerLevelUp = null;
            OnIdleEarningsUpdate = null;
            OnOfflineEarningsCalculated = null;
            OnMiniGameStarted = null;
            OnMiniGameCompleted = null;
            OnMiniGameCancelled = null;
            OnGameSaved = null;
            OnGameLoaded = null;
            OnPrestige = null;
            OnShowPanel = null;
            OnHidePanel = null;
            OnPlaySound = null;
            OnMusicChange = null;

            Debug.Log("[GameEvents] All events cleared");
        }
    }
}
