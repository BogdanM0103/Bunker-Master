# ShelterTheGame — Game Design Document

> Working title. Course: **Advanced 3D Game Project**, UPT Game Development Master's.
> Engine: **Unity (URP)** · Platform: **PC first, mobile later** · Genre: **Reverse-horror management / tycoon**
> Version 0.3 · 2026-12-11

---

## 0. Notes

- The game is based on **Shelter Escape House** (Timișoara), a horror escape room in a former anti-aircraft bunker. The developer works there and has the owner's approval to use the venue as the basis for the game.
- The game may use the real rooms, story and puzzles where useful.
- **Act I details for steps 1–21** are in `Docs/Attachments/Act I walkthrough.md` and `Docs/Attachments/Act I level map.md`; section 6.5 summarizes them. **Steps 22–35 are still to be written** (route only so far).
- Supporting notes (lore, room notes, devlog, playtests) live in the Obsidian vault in `Docs/`. If they conflict with this file, this file wins.

---

## 1. One-line pitch

You are the **Game Master** of a horror escape room in an old bunker. Watch the visitors on CCTV and send costumed actors to scare them, slowing them down so they never finish the escape room.

## 2. Concept

Most horror games put you in the victim's shoes. This one flips it: you sit in the GM room. A group of AI visitors enters the bunker and tries to complete each stage and escape. A round lasts **about 5–10 real minutes**. Your job as GM is to **stop them from escaping before the time runs out**.

Visitors who are calm search fast and solve fast. Visitors who are scared search slowly, fumble, and lose time. So fear is your weapon: the scarier you are, the slower they progress. But your actors have limited stamina, so you have to choose when and how to scare.

Between rounds the game plays like a **tycoon**: earn money, hire more actors, buy better costumes and props, and train your crew.

## 3. Pillars

1. **You are the puppet master.** Information (cameras, fear levels, progress bar) plus timing equals power.
2. **Fear slows them down.** Every scare has a visible effect on the stage progress bar.
3. **Your crew is human.** Actors get tired, go on break, and come back. Managing rotation is the core skill.
4. **Spooky-cute, not gory.** Stylized low-poly / cartoon look. Funny and creepy at the same time.

## 4. Setting and scope

The game currently covers **only Act I: "Adăpostul" (The Shelter)** of Shelter Escape House: the visitors arrive after the last radio transmission of a lost team and must find their way out of the bunker.

Act I is **not a straight line of rooms**. It is 16 areas that the group crosses back and forth, driven by a chain of puzzle **stages** (see 6.5):

- **Areas:** Welcome area, Starting room, Corridor, Unnamed room (north), Unnamed room (south), First bathroom, Second bathroom, Infirmary, Dark zone, Gates, Level 0, Bars, Screw, Tunnel, Radio, End.
- **Shape of the route:** a loop of puzzles and chases in the west block (Starting room, Corridor, unnamed rooms, bathrooms, Infirmary), then down through the Dark zone, Gates and Level 0 to Bars and Screw, a crawl through the Tunnel and back, then up to Radio, where the group splits. The exit is Radio → End.

Later acts ("Bucla", "Disperarea") are not part of this design yet.

Visual direction: chunky low-poly concrete, flickering warm lights, green CCTV tint, exaggerated character proportions, bright readable UI icons. Think "cozy creepy".

---

## 5. Core gameplay loop

### 5.1 One round (5–10 minutes)

```
 Visitors are led into Starting room → Stage 1 is active
        │
        ▼
 ┌───────────────────────────────────────────┐
 │ Visitors work on the active stage         │◀──────────┐
 │ (e.g. Stage 2: find 4 paper pieces that   │           │
 │  form 1 paper → pull the lever)           │           │
 │                                           │           │
 │ Stage progress bar fills over time        │           │
 │   calm visitors  → fills faster           │           │
 │   scared visitors → fills slower          │           │
 │                                           │           │
 │ GM watches CCTV, sends actors to scare    │           │
 │ and to perform story handoffs             │           │
 └───────────────────┬───────────────────────┘           │
                     │ bar full                          │
                     ▼                                   │
     Stage complete → next stage unlocks       ──────────┘
     (may be in a room already visited),
     progress bar resets to 0

 Last stage complete before the timer ends → visitors ESCAPE (GM loses the round)
 Timer runs out first                       → visitors are STOPPED (GM wins the round)
```

### 5.2 Between rounds (tycoon layer)

```
 Round results ──▶ Money & reputation ──▶ Shop: hire / train actors,
       ▲                                  buy costumes, props, cameras
       └──────────────── next group of visitors ◀────┘
```

---

## 6. Mechanics

### 6.1 Stage progress bar ("buffer")

