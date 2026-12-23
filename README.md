# 🔦 Last Shift: Night Watch

<div align="center">

![Unity](https://img.shields.io/badge/Unity-6000.5.6f1-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP%203D-blue?style=for-the-badge)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Android-green?style=for-the-badge)
![Team](https://img.shields.io/badge/Team-3%20Developers-orange?style=for-the-badge)

**A 3D first-person psychological survival horror game built in Unity 6 (URP). Survive the night shift, manage generator power, monitor multi-room CCTV feeds, report anomalies, and keep critical building systems online before your shift ends you.**

[🎮 Play on Itch.io (Windows & Android)](https://towie1206.itch.io/lastshift) • [📺 Watch Devlog (YouTube)](https://youtu.be/6dlOZCVyMVc)

</div>

---

## 👁️ Overview

You take a night security guard shift at an isolated facility running from **12:00 AM to 6:00 AM** (`ShiftClock`).  
The power grid is unstable, anomalous entities roam the halls, and critical building subsystems keep failing. Survive through **Story Mode** (`Home` → `Game`) or jump straight into **Office Mode** (`Game`), balancing security doors, blindspot hallway lights, CCTV surveillance, anomaly reports, and emergency maintenance reboots.

---

## ✨ Engineering Highlights

* **6-State Player FSM (`EntityState` / `StateMachine`):** Cleanly isolates input, camera, and interaction rules across `PlayerFreeState`, `PlayerOfficeState`, `PlayerCCTVState`, `PlayerComputerState`, `PlayerDialogueState`, and `PlayerLetterState`.
* **5-Component Event-Driven Watcher AI:** Decoupled threat loop (`WatcherBrain`, `WatcherObservation`, `WatcherRoaming`, `WatcherMovement`, `WatcherAttack`) where ignoring the entity on CCTV or submitting wrong anomaly reports escalates threat toward a multi-angle office attack — and blocking attacks dynamically shortens future observation timers.
* **Interface-Driven Power & Interaction Systems:** Security `Door` and `LightControl` implement `IPowerConsumer` so `GeneratorSystem` computes live power drain and usage levels without tight coupling; world objects use `IInteractable` (tap) and `IHoldInteractable` (hold) via dual-mode Physics Raycast (`PlayerInteractor`).
* **3-Subsystem Maintenance & Hypoxia Loop:** `MaintenanceBreakdownScheduler` triggers randomized failures across Camera Devices, Lighting, and Ventilation; rebooting runs via Coroutines with live status UI, while ignoring Ventilation triggers a 60-second hypoxia countdown with suffocation blink-fade effects.
* **Decoupled Controller / View / `ScriptableObject` Architecture:** Separates logic, UI presentation, and data for typewriter dialogue (`DialogueController`/`DialogueView`/`DialogueData`), turn-based PC Manager Chat (`ManagerChatController`/`ManagerChatView`/`ManagerChatData`), timestamped phone call subtitles (`PhoneCallController`), and live EN/VI runtime localization (`LanguageManager`).
* **Unified Cross-Platform Input (PC & Android) + Optimization:** `PlayerOfficeState` supports PC edge-hover, right-click drag, and Android `Touchscreen` swipe (blocking world swipes over UI via `EventSystem.IsPointerOverGameObject`), paired with **Occlusion Culling** and **Baked Lighting** for smooth performance across Windows and Android builds.

---

## 🛠️ Tech Stack

| Category | Technologies |
| :--- | :--- |
| **Engine & Language** | Unity 6 (`6000.5.6f1`), C#, URP 3D |
| **Camera & Rendering** | Cinemachine 3 (`CinemachineCamera` blends), `RenderTexture` CCTV feeds, Post-Processing Volume, Baked Lighting, Occlusion Culling |
| **Input & Cross-Platform** | Unity New Input System (`PlayerInput`, `Touchscreen`), Dual-Mode Physics 3D Raycast (`LayerMask`), Windows & Android builds |
| **UI & Audio** | uGUI, TextMeshPro, `UI EventSystems` (`IPointerDown/Up/Enter/Exit`), `CanvasGroup` transitions, `AudioMixer` & spatial `RoomAudio` |
| **Architecture** | Finite State Machine (FSM), Event-Driven (`C# event / Action`), SOLID Interfaces (`IInteractable`, `IHoldInteractable`, `IPowerConsumer`), MVC (Controller–View–`ScriptableObject`), Coroutines |

---

## 🏗️ Core Systems Architecture

### 1. Player FSM & Office View Flow
```text
[PlayerFreeState] ──(Interact)──► [PlayerDialogueState] / [PlayerLetterState] / [PlayerComputerState]
        │
        ▼ (Enter Security Shift)
[PlayerOfficeState] ◄── 4-Direction OfficeViewManager (Front / Right / Back / Left)
   ├──► [PlayerCCTVState]      (Cinemachine blend → CameraSystem + RenderTexture + AnomalyReportUI)
   └──► [PlayerComputerState]  (Cinemachine blend → MaintenanceStation + MaintenanceView)
```

### 2. Event-Driven Threat & Survival Loop (`ShiftGameManager`)
* **Watcher AI (`Assets/Script/Threats/`):**
  * `WatcherObservation` checks whether the Watcher's current `WatcherLocation` matches the active `CameraSystem` feed while `CCTVView` is open; ignoring it fires `IgnoredTooLong`, and every blocked attack reduces `ignoredDuration` down to `minimumIgnoredDuration`.
  * `WatcherBrain` listens to `IgnoredTooLong`, `AnomalyManager.OnReportWrong`, and `WatcherAttack.Blocked` to escalate `threatLevel`, drive `WatcherRoaming`, or trigger `WatcherAttack.BeginAttack()` (supporting door-blocking and 4-view jumpscare anchors: `Front`, `Left`, `Right`, `Back`).
* **CCTV & Anomaly Hunting (`Assets/Script/CCTV/`, `Assets/Script/Anomaly/`):**
  * `CameraSystem` routes multi-room cameras into a shared `RenderTexture` with static transition flashes (`FlashStaticRoutine`), room audio toggling (`RoomAudio`), and clamped panning (`CameraSwing`).
  * `AnomalyManager` spawns `AnomalyObject` variants scaled by shift elapsed time (`Easy` → `Normal` → `Hard`); `AnomalyReportUI` & `AnomalyReportFeedback` validate player location/type reports.
* **Power & Blackout (`Assets/Script/Power & Generator/`):**
  * `GeneratorSystem` aggregates active `IPowerConsumer` drains (`Door`, `LightControl`), supports hold-to-recharge (`RechargeButton`), broadcasts `OnPowerChanged` / `OnUsageLevelChanged` to `GeneratorUI` & `UsageUI`, and fires `OnPowerOutage` to `PowerOutageController` (forcing security doors open and initiating blackout sequence).
* **Maintenance & Hypoxia (`Assets/Script/Maintenance/`):**
  * `MaintenanceSystem` manages 3 subsystems (`CameraDevices`, `Lighting`, `Ventilation`) with single or `RebootAll` Coroutines; listeners (`CameraBreakdownEffect`, `LightingBreakdownEffect`, `VentilationBreakdownEffect`) react cleanly via `SubSystemChanged` and `VentilationExpired` events.
* **Narrative, Terminal & Localization (`Dialogue/`, `Computer/`, `Phone/`, `Localization/`):**
  * `DialogueData` and `ManagerChatData` `ScriptableObject` assets carry both Vietnamese and English entries resolved dynamically via `LanguageManager.IsEnglish` + `OnLanguageChanged`.

---

## 🕹️ Controls

| Action | Windows (PC) | Android (Mobile) |
| :--- | :--- | :--- |
| **Free Roam (Story Mode)** | `W A S D` + Mouse Look | — |
| **Look Around Office (4 Views)** | Move cursor to Left / Right screen edge, or Right-Click Drag | Swipe Left / Right on screen |
| **Interact (Doors, Lights, Terminals)** | Left Click (Hold for Hallway Lights / Recharge) | Tap / Hold on screen |
| **Open CCTV Tablet / Maintenance PC** | Click Desk Tablet / Left Monitor | Tap CCTV / Maintenance Terminal |
| **Exit CCTV / Computer / Letter** | Exit button or Escape / Exit binding | Tap on-screen Exit button |

---

## 📁 Project Structure

```text
Assets/
├── Scenes/
│   ├── Menu.unity                  # Main Menu (Story/Office mode, Controls, Anomaly List, Settings, EN/VI)
│   ├── Home.unity                  # Story Mode intro (curtain wake-up, phone call, PC manager chat)
│   └── Game.unity                  # Main security office survival shift
├── CCTV/                           # CCTV RenderTexture & camera assets
├── InputSystem/                    # Unity New Input System action maps
├── Audio/                          # SFX, ambience & AudioMixer
└── Script/
    ├── Core/FSM/                   # EntityState, StateMachine
    ├── Interface/                  # IInteractable, IHoldInteractable, IPowerConsumer
    ├── Player/                     # Player, 6 PlayerStates, PlayerInteractor, PlayerMovement, PlayerLook
    ├── Office/                     # OfficeViewManager, PhoneCallController
    ├── CCTV/                       # CameraSystem, CCTVStation, CCTVView, CameraSwing, CameraLocation, RoomAudio
    ├── Threats/                    # WatcherBrain, WatcherObservation, WatcherRoaming, WatcherMovement, WatcherAttack, WatcherLocation
    ├── Anomaly/                    # AnomalyManager, AnomalyObject, AnomalyReportUI, AnomalyReportFeedback, enums
    ├── Power & Generator/          # GeneratorSystem, PowerOutageController, GeneratorUI, UsageUI, RechargeButton
    ├── Maintenance/                # MaintenanceSystem, MaintenanceBreakdownScheduler, MaintenanceStation/View, 3 BreakdownEffects
    ├── Interaction/                # Door, DoorController, BrokenDoorButton, LightControl, ToggleLight, QuanLyInteract, PictureFrame
    ├── Computer/                   # ComputerSequence, ComputerStation, ComputerDesktopView, ManagerChatController/View/Data
    ├── Dialogue/                   # DialogueController, DialogueView, DialogueData (ScriptableObject)
    ├── Phone/ & Letter/            # PhoneStation, PhoneRingTrigger, LetterStation
    ├── Localization/               # LanguageManager, LanguageSettingsUI, LanguageOptionHoverTooltip
    ├── Time/ & Manager/            # ShiftClock, ShiftClockUI, ShiftGameManager
    └── UI/                         # Menu controllers, PauseMenu, Settings, CurtainTransition, WinScreen, StaticNoise
```

---

## 🚀 How to Play / Run Locally

### 📥 Playable Builds
* **Windows PC:** Download from [Itch.io](https://towie1206.itch.io/lastshift), extract the archive, and run `LastShift.exe`.
* **Android Mobile:** Download the APK from [Itch.io](https://towie1206.itch.io/lastshift) and install on your Android device.

### 💻 Open in Unity Editor
1. Clone this repository:
   ```bash
   git clone https://github.com/Towie1206/LastShift.git
   ```
2. Open the project in **Unity Hub** using **Unity 6 (`6000.5.6f1`)** or newer.
3. Open `Assets/Scenes/Menu.unity` (for full menu + Story/Office flow) or `Assets/Scenes/Game.unity` (directly into the office shift) and press **Play**.

---

## 👥 Team

* **Nguyen Cong Bang ([@Towie1206](https://github.com/Towie1206))** — Lead Programmer & Systems Architecture (Core Gameplay Systems, Architecture, Code Review & Integration)
* **[@KDotBlack](https://github.com/KDotBlack)** — 3D Art & Gameplay
* **[@LuoihaiDakin](https://github.com/LuoihaiDakin)** — UI/UX, Localization & Audio

---

## 🖤 Acknowledgments

* Inspired by Scott Cawthon's *Five Nights at Freddy's* series and Tesseron's *Alternate Watch*.
* Audio assets sourced from open horror community resources.
