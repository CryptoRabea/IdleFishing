# Idle Fishing Game - API Reference

## Core Systems

### GameManager
**Location**: `IdleFishing.Core.GameManager`

Main game controller that initializes and coordinates all systems.

#### Properties
```csharp
static GameManager Instance          // Singleton instance
GameConfig Config                    // Game configuration
SaveLoadManager SaveLoad             // Save/load manager reference
CurrencyManager Currency             // Currency manager reference
UpgradeManager Upgrades              // Upgrade manager reference
IdleManager Idle                     // Idle manager reference
FishingMiniGame MiniGame            // Mini-game reference
```

#### Methods
```csharp
void SaveGame()                      // Manually saves the game
void ResetGame()                     // Resets all progress
GameData GetGameData()               // Gets current game data
void PauseGame()                     // Pauses the game (Time.timeScale = 0)
void ResumeGame()                    // Resumes the game
```

#### Usage Example
```csharp
// Access from anywhere
GameManager.Instance.SaveGame();
double coins = GameManager.Instance.GetGameData().fishCoins;
```

---

### GameEvents
**Location**: `IdleFishing.Core.GameEvents`

Static event system for game-wide communication.

#### Currency Events
```csharp
event Action<double, double> OnFishCoinsChanged          // (newAmount, delta)
event Action<int, int> OnPremiumCurrencyChanged          // (newAmount, delta)

// Trigger methods
void TriggerFishCoinsChanged(double newAmount, double delta)
void TriggerPremiumCurrencyChanged(int newAmount, int delta)
```

#### Upgrade Events
```csharp
event Action<string, int> OnUpgradePurchased             // (upgradeType, newLevel)
event Action<int> OnFishermanUpgraded                    // (newLevel)
event Action<int> OnBoatUpgraded                         // (newLevel)
event Action<int> OnNetUpgraded                          // (newLevel)

// Trigger methods
void TriggerUpgradePurchased(string upgradeType, int newLevel)
void TriggerFishermanUpgraded(int newLevel)
```

#### Usage Example
```csharp
// Subscribe to event
void Start()
{
    GameEvents.OnFishCoinsChanged += OnCoinsChanged;
}

void OnCoinsChanged(double newAmount, double delta)
{
    Debug.Log($"Coins changed by {delta}. New amount: {newAmount}");
}

void OnDestroy()
{
    GameEvents.OnFishCoinsChanged -= OnCoinsChanged;
}
```

---

## Manager Systems

### CurrencyManager
**Location**: `IdleFishing.Managers.CurrencyManager`

Manages all currency operations.

#### Methods
```csharp
// Fish Coins
void AddFishCoins(double amount)
bool RemoveFishCoins(double amount)               // Returns false if insufficient
bool CanAffordFishCoins(double amount)
double GetFishCoins()
void SetFishCoins(double amount)                  // Debug only

// Premium Currency
void AddPremiumCurrency(int amount)
bool RemovePremiumCurrency(int amount)
bool CanAffordPremiumCurrency(int amount)
int GetPremiumCurrency()

// Experience
void AddExperience(double amount)                 // Handles level-ups automatically

// Formatting
static string FormatCurrency(double amount)       // Returns "1.5K", "2.3M", etc.
static string FormatCurrencyExact(double amount)  // Returns "1,500", "2,300,000"
```

#### Usage Example
```csharp
CurrencyManager currency = FindObjectOfType<CurrencyManager>();

// Add coins
currency.AddFishCoins(100);

// Check affordability before purchase
if (currency.CanAffordFishCoins(500))
{
    currency.RemoveFishCoins(500);
    // Purchase item
}

// Format for display
string formatted = CurrencyManager.FormatCurrency(123456.78);
// Result: "123.46K"
```

---

### SaveLoadManager
**Location**: `IdleFishing.Managers.SaveLoadManager`

Handles game save/load operations.

#### Methods
```csharp
void SaveGame()                                   // Saves current game state
void LoadGame()                                   // Loads game state (auto on start)
GameData GetGameData()                            // Gets current game data
void SetGameData(GameData newData)
bool HasLoadedData()
void DeleteSaveData()                             // Deletes save and creates new game
TimeSpan GetOfflineTime()                         // Time since last save
string ExportGameData()                           // Export as JSON string
bool ImportGameData(string jsonData)              // Import from JSON string
```

