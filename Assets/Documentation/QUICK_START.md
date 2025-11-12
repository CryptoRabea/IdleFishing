# 🚀 Quick Start Guide - 10 Minutes to Working Game

Get the Idle Fishing Game running in just 10 minutes!

## Prerequisites
- Unity 6.2 installed
- Basic Unity knowledge

---

## Step 1: Import Scripts (1 min)
1. ✅ All scripts are already in `Assets/Scripts/` - **Done!**

---

## Step 2: Create GameConfig (2 min)

### Create Resources Folder
1. In Project window: `Assets` → Right-click → **Create Folder** → Name: **"Resources"**

### Create GameConfig
1. Navigate to `Assets/Resources/`
2. Right-click → **Create → IdleFishing → Game Config**
3. Name it: **GameConfig**
4. **Leave all default values** (they're already tuned!)

### Create Upgrade Configs
1. In `Assets/Resources/`, create 3 Upgrade Configs:

**FishermanUpgradeConfig:**
- Right-click → **Create → IdleFishing → Upgrade Config**
- Name: `FishermanUpgradeConfig`
- Set Upgrade Type: **Fisherman**
- Base Cost: `50`
- Cost Growth: `1.15`

**BoatUpgradeConfig:**
- Right-click → **Create → IdleFishing → Upgrade Config**
- Name: `BoatUpgradeConfig`
- Set Upgrade Type: **Boat**
- Base Cost: `1000`
- Cost Growth: `1.25`

**NetUpgradeConfig:**
- Right-click → **Create → IdleFishing → Upgrade Config**
- Name: `NetUpgradeConfig`
- Set Upgrade Type: **Net**
- Base Cost: `500`
- Cost Growth: `1.2`

---

## Step 3: Create Scene Structure (3 min)

### Create Core Objects
In Hierarchy, create these empty GameObjects:

1. **GameManager**
   - Add Component: **Game Manager**
   - Assign GameConfig to **Config** field

2. **Managers** (empty parent)
   - Child: **SaveLoadManager** → Add Component: **Save Load Manager**
   - Child: **CurrencyManager** → Add Component: **Currency Manager**
   - Child: **UpgradeManager** → Add Component: **Upgrade Manager**

3. **Systems** (empty parent)
   - Child: **IdleManager** → Add Component: **Idle Manager**
   - Child: **FishingMiniGame** → Add Component: **Fishing Mini Game**
   - Child: **AudioManager** → Add Component: **Audio Manager**

### Wire UpgradeManager
1. Select **UpgradeManager**
2. Assign the 3 configs:
   - Fisherman Upgrade: `FishermanUpgradeConfig`
   - Boat Upgrade: `BoatUpgradeConfig`
   - Net Upgrade: `NetUpgradeConfig`

### Wire IdleManager
1. Select **IdleManager**
2. Assign **Game Config**: `GameConfig`

---

## Step 4: Create Minimal UI (4 min)

### Create Canvas
1. **GameObject → UI → Canvas**
2. Canvas Scaler settings:
   - UI Scale Mode: **Scale With Screen Size**
   - Reference Resolution: **1080 x 1920**

### Create UI Elements
Create these as children of Canvas:

#### 1. TopBar (Panel)
```
TopBar
├── FishCoinsText (TextMeshPro)  → Text: "100"
└── CPSText (TextMeshPro)        → Text: "0/s"
```
- Position: Top of screen
- FishCoinsText: Font size 48, centered

#### 2. UpgradeButtons (Panel)
```
UpgradeButtons
├── FishermanButton (Button + TMP)
├── BoatButton (Button + TMP)
└── NetButton (Button + TMP)
```
- Position: Bottom of screen
- Each button: 300x100 size

#### 3. CastButton (Button)
- Position: Middle of screen
- Size: 400x150
- Text: "Cast Net"

#### 4. UIManager (Empty GameObject)
- Add Component: **UI Manager**

### Wire UIManager (IMPORTANT!)
Select **UIManager** and assign:
- Fish Coins Text: `FishCoinsText`
- Coins Per Second Text: `CPSText`
- Cast Button: `CastButton`

### Setup Upgrade Buttons

**For FishermanButton:**
1. Add Component: **Upgrade Button**
2. Set these fields:
   - Upgrade Type: **Fisherman**
   - Button: (the button component on same object)
   - Name Text: (the TMP text showing button label)
   - Cost Text: (create a small TMP child for cost)

Repeat for Boat and Net buttons with their respective types.

---

## Step 5: Final Wiring (1 min)

### Connect Everything to GameManager
Select **GameManager**, assign:
- Game Config: `GameConfig`
- Save Load Manager: `SaveLoadManager`
- Currency Manager: `CurrencyManager`
- Upgrade Manager: `UpgradeManager`
- Idle Manager: `IdleManager`
- Fishing Mini Game: `FishingMiniGame`

---

## Step 6: Test! (Now!)

Press **Play**! ▶️

### What You Should See:
✅ Fish Coins shows "100"
✅ Coins per second shows a value
✅ Upgrade buttons show costs
✅ Clicking upgrades works (if you have enough coins)
✅ Numbers update automatically

### Quick Tests:
1. **Add coins**: Right-click GameManager → **"Add 10000 Coins"**
2. **Buy upgrade**: Click Fisherman button
3. **Watch CPS increase**: Check coins per second display
4. **Test save**: Stop and restart - progress should persist

---

## Troubleshooting

### Problem: Nothing happens
- **Solution**: Check Console for errors
- Verify all managers are in scene
- Verify GameConfig is assigned

### Problem: UI doesn't update
- **Solution**: Check UIManager has all text references assigned
- Make sure CurrencyManager is in scene

### Problem: Upgrades don't work
- **Solution**: Verify UpgradeManager has configs assigned
- Check UpgradeButton has UpgradeType set
- Use Context Menu: Right-click UpgradeManager → "Print Upgrade Costs"

### Problem: Can't click buttons
- **Solution**: Make sure EventSystem exists in scene
- Check buttons are on top of UI hierarchy

---

## Next Steps

### Add More Polish
1. **Add mini-game UI** - See SETUP_GUIDE.md Section 4
2. **Add offline earnings panel** - See SETUP_GUIDE.md Section 4
3. **Add better visuals** - Replace placeholder sprites
4. **Add sounds** - Assign audio clips to AudioManager

### Customize Balance
1. Select **GameConfig**
2. Adjust any values:
   - Base Coins Per Second
   - Upgrade multipliers
   - Mini-game rewards
3. Press Play - changes apply instantly!

### Learn the Code
1. Read **API_REFERENCE.md** - Complete API documentation
2. Read **SETUP_GUIDE.md** - Detailed setup and explanations
3. Explore scripts with comments

---

## Essential Shortcuts

### Debug Commands (Right-click in Inspector)

**GameManager:**
- Add 10000 Coins
- Print Game State
- Save Game
- Reset Game

**CurrencyManager:**
- Add 1000 Fish Coins
- Add 100 Premium Currency
- Add 500 Experience

**UpgradeManager:**
- Buy Fisherman
- Buy Boat
- Buy Net
- Print Upgrade Costs

**SaveLoadManager:**
- Save Game
- Load Game
- Delete Save
- Print Save Path

Use these to test quickly!

---

## Minimal Working Example

If you just want the absolute minimum:

### Scene Hierarchy
```
GameScene
├── GameManager (with GameConfig)
├── Managers
│   ├── SaveLoadManager
│   ├── CurrencyManager
│   └── UpgradeManager (with 3 configs)
├── Systems
│   └── IdleManager (with GameConfig)
└── Canvas
    ├── FishCoinsText (TMP)
    └── UIManager (wired to FishCoinsText)
```

This is enough for:
- Idle earnings
- Save/load
- Displaying coins

---

## Default Values Reference

### Starting Values
- Fish Coins: `100`
- Fisherman Level: `1`
- Boat Level: `0`
- Net Level: `0`
- Player Level: `1`

### Upgrade Costs
| Upgrade | Level 1 | Level 2 | Level 3 | Level 10 |
|---------|---------|---------|---------|----------|
| Fisherman | 50 | 58 | 66 | 152 |
| Boat | 1000 | 1250 | 1563 | 9313 |
| Net | 500 | 600 | 720 | 2488 |

### Earnings
- Base: **1 coin/sec** at level 1
- After 3 Fisherman upgrades: **~1.5 coins/sec**
- After 1 Boat upgrade: **~1.65 coins/sec**
- After 1 Net upgrade: **~2.15 coins/sec**

---

## Success Checklist

Setup is complete when you can:
- [ ] See coins displayed in UI
- [ ] See coins increasing automatically
- [ ] Click upgrade buttons
- [ ] Purchase upgrades (costs coins)
- [ ] See coins per second increase after upgrade
- [ ] Stop and restart game - progress persists
- [ ] Use debug menu to add coins

**All checked?** 🎉 **You're ready to build!**

---

## What's Next?

1. **Extend**: Add more upgrade types, currencies, features
2. **Polish**: Add animations, particles, better UI
3. **Content**: Add multiple locations, fish types, quests
4. **Monetize**: Add IAP, ads (framework supports it)
5. **Publish**: Build for Android/iOS

The framework is **production-ready** and **fully modular**!

---

## Need Full Setup?

This quick start gets you a working game fast. For complete setup with:
- Full UI layout
- Mini-game panel
- Offline earnings panel
- All visual polish
- Complete feature set

See: **[SETUP_GUIDE.md](SETUP_GUIDE.md)**

---

## Resources

| Document | Purpose |
|----------|---------|
| **QUICK_START.md** (this file) | Get running in 10 minutes |
| **SETUP_GUIDE.md** | Complete setup with all features |
| **API_REFERENCE.md** | Full API documentation |
| **README.md** | Project overview |

---

**🎣 Happy Fishing! You should be playing in under 10 minutes!**

*Having issues? Check SETUP_GUIDE.md troubleshooting section or use debug tools!*