- Act I is a chain of **stages** (puzzle objectives, see 6.5). Only one stage is active at a time, and the **progress bar belongs to the active stage**, not to a room.
- The bar goes from 0 to 100%. It fills continuously while visitors work on the stage: searching for clues, finding items, solving the stage's puzzle.
- **Fill speed depends on the group's fear.** A calm group fills it at full speed; a terrified group barely moves it. Finding a key clue (e.g. a paper piece) gives a small jump.
- When it reaches 100%, the stage is complete: the next stage unlocks (it may be in a room the group already visited) and the bar **empties and starts over**.
- Clear on-screen display: stage name and the room it is in, bar, current fill speed (arrow up/down), and the round timer.

Example fill rule (tunable in ScriptableObjects):

```
fillPerSecond = baseRate × searchEfficiency(groupFear) × skillModifier
searchEfficiency: fear 0–25 → 100%, 25–50 → 70%, 50–75 → 40%, 75–100 → 15%
```

### 6.2 Visitors (AI)

Visitors are fully AI controlled. Each visitor has:

- **Fear** (0–100). Rises from scares, darkness, noises, being alone. Slowly falls when nothing happens or when they are with the group.
- **Bravery** (how much a scare raises fear).
- **Search skill** (how fast they find clues and solve).
- **Perception** (sight cone + hearing radius; decides what scares they notice).

**Fear states:**

| Fear | State | Behavior |
|---|---|---|
| 0–25 | Calm | Searches efficiently, bar fills fast. |
| 25–50 | Nervous | Looks around more, searches slower. |
| 50–75 | Scared | Sticks to the group, hesitates, drops found items. |
| 75–100 | Terrified | Freezes, hides in a corner or runs around; almost no progress. |

The group's progress is the sum of what each visitor contributes, so isolating and scaring one visitor matters.

**Archetypes (MVP needs 1–2):** Brave (low fear gain), Coward (high fear gain). Possible later: Puzzle Nerd, Skeptic, Couple.

**Group size:** the MVP uses a fixed group of **4** visitors. Later, groups are **3–6**, with bigger groups arriving as reputation grows. The minimum of 3 keeps a real group after the split, when the Communications visitor stays in Radio. (The real venue takes groups of 2–6 players for Act I.)

**Roles:** each visitor gets a paper with a role. Two roles matter so far:

- **Prospector:** must enter the Tunnel first, or the tunnel lights stay off (step 17).
- **Communications:** stays behind in Radio when the rest of the group leaves (step 21).

**Group split:** from step 22 the group splits. The main group returns to Infirmary, while the Communications visitor stays in Radio and is later chased back to the group.

**AI behaviors:** Explore/Search, Pick up clue, Solve (at a puzzle spot), React to scare (scream, flinch, run), Regroup, Hide, Freeze, Move to next stage location, Follow light (guided by light, see 6.8).

### 6.3 Actors (your crew)

Actors are staff dressed up as monsters. You select an actor, choose an action, and tap a target (visitor, spot, or object). Actors move with NavMesh pathfinding through hidden service corridors and the rooms.

**Actions:**

| Action | What happens | Effect |
|---|---|---|
| **Closet jump-out** | Actor hides in a closet/hiding spot, then jumps out when a visitor is close | Big fear spike for nearby visitors |
| **Jumpscare approach** | Actor sneaks up to a visitor and appears right in front of them | Big fear spike on one visitor, medium for others who see it |
| **Grab & abduct** | Grabs one visitor by the leg, drags them into a dark area, holds them, then releases them | That visitor stops contributing for a while and comes back terrified; the group panics |
| **Steal shoes** | Variant of grab: steals the visitor's shoes while grabbing | Visitor moves slower for the rest of the round |
| **Throw object** | Throws a prop toward the visitors from out of sight | Medium fear, can interrupt someone solving |
| **Make noises** | Knocking, scratching, footsteps, growls from behind a wall (e.g. bangs on the staff door to Welcome area, step 5) | Small fear over time, can pull visitors away from clues |
| **Chase** | Actor with a shovel chases the group from room to room (steps 8–10) | Steady fear while chased; the group runs instead of searching |

Each action has a **stamina cost**, a **cooldown**, and works best under certain conditions (dark room, visitor alone, visitor not looking).

**Scenario actions.** Some actions are offered only in a specific room or stage. Their buttons are defined as data on the room or stage definition, and they appear only while that scenario is active. The clown in the Infirmary is the first example.

**Clown lifecycle:**
1. **Send Clown.** The GM presses the button. The clown pathfinds from the GM room to the Infirmary and stays there.
2. **Waiting.** In the Infirmary the clown stays in the dark and does nothing. He doesn't interact with the visitors until the GM gives an order.
3. **Orders.** On arrival, the action buttons that need the clown in the Infirmary appear. Two kinds:
   - **Basic scare (repeatable):** a random pick from a weighted table: a jump scare (fear spike on the visitors), a shoe steal (the StealShoes effect, chance-based and not required for progress), or a trip and fall (a mistake, no fear applied). Each use costs stamina and triggers the cooldown.
   - **One-shot actions:** for example, "Clown pushes wheelchair." The action happens once, and its button disappears for good.
