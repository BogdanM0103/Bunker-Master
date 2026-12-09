# ShelterTheGame — Game Design Document

> Working title. Course: **Advanced 3D Game Project**, UPT Game Development Master's.
> Engine: **Unity (URP)** · Platform: **PC first, mobile later** · Genre: **Reverse-horror management / tycoon**
> Version 0.2 · 2026-11-30

---

## 0. Notes

- The game is based on **Shelter Escape House** (Timișoara), a horror escape room in a former anti-aircraft bunker. The developer works there and has the owner's approval to use the venue as the basis for the game.
- The game may use the real rooms, story and puzzles where useful. **Puzzle and room details for Act I are still to be provided** (see section 6.5); placeholders are used until then.

---

## 1. One-line pitch

You are the **Game Master** of a horror escape room in an old bunker. Watch the visitors on CCTV and send costumed actors to scare them, slowing them down so they never finish the escape room.

## 2. Concept

Most horror games put you in the victim's shoes. This one flips it: you sit in the control room. A group of AI visitors enters the bunker and tries to complete each room and escape. A round lasts **about 5–10 real minutes**. Your job as GM is to **stop them from escaping before the time runs out**.

Visitors who are calm search fast and solve fast. Visitors who are scared search slowly, fumble, and lose time. So fear is your weapon: the scarier you are, the slower they progress. But your actors have limited stamina, so you have to choose when and how to scare.

Between rounds the game plays like a **tycoon**: earn money, hire more actors, buy better costumes and props, and train your crew.

## 3. Pillars

1. **You are the puppet master.** Information (cameras, fear levels, progress bar) plus timing equals power.
2. **Fear slows them down.** Every scare has a visible effect on the room progress bar.
3. **Your crew is human.** Actors get tired, go on break, and come back. Managing rotation is the core skill.
4. **Spooky-cute, not gory.** Stylized low-poly / cartoon look. Funny and creepy at the same time.

## 4. Setting and scope

The game currently covers **only Act I: "Adăpostul" (The Shelter)** of Shelter Escape House: the visitors arrive after the last radio transmission of a lost team and must find their way out of the bunker. Act I is made of several rooms played in sequence.

Later acts ("Bucla", "Disperarea") are not part of this design yet.

Visual direction: chunky low-poly concrete, flickering warm lights, green CCTV tint, exaggerated character proportions, bright readable UI icons. Think "cozy creepy".

---

## 5. Core gameplay loop

### 5.1 One round (5–10 minutes)

```
 Visitors enter Room 1
        │
        ▼
 ┌───────────────────────────────────────────┐
 │ Visitors search the room for clues        │◀──────────┐
 │ (e.g. Room 1: 4 paper pieces that form    │           │
 │  1 full paper with the room instructions) │           │
 │                                           │           │
 │ Room progress bar fills over time         │           │
 │   calm visitors  → fills faster           │           │
 │   scared visitors → fills slower          │           │
 │                                           │           │
 │ GM watches CCTV and sends actors to scare │           │
 └───────────────────┬───────────────────────┘           │
                     │ bar full                          │
                     ▼                                   │
           Room complete → next room,  ──────────────────┘
           progress bar resets to 0

 Last room complete before the timer ends → visitors ESCAPE (GM loses the round)
 Timer runs out first                      → visitors are STOPPED (GM wins the round)
```

### 5.2 Between rounds (tycoon layer)

```
 Round results ──▶ Money & reputation ──▶ Shop: hire / train actors,
       ▲                                  buy costumes, props, cameras
       └──────────────── next group of visitors ◀────┘
```

---

## 6. Mechanics

### 6.1 Room progress bar ("buffer")

- Each room has a **progress bar** from 0 to 100%.
- It fills continuously while visitors work on the room: searching for clues, finding items, solving the room's puzzle.
- **Fill speed depends on the group's fear.** A calm group fills it at full speed; a terrified group barely moves it. Finding a key clue (e.g. a paper piece) gives a small jump.
- When it reaches 100%, the room is complete: the group moves on to the next room and the bar **empties and starts over**.
- Clear on-screen display: room name, bar, current fill speed (arrow up/down), and the round timer.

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

