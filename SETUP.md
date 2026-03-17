# Monopoly Game — Unity Setup Guide

## Prerequisites
- Unity Hub + **Unity 6000.0.x LTS**
- Xcode (for iOS builds, Mac only)
- Android Studio + Android SDK/NDK (for Android builds)
- Free Adobe account at mixamo.com

---

## Step 1 — Create the Unity Project

1. Open Unity Hub → **New Project**
2. Select template: **3D (URP)**
3. Name it `MonopolyGame`
4. Choose a location (or use the existing `MonopolyGame` folder from this repo)
5. Click **Create**

---

## Step 2 — Copy Scripts

Copy the entire `Assets/Scripts/` folder from this repo into your Unity project's `Assets/` folder.

Copy `Packages/manifest.json` to replace the project's `Packages/manifest.json`.

Unity will automatically install all required packages (TextMeshPro, URP, Cinemachine, etc.).

---

## Step 3 — Get 3D Character Models (Realistic Style)

### Option A — Mixamo (Free, Recommended)
1. Go to **mixamo.com** and sign in
2. Search for a realistic human character (e.g. "Remy", "Maximo", or any suit/casual style)
3. Download the character in **FBX for Unity** format
4. Search for the **"Walking"** animation → apply to the same character → download
5. Import both FBX files into Unity → `Assets/Characters/`

### Option B — Unity Asset Store (Free realistic characters)
Search for: `Unity Chan`, `RPG Character Mecanim`, or `Realistic Human`

### Setting up the Animator
1. Create an **Animator Controller** → `Assets/Animations/TokenAnimator.controller`
2. Add two states: **Idle** and **Walk**
3. Add a Bool parameter named **`IsWalking`**
4. Transition: `Idle → Walk` when `IsWalking = true`
5. Transition: `Walk → Idle` when `IsWalking = false`
6. Assign the Animator Controller to your character prefab
7. Ensure the character has the `TokenMovementController` component attached

---

## Step 4 — Build the Game Scene

### Scene Hierarchy
```
GameScene
├── Managers
│   ├── GameManager          [GameManager.cs]
│   ├── BoardManager         [BoardManager.cs]
│   ├── BankManager          [BankManager.cs]
│   ├── TurnManager          [TurnManager.cs]
│   ├── CardDeckManager      [CardDeckManager.cs]
│   ├── JailManager          [JailManager.cs]
│   ├── AuctionManager       [AuctionManager.cs]
│   ├── TradeManager         [TradeManager.cs]
│   ├── DiceController       [DiceController.cs]
│   └── AIDecisionEngine     [AIDecisionEngine.cs]
│
├── Board
│   ├── BoardMesh            (your 3D board model)
│   └── SquareAnchors        (40 child objects, one per square)
│       ├── Square_00_GO
│       ├── Square_01_Mediterranean
│       └── ... (40 total)
│
├── Lighting
│   ├── Directional Light    (warm sun angle, intensity 1.2)
│   └── ReflectionProbe
│
├── Main Camera              [CameraController.cs]
│
├── Dice
│   ├── Die1                 (3D cube with face textures)
│   └── Die2
│
└── UI (Canvas — Screen Space Overlay)
    ├── UIManager            [UIManager.cs]
    ├── GameHUD              [GameHUD.cs]
    ├── PropertyCardPanel    [PropertyCardUI.cs]
    ├── AuctionPanel         [AuctionUI.cs]
    ├── TradePanel           [TradeUI.cs]
    ├── BuildPanel           [BuildUI.cs]
    ├── MortgagePanel        [MortgageUI.cs]
    ├── JailPanel            [JailUI.cs]
    ├── CardRevealPanel      [CardRevealUI.cs]
    ├── BankruptcyPanel      [BankruptcyUI.cs]
    └── NotificationUI       [NotificationUI.cs]
```

---

## Step 5 — Configure the Board Squares

1. Create an empty GameObject named `SquareAnchors` under `Board`
2. Add **40 child GameObjects** named `Square_00` through `Square_39`
3. Position them around the board perimeter:

```
Board Layout (looking from above, standard Monopoly):

Square 20 (Free Parking) ─────────────────────── Square 30 (Go To Jail)
     |                                                      |
  21-29 (left column, bottom to top)          39-31 (right column, top to bottom)
     |                                                      |
Square 10 (Jail) ──────────────────────────── Square 00 (GO)
                    Squares 1–9 (bottom row)
```

4. Drag all 40 Transforms into `BoardManager.SquareTransforms[]` in order

---

## Step 6 — Wire Inspector References

### GameManager Inspector
| Field | Assignment |
|-------|-----------|
| Config | Create → Assets/GameConfig.asset |
| boardManager | Scene ref |
| bankManager | Scene ref |
| turnManager | Scene ref |
| cardDeckManager | Scene ref |
| jailManager | Scene ref |
| auctionManager | Scene ref |
| tradeManager | Scene ref |
| diceController | Scene ref |
| aiEngine | Scene ref |
| uiManager | Scene ref |
| cameraController | Scene ref |
| humanTokenPrefab | Your Mixamo character prefab with TokenMovementController |
| aiTokenPrefab | Second character prefab (different appearance) |

---

## Step 7 — URP Realistic Lighting Setup

1. In **Project Settings → Graphics** → assign the URP Asset
2. In the URP Asset enable:
   - **HDR**: On
   - **Post Processing**: On
3. Add **Volume** to scene with:
   - **Bloom** (subtle, Intensity 0.3)
   - **Color Adjustments** (slight warmth: Post Exposure +0.1)
   - **Ambient Occlusion**
   - **Depth of Field** (Focus Distance: distance to board)

### Board Material (Realistic felt)
1. Create a URP/Lit material
2. Set Base Color to dark green `(0.08, 0.25, 0.08)`
3. Smoothness: 0.1 (matte felt)
4. Normal Map: fabric weave texture (downloadable free from ambientcg.com)

---

## Step 8 — Mobile Build Settings

### Android
1. File → Build Settings → Android
2. Switch Platform
3. Player Settings:
   - Company Name, Product Name
   - Minimum API Level: Android 8.0 (API 26)
   - Scripting Backend: **IL2CPP**
   - Target Architectures: **ARM64** ✓
4. Build → Run on device

### iOS
1. File → Build Settings → iOS
2. Switch Platform
3. Player Settings:
   - Bundle Identifier: `com.yourcompany.monopoly`
   - Target minimum iOS: 14.0
   - Signing: Your Apple Developer Team
4. Build → opens Xcode → Archive → distribute

---

## Step 9 — Game Config ScriptableObject

1. Right-click in Project window → **Monopoly → Game Config**
2. Adjust:
   - Starting Money: 1500
   - AI Personality: Balanced / Aggressive / Conservative / Trader
   - Token move speed, step pause, camera speed

---

## Folder Structure Summary

```
Assets/
  Scripts/          All C# game scripts (provided)
  Characters/       Mixamo FBX characters
  Animations/       Animator controllers
  Prefabs/          Token prefabs, UI prefabs
  Materials/        Board felt, property colors
  Textures/         Character textures, card textures
  ScriptableObjects/GameConfig.asset
  Scenes/
    MainMenu.unity
    GameScene.unity
```

---

## AI Personalities

| Personality | Buys | Bids | Builds | Trades |
|-------------|------|------|--------|--------|
| Aggressive  | Everything possible | Up to 140% price | Immediately | Rarely |
| Conservative| Only good ROI props | Up to 90% price | Slowly | Rarely |
| Balanced    | Smart selection | Up to 110% price | When safe | Occasionally |
| Trader      | Strategic picks | Up to 120% price | Moderate | Frequently |

---

## Quick Troubleshooting

| Issue | Fix |
|-------|-----|
| Token doesn't walk | Check Animator has `IsWalking` bool parameter |
| Board squares wrong | Ensure 40 Transforms assigned to BoardManager in correct order |
| AI never buys | Set AI Personality to Aggressive in GameConfig |
| Camera jerky | Lower Camera Follow Speed in CameraController |
| Build error Newtonsoft | Package already in manifest.json — reimport packages |