4. **Idle timeout.** If the clown waits too long with no order, he walks back to the GM room. He can't be sent to the Infirmary again until he is back in the GM room and his stamina is full.
5. **Exhaustion.** Each basic scare costs stamina. When stamina hits 0, the clown finishes the action he is doing, then walks back to the GM room on his own (§6.4). Like the idle timeout, he can't be sent out again until his stamina is full. One-shot actions still count as actions, so a one-shot that empties his stamina also ends his shift.
6. **Rushed visit.** If the visitors finish the room before the clown has arrived, he turns back to the GM room without acting. This is a deliberate penalty: the GM sent the actor too late, and the walk back disrupts the GM's next orders.

Walk times, the idle timeout, stamina costs and cooldowns for scenario actions are tunable (see §14).

**Room controls.** Each room has its own small control set on its CCTV feed (§6.6). A control appears only while its room is in use, and its rules are data on the room definition. There are two kinds, inspired by the room-specific controls of FNAF Ultimate Custom Night and the music box in FNAF 2:
- **One-shot buttons** (scenario buttons, such as "Clown pushes wheelchair"): the action happens once, then the button is gone for good.
- **Tended controls** (the music box): a meter drains while the control's condition holds, and the GM taps to top it up. If the meter empties, a consequence fires. Unlike FNAF, the GM is the cause of the fear here, so a tended control keeps something of the GM's own in line rather than calming an enemy. Example: **actor nerves.** An actor waiting in a closet or dark corner gets nervous over time. The GM tops up the meter from the feed. If it empties, the actor breaks cover early and the visitors notice.

The GM's attention is split across rooms, so the room you aren't watching is the one that can go wrong.

**Active cap:** only a limited number of actors can be in the bunker at once. The cap starts at **2**, and you start with **3 hired** actors; the rest wait in the GM room. An actor doing a story handoff (below) uses an active slot. The cap can be raised in the shop (see 6.7). (The real venue runs Act I with 1–2 actors on shift.)

#### Story handoffs

Some stages can only be completed when the GM **dispatches an actor** to hand something over:

| Step | Handoff | Where |
|---|---|---|
| 3 | Lower the bucket with the key to the door between Starting room and Corridor | Actor in Second bathroom, through the hole in the wall to First bathroom |
| 16 | Hand over the paper that sends the group to Screw and into the Tunnel | Actor behind the barred door between Bars and Radio |
| 18 | Trade the Tunnel key for the plastic tag from Second bathroom | Actor near the end of the Tunnel |

- A well-timed handoff also counts as a scare (e.g. the bucket drop usually gives a fear spike to visitors entering First bathroom).
- **Anti-stall rule (values tunable):** while a handoff is pending, visitors lose patience and **reputation drains**. After a timeout, staff perform the handoff automatically, with no scare bonus. This stops the GM from winning by never handing anything over.

### 6.4 Stamina and the GM room

**GM room:** the one room where the GM sits. It holds the CCTV control panel and the break area where actors rest. Older notes call it the control room, the break room or the admin room; they all mean the GM room.

- Every action uses stamina. Bigger actions (grab, jumpscare) cost more.
- As stamina drops, the actor gets slower and their scares get weaker.
- At 0 stamina the actor **leaves the room on their own and walks back to the GM room**.
- In the GM room's break area they recover by doing idle activities: **drinking soda, smoking a cigarette, scrolling on their phone**, etc. (animated, visible from the GM's camera).
- You can also send an actor on break early. A recovered actor is ready to be sent back in.
- Since you can't keep everyone active at once, **rotating your crew** is the main strategic layer during a round.
- Because the active cap is below the crew size, someone is always resting, so rotation never stops.

### 6.5 Rooms and puzzles (Act I)

Full detail: `Docs/Attachments/Act I walkthrough.md` and `Docs/Attachments/Act I level map.md`.

**What connects to what:**

| Room | Opens to |
|---|---|
| Welcome area | Corridor (staff door, closed during the game), End |
| Starting room | Corridor, Unnamed room (north) |
| Corridor | Welcome area (staff door, closed during the game), Starting room, Infirmary |
| Unnamed room (north) | Starting room, First bathroom |
| First bathroom | Unnamed room (north), Second bathroom (bucket hole only) |
| Second bathroom | Unnamed room (south), First bathroom (bucket hole only) |
| Unnamed room (south) | Second bathroom, Infirmary |
| Infirmary | Corridor, Dark zone, Unnamed room (south) |
| Dark zone | Infirmary, Gates |
| Gates | Dark zone, Level 0 |
| Level 0 | Gates, Bars |
| Bars | Radio, Level 0, Screw |
| Screw | Bars, Tunnel (crawl opening) |
| Tunnel | Screw (crawl opening) |
| Radio | Bars, End |
| End | Radio, Welcome area |

**Stages (steps 1–21).** Each step is one move from one room to the next:

