using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using IdleFishing.Core;
using IdleFishing.Config;
using IdleFishing.Managers;

namespace IdleFishing.Systems
{
    /// <summary>
    /// Manages the active fishing mini-game.
    /// Player taps to stop indicator in target zone for bonus coins.
    /// Timing-based mechanic with perfect/good/okay zones.
    /// </summary>
    public class FishingMiniGame : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject miniGamePanel;
        [SerializeField] private RectTransform indicator;
        [SerializeField] private RectTransform targetZone;
        [SerializeField] private RectTransform perfectZone;
        [SerializeField] private Image progressBar;
        [SerializeField] private Button tapButton;

        [Header("Configuration")]
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private CurrencyManager currencyManager;
        [SerializeField] private IdleManager idleManager;

        [Header("Visual Feedback")]
        [SerializeField] private Color perfectColor = Color.green;
        [SerializeField] private Color goodColor = Color.yellow;
        [SerializeField] private Color missColor = Color.red;

        // Mini-game state
        private bool isPlaying = false;
        private bool canPlay = true;
        private float currentPosition = 0f;
        private float moveDirection = 1f;
        private float gameTimer = 0f;
        private float cooldownTimer = 0f;

        // Zone positions (0 to 1)
        private float targetZoneCenter = 0.75f;
        private float targetZoneSize = 0.15f;
        private float perfectZoneSize = 0.05f;

        #region Initialization

        private void Awake()
        {
            // Find references if not assigned
            if (gameConfig == null)
                gameConfig = Resources.Load<GameConfig>("GameConfig");
            if (currencyManager == null)
                currencyManager = FindObjectOfType<CurrencyManager>();
            if (idleManager == null)
                idleManager = FindObjectOfType<IdleManager>();

            // Setup button
            if (tapButton != null)
            {
                tapButton.onClick.AddListener(OnTapButtonPressed);
            }

            // Hide panel initially
            if (miniGamePanel != null)
            {
                miniGamePanel.SetActive(false);
            }
        }

        private void Start()
        {
            // Randomize target zone position
            RandomizeTargetZone();
        }

