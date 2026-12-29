---
status: checklist
source: CLAUDE.md §5–§10, §9.1
---

# Scripts and Objects

Everything the game needs: scripts, data assets, prefabs and scene objects, grouped by system. The GDD (`CLAUDE.md`) wins on any conflict. Architecture rules: GDD §9.1 and [[Architecture]].

Kinds:
- **MB** = MonoBehaviour (on a GameObject)
- **SO** = ScriptableObject (data asset)
- **C#** = plain class/struct, testable
- **I** = interface

☆ = stretch, not needed for the MVP (steps 1–7).

## Build order (tick as you go, one feature branch each)

### 1. Core + stage loop
- [x] EventBus, IGameEvent, event structs (so far: ScareEvent, StageStarted, StageCompleted, ClueFound, CountdownTicked, VisitorsReachedMiddle)
- [x] GameSettings, GameTimer, GameSession (timer only; win and lose come later)
- [x] StageProgress
- [x] PaperSearch, PaperSearchSettings (any room with paper pieces), StageWork
- [x] PaperStage, PaperStageSettings (step 2, in `Sandbox_Step2` and `Act1_Shelter`)
- [x] BucketStage, BucketStageSettings, BucketChain, KeyItem (step 3, in `Sandbox_Step3` and `Act1_Shelter`)
- [x] MoveOnStage (step 4, in `Sandbox_Step4` and `Act1_Shelter`)
- [x] InfirmaryStage, InfirmaryStageSettings, Wheelchair (step 5)
- [x] MedsStage, MedsStageSettings, AlarmSiren (step 6, in `Sandbox_Step6` only)
- [x] TagStage, TagStageSettings (step 7, in `Sandbox_Step7` only)
- [x] ChaseStage, ChaseStageSettings (step 8, in `Sandbox_Step8` only)
- [x] Ambush, AmbushSettings (step 9, in `Sandbox_Step9` only)
- [x] ChestStage, ChestStageSettings, AxeSwing, AxeSwingSettings, ItemBox (step 10, in `Sandbox_Step10` only)
- [x] VaultStage, VaultStageSettings, AnalogClock, ClockTime (step 11, in `Sandbox_Step11` only)
- [ ] StageDefinition (+ Step01–Step07 assets), StageChain, StageProgressBar, StageController
- [x] LockedDoor
- [x] ClueItem, Lever
- [ ] PuzzleSpot
- [x] DebugOverlay (step 1 beat, countdown, fear; step 2 bar, timer, stamina, visitor status)
- [x] OpeningSequence, OpeningSettings, RoomLights, StrobePattern (step 1)

### 2. CCTV
- [x] CameraSwitcher (shows one camera at a time; no RenderTextures yet)
- [ ] CCTVCamera
- [ ] CCTVEffect (renderer feature + shader)
- [ ] OverviewCamera (Cinemachine)
- [ ] Placeholder HUD

### 3. Visitors v1
- [x] CharacterMotor
- [ ] Visitor
- [ ] VisitorBrain: Search, Solve, MoveToStage
- [ ] VisitorCoordinator, VisitorSpawner

### 4. Fear
- [ ] Perception (sight + hearing)
- [x] FearModel and VisitorFearMeter (one shared meter; every scare counts until Perception exists)
- [ ] React, Regroup, Hide, Freeze
- [x] Fear → fill rate (step 2)

### 5. Actors + input → ⭐ playable prototype (steps 1–7)
- [x] Actor, StaminaModel (spending only; recovery comes with the GM room)
- [ ] ActorController
- [ ] SelectionController, ActorCommand
- [ ] ClosetJump, Jumpscare
- [x] BucketHandoff, BucketHandoffSettings, ActorCrew (step 3 bucket, in `Sandbox_Step3` and `Act1_Shelter`)
- [x] ActorDispatch, ActorPost (sending actors ahead, in `Act1_Shelter`)
- [ ] HandoffRequest (shared version, for steps 16 and 18)

### 6. More actions + stamina
- [x] DoorBang, DoorBangSettings (step 2)
- [x] WheelchairPush, WheelchairPushSettings (step 5)
- [x] ActorsTakePlaces (step 6 to 7, in `Sandbox_Step6` only)
- [ ] GrabAbduct, MakeNoise
- [ ] CrewManager, GMRoom, GMRoomBehavior, IdleActivity