| Step | Move | What happens | Actor beat |
|---|---|---|---|
| 1 | Welcome area → Starting room | Staff lead the blindfolded group through the staff door into Starting room. | When the game begins, an actor locks himself in with the players, locks the door between Starting room and Corridor, scares them at the "GO" signal, then leaves through a closet while the lights are off and goes back to the GM room. |
| 2 | Starting room → First bathroom | Find 4 paper pieces that form one paper. It tells them to pull a lever in Starting room, which unlocks the door from Corridor to Infirmary (called 3Z), and then to go to First bathroom. | |
| 3 | First bathroom → Starting room | The bucket holds the key to the door between Starting room and Corridor. | **Handoff:** actor in Second bathroom lowers a bucket through the hole in the wall, which usually scares the players as they enter First bathroom. |
| 4 | Starting room → Corridor | Open that door with the bucket key. | |
| 5 | Corridor → Infirmary | If they pulled the lever at step 2, they can walk into Infirmary. | Bangs on the staff door to Welcome area scare them. |
| 6 | Infirmary → Second bathroom (through the unnamed room) | Another 4 paper pieces form a paper: find meds in Infirmary, place them on the hospital table and retreat to 3Z. Then an alarm sounds and they can retreat to Second bathroom. | |
| 7 | Second bathroom → Infirmary (through the unnamed room) | Find a plastic tag in a bucket and a paper that probably sends them back to First bathroom. Light guides them back to Infirmary. | |
| 8 | Infirmary → Corridor | | Actor with a shovel chases them. |
| 9 | Corridor → Starting room | | Still chased. |
| 10 | Starting room → First bathroom | Break the lock on a chest using information from the paper found at step 7. | Chased all the way in. |
| 11 | First bathroom → Starting room | The key from the chest unlocks a vault with a paper inside. | They meet the Widow. |
| 12 | Starting room → Corridor | | |
| 13 | Corridor → Infirmary | | |
| 14 | Infirmary → Gates (through the dark zone) | They need another code, which opens the padlocked gate to Level 0. | |
| 15 | Gates → Level 0 | Find the screwing device that mounts on the panel in Screw. | |
| 16 | Level 0 → Bars, up to the door to Radio | A paper tells them to go to Screw and into the Tunnel. | **Handoff:** actor behind the barred door. |
| 17 | Bars → Screw | Mount the screwing device on the panel. The tunnel lights come on, but only if the Prospector goes into the Tunnel first. | |
| 18 | Screw → Tunnel | Crawl almost to the end. | **Handoff:** actor trades a key for the plastic tag from Second bathroom. |
| 19 | Tunnel → Screw | Crawl back out. | |
| 20 | Screw → Bars | The Tunnel key opens the barred door. | |
| 21 | Bars → Radio | A paper says everyone returns to Infirmary except the player with the communications role, who stays in Radio. | |

**Steps 22–35: route only, details TBD.**

- Main group (steps 22–26): Radio → Bars → Level 0 → Gates → Infirmary. Once there the lights are on, and they move freely through Infirmary, Corridor, Starting room, both bathrooms and both unnamed rooms.
- Communications player (steps 27–30): chased from Radio through Bars, Level 0 and Gates to Infirmary, where they rejoin the group.
- Evacuation (steps 31–35): after an evacuation order, light guides everyone from Infirmary through Gates, Level 0, Bars and Radio to End.

**Key items:**

| Item | Where | Step | What it does |
|---|---|---|---|
| Paper pieces (4) | Starting room | 2 | Form the paper about the lever and First bathroom |
| Lever | Starting room (bottom-right corner) | 2 | Unlocks the 3Z door from Corridor to Infirmary |
| Bucket on a chain | Bathroom wall hole; hangs in First bathroom | 3 | Lowered by an actor in Second bathroom; holds the Corridor door key |
| Corridor door key | Bucket | 3 to 4 | Opens the door from Starting room to Corridor |
| Paper pieces (4) | Infirmary | 6 | Form the paper about the meds and the retreat to 3Z |
| Meds and hospital table | Infirmary (table center-left) | 6 | Placing the meds leads to the alarm |
| Plastic tag | Second bathroom bucket (top-left corner) | 7 | Traded in the Tunnel at step 18 |
| Paper | Second bathroom | 7 | Holds the information for the chest lock |
| Chest | First bathroom | 10 | Holds the vault key |
| Vault | Starting room (middle-left) | 11 | Holds a paper |
| Gate code | Gates | 14 | Opens the padlocked gate to Level 0 |
| Screwing device | Level 0 | 15 | Mounts on the Screw panel |
| Screw panel | Screw (bottom-right corner) | 17 | Turns on the tunnel lights if the Prospector enters first |
| Tunnel key | Actor in Tunnel | 18 | Opens the barred door between Bars and Radio |
| Radio paper | Radio | 21 | Splits the group |
| Role papers | Every player | Start | Includes the Prospector and the communications role |

Positions are as seen on the level map, north up.

**Per stage, the game data defines:** its room, clue items and hiding spots, puzzle spot(s), what it unlocks, an optional story handoff, base progress rate. **Per room:** camera positions, actor hiding spots (closets, dark corners) and service corridor entrances.

