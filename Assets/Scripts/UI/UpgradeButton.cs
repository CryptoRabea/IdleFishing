using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleFishing.Core;
using IdleFishing.Config;
using IdleFishing.Managers;

namespace IdleFishing.UI
{
    /// <summary>
    /// UI component for upgrade buttons.
    /// Displays upgrade info, cost, and handles purchase interaction.
    /// Automatically updates based on game state and events.
    /// </summary>
    public class UpgradeButton : MonoBehaviour
    {
        [Header("Upgrade Type")]
        [SerializeField] private UpgradeType upgradeType = UpgradeType.Fisherman;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI descriptionText;

        [Header("Visual Feedback")]
        [SerializeField] private Color canAffordColor = Color.white;
        [SerializeField] private Color cannotAffordColor = Color.gray;
        [SerializeField] private Image costBackground;

        // Manager references
        private UpgradeManager upgradeManager;
        private CurrencyManager currencyManager;

        // Cached values
        private UpgradeConfig config;
        private int currentLevel = 0;
        private double currentCost = 0;

        #region Initialization

        private void Awake()
        {
            // Find managers
            upgradeManager = FindObjectOfType<UpgradeManager>();
            currencyManager = FindObjectOfType<CurrencyManager>();

            // Setup button click
            if (button != null)
            {
                button.onClick.AddListener(OnButtonClicked);
            }
        }

        private void Start()
        {
            // Get upgrade config
            LoadUpgradeConfig();

            // Subscribe to events
            GameEvents.OnFishCoinsChanged += OnCurrencyChanged;
            GameEvents.OnUpgradePurchased += OnUpgradePurchased;
            GameEvents.OnGameLoaded += OnGameLoaded;

            // Initial update
            UpdateDisplay();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            GameEvents.OnFishCoinsChanged -= OnCurrencyChanged;
            GameEvents.OnUpgradePurchased -= OnUpgradePurchased;
            GameEvents.OnGameLoaded -= OnGameLoaded;
        }

        private void LoadUpgradeConfig()
        {
            if (upgradeManager == null)
                return;

            switch (upgradeType)
            {
                case UpgradeType.Fisherman:
                    config = upgradeManager.GetFishermanConfig();
                    break;
                case UpgradeType.Boat:
                    config = upgradeManager.GetBoatConfig();
                    break;
                case UpgradeType.Net:
                    config = upgradeManager.GetNetConfig();
                    break;
            }

            if (config != null && iconImage != null && config.icon != null)
            {
                iconImage.sprite = config.icon;
            }
        }

        #endregion

        #region Event Handlers

        private void OnCurrencyChanged(double newAmount, double delta)
        {
            UpdateAffordability();
        }

        private void OnUpgradePurchased(string purchasedUpgradeType, int newLevel)
        {
            // Update if this upgrade was purchased
            if (purchasedUpgradeType == upgradeType.ToString())
            {
                UpdateDisplay();
            }
        }

        private void OnGameLoaded(Data.GameData gameData)
        {
            UpdateDisplay();
        }

        #endregion

        #region Display Update

        /// <summary>
        /// Updates all display elements
        /// </summary>
        public void UpdateDisplay()
        {
            if (upgradeManager == null || config == null)
                return;

            // Get current level and cost
            switch (upgradeType)
            {
                case UpgradeType.Fisherman:
                    currentLevel = upgradeManager.GetFishermanLevel();
                    currentCost = upgradeManager.GetFishermanUpgradeCost();
                    break;
                case UpgradeType.Boat:
                    currentLevel = upgradeManager.GetBoatLevel();
                    currentCost = upgradeManager.GetBoatUpgradeCost();
                    break;
                case UpgradeType.Net:
                    currentLevel = upgradeManager.GetNetLevel();
                    currentCost = upgradeManager.GetNetUpgradeCost();
                    break;
            }

            // Update UI elements
            UpdateNameText();
            UpdateLevelText();
            UpdateCostText();
            UpdateDescriptionText();
            UpdateAffordability();
        }

        private void UpdateNameText()
        {
            if (nameText != null && config != null)
            {
                nameText.text = config.upgradeName;
            }
        }

        private void UpdateLevelText()
        {
            if (levelText != null)
            {
                levelText.text = $"Lv. {currentLevel}";
            }
        }

        private void UpdateCostText()
        {
            if (costText != null)
            {
                costText.text = CurrencyManager.FormatCurrency(currentCost);
            }
        }

        private void UpdateDescriptionText()
        {
            if (descriptionText != null && config != null)
            {
                // Calculate effect for display
                double effect = CalculateUpgradeEffect();
                descriptionText.text = config.GetFormattedDescription(currentLevel, currentCost, effect);
            }
        }

        private void UpdateAffordability()
        {
            if (upgradeManager == null || button == null)
                return;

            bool canAfford = false;

            switch (upgradeType)
            {
                case UpgradeType.Fisherman:
                    canAfford = upgradeManager.CanAffordFishermanUpgrade();
                    break;
                case UpgradeType.Boat:
                    canAfford = upgradeManager.CanAffordBoatUpgrade();
                    break;
                case UpgradeType.Net:
                    canAfford = upgradeManager.CanAffordNetUpgrade();
                    break;
            }

            // Update button interactability
            button.interactable = canAfford;

            // Update visual feedback
            if (costBackground != null)
            {
                costBackground.color = canAfford ? canAffordColor : cannotAffordColor;
            }
        }

        #endregion

        #region Upgrade Logic

        private void OnButtonClicked()
        {
            if (upgradeManager == null)
                return;

            bool success = false;

            switch (upgradeType)
            {
                case UpgradeType.Fisherman:
                    success = upgradeManager.PurchaseFishermanUpgrade();
                    break;
                case UpgradeType.Boat:
                    success = upgradeManager.PurchaseBoatUpgrade();
                    break;
                case UpgradeType.Net:
                    success = upgradeManager.PurchaseNetUpgrade();
                    break;
            }

            if (success)
            {
                // Visual feedback could be added here (particle effect, animation, etc.)
                Debug.Log($"[UpgradeButton] {upgradeType} upgrade purchased!");
            }
        }

        #endregion

        #region Utility

        /// <summary>
        /// Calculates the effect value for display
        /// </summary>
        private double CalculateUpgradeEffect()
        {
            if (config == null)
                return 0;

            switch (config.effectType)
            {
                case UpgradeEffectType.BaseMultiplier:
                    return Mathf.Pow((float)config.effectPerLevel, currentLevel + 1);

                case UpgradeEffectType.PercentageBonus:
                    return (currentLevel + 1) * config.effectPerLevel * 100; // Convert to percentage

                case UpgradeEffectType.FlatBonus:
                    return (currentLevel + 1) * config.flatBonusPerLevel;

                default:
                    return 0;
            }
        }

        /// <summary>
        /// Sets the upgrade type (useful for dynamic button setup)
        /// </summary>
        public void SetUpgradeType(UpgradeType type)
        {
            upgradeType = type;
            LoadUpgradeConfig();
            UpdateDisplay();
        }

        #endregion

        #region Debug

        [ContextMenu("Update Display")]
        private void DebugUpdateDisplay()
        {
            UpdateDisplay();
        }

        [ContextMenu("Test Purchase")]
        private void DebugTestPurchase()
        {
            OnButtonClicked();
        }

        #endregion
    }
}