#### Usage Example
```csharp
SaveLoadManager saveLoad = FindObjectOfType<SaveLoadManager>();

// Get game data
GameData data = saveLoad.GetGameData();
Debug.Log($"Player Level: {data.playerLevel}");

// Manual save
saveLoad.SaveGame();

// Check offline time
TimeSpan offline = saveLoad.GetOfflineTime();
Debug.Log($"Offline for {offline.TotalMinutes} minutes");
```

---

### UpgradeManager
**Location**: `IdleFishing.Managers.UpgradeManager`

Manages upgrade purchases and levels.

#### Methods
```csharp
// Purchase Methods
bool PurchaseFishermanUpgrade()                   // Returns true if successful
bool PurchaseBoatUpgrade()
bool PurchaseNetUpgrade()

// Cost Queries
double GetFishermanUpgradeCost()
double GetBoatUpgradeCost()
double GetNetUpgradeCost()

// Level Queries
int GetFishermanLevel()
int GetBoatLevel()
int GetNetLevel()

// Affordability Checks
bool CanAffordFishermanUpgrade()
bool CanAffordBoatUpgrade()
bool CanAffordNetUpgrade()

// Configuration Access
UpgradeConfig GetFishermanConfig()
UpgradeConfig GetBoatConfig()
UpgradeConfig GetNetConfig()

// Prestige
bool CanPrestige(GameConfig config)
void Prestige(GameConfig config)
```

#### Usage Example
```csharp
UpgradeManager upgrades = FindObjectOfType<UpgradeManager>();

// Check if can afford and purchase
if (upgrades.CanAffordFishermanUpgrade())
{
    bool success = upgrades.PurchaseFishermanUpgrade();
    if (success)
    {
        Debug.Log("Upgrade purchased!");
    }
}

// Get upgrade info
int level = upgrades.GetFishermanLevel();
double cost = upgrades.GetFishermanUpgradeCost();
Debug.Log($"Fisherman Level {level}, Next cost: {cost}");
```

---

## Game Systems

### IdleManager
**Location**: `IdleFishing.Systems.IdleManager`

Calculates and applies idle earnings.

#### Methods
```csharp
void CalculateCoinsPerSecond()                    // Recalculates earnings rate
double GetCoinsPerSecond()                        // Gets current CPS
void StartIdleEarnings()                          // Starts earning (auto on load)
void StopIdleEarnings()                           // Stops earning
void CalculateOfflineEarnings()                   // Calculates and applies offline earnings
double GetEstimatedOfflineEarnings(TimeSpan duration)
string GetEarningsBreakdown()                     // Debug info string
```

#### Formula
```
CPS = (baseCoinsPerSecond * fishermanMultiplier^fishermanLevel + netLevel * netBonusPerLevel)
      * (1 + boatLevel * boatBonusPerLevel) * (1 + prestigePoints * prestigeMultiplierPerPoint)
```

#### Usage Example
```csharp
IdleManager idle = FindObjectOfType<IdleManager>();

// Get current earnings rate
double cps = idle.GetCoinsPerSecond();
Debug.Log($"Earning {cps} coins per second");

// Get estimated offline earnings
TimeSpan oneHour = TimeSpan.FromHours(1);
double estimated = idle.GetEstimatedOfflineEarnings(oneHour);
Debug.Log($"Would earn {estimated} in 1 hour");

// Debug breakdown
Debug.Log(idle.GetEarningsBreakdown());
```

---

### FishingMiniGame
**Location**: `IdleFishing.Systems.FishingMiniGame`

Manages the fishing mini-game mechanics.

#### Methods
```csharp
void StartMiniGame()                              // Starts the mini-game
void CancelMiniGame()                             // Cancels current game
bool CanPlayMiniGame()                            // Checks if can start
float GetCooldownRemaining()                      // Gets cooldown time left
bool IsPlaying()                                  // Checks if currently active
```

#### Events Fired
- `OnMiniGameStarted`
- `OnMiniGameCompleted(bool success, double reward, float accuracy)`
- `OnMiniGameCancelled`

#### Usage Example
```csharp
FishingMiniGame miniGame = FindObjectOfType<FishingMiniGame>();

// Check if can play
if (miniGame.CanPlayMiniGame())
{
    miniGame.StartMiniGame();
}
else
{
    float cooldown = miniGame.GetCooldownRemaining();
    Debug.Log($"Wait {cooldown} seconds");
}

// Listen for completion
void Start()
{
    GameEvents.OnMiniGameCompleted += OnMiniGameComplete;
}

void OnMiniGameComplete(bool success, double reward, float accuracy)
{
    if (success)
    {
        Debug.Log($"Caught! Reward: {reward}, Accuracy: {accuracy}");
    }
}
```