### 6.6 CCTV and cameras

- The GM sees the bunker **only through CCTV cameras** in each room, switched from a camera panel. CCTV view has grain, scanlines and a green tint.
- An **overview map** (top-down RTS-style camera) shows the floor plan with visitor and actor icons, used to give orders.
- Some corners have no camera until you buy one in the shop.
- Under each feed, a control strip shows that room's room controls (§6.3). It appears only while the room is in use and has controls available.

### 6.7 Round results and tycoon economy

At the end of each round:

- **Result:** visitors stopped (win) or escaped (loss), and how far they got.
- **Money** earned from the round, with bonuses for stopping them, for big scares, and for combos (several scares in a short time).
- **Reputation** goes up when visitors leave terrified and impressed, and down when they escape easily.

Spend money in the shop on:

- **Hiring** more actors
- **Training** actors (more stamina, faster recovery, stronger scares)
- **Costumes** (monster outfits that raise fear power)
- **Props** (throwable objects, closets/hiding spots, noise makers)
- **Cameras** (cover more of the bunker)
- **GM room upgrades** (better couch, soda machine → faster stamina recovery)
- **Active cap** (more actors in the bunker at once: 2 → 3 → 4)

Harder groups (braver visitors, faster solvers, bigger groups) arrive as reputation grows.

### 6.8 Lights

Lighting is part of the Act I script:

- **Lights off** at the start: the actor who locks the group in Starting room leaves through a closet while the lights are off (step 1).
- **Light guidance:** light guides the group back to Infirmary (step 7), and during the evacuation light guides everyone from Infirmary to End (steps 31–35).
- **Lights on** after the split: once the main group is back in Infirmary (end of steps 22–26), the lights are on and they move freely through Infirmary, Corridor, Starting room, both bathrooms and both unnamed rooms.
- **Darkness raises fear.** The Dark zone between Infirmary and Gates is unlit, and actors wait there to pounce on players in Infirmary.

In the MVP, light cues are scripted per stage. GM control of the lights can come later.

---

## 7. Controls and UI

Designed for **tap/click only** from day one so the mobile port is easy.

| Action | PC | Mobile (later) |
|---|---|---|
| Select actor | Left click portrait or actor | Tap |
| Choose action | Click action button | Tap button |
| Choose target | Click visitor / spot | Tap |
| Switch CCTV camera | Camera panel click, number keys | Camera panel tap |
| Pan / zoom overview | Drag / mouse wheel | Drag / pinch |
| Send actor on break | Break button | Tap button |

HUD layout (landscape):
- **Top:** round timer, current stage name and its room, **stage progress bar** with fill-speed indicator.
- **Center:** CCTV feed (or overview map).
- **Right:** camera list with thumbnails.
- **Bottom:** actor portraits with stamina bars and status (active / tired / on break), action buttons for the selected actor. Room controls sit on each CCTV feed, not in this bar.
- Visitor fear shown as a small icon/bar above each visitor in the feed.

UI rules: large buttons (min ~88 px at 1080p), no hover-only info, Unity **Input System** with pointer + touch bindings, **Canvas Scaler** at 1920×1080 reference, respect safe areas.

---

## 8. Technical showcase (for grading)

1. **CCTV camera system:** multiple cameras rendering to RenderTextures, camera switching, custom URP post effect (grain, scanlines, vignette, tint), plus a Cinemachine overview camera.
2. **NavMesh actor AI:** actors path through rooms and hidden service corridors; off-mesh links for closets and doors; abduction drags a visitor along a path into a dark zone.
3. **Visitor perception and emotion AI:** sight cones (raycast + angle), hearing radius for noise events, a fear model with decay, and a state machine / utility AI (Search, Solve, React, Regroup, Hide, Freeze).
4. **Fear-driven progress system:** the stage progress bar is driven directly by the AI's emotional state.
5. **Stamina and autonomous break behavior:** actors decide on their own to return to the GM room and play idle activities.
6. **Dynamic lighting with URP:** dark zones, flicker, light probes; baked + realtime mix for performance.
7. **Data-driven design:** actors, actions, visitors, rooms and upgrades as ScriptableObjects for balancing without code changes.
8. **Event-driven architecture:** scares, noises and clue events through an event bus so AI and UI stay decoupled.

---

## 9. Suggested Unity project structure

