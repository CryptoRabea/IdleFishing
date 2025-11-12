# Idle Fishing Game - Complete Setup Guide

## Table of Contents
1. [Project Setup](#project-setup)
2. [Creating Configuration Assets](#creating-configuration-assets)
3. [Scene Hierarchy Setup](#scene-hierarchy-setup)
4. [UI Setup](#ui-setup)
5. [Manager Setup](#manager-setup)
6. [Prefab Creation](#prefab-creation)
7. [Testing the Game](#testing-the-game)
8. [Troubleshooting](#troubleshooting)

---

## 1. Project Setup

### Prerequisites
- Unity 6.2 or later
- TextMeshPro package (will be imported automatically when you create UI)

### Initial Setup
1. Create a new Unity 2D project
2. Copy all the scripts from the `Assets/Scripts` folder to your project
3. Go to **Window > TextMeshPro > Import TMP Essential Resources** (when prompted)

---

## 2. Creating Configuration Assets

### Step 1: Create GameConfig
1. In the Project window, navigate to `Assets/Resources` (create this folder if it doesn't exist)
2. Right-click → **Create > IdleFishing > Game Config**
3. Name it **"GameConfig"**
4. Configure the following settings:
   - Base Coins Per Second: `1.0`
   - Fisherman Multiplier: `1.15`
   - Boat Bonus Per Level: `0.1`
   - Net Bonus Per Level: `0.5`
   - Prestige Multiplier Per Point: `0.05`
   - Max Offline Hours: `24`
   - Offline Multiplier: `0.75`
   - Perfect Catch Multiplier: `5.0`
   - Good Catch Multiplier: `3.0`
   - Okay Catch Multiplier: `1.5`
   - Mini Game Duration: `5.0`
   - Target Zone Size: `0.15`
   - Perfect Zone Size: `0.05`
   - Indicator Speed: `0.5`
   - Mini Game Cooldown: `10.0`
   - Auto Save Interval: `60.0`

### Step 2: Create Upgrade Configurations

#### Fisherman Upgrade Config
1. Right-click in Project → **Create > IdleFishing > Upgrade Config**
2. Name it **"FishermanUpgradeConfig"**
3. Configure:
   - Upgrade Name: `Fisherman`
   - Upgrade Type: `Fisherman`
   - Base Cost: `50`
   - Cost Growth: `1.15`
   - Effect Type: `BaseMultiplier`
   - Effect Per Level: `1.15`
   - Description Template: `Level {0}\nCost: {1} coins\nNext: x{2} earnings`

#### Boat Upgrade Config
1. Create another Upgrade Config
2. Name it **"BoatUpgradeConfig"**
3. Configure:
   - Upgrade Name: `Boat`
   - Upgrade Type: `Boat`
   - Base Cost: `1000`
   - Cost Growth: `1.25`
   - Effect Type: `PercentageBonus`
   - Effect Per Level: `0.1`
   - Description Template: `Level {0}\nCost: {1} coins\n+{2}% earnings`

#### Net Upgrade Config
1. Create another Upgrade Config
2. Name it **"NetUpgradeConfig"**
3. Configure:
   - Upgrade Name: `Net`
   - Upgrade Type: `Net`
   - Base Cost: `500`
   - Cost Growth: `1.2`
   - Effect Type: `FlatBonus`
   - Flat Bonus Per Level: `0.5`
   - Description Template: `Level {0}\nCost: {1} coins\n+{2}/s`

---

## 3. Scene Hierarchy Setup

### Create Main Scene Structure

Create the following hierarchy in your scene:

```
GameScene
├── GameManager
├── Managers
│   ├── SaveLoadManager
│   ├── CurrencyManager
│   └── UpgradeManager
├── Systems
│   ├── IdleManager
│   ├── FishingMiniGame
│   └── AudioManager
├── Canvas (Screen Space - Overlay)
│   ├── TopBar
│   │   ├── FishCoinsPanel
│   │   │   ├── Icon
│   │   │   └── FishCoinsText (TMP)
│   │   ├── PremiumCurrencyPanel
│   │   │   ├── Icon
│   │   │   └── PremiumText (TMP)
│   │   └── PlayerLevelPanel
│   │       ├── LevelText (TMP)
│   │       └── ExpBar (Image)
│   ├── MiddleArea
│   │   ├── Background
│   │   ├── Water
│   │   ├── Dock
│   │   ├── Fisherman
│   │   └── CoinsPerSecondText (TMP)
│   ├── BottomPanel
│   │   ├── UpgradeButtons
│   │   │   ├── FishermanUpgradeButton
│   │   │   ├── BoatUpgradeButton
│   │   │   └── NetUpgradeButton
│   │   └── CastButton
│   ├── MiniGamePanel
│   │   ├── Background
│   │   ├── ProgressBar
│   │   ├── TimingBar
│   │   │   ├── TargetZone (Green)
│   │   │   ├── PerfectZone (Yellow)
│   │   │   └── Indicator (Red)
│   │   └── TapButton
│   ├── OfflineEarningsPanel
│   │   ├── Background
│   │   ├── TitleText (TMP)
│   │   ├── EarningsText (TMP)
│   │   └── CollectButton
│   └── UIManager
└── EventSystem
```

### Detailed Setup Steps

#### Step 1: Create GameManager
1. Create empty GameObject, name it **"GameManager"**
2. Add Component → **Game Manager** (IdleFishing.Core)
3. Assign **GameConfig** to the Config field

#### Step 2: Create Managers Parent
1. Create empty GameObject, name it **"Managers"**
2. Create three child GameObjects:
   - **SaveLoadManager** - Add Component: SaveLoadManager
   - **CurrencyManager** - Add Component: CurrencyManager
   - **UpgradeManager** - Add Component: UpgradeManager

#### Step 3: Configure UpgradeManager
1. Select **UpgradeManager**
2. Assign the three upgrade configs:
   - Fisherman Upgrade: `FishermanUpgradeConfig`
   - Boat Upgrade: `BoatUpgradeConfig`
   - Net Upgrade: `NetUpgradeConfig`

#### Step 4: Create Systems Parent
1. Create empty GameObject, name it **"Systems"**
2. Create three child GameObjects:
   - **IdleManager** - Add Component: IdleManager
   - **FishingMiniGame** - Add Component: FishingMiniGame
   - **AudioManager** - Add Component: AudioManager

#### Step 5: Configure IdleManager
1. Select **IdleManager**
2. Assign:
   - Game Config: `GameConfig`
   - Tick Rate: `0.5`

---

## 4. UI Setup

### Canvas Settings
1. Create Canvas (if not exists): **GameObject > UI > Canvas**
2. Set Canvas to **Screen Space - Overlay**
3. Canvas Scaler settings:
   - UI Scale Mode: **Scale With Screen Size**
   - Reference Resolution: **1080 x 1920** (portrait)
   - Match: **0.5** (match width/height)

### Top Bar Setup

#### Fish Coins Display
1. Create Panel: Right-click Canvas → **UI > Panel**, name it **"TopBar"**
2. Position: Top of screen
3. Create child Panel: **"FishCoinsPanel"**
4. Add child Image: **"Icon"** (use coin sprite placeholder)
5. Add child TextMeshPro: **"FishCoinsText"**
   - Font Size: 36
   - Alignment: Middle Center
   - Text: "100"

#### Premium Currency Display
1. Duplicate FishCoinsPanel → **"PremiumCurrencyPanel"**
2. Position to the right of FishCoinsPanel
3. Change icon and text accordingly

#### Player Level Display
1. Create Panel: **"PlayerLevelPanel"**
2. Add TextMeshPro: **"LevelText"**
   - Text: "Lv. 1"
3. Add Image: **"ExpBar"**
   - Image Type: **Filled**
   - Fill Method: **Horizontal**
   - Fill Amount: `0.5`

### Middle Area Setup

#### Background and Visual Elements
1. Create Panel: **"MiddleArea"**
2. Create child Image: **"Background"** (blue color for sky)
3. Create child Image: **"Water"** (darker blue, bottom half)
4. Create child Image: **"Dock"** (brown rect at water surface)
5. Create child Image: **"Fisherman"** (placeholder sprite)

#### Coins Per Second Display
1. Add TextMeshPro: **"CoinsPerSecondText"**
2. Position: Below fisherman
3. Text: "0.0/s"
4. Font Size: 32
5. Alignment: Center

### Bottom Panel - Upgrade Buttons

#### Create Upgrade Button Prefab Template
1. Create Panel: **"UpgradeButton"**
2. Add the following children:
   - **Background** (Image - rounded rect)
   - **Icon** (Image - left side)
   - **NameText** (TMP - top left)
   - **LevelText** (TMP - top right)
   - **CostBackground** (Image - bottom)
   - **CostText** (TMP - in cost background)
   - **DescriptionText** (TMP - middle, small font)
3. Add Button component to root
4. Add **UpgradeButton** script component
5. Wire up references in inspector

#### Create Three Upgrade Buttons
1. Create Panel: **"BottomPanel"**
2. Position at bottom of screen
3. Duplicate the upgrade button template 3 times:
   - **FishermanUpgradeButton** - Set Upgrade Type: `Fisherman`
   - **BoatUpgradeButton** - Set Upgrade Type: `Boat`
   - **NetUpgradeButton** - Set Upgrade Type: `Net`

#### Cast Button
1. Create Button: **"CastButton"**
2. Position: Center of BottomPanel
3. Add TextMeshPro child: **"CastButtonText"**
4. Text: "Cast Net"
5. Make it prominent (large, colorful)

### Mini-Game Panel Setup

#### Main Panel
1. Create Panel: **"MiniGamePanel"**
2. Set to full screen
3. Add semi-transparent black background
4. Set Active: **false** (hide by default)

#### Progress Bar
1. Add Image: **"ProgressBar"**
2. Image Type: **Filled**
3. Fill Method: **Horizontal**
4. Position: Top of panel

#### Timing Bar
1. Create Panel: **"TimingBar"**
2. Position: Middle of panel
3. Width: 800, Height: 100

#### Target Zone (Green)
1. Add Image child: **"TargetZone"**
2. Color: Green with transparency
3. Anchors: Will be set by script
4. Initial width: ~15% of timing bar

#### Perfect Zone (Yellow)
1. Add Image child: **"PerfectZone"**
2. Color: Yellow
3. Anchors: Will be set by script
4. Initial width: ~5% of timing bar

#### Indicator (Red)
1. Add Image child: **"Indicator"**
2. Color: Red
3. Make it a thin vertical line
4. Anchors: Will be animated by script

#### Tap Button
1. Create Button: **"TapButton"**
2. Position: Bottom of panel
3. Text: "TAP!"
4. Make it large and prominent

### Offline Earnings Panel

1. Create Panel: **"OfflineEarningsPanel"**
2. Center of screen
3. Add semi-transparent background
4. Set Active: **false**

#### Content
1. Add TextMeshPro: **"TitleText"**
   - Text: "Welcome Back!"
   - Font Size: 48
2. Add TextMeshPro: **"EarningsText"**
   - Text: "You earned X coins while away"
   - Font Size: 36
3. Add Button: **"CollectButton"**
   - Text: "Collect"

### UIManager Setup

1. Create empty GameObject under Canvas: **"UIManager"**
2. Add Component: **UI Manager** script
3. Wire up all references:
   - Fish Coins Text: `FishCoinsText`
   - Premium Currency Text: `PremiumCurrencyText`
   - Player Level Text: `LevelText`
   - Exp Bar: `ExpBar`
   - Coins Per Second Text: `CoinsPerSecondText`
   - Offline Earnings Panel: `OfflineEarningsPanel`
   - Offline Earnings Text: `EarningsText`
   - Collect Offline Button: `CollectButton`
   - Fisherman Upgrade Button: `FishermanUpgradeButton`
   - Boat Upgrade Button: `BoatUpgradeButton`
   - Net Upgrade Button: `NetUpgradeButton`
   - Cast Button: `CastButton`
   - Cast Button Text: `CastButtonText`

---

## 5. Manager Setup - Wiring Everything Together

### GameManager Final Setup
1. Select **GameManager**
2. Assign all manager references:
   - Save Load Manager: `SaveLoadManager`
   - Currency Manager: `CurrencyManager`
   - Upgrade Manager: `UpgradeManager`
   - Idle Manager: `IdleManager`
   - Fishing Mini Game: `FishingMiniGame`

### FishingMiniGame Setup
1. Select **FishingMiniGame**
2. Assign:
   - Mini Game Panel: `MiniGamePanel`
   - Indicator: `Indicator` (RectTransform)
   - Target Zone: `TargetZone` (RectTransform)
   - Perfect Zone: `PerfectZone` (RectTransform)
   - Progress Bar: `ProgressBar` (Image)
   - Tap Button: `TapButton`
   - Game Config: `GameConfig`

---

## 6. Prefab Creation (Optional but Recommended)

### Create Prefabs for Reusability
1. Create folder: `Assets/Prefabs`
2. Drag the following into Prefabs folder:
   - **UpgradeButton** (before making instances)
   - **MiniGamePanel** (complete setup)
   - **OfflineEarningsPanel**

### Visual Asset Placeholders
Until you have actual sprites, use Unity's built-in UI sprites:
1. For icons: Use **UISprite** or **Knob**
2. For backgrounds: Use **Background** or **Panel**
3. For buttons: Use **UISprite**

To create placeholder sprites:
1. Create folder: `Assets/Sprites/Placeholders`
2. Create solid color sprites in any image editor
3. Import to Unity
4. Set Texture Type to **Sprite (2D and UI)**

---

## 7. Testing the Game

### Initial Test Checklist
1. **Play the scene**
2. **Check Console** for any errors
3. **Verify UI displays**:
   - Fish coins shows "100"
   - Level shows "Lv. 1"
   - Coins per second shows a value
4. **Test Upgrades**:
   - Click Fisherman upgrade button
   - Verify coins decrease
   - Verify level increases
5. **Test Mini-Game**:
   - Click Cast button
   - Watch indicator move
   - Click Tap button when indicator is in green zone
   - Verify reward is received
6. **Test Save/Load**:
   - Make some upgrades
   - Close and reopen the game
   - Verify progress is saved

### Debug Features
All managers have context menu debug options:
- Right-click on any manager script in inspector
- Use options like:
  - "Add 1000 Fish Coins"
  - "Save Game"
  - "Delete Save"
  - "Print Game State"

### Testing Offline Earnings
1. Play the game
2. Make some upgrades
3. Stop playing
4. In SaveLoadManager, find the save file:
   - Windows: `%AppData%/../LocalLow/[CompanyName]/[ProjectName]/`
   - Mac: `~/Library/Application Support/[CompanyName]/[ProjectName]/`
5. Edit the JSON file, change `lastSaveTimeTicks` to an older time
6. Play again - you should see offline earnings panel

---

## 8. Troubleshooting

### Common Issues

#### UI Not Updating
- **Solution**: Check that UIManager has all references assigned
- Verify GameEvents are being triggered (add Debug.Logs)

#### Upgrades Not Working
- **Solution**: Verify UpgradeManager has upgrade configs assigned
- Check CurrencyManager is in the scene
- Verify UpgradeButton script has correct UpgradeType set

#### Mini-Game Not Starting
- **Solution**: Check FishingMiniGame has all UI references
- Verify GameConfig is assigned
- Check that MiniGamePanel is initially inactive

#### Save/Load Not Working
- **Solution**: Check SaveLoadManager settings
- Verify persistent data path is writable
- Use Context Menu → "Print Save Path" to see where save file is

#### No Idle Earnings
- **Solution**: Check IdleManager has GameConfig assigned
- Verify CurrencyManager reference is set
- Check that CalculateCoinsPerSecond() is being called

#### Null Reference Exceptions
- **Solution**: Most common cause is missing references
- Check all manager assignments in inspectors
- Verify all UI references in UIManager

### Performance Tips
1. Keep Idle tick rate at 0.5s or higher
2. Use object pooling for particle effects
3. Don't create too many audio sources
4. Batch UI updates where possible

### Getting Help
- Check Debug.Logs in Console
- Use Context Menu debug functions
- Verify all script references are assigned
- Check that all required packages are imported

---

## Next Steps

### Extending the Game
1. **Add More Upgrades**: Create new UpgradeConfig assets
2. **Add Prestige System**: Implement PrestigeManager
3. **Add Achievements**: Create AchievementSystem
4. **Add More Mini-Games**: Extend FishingMiniGame or create variants
5. **Add Visual Effects**: Use particle systems for catches, upgrades
6. **Add Animations**: Animate fisherman, boat, water
7. **Add More Currencies**: Extend CurrencyManager

### Art and Audio
1. Replace placeholder sprites with actual art
2. Add sound effects to AudioManager's sound effects list
3. Add background music
4. Create animations for UI transitions
5. Add particle effects for coins, catches

### Polish
1. Add screen shake on successful catches
2. Add number popups for earnings
3. Add transition animations between panels
4. Add tutorial system
5. Add daily rewards
6. Add cloud save support

---

## Congratulations!

You now have a fully functional Idle Fishing Game framework! The game includes:
- ✅ Idle earnings system
- ✅ Upgrade system (Fisherman, Boat, Net)
- ✅ Fishing mini-game
- ✅ Save/Load system
- ✅ Offline earnings
- ✅ Experience and leveling
- ✅ Event-driven architecture
- ✅ Modular, extensible code

Happy fishing! 🎣