---

### AudioManager
**Location**: `IdleFishing.Systems.AudioManager`

Manages all audio playback.

#### Methods
```csharp
void PlaySound(string soundName)                  // Plays a sound effect
void PlayMusic(string musicName)                  // Changes music track
void StopMusic()                                  // Stops music
void SetMasterVolume(float volume)                // 0.0 to 1.0
void SetMusicVolume(float volume)
void SetSFXVolume(float volume)
void MuteAll(bool mute)
float GetMasterVolume()
float GetMusicVolume()
float GetSFXVolume()
```

#### Sound Names (Default)
- `upgrade_purchased`
- `cannot_afford`
- `minigame_start`
- `catch_success`
- `catch_fail`
- `coin_collect`
- `prestige`

#### Usage Example
```csharp
// Play sound via event system (recommended)
GameEvents.TriggerPlaySound("upgrade_purchased");

// Or directly
AudioManager audio = FindObjectOfType<AudioManager>();
audio.PlaySound("catch_success");

// Volume control
audio.SetSFXVolume(0.8f);
audio.SetMusicVolume(0.5f);
```

---

## UI Components

### UIManager
**Location**: `IdleFishing.UI.UIManager`

Coordinates all UI updates and panels.

#### Methods
```csharp
void ShowPanel(string panelName)                  // Shows a panel
void HidePanel(string panelName)                  // Hides a panel
void OnSettingsButtonClicked()
void OnPrestigeButtonClicked()
```

#### Usage Example
```csharp
UIManager ui = FindObjectOfType<UIManager>();

// Show/hide panels
ui.ShowPanel("settings");
ui.HidePanel("settings");
```

---

### UpgradeButton
**Location**: `IdleFishing.UI.UpgradeButton`

UI component for upgrade buttons.

#### Methods
```csharp
void UpdateDisplay()                              // Refreshes all UI elements
void SetUpgradeType(UpgradeType type)            // Changes upgrade type
```

#### Setup
1. Add to UI GameObject
2. Assign UI references in inspector
3. Set UpgradeType (Fisherman, Boat, or Net)
4. Button automatically handles purchase logic

---

## Data Structures

### GameData
**Location**: `IdleFishing.Data.GameData`

Main save data structure.

#### Properties
```csharp
// Currency
double fishCoins
int premiumCurrency

// Progress
int playerLevel
double currentExp
double expToNextLevel

// Upgrades
int fishermanLevel
int boatLevel
int netLevel

// Prestige
int prestigeCount
int prestigePoints

// Timestamps
long lastSaveTimeTicks
double totalPlayTime

// Statistics
double totalCoinsEarned
int totalFishCaught
int totalMiniGamesCompleted
int successfulCatches
```

#### Methods
```csharp
GameData Clone()                                  // Creates deep copy
DateTime GetLastSaveTime()                        // Converts ticks to DateTime
void UpdateSaveTime()                             // Sets lastSaveTimeTicks to now
```

---

## Configuration

### GameConfig
**Location**: `IdleFishing.Config.GameConfig`

ScriptableObject for game balance.

#### Key Methods
```csharp
double CalculateCoinsPerSecond(int fishermanLevel, int boatLevel,
                               int netLevel, int prestigePoints)
double GetExpRequirementForLevel(int level)
int CalculatePrestigePoints(double totalEarnings)
```

#### All Parameters
See SETUP_GUIDE.md for complete list of configurable values.

---

### UpgradeConfig
**Location**: `IdleFishing.Config.UpgradeConfig`

ScriptableObject for individual upgrade configuration.

#### Methods
```csharp
double GetCostForLevel(int level)
string GetFormattedDescription(int currentLevel, double cost, double effect)
```

---

## Utility Classes

### NumberFormatter
**Location**: `IdleFishing.Utilities.NumberFormatter`

Static utility for formatting numbers.

#### Methods
```csharp
static string FormatNumber(double number, int decimals = 2)
    // Returns: "1.5K", "2.3M", "4.7B"

static string FormatExact(double number)
    // Returns: "1,500", "2,300,000"

static string FormatCurrency(double amount, bool showDecimals = true)
    // Smart formatting for currency

static string FormatTime(double seconds)
    // Returns: "1h 30m", "45m 20s"

static string FormatPercentage(double value, int decimals = 1)
    // Returns: "50.0%"

static string FormatMultiplier(double value, int decimals = 2)
    // Returns: "x1.50"

static double ParseFormattedNumber(string formatted)
    // Converts "1.5K" back to 1500

static string FormatCompact(double number)
    // Returns compact format with 1 decimal

static string FormatWithSign(double number)
    // Returns "+1.5K" or "-500"
```