```
Assets/
  _Project/
    Art/
      Models/        Materials/     Textures/     Animations/    VFX/
    Audio/
      Music/         SFX/           Ambience/
    Prefabs/
      Actors/        Visitors/      Props/        Rooms/         UI/
    Scenes/
      Boot.unity          // loads managers, then MainMenu
      MainMenu.unity
      Act1_Shelter.unity  // the game level (all Act I rooms + GM room)
      Sandbox_AI.unity    // test scene for AI tuning
    ScriptableObjects/
      Actors/        // ActorDefinition (stats, costume)
      Actions/       // ScareAction assets (ClosetJump, Jumpscare, Grab, StealShoes, Throw, Noise)
      Visitors/      // VisitorArchetype assets
      Rooms/         // RoomDefinition (cameras, hiding spots, corridor entrances, room controls, scenario buttons)
      Stages/        // StageDefinition (room, clues, unlocks, handoff, base rate)
      Upgrades/      Balancing/
    Scripts/
      Core/          // GameManager, RoundManager, RoundTimer, EventBus, SaveSystem
      Rooms/         // RoomController, StageController, StageProgressBar, ClueItem, PuzzleSpot, LockedDoor, KeyItem
      Story/         // HandoffRequest, LightCues
      Cameras/       // CCTVCamera, CameraSwitcher, OverviewCamera
      Actors/        // ActorController, Stamina, GMRoomBehavior
      Actions/       // ScareActionBase + one class per action
      Visitors/      // VisitorBrain, FearModel, Perception, GroupCoordinator
      Economy/       // Wallet, Reputation, Shop
      Input/         // InputActions + SelectionController
      UI/            // HUD, ActorBar, CameraPanel, ResultsScreen, ShopUI
    Settings/
      URP/           // PC_High, Mobile_Low
      Input/
    Tests/           // EditMode tests for pure logic (see 9.1, rule 7)
  ThirdParty/
```

Recommended packages: **Universal RP**, **Input System**, **Cinemachine**, **AI Navigation**, **TextMeshPro**. Optional: **DOTween**.

Conventions: one MonoBehaviour per file, PascalCase, ScriptableObjects hold data, MonoBehaviours hold behavior. Use **Git + Git LFS** and Unity's `.gitignore`, Asset Serialization set to *Force Text*.

### 9.1 Code architecture

These rules apply to every script in the project. Each one says what to do, why it matters here, and an example from this game.

**1. Data in ScriptableObjects, state in plain C#.**
- *What:* definitions are assets that are only read at runtime: ActorDefinition, ScareAction, VisitorArchetype, StageDefinition, RoomDefinition, upgrades. Values that change during a round live in plain C# objects owned by a MonoBehaviour.
- *Why:* balancing fear, stamina and fill rates (§13, the biggest risk) happens in the Inspector without code changes. Writing to an SO during play changes the asset itself in the editor, and the change stays after Play mode stops.
- *Example:* `ActorDefinition` holds max stamina 100 and recovery 5/s. `ActorState` holds the current stamina 37 and the cooldown timers.

**2. Event bus for everything that "happens".**
- *What:* one typed `EventBus` in `Scripts/Core`. Events are small structs: `ScareEvent`, `NoiseEvent`, `ClueFound`, `StageCompleted`, `HandoffRequested`, `ActorExhausted`, `RoundEnded`. Systems publish them, and any system can listen. Subscribe in `OnEnable`, unsubscribe in `OnDisable`.
- *Why:* one scare touches visitor fear, the stage bar, money combos, the HUD and audio. Without events, the actor script would have to know about all of them.
- *Example:* a closet jump-out publishes `ScareEvent(position, strength)`. `Perception` decides which visitors noticed it, `ResultsTracker` counts the combo, and the HUD flashes. The actor knows none of them.

**3. One-way dependencies.**
- *What:* `Core` knows nothing about the game. Gameplay systems (Rooms/Stages, Visitors, Actors, Actions, Economy) talk through events, interfaces and SO data. `UI` only reads state and listens to events, and holds no game rules.
- *Why:* each system can be built, tested and replaced on its own, and a bug in the UI can't break the rules.
- *Example:* Visitors never reference Actors. A visitor reacts to a `ScareEvent` its `Perception` noticed, whether an actor, a handoff or a scripted light cue caused it.

**4. State machines for AI.**
- *What:* each AI state is a small plain C# class with `Enter / Tick / Exit`. The brain holds the current state and switches it.
- *Why:* the behaviors in §6.2 and §6.4 are clear states, a state machine is easy to debug (show the state name over the head) and it is a grading point (§8.3). Utility scoring that picks the best state can be added later without a rewrite.
- *Example:* VisitorBrain: Search, Solve, React, Regroup, Hide, Freeze, FollowLight. Actor: Idle, Moving, Hiding, Performing, Exhausted, OnBreak. At 0 stamina an actor goes to Exhausted, which walks it to the GM room (§6.4).

**5. Command pattern for GM orders.**
- *What:* select actor → choose action → choose target builds one `ActorCommand` object, and the actor executes it.
- *Why:* mouse, touch and UI buttons all create the same command, so the mobile port (§7) needs no new logic. Commands can also be queued or cancelled later.
- *Example:* `new ActorCommand(actor: Ghoul, action: ClosetJump, target: StartingRoomCloset)`. A story handoff is also a command: `HandoffCommand(step 3, bucket)`.

**6. Strategy for scare actions.**
- *What:* `ScareActionBase` defines `CanExecute(actor, target)` and `Execute(actor, target)`. Each action is one subclass plus a ScareAction asset with its cost, cooldown, fear amount and best conditions.
- *Why:* the MVP has 4 actions and the stretch adds more (§10). A new action is a new class and a new asset, and the actor code doesn't change.
- *Example:* `StealShoes` extends the grab behavior and adds a slow-down. Its asset sets stamina cost 30 and cooldown 20 s.

