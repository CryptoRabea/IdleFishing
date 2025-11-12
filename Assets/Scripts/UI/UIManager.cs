using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleFishing.Core;
using IdleFishing.Managers;
using IdleFishing.Systems;
using System.Collections;

namespace IdleFishing.UI
{
    /// <summary>
    /// Main UI manager that coordinates all UI panels and displays.
    /// Subscribes to game events and updates UI accordingly.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Top Bar UI")]
        [SerializeField] private TextMeshProUGUI fishCoinsText;
        [SerializeField] private TextMeshProUGUI premiumCurrencyText;
        [SerializeField] private TextMeshProUGUI playerLevelText;
        [SerializeField] private Image expBar;

        [Header("Earnings Display")]
        [SerializeField] private TextMeshProUGUI coinsPerSecondText;
        [SerializeField] private GameObject offlineEarningsPanel;
        [SerializeField] private TextMeshProUGUI offlineEarningsText;
        [SerializeField] private Button collectOfflineButton;

        [Header("Upgrade Buttons")]
        [SerializeField] private UpgradeButton fishermanUpgradeButton;
        [SerializeField] private UpgradeButton boatUpgradeButton;
        [SerializeField] private UpgradeButton netUpgradeButton;

        [Header("Action Buttons")]
        [SerializeField] private Button castButton;
        [SerializeField] private TextMeshProUGUI castButtonText;