---

## Event Flow Examples

### Upgrade Purchase Flow
```
1. User clicks UpgradeButton
2. UpgradeButton calls UpgradeManager.PurchaseFishermanUpgrade()
3. UpgradeManager checks affordability via CurrencyManager
4. If affordable:
   a. CurrencyManager.RemoveFishCoins()
   b. GameData.fishermanLevel++
   c. GameEvents.TriggerFishermanUpgraded()
   d. GameEvents.TriggerUpgradePurchased()
   e. SaveLoadManager.SaveGame()
5. Events propagate:
   a. IdleManager recalculates CPS
   b. UIManager updates displays
   c. UpgradeButton refreshes
```

### Idle Earnings Flow
```
1. IdleManager.Update() ticks every 0.5s
2. Calculate: coinsEarned = CPS * tickTime
3. CurrencyManager.AddFishCoins(coinsEarned)
4. GameEvents.TriggerFishCoinsChanged()
5. UIManager updates coin display
6. CurrencyManager.AddExperience() (based on coins)
7. If level up: GameEvents.TriggerPlayerLevelUp()
```

### Mini-Game Flow
```
1. User clicks Cast button
2. FishingMiniGame.StartMiniGame()
3. GameEvents.TriggerMiniGameStarted()
4. MiniGamePanel activates
5. Update loop animates indicator
6. User taps button
7. Evaluate catch (Perfect/Good/Okay/Miss)
8. Calculate reward (CPS * duration * multiplier)
9. CurrencyManager.AddFishCoins(reward)
10. GameEvents.TriggerMiniGameCompleted()
11. Start cooldown
12. Hide panel
```

---

## Extension Points

### Adding New Upgrades
1. Create new `UpgradeConfig` ScriptableObject
2. Add fields to `GameData` for level tracking
3. Add methods to `UpgradeManager` for purchase
4. Add case to `IdleManager.CalculateCoinsPerSecond()`
5. Create new `UpgradeButton` in UI
6. Add new events to `GameEvents` if needed

### Adding New Currency
1. Add field to `GameData`
2. Add methods to `CurrencyManager`
3. Add events to `GameEvents`
4. Update UI to display new currency

### Adding New Mini-Games
1. Create new script similar to `FishingMiniGame`
2. Add UI panel
3. Add events to `GameEvents`
4. Wire up in `GameManager`

---

## Best Practices

### Event Subscription
Always unsubscribe in `OnDestroy()`:
```csharp
void Start()
{
    GameEvents.OnFishCoinsChanged += OnCoinsChanged;
}

void OnDestroy()
{
    GameEvents.OnFishCoinsChanged -= OnCoinsChanged;
}
```

### Finding Managers
Use singleton pattern or FindObjectOfType in Awake():
```csharp
private CurrencyManager currency;

void Awake()
{
    currency = FindObjectOfType<CurrencyManager>();
}
```

### Saving
- Auto-save happens every 60 seconds
- Manual save after important actions (upgrades, prestige)
- Save on app pause/quit (automatic)

### Performance
- Use tick-based updates instead of Update() where possible
- Cache manager references
- Use events instead of polling
- Keep idle tick rate at 0.5s or higher

---

## Debug Tools

Most managers have Context Menu debug options. Right-click the script component in Inspector to access:

- **GameManager**: Save Game, Reset Game, Print Game State, Add Coins
- **CurrencyManager**: Add Coins, Add Premium Currency, Add Experience
- **UpgradeManager**: Buy upgrades, Print Costs
- **IdleManager**: Calculate Earnings, Print Breakdown, Simulate Offline
- **SaveLoadManager**: Save/Load/Delete, Print Path, Print Data
- **FishingMiniGame**: Start/Cancel Game, Reset Cooldown

---

## Common Patterns

### Singleton Access
```csharp
GameManager.Instance.SaveGame();
```

### Event-Driven Updates
```csharp
GameEvents.OnFishCoinsChanged += (amount, delta) => {
    UpdateUI();
};
```

### Checking Affordability
```csharp
if (currency.CanAffordFishCoins(cost))
{
    if (currency.RemoveFishCoins(cost))
    {
        // Purchase successful
    }
}
```

---

## Need More Help?

- Check SETUP_GUIDE.md for step-by-step setup
- Use Debug.Log extensively
- Use Context Menu debug functions
- Check that all references are assigned in Inspector