**7. Pure logic kept testable.**
- *What:* the fear model, `searchEfficiency`, stage bar fill, stamina drain and money/reputation math are plain C# functions with no MonoBehaviour. EditMode tests (Unity Test Framework) live in `_Project/Tests/`.
- *Why:* the numbers decide whether the game is fun. Tests catch a balancing change that breaks a rule in seconds, without playing a round.
- *Example:* a test checks that `searchEfficiency(fear: 80)` returns 0.15 (§6.1) and that the bar never passes 100%.

**8. Few managers, no singleton chain.**
- *What:* the `Boot` scene creates `GameManager` and `RoundManager`. Scene objects get references through `[SerializeField]` fields set in the Inspector. No `FindObjectOfType`, and no `static Instance` except on the EventBus.
- *Why:* hidden global access makes it unclear who changes what, and it breaks when scenes load in a different order.
- *Example:* `StageController` gets its `StageDefinition` list and `StageProgressBar` through the Inspector, not by searching the scene.

**9. Assembly definitions and namespaces.**
- *What:* three assemblies, created with the first scripts (Week 5): `Shelter.Runtime` (Scripts), `Shelter.Editor` and `Shelter.Tests`. Namespaces match the folders: `Shelter.Core`, `Shelter.Visitors`, `Shelter.Actors`, and so on.
- *Why:* faster compiles, editor code never ships in a build, and the assembly references make rule 3 visible.
- *Example:* `Shelter.Tests` references `Shelter.Runtime` to test `FearModel`. Runtime code never references Tests or Editor.

**10. Code style.**
- *What:* one class per file, and the file name matches the class. PascalCase for types and methods, `_camelCase` for private fields. `[SerializeField] private` instead of public fields. `[Header]` and `[Tooltip]` on tunables, `[RequireComponent]` where a script needs another component.
- *Why:* consistent code is quicker to read back months later, and the professor can read it too.
- *Example:* `[SerializeField, Tooltip("Fear lost per second when calm")] private float _fearDecay = 2f;`

**11. Debug as you go.**
- *What:* every system gets a way to see it working: Gizmos for sight cones and hearing radius, an on-screen overlay with each visitor's fear and the current fill rate (§13), and the AI state name over each character. `Sandbox_AI` is for tuning without a full round.
- *Why:* AI bugs are invisible without this, and the overlay also shows the systems in the grading video.
- *Example:* toggle the overlay with F1 to see "Visitor 2: Fear 64 · Scared · Regroup · fill ×0.4".

**12. Git habit.**
- *What:* one feature branch per milestone (e.g. `stage-system`, `cctv`), merged into main when it works. Commits are small and named after what changed. The developer stages and commits.
- *Why:* main always opens and plays, and a broken experiment can be thrown away.
- *Example:* `stage-system` holds Week 5 and merges into main after steps 1–2 play through.

#### SOLID

The rules above follow the SOLID principles:

- **S, Single responsibility:** one class, one job. `FearModel` computes fear, `Perception` senses, `VisitorBrain` decides, `StageProgressBar` fills, and the UI only displays. SOs hold data, MonoBehaviours hold behavior (rules 1, 3, 4).
- **O, Open/closed:** new scare actions, AI states and stages are added as new classes or assets without editing existing code (rules 4, 6, and StageDefinition assets).
- **L, Liskov substitution:** any `ScareActionBase` subclass or AI state can stand in for its base. Callers never check the concrete type (rules 4, 6).
- **I, Interface segregation:** small interfaces instead of one large one: `IScareable` (visitors), `IStaminaUser` (actors), `IInteractable` (clues, puzzle spots, doors).
- **D, Dependency inversion:** systems depend on events, SO definitions and interfaces, not on each other's concrete classes. References come in through `[SerializeField]`, not `Find` (rules 2, 3, 8).

Pragmatic limit: apply SOLID where it pays off. A one-off script such as a flickering light doesn't need an interface or an event.

---

## 10. Scope

### MVP (semester goal)

- **Act I only**, with **steps 1–7** fully implemented: 4 paper pieces → lever (3Z) → bucket key → Corridor → Infirmary meds + alarm → plastic tag. The bucket handoff (step 3) is dispatched by the GM.
- Stage progress bar driven by fear; stage completion, unlock and reset
- Round timer of 5–10 minutes with win/lose
- **3 hired actors, 2 active at once**, with stamina, autonomous GM room behavior and idle animations
- A fixed group of **4 visitors**
- At least 4 scare actions: closet jump-out, jumpscare, grab & abduct, make noises
- 1–2 visitor archetypes with perception and fear AI
- CCTV cameras + overview map
- Results screen and a simple shop (hire, train, costumes)
- PC build with tap-friendly controls

### Stretch