### 7. Results, then tycoon (later)
- [ ] ResultsTracker, GameScoring
- [ ] Wallet, Reputation, Shop, SaveSystem
- [ ] ResultsScreen, ShopUI

### 8. Polish
- [ ] LightCues, AudioManager
- [ ] Art
- [ ] MainMenu, Boot

---

# Reference by system

## 1. Core (no game knowledge)
| Script | Kind | Job |
|---|---|---|
| `EventBus` | static C# | Publish/subscribe for events |
| `IGameEvent` | I | Marker for event structs |
| `IState`, `StateMachine` | I, C# | Used by the visitor and actor AI |
| `GameManager` | MB | Lives across scenes. Loads scenes, holds the save. |
| `SaveSystem` | C# | Money, reputation, crew and upgrades to and from JSON |
| `SceneLoader` | C# | Boot → MainMenu → Act1_Shelter |

**Events (structs):**
- Game flow: `GameStarted`, `GameEnded`, `StageStarted`, `StageCompleted`, `VisitorsReachedMiddle` (step 5: the wheelchair can be pushed from now on).
- Clues and story: `ClueFound`, `HandoffRequested`, `HandoffDelivered`.
- Scares: `ScareEvent`, `NoiseEvent`, `VisitorFearChanged`.
- Actors: `ActorExhausted`, `ActorReturned`.
- Lights: `LightCue`.

## 2. Game and stages (§5.1, §6.1, §6.5)
| Script | Kind | Job |
|---|---|---|
| `GameSettings` | SO | Game length 5–10 min, clue bonus, anti-stall values |
| `GameTimer` | C# | Countdown |
| `GameSession` | MB | Starts and ends the game, decides win or lose |
| `StageDefinition` | SO | Step, name, room, base rate, clues needed, puzzle, handoff yes/no |
| `StageChain` | C# | Active stage, progress 0–1, clue count, waiting for a handoff |
| `StageProgress` | C# | One stage's bar, made of tasks that are each worth a share. Tested. |
| `StageController` | MB | Runs the StageChain each frame and publishes stage events |
| `StageProgressBar` | MB | The active stage's bar value and fill rate, using StageProgress math; the HUD reads it |
| `ClueItem` | MB, `IInteractable` | Paper pieces, plastic tag |
| `Lever` | MB | The step 2 lever; pulling it once is final. Turns the lever prop around a pivot marker at the wall |
| `PuzzleSpot` | MB, `IInteractable` | Hospital table, ☆ chest, ☆ vault |
| `KeyItem` | MB | Corridor door key (from the bucket) |
| `BucketChain` | MB | The two buckets on one chain: one goes down, the other goes up |
| `Wheelchair` | MB | Step 5: pushed once, rolls to a marker and stops |
| `LockedDoor` | MB | Opens on a given stage or key. Toggles its NavMeshObstacle. |
| `RoomDefinition` | SO | Room name, camera spots, hiding spots, corridor entrances |
| `RoomController` | MB | One per room. Holds its spots and tells whether a visitor is inside. |

**Assets:**
- `Step01` … `Step07` StageDefinitions (☆ up to `Step21`).
- 16 RoomDefinitions (MVP: Starting room, Corridor, the 2 unnamed rooms, the 2 bathrooms, Infirmary).
- `GameSettings`.

