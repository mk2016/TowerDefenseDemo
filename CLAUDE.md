# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Tower Defense game built on [GameFramework (GF)](https://github.com/EllanJiang/GameFramework). Originally derived from Unity's Tower Defense Template, re-implemented and extended with GF. Unity 2019.4.1f1, GameFramework 2020.12.31.

All code lives in the `Flower` namespace under `Assets/GameMain/Scripts/`.

## Running the Project

Open in Unity 2019.4.1f1. In Editor mode, the game starts directly without downloading AB bundles — this is the default and correct behavior for development.

To test hot-update/bundled resource mode:
1. Uncheck **Editor Resource Mode** on the Base component
2. Set Resource component's **Resource Mode** to `Updatable`
3. Build and deploy resources (e.g., via HFS for local testing)

There are no CLI build commands — builds are performed through the Unity Editor.

## Architecture

### Boot Sequence

The game uses a two-stage boot — USDK must complete before GF takes over:

1. **Launch scene** → `LunchGameBootstrap` (MonoBehaviour in `Assets/GameMain/Scripts/Launch/`)
   - Loads `USDKUI` scene additively
   - Initializes GPC SDK (`Kungfu.ShareInstance`) with `GameId = "40001902021"`
   - Runs agreement signing → app config loading (`server_config_v3`) → quick login
   - On successful login: loads `GameStart` scene
2. **GameStart scene** → `GameEntry` singleton → GF Procedure FSM starts

### Game Flow (Procedures)

GF uses a **Procedure FSM** to control overall game flow. Each procedure is a state:

```
ProcedureLaunch → ProcedureSplash → ProcedureCheckVersion → ProcedureCheckResources
→ ProcedureInitResources / ProcedureUpdateVersion+Resources
→ ProcedurePreload → ProcedureMenu → ProcedureChangeScene → ProcedureLevel
```

All procedures are in `Assets/GameMain/Scripts/Procedure/`. To add new game flow states, subclass `ProcedureBase` and register in the Procedure component on the GameFramework prefab.

### Entry Point (GF)

`GameEntry` (MonoBehaviour singleton) exposes all GF components as static properties:
- `GameEntry.Builtin.cs` — wraps built-in GF components (Entity, UI, Sound, Scene, Resource, etc.)
- `GameEntry.Custom.cs` — wraps custom components (Data, Item, BuiltinData)

Access any system via `GameEntry.XXX` anywhere in code.

### Data Layer

All game data is configured in Excel, exported to binary DataTables loaded at runtime. Generated C# reader classes live in `Assets/GameMain/Scripts/DataTable/`.

**Data managers** (`Assets/GameMain/Scripts/Data/`) each handle one domain:
- `DataTower`, `DataEnemy`, `DataLevel`, `DataPlayer`, `DataWave`, `DataScene`, `DataUI`, `DataSound`
- All inherit from `DataBase` which provides `Preload()` / `Load()` / `Unload()` lifecycle hooks
- Accessed via `GameEntry.Data.GetData<DataXxx>()`

### Entity System

GF entities are game objects with an `EntityLogic` component. All entity types are in `Assets/GameMain/Scripts/Entity/EntityLogic/`. Key classes:
- `EntityTowerBase` / `EntityTowerAttacker` — tower display and attack
- `EntityEnemy` / `EntityFlyingEnemy` — enemy movement and FSM
- `EntityProjectile*` — Ballistic, Hitscan, WobblingHoming variants
- `EntityTargetable` — marks objects as valid targets

Show/hide entities through `GameEntry.Entity`, never instantiate directly.

### Tower Mechanics

`Assets/GameMain/Scripts/Tower/` contains the core tower logic decoupled from entities:
- `Attacker` + `AttackerData` — damage, fire rate, targeting
- `Targetter` — targeting strategies (nearest/strongest/first/last)
- `Ballistics` — all projectile physics (arc calculation, homing, hitscan)
- `TowerPlacementGrid` / `SingleTowerPlacementArea` — grid-based placement validation

### Enemy AI