- Steal shoes and throw object actions
- Steps 8–21: Chase action, the Widow, Gates → Level 0 → Bars → Screw → Tunnel → Radio (with the step 16 and 18 handoffs)
- Steps 22–35 once they are written: group split, chase of the Communications player, evacuation
- More visitor archetypes and harder groups
- Mobile (Android) build
- Localization (EN / RO)

### Out of scope (for now)

- Acts II and III, multiplayer, realistic gore.

---

## 11. Milestone plan (suggested, ~14 weeks)

| Week | Milestone | Deliverable |
|---|---|---|
| 1 | Pre-production | This GDD, Act I room details from the developer, floor plan (done: Act I walkthrough steps 1–21 and level map) |
| 2 | Project setup | Unity + URP project, Git/LFS, folder structure, Input System |
| 3 | Greybox level | Act I rooms + GM room in ProBuilder, NavMesh baked. Fix the blockout gaps from the level map: bucket hole between First and Second bathroom, where Bars stops in the open strip from Radio down to Screw, the Tunnel running off the plan east of Screw. Place markers for the step props at their positions: lever and vault (Starting room), bucket (First bathroom), tag bucket (Second bathroom), hospital table (Infirmary), panel (Screw) |
| 4 | CCTV system | RenderTexture cameras, camera panel, CCTV post effect, overview map, room control strip under each feed |
| 5 | Stage system | Stage progress bar, steps 1–2 (4 paper pieces, lever), stage completion, unlock and reset, round timer |
| 6 | Visitor AI v1 | Search, pick up clues, move between rooms |
| 7 | Perception + fear | Sight/hearing, fear model, fear states, fear → progress speed |
| 8 | **Playable prototype** | Full round of steps 1–7 with 1 actor and 2 actions, placeholder art |
| 9 | Actor actions | Closet jump-out, jumpscare, grab & abduct, noises, scenario buttons (clown lifecycle) |
| 10 | Stamina + GM room | Stamina, auto-return, idle activities, crew rotation |
| 11 | Tycoon layer | Results, money, reputation, shop, save/load |
| 12 | Art pass | Low-poly models, monster costumes, lighting, audio |
| 13 | Polish + balance | Tuning, UI juice, bug fixing, playtests |
| 14 | Final | PC build, gameplay video, presentation slides |

Buffer tip: if behind after week 8, drop steal shoes / throw object and extra archetypes first.

---

## 12. Art and audio

- **Models:** low-poly, flat or gradient-mapped materials, shared texture atlases.
- **Actors:** staff in exaggerated monster costumes with readable silhouettes; funny idle animations in the GM room's break area (soda, cigarette, phone).
- **Visitors:** big-headed cartoon characters with clear fear expressions (wide eyes, shaking, screaming).
- **Lighting:** warm bulbs vs. cold concrete, dark zones for grabs and ambushes.
- **Audio:** low drone ambience, radio static, knocking/scratching, comedic stingers on scares, cartoonish screams.

## 13. Risks

| Risk | Mitigation |
|---|---|
| Balancing fear vs. progress is hard | All rates in ScriptableObjects, debug overlay showing fear and fill rate, sandbox scene |
| Grab/abduct animation is complex | Start with a simple "drag along path + fade to dark", polish later |
| Performance with many cameras | Render only the active CCTV camera at full rate, others at low rate/resolution |
| Act I room details arrive late | Placeholder "find N clues" rooms so development isn't blocked |
| Backtracking route confuses players | HUD shows the current stage and its room; light guidance |
| GM stalls story handoffs forever | Anti-stall rule: reputation drain, then automatic handoff after a timeout |
| GM overwhelmed by buttons and meters | Room controls appear only while their room is in use; a meter close to empty is flagged on the feed |

## 14. Open questions

- Step 6: is 3Z the Corridor, or a spot by the door between Corridor and Infirmary? The route goes from Infirmary straight to Second bathroom.
- Step 7: does the Second bathroom paper send the players back to First bathroom?
- Step 11: who is the Widow, and what does the vault paper say?
- Step 14: where is the gate code found?
- Where is the closet in Starting room? (The GM room is defined in §6.4.)
- Scenario actions: stamina cost, cooldown, walk time (pathfinding) and idle timeout for the clown and other scenario actions.
- Scenario actions: is "Send Clown" alone a scare, or only a deployment (the scares are the buttons that appear after arrival)? The current text says deployment only.
- Scenario actions: how long the clown waits before the idle timeout, and whether a one-shot action drains stamina like the basic scare.
- Is the clown in the MVP? §10 lists four scare actions, and the clown is a scenario action.
- Room controls: which tended controls each room has, the meter drain rate and top-up amount, and what happens when a meter empties.
- Actor nerves: how fast the meter builds while an actor hides, and what the early breakout costs.
- What happens in steps 22–35, after the split?
- Anti-stall rule values: how fast reputation drains and how long until the automatic handoff.
- Final game title.
- Does scaring visitors too much ever have a downside (e.g. a visitor quits)?