        private void Update()
        {
            // Update cooldown
            if (!canPlay)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer <= 0)
                {
                    canPlay = true;
                }
            }

            // Update mini-game
            if (isPlaying)
            {
                UpdateMiniGame();
            }
        }

        #endregion

        #region Mini-Game Control

        /// <summary>
        /// Starts the fishing mini-game
        /// </summary>
        public void StartMiniGame()
        {
            if (!canPlay)
            {
                Debug.Log($"[FishingMiniGame] On cooldown. Wait {cooldownTimer:F1}s");
                return;
            }

            if (isPlaying)
            {
                Debug.LogWarning("[FishingMiniGame] Mini-game already in progress");
                return;
            }

            // Initialize mini-game
            isPlaying = true;
            currentPosition = 0f;
            moveDirection = 1f;
            gameTimer = 0f;

            // Randomize zones
            RandomizeTargetZone();
            UpdateZoneVisuals();

            // Show panel
            if (miniGamePanel != null)
            {
                miniGamePanel.SetActive(true);
            }

            // Fire event
            GameEvents.TriggerMiniGameStarted();
            GameEvents.TriggerPlaySound("minigame_start");

            Debug.Log("[FishingMiniGame] Mini-game started");
        }

        /// <summary>
        /// Updates mini-game logic each frame
        /// </summary>
        private void UpdateMiniGame()
        {
            if (gameConfig == null)
                return;

            // Move indicator
            float speed = gameConfig.indicatorSpeed;
            currentPosition += moveDirection * speed * Time.deltaTime;

            // Bounce at edges
            if (currentPosition >= 1f)
            {
                currentPosition = 1f;
                moveDirection = -1f;
            }
            else if (currentPosition <= 0f)
            {
                currentPosition = 0f;
                moveDirection = 1f;
            }

            // Update indicator position
            UpdateIndicatorVisual();

            // Update timer
            gameTimer += Time.deltaTime;
            UpdateProgressBar();

            // Auto-fail if time runs out
            if (gameTimer >= gameConfig.miniGameDuration)
            {
                FailMiniGame();
            }
        }

        /// <summary>
        /// Called when player taps the button
        /// </summary>
        private void OnTapButtonPressed()
        {
            if (!isPlaying)
            {
                // If not playing, start the mini-game
                StartMiniGame();
                return;
            }

            // Check if indicator is in target zone
            CatchResult result = EvaluateCatch();

            switch (result)
            {
                case CatchResult.Perfect:
                    CompleteMiniGame(true, gameConfig.perfectCatchMultiplier, "Perfect!");
                    break;
                case CatchResult.Good:
                    CompleteMiniGame(true, gameConfig.goodCatchMultiplier, "Good!");
                    break;
                case CatchResult.Okay:
                    CompleteMiniGame(true, gameConfig.okayCatchMultiplier, "Okay!");
                    break;
                case CatchResult.Miss:
                    FailMiniGame();
                    break;
            }
        }

        /// <summary>
        /// Evaluates the catch based on indicator position
        /// </summary>
        private CatchResult EvaluateCatch()
        {
            if (gameConfig == null)
                return CatchResult.Miss;

            float distance = Mathf.Abs(currentPosition - targetZoneCenter);

            // Check perfect zone
            if (distance <= perfectZoneSize / 2f)
            {
                return CatchResult.Perfect;
            }

            // Check good zone (inner half of target zone)
            if (distance <= targetZoneSize / 4f)
            {
                return CatchResult.Good;
            }

            // Check okay zone (outer target zone)
            if (distance <= targetZoneSize / 2f)
            {
                return CatchResult.Okay;
            }

            // Miss
            return CatchResult.Miss;
        }

        /// <summary>
        /// Completes mini-game successfully
        /// </summary>
        private void CompleteMiniGame(bool success, float multiplier, string message)
        {
            if (!isPlaying)
                return;

            isPlaying = false;

            // Calculate reward based on current idle earnings
            double baseReward = idleManager.GetCoinsPerSecond() * 10; // 10 seconds worth
            double finalReward = baseReward * multiplier;

            // Award coins
            currencyManager.AddFishCoins(finalReward);

            // Update statistics
            var gameData = FindObjectOfType<SaveLoadManager>()?.GetGameData();
            if (gameData != null)
            {
                gameData.totalMiniGamesCompleted++;
                if (success)
                {
                    gameData.successfulCatches++;
                    gameData.totalFishCaught++;
                }
            }

            // Calculate accuracy for event
            float accuracy = 1f - Mathf.Abs(currentPosition - targetZoneCenter) / targetZoneSize;
            accuracy = Mathf.Clamp01(accuracy);

            // Fire events
            GameEvents.TriggerMiniGameCompleted(success, finalReward, accuracy);
            GameEvents.TriggerPlaySound(success ? "catch_success" : "catch_fail");

            // Start cooldown
            StartCooldown();

            // Hide panel
            StartCoroutine(HidePanelAfterDelay(1f, message, success ? perfectColor : goodColor));

            Debug.Log($"[FishingMiniGame] {message} Reward: {finalReward:F2} coins");
        }

        /// <summary>
        /// Fails the mini-game
        /// </summary>
        private void FailMiniGame()
        {
            if (!isPlaying)
                return;

            isPlaying = false;

            // Update statistics
            var gameData = FindObjectOfType<SaveLoadManager>()?.GetGameData();
            if (gameData != null)
            {
                gameData.totalMiniGamesCompleted++;
            }

            // Fire events
            GameEvents.TriggerMiniGameCompleted(false, 0, 0);
            GameEvents.TriggerPlaySound("catch_fail");

            // Start cooldown
            StartCooldown();

            // Hide panel
            StartCoroutine(HidePanelAfterDelay(1f, "Miss!", missColor));

            Debug.Log("[FishingMiniGame] Miss!");
        }

        /// <summary>
        /// Cancels the mini-game
        /// </summary>
        public void CancelMiniGame()
        {
            if (!isPlaying)
                return;

            isPlaying = false;

            // Hide panel
            if (miniGamePanel != null)
            {
                miniGamePanel.SetActive(false);
            }

            // Fire event
            GameEvents.TriggerMiniGameCancelled();

            Debug.Log("[FishingMiniGame] Cancelled");
        }

        /// <summary>
        /// Starts cooldown timer
        /// </summary>
        private void StartCooldown()
        {
            canPlay = false;
            cooldownTimer = gameConfig?.miniGameCooldown ?? 10f;
        }

        #endregion

        #region Visuals

        /// <summary>
        /// Randomizes target zone position
        /// </summary>
        private void RandomizeTargetZone()
        {
            if (gameConfig == null)
                return;

            targetZoneSize = gameConfig.targetZoneSize;
            perfectZoneSize = gameConfig.perfectZoneSize;

            // Random position between 0.3 and 0.7 to keep it visible
            targetZoneCenter = Random.Range(0.3f, 0.7f);
        }

        /// <summary>
        /// Updates zone visuals
        /// </summary>
        private void UpdateZoneVisuals()
        {
            if (targetZone != null)
            {
                // Position target zone
                targetZone.anchorMin = new Vector2(targetZoneCenter - targetZoneSize / 2f, 0.5f);
                targetZone.anchorMax = new Vector2(targetZoneCenter + targetZoneSize / 2f, 0.5f);
            }

            if (perfectZone != null)
            {
                // Position perfect zone
                perfectZone.anchorMin = new Vector2(targetZoneCenter - perfectZoneSize / 2f, 0.5f);
                perfectZone.anchorMax = new Vector2(targetZoneCenter + perfectZoneSize / 2f, 0.5f);
            }
        }

        /// <summary>
        /// Updates indicator visual position
        /// </summary>
        private void UpdateIndicatorVisual()
        {
            if (indicator != null)
            {
                indicator.anchorMin = new Vector2(currentPosition, 0.5f);
                indicator.anchorMax = new Vector2(currentPosition, 0.5f);
            }
        }

        /// <summary>
        /// Updates progress bar
        /// </summary>
        private void UpdateProgressBar()
        {
            if (progressBar != null && gameConfig != null)
            {
                float progress = gameTimer / gameConfig.miniGameDuration;
                progressBar.fillAmount = progress;
            }
        }

        /// <summary>
        /// Hides panel after delay with message
        /// </summary>
        private IEnumerator HidePanelAfterDelay(float delay, string message, Color color)
        {
            // TODO: Show message (implement with TextMeshPro label)
            Debug.Log($"[FishingMiniGame] {message}");

            yield return new WaitForSeconds(delay);

            if (miniGamePanel != null)
            {
                miniGamePanel.SetActive(false);
            }
        }

        #endregion

        #region Public Queries

        /// <summary>
        /// Checks if mini-game can be played
        /// </summary>
        public bool CanPlayMiniGame()
        {
            return canPlay && !isPlaying;
        }

        /// <summary>
        /// Gets cooldown remaining time
        /// </summary>
        public float GetCooldownRemaining()
        {
            return cooldownTimer;
        }

        /// <summary>
        /// Checks if mini-game is currently active
        /// </summary>
        public bool IsPlaying()
        {
            return isPlaying;
        }

        #endregion

        #region Debug

        [ContextMenu("Start Mini-Game")]
        private void DebugStartMiniGame()
        {
            StartMiniGame();
        }

        [ContextMenu("Cancel Mini-Game")]
        private void DebugCancelMiniGame()
        {
            CancelMiniGame();
        }

        [ContextMenu("Reset Cooldown")]
        private void DebugResetCooldown()
        {
            canPlay = true;
            cooldownTimer = 0;
        }

        #endregion

        /// <summary>
        /// Result of catch attempt
        /// </summary>
        private enum CatchResult
        {
            Miss,
            Okay,
            Good,
            Perfect
        }
    }
}