## 3. Story and lights (§6.3 handoffs, §6.8)
| Script | Kind | Job |
|---|---|---|
| `HandoffRequest` | MB | Spot + item. Waits for an actor, then publishes `HandoffDelivered`. Runs the anti-stall timer. |
| `LightCues` | MB | Per-stage light script: lights off at step 1, the light path back to Infirmary at step 7 |
| `OpeningSequence` | MB | Step 1, start to finish. Setup: [[Step 1 scene setup]] |
| `OpeningSettings` | SO | Step 1 timing, scare strength, reduced flashing |
| `PaperStage` | MB | Step 2, start to finish: search, read, lever, leave |
| `PaperStageSettings` | SO | Step 2 work times and bar shares |
| `PaperSearch` | MB | How visitors search a room for paper pieces: random wandering, fear lowers the chance of going to a hiding place. Reused at step 6 |
| `PaperSearchSettings` | SO | Chance when calm, search time, wander distance, look time |
| `BucketStage` | MB | Step 3, the visitors: wait for the bucket, take the key, bring it to the Corridor door, unlock it (scared visitors can drop the key) |
| `MoveOnStage` | MB | A step where the visitors only walk somewhere, such as step 4 |
| `InfirmaryStage` | MB | Step 5, the visitors: scripted bangs on the staff door, they run to the middle of the Infirmary and stop there for a moment |
| `InfirmaryStageSettings` | SO | Step 5 bangs, their fear, and how long the visitors stand in the middle |
| `BucketStageSettings` | SO | Step 3 work time and bar shares |
| `IVisitorStatuses` | interface | A step that can tell the overlay what each visitor is doing |
| `StageWork` | static C# | Works on one task of the bar; fear makes it slower |
| `StepStarter` | MB | Sandbox scenes only: starts one step directly, with some fear left over |
| `RoomLights` | MB | One room's lights: on, off, strobe, cut by the GM for 5 seconds. In `Act1_Shelter`: Starting room, First bathroom and Corridor |
| `FlickerLight` | MB | Ambient flicker. A one-off script, no event needed. |
| `MedsStage` | MB | Step 6, the visitors: search, read, put the meds on the table, wait at 3Z for the alarm, run to Second bathroom |
| `MedsStageSettings` | SO | Step 6 work times, bar shares, and when the alarm sounds by itself |
| `TagStage` | MB | Step 7, the visitors: find the tag and the paper, read, then follow the light back to the Infirmary |
| `TagStageSettings` | SO | Step 7 work times, bar shares and light timing |
| `ChaseStage` | MB | A chase step, such as step 8: an optional jump-out, then the visitors run to the next room and the chaser runs after them |
| `ChaseStageSettings` | SO | Chase timing and fear |
| `Ambush` | MB | Step 9: the GM orders the actor hiding in the room to jump out at the visitors, once |
| `AmbushSettings` | SO | Ambush fear, stamina cost and timing |
| `ChestStage` | MB | Step 10, the visitors' side: run in, work out the code, open the chest, flee while the axe swings |
| `ChestStageSettings` | SO | Step 10 work times and bar shares |
| `AxeSwing` | MB | Step 10, Constantin's side: chase, fetch the ice axe, swing, slip out if the GM cuts the lights |
| `AxeSwingSettings` | SO | Axe swing fear and timing |
| `ItemBox` | MB | A chest or vault: opens its lid and shows what is inside |
| `VaultStage` | MB | Step 11: open the vault with the key, read the paper, set the clock |
| `VaultStageSettings` | SO | Step 11 work times and bar shares |
| `AnalogClock` | MB | The wall clock: its hands turn from the start time to the hour from the vault paper |
| `ClockTime` | C# | The angles of the clock hands (tested) |
| `AlarmSiren` | MB | Step 6 alarm: red light for now, sound later. Works once, after it is armed |

## 4. Visitors (§6.2, §8.3)
| Script | Kind | Job |
|---|---|---|
| `VisitorArchetype` | SO | Search skill, sight range and angle, hearing radius. Names and effects not decided |
| `VisitorRole` | enum | Prospector, Communications, Medical, Investigation |
| `FearModel` | C# | Fear states, efficiency, scare, decay |
| `VisitorFearMeter` | MB | Owns the one shared FearModel, listens to ScareEvent, drains over time |
| `Visitor` | MB, `IScareable` | Holds archetype and role. Has no fear of its own. |
| `Perception` | MB | Sight cone (raycast + angle) and hearing. Listens to Scare/Noise events. |
| `VisitorBrain` | MB | StateMachine with states `SearchState`, `SolveState`, `MoveToStageState`, `ReactState`, `RegroupState`, `HideState`, `FreezeState`, ☆ `FollowLightState` |
| `CharacterMotor` | MB | In Core, shared with actors. Wraps NavMeshAgent: walk, run, slow (☆ for stolen shoes) |
| `VisitorCoordinator` | MB, `IVisitorsState` | Search contribution, regroup point. Feeds StageController. |
| `VisitorSpawner` | MB | Spawns 4 visitors with archetypes and roles at the step 1 entry |

**Assets:** 1–2 VisitorArchetypes (not decided yet).

**Prefab:** `Visitor`: capsule + NavMeshAgent + Visitor + Perception + Brain + Motor.