Enemies use a GF FSM with states in `Assets/GameMain/Scripts/Enemy/`:
- Ground enemies: `EnemyMoveState` → `EnemyAttackTowerState` / `EnemyAttackHomeBaseState`
- Flying enemies bypass blocked paths and don't attack towers

### Event System

Decoupled via GF events. All event args are in `Assets/GameMain/Scripts/Event/`. Subscribe/unsubscribe in `OnShow`/`OnHide` of UI forms, or entity `OnShow`/`OnHide`. Use `GameEntry.Event.Subscribe/Unsubscribe/Fire`.

### UI System

All UI forms inherit from `UGuiForm` (or `UIGuiFormEx`). Open UI via `GameEntry.UI.OpenUIForm(EnumUIForm.UIXxxForm, ...)`. Pass parameters using classes in `Assets/GameMain/Scripts/UI/UIOpenParam/`.

### Resource / Object Pooling

- **ReferencePool**: For C# objects (Tower data, event args). Call `ReferencePool.Acquire<T>()` / `ReferencePool.Release(obj)`. Types must implement `IReference`.
- **GF ObjectPool**: For Unity objects managed by the Entity and UI systems automatically.

## USDK / GPC SDK Integration

All USDK integration code is in `Assets/GameMain/Scripts/USDK/`. The SDK namespace is `GPC.*`.

**Key classes:**
- `PeapodSDKHelper` — static wrapper for Peapod analytics (init, consent, events, uninstall tracking). Methods are no-ops in Editor/standalone.
- `USDKGameDelegateImpl` — `IGPCGameDelegate` implementation (game metadata for SDK)
- `USDKUIScene` — singleton that holds the UGUI canvas loaded from the `USDKUI` scene
- Listener/callback `*Impl` classes — one per SDK callback interface (agreement signing, app conf, quick login, account UI, session errors)

**Platform guards:** Most `PeapodSDKHelper` methods are wrapped in `#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR` — they're intentionally inert in the Editor. WebView uses `ZFBrowserWebViewFactoryImpl` on non-mobile platforms and `UniWebViewFactoryImpl` on Android/iOS.

**Google login:** `GPCGoogleAccountProfileWindowsImpl` requires `YOUR_CLIENT_ID` / `YOUR_CLIENT_SECRET` placeholders replaced before a desktop build. Mobile uses `GPCGoogleAccountProfileMobileImpl`.

**Config keys to update for a real game:**
- `GameId` in `LunchGameBootstrap.cs` (Apollo backend)
- `AppsFlyerDevKey` / `AppleId` in `PeapodSDKHelper.cs`
- App config key `"server_config_v3"` in `LoadAppConf()`

## Editor Tooling

Editor scripts live in `Assets/GameMain/Scripts/Editor/`. DataTable and Localization code is generated — do not hand-edit files in `Assets/GameMain/Scripts/DataTable/` or the localization outputs.

- **DataTableGenerator**: Reads Excel → generates C# reader classes in `DataTable/` and binary data assets
- **LocalizationDictionaryGenerator**: Generates localization dictionary C# from source sheets
- **EnumGenerator**: Generates enum files from configuration
- Run these from Unity Editor menus (GameMain > ...) after modifying Excel data files



| File | Purpose |
|------|---------|
| `Definition/Enum/EnumEntity.cs` | Entity type IDs (match DataTable IDs) |
| `Definition/Enum/EnumUIForm.cs` | UI form type IDs |
| `Definition/Enum/EnumSound.cs` | Sound IDs |
| `Definition/Constant/Constant.Config.cs` | Config file path constants |
| `Definition/Constant/Constant.Setting.cs` | PlayerPrefs key constants |

## Adding New Content

- **New tower/enemy type**: Add row to Excel DataTable → re-export → add EntityLogic subclass → register EntityId in `EnumEntity`.
- **New UI form**: Subclass `UGuiForm`, add to `EnumUIForm`, create prefab, register in `DataUI` DataTable.
- **New event**: Create `XxxEventArgs : GameEventArgs`, implement `IReference`, register `EventId` as a static `int` field.
- **New data manager**: Subclass `DataBase`, register in `GameEntry.Custom.cs`.