        [Header("Panels")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject prestigePanel;

        [Header("Settings")]
        [SerializeField] private float currencyAnimationSpeed = 2f;
        [SerializeField] private bool useAnimatedCurrency = true;

        // Manager references
        private CurrencyManager currencyManager;
        private IdleManager idleManager;
        private SaveLoadManager saveLoadManager;
        private FishingMiniGame fishingMiniGame;

        // Animated values
        private double displayedFishCoins = 0;
        private double targetFishCoins = 0;

        #region Initialization

        private void Awake()
        {
            // Find managers
            currencyManager = FindObjectOfType<CurrencyManager>();
            idleManager = FindObjectOfType<IdleManager>();
            saveLoadManager = FindObjectOfType<SaveLoadManager>();
            fishingMiniGame = FindObjectOfType<FishingMiniGame>();

            // Setup buttons
            SetupButtons();

            // Hide panels initially
            if (offlineEarningsPanel != null)
                offlineEarningsPanel.SetActive(false);
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
            if (prestigePanel != null)
                prestigePanel.SetActive(false);
        }

        private void Start()
        {
            // Subscribe to events
            SubscribeToEvents();

            // Initial UI update
            StartCoroutine(InitialUIUpdate());
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        private void SetupButtons()
        {
            if (castButton != null)
            {
                castButton.onClick.AddListener(OnCastButtonClicked);
            }

            if (collectOfflineButton != null)
            {
                collectOfflineButton.onClick.AddListener(OnCollectOfflineEarnings);
            }
        }

        private IEnumerator InitialUIUpdate()
        {
            // Wait one frame for managers to initialize
            yield return null;

            // Update all UI elements
            UpdateCurrencyDisplay();
            UpdatePlayerLevelDisplay();
            UpdateCoinsPerSecondDisplay();
        }

        #endregion

        #region Event Subscription

        private void SubscribeToEvents()
        {
            GameEvents.OnFishCoinsChanged += OnFishCoinsChanged;
            GameEvents.OnPremiumCurrencyChanged += OnPremiumCurrencyChanged;
            GameEvents.OnPlayerLevelUp += OnPlayerLevelUp;
            GameEvents.OnExperienceGained += OnExperienceGained;
            GameEvents.OnIdleEarningsUpdate += OnIdleEarningsUpdate;
            GameEvents.OnOfflineEarningsCalculated += OnOfflineEarningsCalculated;
            GameEvents.OnUpgradePurchased += OnUpgradePurchased;
            GameEvents.OnGameLoaded += OnGameLoaded;
        }

        private void UnsubscribeFromEvents()
        {
            GameEvents.OnFishCoinsChanged -= OnFishCoinsChanged;
            GameEvents.OnPremiumCurrencyChanged -= OnPremiumCurrencyChanged;
            GameEvents.OnPlayerLevelUp -= OnPlayerLevelUp;
            GameEvents.OnExperienceGained -= OnExperienceGained;
            GameEvents.OnIdleEarningsUpdate -= OnIdleEarningsUpdate;
            GameEvents.OnOfflineEarningsCalculated -= OnOfflineEarningsCalculated;
            GameEvents.OnUpgradePurchased -= OnUpgradePurchased;
            GameEvents.OnGameLoaded -= OnGameLoaded;
        }

        #endregion

        #region Event Handlers

        private void OnFishCoinsChanged(double newAmount, double delta)
        {
            targetFishCoins = newAmount;

            if (!useAnimatedCurrency)
            {
                displayedFishCoins = newAmount;
            }

            UpdateCurrencyDisplay();
        }

        private void OnPremiumCurrencyChanged(int newAmount, int delta)
        {
            UpdatePremiumCurrencyDisplay(newAmount);
        }

        private void OnPlayerLevelUp(int newLevel)
        {
            UpdatePlayerLevelDisplay();
        }

        private void OnExperienceGained(double currentExp, double expToNext)
        {
            UpdateExperienceBar(currentExp, expToNext);
        }

        private void OnIdleEarningsUpdate(double coinsEarned, double coinsPerSecond)
        {
            UpdateCoinsPerSecondDisplay();
        }

        private void OnOfflineEarningsCalculated(double offlineCoins, System.TimeSpan offlineTime)
        {
            ShowOfflineEarningsPanel(offlineCoins, offlineTime);
        }

        private void OnUpgradePurchased(string upgradeType, int newLevel)
        {
            // Update coins per second display when upgrades change
            UpdateCoinsPerSecondDisplay();
        }

        private void OnGameLoaded(Data.GameData gameData)
        {
            // Refresh all UI
            UpdateCurrencyDisplay();
            UpdatePlayerLevelDisplay();
            UpdateCoinsPerSecondDisplay();
        }

        #endregion

        #region UI Updates

        private void Update()
        {
            // Animate currency display
            if (useAnimatedCurrency && displayedFishCoins != targetFishCoins)
            {
                displayedFishCoins = Mathf.Lerp(
                    (float)displayedFishCoins,
                    (float)targetFishCoins,
                    Time.deltaTime * currencyAnimationSpeed
                );

                // Snap to target if close enough
                if (Mathf.Abs((float)(targetFishCoins - displayedFishCoins)) < 0.01f)
                {
                    displayedFishCoins = targetFishCoins;
                }

                UpdateFishCoinsText();
            }

            // Update cast button
            UpdateCastButton();
        }

        private void UpdateCurrencyDisplay()
        {
            if (currencyManager == null)
                return;

            targetFishCoins = currencyManager.GetFishCoins();

            if (!useAnimatedCurrency)
            {
                displayedFishCoins = targetFishCoins;
            }

            UpdateFishCoinsText();
            UpdatePremiumCurrencyDisplay(currencyManager.GetPremiumCurrency());
        }

        private void UpdateFishCoinsText()
        {
            if (fishCoinsText != null)
            {
                fishCoinsText.text = CurrencyManager.FormatCurrency(displayedFishCoins);
            }
        }

        private void UpdatePremiumCurrencyDisplay(int amount)
        {
            if (premiumCurrencyText != null)
            {
                premiumCurrencyText.text = amount.ToString();
            }
        }

        private void UpdatePlayerLevelDisplay()
        {
            if (saveLoadManager == null)
                return;

            var gameData = saveLoadManager.GetGameData();
            if (gameData == null)
                return;

            if (playerLevelText != null)
            {
                playerLevelText.text = $"Lv. {gameData.playerLevel}";
            }

            UpdateExperienceBar(gameData.currentExp, gameData.expToNextLevel);
        }

        private void UpdateExperienceBar(double currentExp, double expToNext)
        {
            if (expBar != null)
            {
                float fillAmount = (float)(currentExp / expToNext);
                expBar.fillAmount = Mathf.Clamp01(fillAmount);
            }
        }

        private void UpdateCoinsPerSecondDisplay()
        {
            if (coinsPerSecondText != null && idleManager != null)
            {
                double cps = idleManager.GetCoinsPerSecond();
                coinsPerSecondText.text = $"{CurrencyManager.FormatCurrency(cps)}/s";
            }
        }

        private void UpdateCastButton()
        {
            if (fishingMiniGame == null || castButton == null)
                return;

            if (fishingMiniGame.CanPlayMiniGame())
            {
                castButton.interactable = true;
                if (castButtonText != null)
                    castButtonText.text = "Cast Net";
            }
            else if (fishingMiniGame.IsPlaying())
            {
                castButton.interactable = true;
                if (castButtonText != null)
                    castButtonText.text = "Tap!";
            }
            else
            {
                castButton.interactable = false;
                float cooldown = fishingMiniGame.GetCooldownRemaining();
                if (castButtonText != null)
                    castButtonText.text = $"Wait {cooldown:F0}s";
            }
        }

        #endregion

        #region Offline Earnings Panel

        private void ShowOfflineEarningsPanel(double coins, System.TimeSpan time)
        {
            if (offlineEarningsPanel == null || coins <= 0)
                return;

            if (offlineEarningsText != null)
            {
                string timeString = FormatTimeSpan(time);
                offlineEarningsText.text = $"Welcome back!\nYou were away for {timeString}\n\nYou earned:\n{CurrencyManager.FormatCurrency(coins)} Fish Coins";
            }

            offlineEarningsPanel.SetActive(true);
        }

        private void OnCollectOfflineEarnings()
        {
            if (offlineEarningsPanel != null)
            {
                offlineEarningsPanel.SetActive(false);
            }

            GameEvents.TriggerPlaySound("coin_collect");
        }

        private string FormatTimeSpan(System.TimeSpan time)
        {
            if (time.TotalHours >= 1)
                return $"{time.TotalHours:F1} hours";
            else if (time.TotalMinutes >= 1)
                return $"{time.TotalMinutes:F0} minutes";
            else
                return $"{time.TotalSeconds:F0} seconds";
        }

        #endregion

        #region Button Handlers

        private void OnCastButtonClicked()
        {
            if (fishingMiniGame != null)
            {
                if (fishingMiniGame.IsPlaying())
                {
                    // Mini-game is active, button acts as tap
                    // This is handled by FishingMiniGame's tap button
                }
                else
                {
                    // Start mini-game
                    fishingMiniGame.StartMiniGame();
                }
            }
        }

        public void OnSettingsButtonClicked()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(!settingsPanel.activeSelf);
            }
        }

        public void OnPrestigeButtonClicked()
        {
            if (prestigePanel != null)
            {
                prestigePanel.SetActive(true);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Shows a specific panel by name
        /// </summary>
        public void ShowPanel(string panelName)
        {
            switch (panelName.ToLower())
            {
                case "settings":
                    if (settingsPanel != null)
                        settingsPanel.SetActive(true);
                    break;
                case "prestige":
                    if (prestigePanel != null)
                        prestigePanel.SetActive(true);
                    break;
            }
        }

        /// <summary>
        /// Hides a specific panel by name
        /// </summary>
        public void HidePanel(string panelName)
        {
            switch (panelName.ToLower())
            {
                case "settings":
                    if (settingsPanel != null)
                        settingsPanel.SetActive(false);
                    break;
                case "prestige":
                    if (prestigePanel != null)
                        prestigePanel.SetActive(false);
                    break;
            }
        }

        #endregion
    }
}