**AI behaviors:** Explore/Search, Pick up clue, Solve (at a puzzle spot), React to scare (scream, flinch, run), Regroup, Hide, Freeze, Move to next room.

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
| **Make noises** | Knocking, scratching, footsteps, growls from behind a wall | Small fear over time, can pull visitors away from clues |

Each action has a **stamina cost**, a **cooldown**, and works best under certain conditions (dark room, visitor alone, visitor not looking).

### 6.4 Stamina and the break room

- Every action uses stamina. Bigger actions (grab, jumpscare) cost more.
- As stamina drops, the actor gets slower and their scares get weaker.
- At 0 stamina the actor **leaves the room on their own and walks back to the break room** next to the control room.
- In the break room they recover by doing idle activities: **drinking soda, smoking a cigarette, scrolling on their phone**, etc. (animated, visible from the GM's camera).
- You can also send an actor on break early. A recovered actor is ready to be sent back in.
- Since you can't keep everyone active at once, **rotating your crew** is the main strategic layer during a round.

### 6.5 Rooms and puzzles (Act I)

- Act I is a sequence of rooms. **Room 1:** the visitors must find **4 paper pieces** hidden in the room that together form 1 full paper with the room instructions.
- The remaining rooms, their clues and puzzles (including real solutions if needed) **will be specified later** by the developer. Until then each room uses a generic "find N clues, then solve" placeholder.
- Each room defines: clue items and hiding spots, puzzle spot(s), base progress rate, camera positions, actor hiding spots (closets, dark corners), and service corridor entrances.

### 6.6 CCTV and cameras

- The GM sees the bunker **only through CCTV cameras** in each room, switched from a camera panel. CCTV view has grain, scanlines and a green tint.
- An **overview map** (top-down RTS-style camera) shows the floor plan with visitor and actor icons, used to give orders.
- Some corners have no camera until you buy one in the shop.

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
- **Break room upgrades** (better couch, soda machine → faster stamina recovery)

Harder groups (braver visitors, faster solvers, bigger groups) arrive as reputation grows.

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
- **Top:** round timer, current room name, **room progress bar** with fill-speed indicator.
- **Center:** CCTV feed (or overview map).
- **Right:** camera list with thumbnails.
- **Bottom:** actor portraits with stamina bars and status (active / tired / on break), action buttons for the selected actor.
- Visitor fear shown as a small icon/bar above each visitor in the feed.

UI rules: large buttons (min ~88 px at 1080p), no hover-only info, Unity **Input System** with pointer + touch bindings, **Canvas Scaler** at 1920×1080 reference, respect safe areas.

---

## 8. Technical showcase (for grading)

1. **CCTV camera system:** multiple cameras rendering to RenderTextures, camera switching, custom URP post effect (grain, scanlines, vignette, tint), plus a Cinemachine overview camera.
2. **NavMesh actor AI:** actors path through rooms and hidden service corridors; off-mesh links for closets and doors; abduction drags a visitor along a path into a dark zone.
3. **Visitor perception and emotion AI:** sight cones (raycast + angle), hearing radius for noise events, a fear model with decay, and a state machine / utility AI (Search, Solve, React, Regroup, Hide, Freeze).
4. **Fear-driven progress system:** the room progress bar is driven directly by the AI's emotional state.
5. **Stamina and autonomous break behavior:** actors decide on their own to return to the break room and play idle activities.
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
      Act1_Shelter.unity  // the game level (all Act I rooms + control room + break room)
      Sandbox_AI.unity    // test scene for AI tuning
    ScriptableObjects/
      Actors/        // ActorDefinition (stats, costume)
      Actions/       // ScareAction assets (ClosetJump, Jumpscare, Grab, StealShoes, Throw, Noise)
      Visitors/      // VisitorArchetype assets
      Rooms/         // RoomDefinition (clues, base rate, next room)
      Upgrades/      Balancing/
    Scripts/
      Core/          // GameManager, RoundManager, RoundTimer, EventBus, SaveSystem
      Rooms/         // RoomController, RoomProgressBar, ClueItem, PuzzleSpot
      Cameras/       // CCTVCamera, CameraSwitcher, OverviewCamera
      Actors/        // ActorController, Stamina, BreakRoomBehavior
      Actions/       // ScareActionBase + one class per action
      Visitors/      // VisitorBrain, FearModel, Perception, GroupCoordinator
      Economy/       // Wallet, Reputation, Shop
      Input/         // InputActions + SelectionController
      UI/            // HUD, ActorBar, CameraPanel, ResultsScreen, ShopUI
    Settings/
      URP/           // PC_High, Mobile_Low
      Input/
  ThirdParty/
```

Recommended packages: **Universal RP**, **Input System**, **Cinemachine**, **AI Navigation**, **TextMeshPro**. Optional: **DOTween**.

Conventions: one MonoBehaviour per file, PascalCase, ScriptableObjects hold data, MonoBehaviours hold behavior. Use **Git + Git LFS** and Unity's `.gitignore`, Asset Serialization set to *Force Text*.

---

## 10. Scope

### MVP (semester goal)

- **Act I only**, with Room 1 (4 paper pieces) fully implemented and the next rooms as placeholders until details are provided
- Room progress bar driven by fear; room transition and reset
- Round timer of 5–10 minutes with win/lose
- **2–3 actors** with stamina, autonomous break room behavior and idle animations
- At least 4 scare actions: closet jump-out, jumpscare, grab & abduct, make noises
- 1–2 visitor archetypes with perception and fear AI
- CCTV cameras + overview map
- Results screen and a simple shop (hire, train, costumes)
- PC build with tap-friendly controls

### Stretch

- Steal shoes and throw object actions
- All Act I rooms with real puzzles
- More visitor archetypes and harder groups
- Mobile (Android) build
- Localization (EN / RO)

### Out of scope (for now)

- Acts II and III, multiplayer, realistic gore.

---

## 11. Milestone plan (suggested, ~14 weeks)

| Week | Milestone | Deliverable |
|---|---|---|
| 1 | Pre-production | This GDD, Act I room details from the developer, floor plan |
| 2 | Project setup | Unity + URP project, Git/LFS, folder structure, Input System |
| 3 | Greybox level | Act I rooms + control room + break room in ProBuilder, NavMesh baked |
| 4 | CCTV system | RenderTexture cameras, camera panel, CCTV post effect, overview map |
| 5 | Room progress | Progress bar, clue items (4 paper pieces), room transition and reset, round timer |
| 6 | Visitor AI v1 | Search, pick up clues, move between rooms |
| 7 | Perception + fear | Sight/hearing, fear model, fear states, fear → progress speed |
| 8 | **Playable prototype** | Full round with 1 actor and 2 actions, placeholder art |
| 9 | Actor actions | Closet jump-out, jumpscare, grab & abduct, noises |
| 10 | Stamina + break room | Stamina, auto-return, idle activities, crew rotation |
| 11 | Tycoon layer | Results, money, reputation, shop, save/load |
| 12 | Art pass | Low-poly models, monster costumes, lighting, audio |
| 13 | Polish + balance | Tuning, UI juice, bug fixing, playtests |
| 14 | Final | PC build, gameplay video, presentation slides |

Buffer tip: if behind after week 8, drop steal shoes / throw object and extra archetypes first.

---

## 12. Art and audio

- **Models:** low-poly, flat or gradient-mapped materials, shared texture atlases.
- **Actors:** staff in exaggerated monster costumes with readable silhouettes; funny idle animations in the break room (soda, cigarette, phone).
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

## 14. Open questions

- Details of every Act I room: clues, puzzles, layout (to be provided).
- Final game title.
- How many actors can be active at once, and how many visitors per group?
- Does scaring visitors too much ever have a downside (e.g. a visitor quits)?