## 5. Actors and actions (§6.3, §6.4, §8.2, §8.5)
| Script | Kind | Job |
|---|---|---|
| `ActorDefinition` | SO | Name, max stamina, recovery, speed, costume |
| `ActorState` | C# | Current stamina, cooldowns, on shift or on break |
| `Actor` | MB, `IStaminaUser` | Owns its ActorState and NavMeshAgent. `GoWaitAt` sends him to a post without using the 3Z door. Start Post: where he is already waiting when the scene starts (optional) |
| `ActorCrew` | static C# | Picks the nearest free actor for an order |
| `ActorDispatch` | MB | The GM sends actors to wait in the Dark zone or the Infirmary. They take the back way and stay free for other orders. The 3Z doorway has its own NavMesh area, `ActorFrontWay`, which is closed to them until they get another order |
| `ActorPost` | MB | A room where actors can wait: its name, from which step, and one spot per actor |
| `BucketHandoff` | MB | Step 3, the actor: sent by the GM, lowers the bucket on order, then goes to the dark zone. Drops the bucket by itself if nobody does |
| `BucketHandoffSettings` | SO | Crash fear on time and late, time until it drops by itself |
| `WheelchairPush` | MB | Step 5, the actor: on the GM's order, an actor already waiting in the dark zone pushes the wheelchair at the visitors, once |
| `WheelchairPushSettings` | SO | Push fear, stamina cost and rolling speed |
| `ActorsTakePlaces` | MB | When a step starts, the listed actors walk to their posts, such as Constantin to the Dark zone at step 7 |
| `ActorController` | MB | StateMachine with states `IdleState`, `MovingState`, `HidingState`, `PerformingState`, `ExhaustedState`, `OnBreakState` |
| `ActorCommand`, `HandoffCommand` | C# | One GM order |
| `CrewManager` | MB | Hired crew, active cap (2 → 3 → 4), who is in the bunker and who is on break |
| `ScareAction` | SO | Cost, cooldown, fear, radius, best conditions |
| `ScareActionBase` | abstract C# | Checks stamina and cooldown, then calls `Perform` |
| `ClosetJump`, `Jumpscare`, `GrabAbduct`, `MakeNoise` | C# | MVP actions |
| ☆ `StealShoes`, `ThrowObject`, `Chase` | C# | Stretch actions |
| `HidingSpot` | MB | Closet or dark corner, with an off-mesh link to get in |
| `ServiceCorridorEntrance` | MB | Hidden door between a room and the service corridors |
| `GMRoom` | MB | Recovery spots and idle activity slots |
| `GMRoomBehavior` | MB | On the actor: walks to the GM room, picks an IdleActivity, recovers stamina |
| `IdleActivity` | MB | Soda, cigarette, phone: an animation and a recovery bonus |

**Assets:**
- 3 ActorDefinitions (see [[Characters]]).
- 4 ScareActions (☆ +3).

**Prefabs:** `Actor` (capsule + NavMeshAgent + Actor + Controller), `Closet`, `IdleActivity` spots.

## 6. GM input and cameras (§6.6, §7, §8.1)
| Script | Kind | Job |
|---|---|---|
| `InputSystem_Actions` | asset | Already exists: pointer + touch + number keys |
| `SelectionController` | MB | Click or tap: select actor → action → target, then builds the ActorCommand |
| `ISelectable` | I | Actors, visitors and spots you can click |
| `CCTVCamera` | MB | Renders to a RenderTexture. Low frame rate when not active. |
| `CameraSwitcher` | MB | Camera panel and number keys |
| `CCTVEffect` | URP Renderer Feature + shader | Grain, scanlines, vignette, green tint |
| `OverviewCamera` | MB + Cinemachine | Top-down, pan and zoom |

**Scene objects:**
- One CCTVCamera per room at its camera spot, with RenderTextures.
- A Cinemachine overview camera.

## 7. UI (§7)
| Script | Kind | Job |
|---|---|---|
| `HUD` | MB | Timer, stage + room, progress bar with fill arrow |
| `ActorBar` / `ActorPortrait` | MB | Portraits, stamina bars, status, action buttons, break button |
| `CameraPanel` | MB | Camera thumbnails on the right |
| `VisitorFearBar` | MB | The shared fear meter, in the top bar |
| `HandoffPrompt` | MB | "Handoff needed" alert with the anti-stall countdown |
| `ResultsScreen` | MB | Stopped, forfeited or escaped, and how far the visitors got |
| `ShopUI` | MB | Hire, train, costumes, cameras, active cap |
| `MainMenu` | MB | Start and quit |
| `DebugOverlay` | MB | F1: fear, state names, fill rate (rule 11) |

**Prefabs:** `HUD` canvas (1920×1080 scaler), `ResultsScreen`, `Shop`.

## 8. Economy and tycoon (§6.7, later)
| Script | Kind | Job |
|---|---|---|
| `ResultsTracker` | MB | Counts scares and combos during the game |
| `GameScoring` | C# | Money and reputation from the results. Tested. |
| `Wallet`, `Reputation` | C# | Saved values |
| `UpgradeDefinition` | SO | Cost, effect (stamina, recovery, active cap, camera, costume) |
| `Shop` | C# | Buy → apply the upgrade → save |
| `DifficultyCurve` | SO | Group size and archetype mix by reputation (☆ 3–6 visitors) |

**Assets:** UpgradeDefinitions for hire, training, costumes, cameras, GM room and active cap.

## 9. Audio and feedback (§12)
- `AudioManager` (MB) listens to events and plays stingers, screams and knocks.
- `AmbienceZone` (MB) plays a drone per room.
- An AudioMixer with Music, SFX and Ambience groups.

## 10. Scenes and hierarchy
- `Boot`: GameManager, AudioManager, then loads MainMenu.
- `MainMenu`: menu UI.
- `Act1_Shelter`:
  - `_Managers`: GameSession, StageController, CrewManager, VisitorCoordinator, ResultsTracker
  - `Level/`: one parent per room, each with `Geometry`, later a RoomController and markers (ClueSpots, PuzzleSpot, CameraSpots, HidingSpots, CorridorEntrances)
  - `ServiceCorridors`, `GMRoom`
  - `Cameras` (CCTV + overview)
  - `UI`
  - NavMeshSurface
- `Sandbox_StepN`: one isolated scene per step. Each step is built and tested here first, then implemented in `Act1_Shelter` once it works as intended (GDD §0.1).
- `Sandbox_Step1`: a made-up room for watching and tuning step 1.
- `Sandbox_Step2`: a simple Starting room, Corridor and First bathroom for watching and tuning step 2. Seen through `Cam_StartingRoom_01`, in the same place as in `Act1_Shelter`; `Cam_Overhead` (switched off) shows the whole scene from above. Temporary keys: B bangs on the door, L cuts the lights.
- `Sandbox_Step3`: the rooms from Starting room to the dark zone, for watching and tuning step 3. Cameras: First bathroom, overhead, Starting room. Temporary keys: N sends the bucket actor, K lowers the bucket, C changes the camera, L cuts the lights.
- `Sandbox_Step4`: the same rooms plus Corridor, for the unlocking and step 4. Cameras: Starting room, Corridor, First bathroom, overhead. The same keys, and B bangs on the door.
- `Sandbox_Step5`: the same rooms, for the staff door bangs and the wheelchair. Cameras: Corridor, Infirmary, overhead, Starting room. One actor, already waiting in the dark zone. Keys: W pushes the wheelchair, I and D send him elsewhere and back.
- `Sandbox_Step6`: the same rooms, with hiding places, meds, hospital table and alarm in the Infirmary. Cameras: Infirmary, Second bathroom, Corridor, overhead. Keys: A sounds the alarm.
- `Sandbox_Step7`: the same rooms, with the tag bucket and the paper in Second bathroom. Cameras: Second bathroom, Unnamed room south, Infirmary, overhead.
- `Sandbox_Step8`: the same rooms, for the jump-out and the chase into Corridor. Cameras: Infirmary, Corridor, Starting room, overhead.
- `Sandbox_Step9`: the same rooms, for the chase into Starting room and the ambush. Cameras: Corridor, Starting room, overhead.
- `Sandbox_Step10`: the same rooms, for the chest and the ice axe swing. Cameras: First bathroom, Starting room, Corridor, overhead.
- `Sandbox_Step11`: the same rooms, for the vault and the clock. Cameras: Starting room (two), First bathroom, overhead.
- `Sandbox_Step12`: the same rooms plus a stand-in for the back way, for the walk to Corridor and the gate actor. Cameras: Starting room (two), Corridor, overhead.
- `Sandbox_AI`: one room, 4 visitors, 1 actor, the debug overlay.

## 11. Tests (`BunkerMaster.Tests`, EditMode)
FearModel, StageProgress, StageChain, GameTimer, EventBus, StateMachine, ScareActionBase (stamina and cooldown), GameScoring, Shop.

---

