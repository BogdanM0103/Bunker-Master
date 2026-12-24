---
status: current
source: code in Assets/_Project/Scripts and the Inspector wiring in Act1_Shelter
checked: 2026-12-24 (branch actor-back-route, commit 153b642)
---

# Architecture as built

How the game's systems interact at runtime **today**. Every arrow was read from the code. [[Architecture]] shows the planned design, and much of it doesn't exist yet.

- **Game:** BunkerMaster, a reverse-horror management game. You are the Game Master (GM) of an escape room and send actors to scare the visitors, so they don't get out in time.
- **Engine:** Unity 6000.6.11f1, URP.
- **Loop in the code now:** steps 1–5 of Act I play one after another. The GM gives orders with test keys, scares raise the shared fear, and fear slows the visitors' work. Winning and losing aren't built yet.

## Legend

```mermaid
flowchart LR
    a1[Caller] -->|"direct call or reference"| a2[Receiver]
    b1[Publisher] -.->|"event through the EventBus"| b2[Listener]
    c1[Reader] -.->|"shared data, read only"| c2[(Settings asset)]
    d1[A] ==>|"physics (none in the code)"| d2[B]
    linkStyle 1 stroke:#d9480f,stroke-width:2px,stroke-dasharray:9 5
    linkStyle 2 stroke:#1971c2,stroke-width:2px,stroke-dasharray:2 4
    linkStyle 3 stroke-width:5px
```

- An arrow starts at the system that initiates the interaction. A two-headed event arrow means the system both publishes (**out**) and listens (**in**).
- **Green border** = outlives a scene change. Every other box belongs to one scene.
- **No physics:** there are no Rigidbodies, triggers, collision callbacks or physics raycasts, so no diagram has a thick arrow. Characters move on the NavMesh, and `NavMesh.Raycast` in `CharacterMotor` is a NavMesh query.

## 1. System overview

The overview leaves out three groups of arrows to stay readable: what the debug overlay reads (section 2.3), the GM orders' calls to movement and props (2.1; movement is reached through the actor), and step 1 marking its actor as busy (2.2).

![[architecture-overview.png]]

> [!note]- Mermaid source of this picture (edit here, then export the picture again)
> It is embedded as a picture because older Mermaid versions, such as the one in Obsidian, may draw it with more crossing lines.
>
> ```mermaid
> %%{init: {"look": "classic", "flowchart": {"wrappingWidth": 330, "nodeSpacing": 45, "rankSpacing": 60}}}%%
> flowchart TB
>     subgraph INPUT["INPUT"]
>         KEYS["<b>GM test keys</b><br/>GMTestKeys<br/><i>Turns key presses into GM orders</i>"]
>     end
>     subgraph GAME["GAMEPLAY"]
>         ORD["<b>GM orders</b><br/>ActorDispatch, BucketHandoff,<br/>DoorBang, WheelchairPush<br/><i>Checks an order and runs it</i>"]
>         STORY["<b>Story steps 1–5</b><br/>OpeningSequence, PaperStage, PaperSearch,<br/>BucketStage, MoveOnStage, InfirmaryStage,<br/>StageProgress, StageWork<br/><i>Moves the visitors, fills the progress bar</i>"]
>     end
>     subgraph PRES["PRESENTATION"]
>         CAM["<b>CCTV cameras</b><br/>CameraSwitcher<br/><i>Shows one room camera at a time</i>"]
>         UI["<b>Debug overlay</b><br/>DebugOverlay<br/><i>Shows step, fear, timer and orders</i>"]
>     end
>     subgraph AUDIO["PRESENTATION (audio)"]
>         SPK["<b>Speaker</b><br/>AudioSource<br/><i>Countdown voice (no clips yet)</i>"]
>     end
>     subgraph WORLD["WORLD / AI"]
>         ACT["<b>Actors</b><br/>Actor, ActorCrew, ActorPost, StaminaModel<br/><i>Who is free, where, and how tired</i>"]
>         MOVE["<b>Character movement</b><br/>CharacterMotor, CharacterWalk<br/><i>Walks visitors and actors</i>"]
>         PROPS["<b>Doors and props</b><br/>LockedDoor, BucketChain, KeyItem,<br/>Lever, ClueItem, Wheelchair<br/><i>Objects that open, fall or roll</i>"]
>         LIGHT["<b>Room lights</b><br/>RoomLights, StrobePattern<br/><i>On, off, strobe, 5 s cut</i>"]
>         NAV["<b>Unity NavMesh</b><br/>NavMeshAgent, NavMeshObstacle<br/><i>Finds paths</i>"]
>         FEAR["<b>Visitor fear</b><br/>VisitorFearMeter, FearModel<br/><i>The one shared fear value</i>"]
>     end
>     subgraph CORE["CORE / DATA"]
>         BUS(["<b>EventBus</b><br/>static class<br/><i>Delivers typed events</i>"])
>         SESS["<b>Game session</b><br/>GameSession, GameTimer<br/><i>Counts the game time down</i>"]
>         DATA[("<b>Settings assets</b><br/>9 ScriptableObject types<br/><i>Tuning numbers</i>")]
>     end
>     KEYS -->|"Order(), Send(), Lower()"| ORD
>     KEYS -->|"Cut()"| LIGHT
>     KEYS -->|"ShowNext()"| CAM
>     ORD -->|"NearestFree(), GoWaitAt(post), TrySpend(cost)"| ACT
>     ACT -->|"WalkTo(spot), SetAreaAllowed()"| MOVE
>     STORY -->|"WalkTo(), RunTo(), SetAreaAllowed()"| MOVE
>     STORY -->|"TryOpen(), Pull(), GiveTo(visitor)"| PROPS
>     STORY -->|"TurnOff(), StartStrobe(), reads IsOn"| LIGHT
>     STORY -->|"PlayOneShot(clip)"| SPK
>     STORY -->|"reads Value for work speed"| FEAR
>     MOVE -->|"SetDestination(), areaMask"| NAV
>     PROPS -->|"door obstacle on / off"| NAV
>     ORD <-.->|"out: ScareEvent<br/>in: StageStarted, StageCompleted,<br/>VisitorsReachedMiddle"| BUS
>     STORY <-.->|"out: StageStarted, StageCompleted, ScareEvent,<br/>ClueFound, CountdownTicked, VisitorsReachedMiddle<br/>in: StageStarted"| BUS
>     BUS -.->|"ScareEvent(position, strength)"| FEAR
>     BUS -.->|"StageStarted(2)"| SESS
>     BUS -.->|"StageStarted, CountdownTicked"| UI
>     GAME -.->|"8 settings types"| DATA
>     SESS -.->|"GameSettings"| DATA
>     linkStyle 12,13,14,15,16 stroke:#d9480f,stroke-width:2px,stroke-dasharray:9 5
>     linkStyle 17,18 stroke:#1971c2,stroke-width:2px,stroke-dasharray:2 4
>     classDef persists stroke:#2f9e44,stroke-width:4px
>     class BUS,DATA persists
> ```

## 2. Subsystems

### 2.1 GM orders

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 330}}}%%
flowchart LR
    KEYS["<b>GMTestKeys</b><br/><i>B, N, K, W, D, I</i>"]
    subgraph ORD["GM orders"]
        BUCK["<b>BucketHandoff</b><br/><i>Actor lowers the key bucket</i>"]
        DIS["<b>ActorDispatch</b><br/><i>Sends an actor ahead to wait</i>"]
        BANG["<b>DoorBang</b><br/><i>Actor bangs on the Corridor door</i>"]
        CHAIR["<b>WheelchairPush</b><br/><i>Actor pushes the wheelchair</i>"]
    end
    CHAIN["<b>BucketChain</b><br/><i>The falling bucket</i>"]
    ACT["<b>Actor</b>, ActorCrew, StaminaModel<br/><i>Picks the nearest free actor, tracks his state</i>"]
    MOTOR["<b>CharacterMotor</b><br/><i>Walks on the NavMesh</i>"]
    WC["<b>Wheelchair</b><br/><i>Rolls once</i>"]
    KEYS -->|"Order(), Send(), Lower()"| ORD
    BUCK -->|"Drop()"| CHAIN
    BUCK -->|"IsBusy, WalkTo(spot)"| ACT
    DIS -->|"GoWaitAt(post, spot)"| ACT
    BANG -->|"IsBusy, TrySpend(cost), WalkTo(spot)"| ACT
    CHAIR -->|"IsBusy, TrySpend(cost), WalkTo(spot)"| ACT
    CHAIR -->|"TryClaim(), Roll(target, speed)"| WC
    ACT -->|"WalkTo(spot), SetAreaAllowed()"| MOTOR
```

All four orders pick their actor with `ActorCrew.NearestFree()`. `WalkTo(spot)` is called through `actor.Motor`, so the orders depend on `CharacterMotor` too. DoorBang, BucketHandoff and WheelchairPush also set the actor's `Post`.

| Order | Listens to | Publishes | Settings asset |
|---|---|---|---|
| ActorDispatch | `StageStarted` | – | – |
| DoorBang | `StageStarted`, `StageCompleted` | `ScareEvent` (bang, caught at the door) | DoorBangSettings |
| BucketHandoff | `StageStarted` | `ScareEvent` (bucket crash) | BucketHandoffSettings |
| WheelchairPush | `VisitorsReachedMiddle`, `StageCompleted` | `ScareEvent` (wheelchair stops) | WheelchairPushSettings |

### 2.2 Story steps

Each step waits for its own `StageStarted` number and publishes the next one. There is no central stage controller.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 330}}}%%
flowchart TB
    S1["<b>Step 1</b> OpeningSequence<br/><i>Entry, countdown, strobe scare</i>"]
    S2["<b>Step 2</b> PaperStage + PaperSearch<br/><i>Find 4 pieces, read, pull the lever</i>"]
    S3["<b>Step 3</b> BucketStage<br/><i>Take the key, unlock the door</i>"]
    S4["<b>Step 4</b> MoveOnStage<br/><i>Walk to the 3Z door</i>"]
    S5["<b>Step 5</b> InfirmaryStage<br/><i>Bangs, run to the Infirmary</i>"]
    S6["<b>Nobody listens</b><br/><i>Step 6 isn't built</i>"]
    S1 -.->|"StageStarted(2)"| S2
    S2 -.->|"StageStarted(3)"| S3
    S3 -.->|"StageStarted(4)"| S4
    S4 -.->|"StageStarted(5)"| S5
    S5 -.->|"StageStarted(6)"| S6
    linkStyle 0,1,2,3,4 stroke:#d9480f,stroke-width:2px,stroke-dasharray:9 5
```

| Step script | Calls directly | Publishes, besides `StageStarted(next)` | Settings asset |
|---|---|---|---|
| OpeningSequence | CharacterMotor, LockedDoor, RoomLights, Speaker, `Actor.IsBusy` | `CountdownTicked`, `ScareEvent` | OpeningSettings |
| PaperStage | CharacterMotor, PaperSearch, Lever, RoomLights (`IsOn`), VisitorFearMeter (`Value`), ClueItem | `StageCompleted(2)` | PaperStageSettings |
| PaperSearch | CharacterMotor, ClueItem, VisitorFearMeter (`Value`) | `ClueFound` | PaperSearchSettings |
| BucketStage | CharacterMotor, BucketChain (`IsDown`), KeyItem, LockedDoor, RoomLights (`IsOn`), VisitorFearMeter (`Value`) | `StageCompleted(3)` | BucketStageSettings |
| MoveOnStage | CharacterMotor | `StageCompleted(4)` | – |
| InfirmaryStage | CharacterMotor, LockedDoor, Wheelchair (`IsClaimed`, `HasStopped`) | `ScareEvent`, `VisitorsReachedMiddle(5)`, `StageCompleted(5)` | InfirmaryStageSettings |

`StepStarter` replaces the previous steps in the sandbox scenes only. It publishes `ScareEvent` and `StageStarted`.

### 2.3 Debug overlay

The overlay only reads. It never changes the game.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 330}}}%%
flowchart LR
    BUS(["<b>EventBus</b>"])
    UI["<b>DebugOverlay</b>"]
    STORY["<b>Story steps 1–5</b>"]
    ORD["<b>GM orders</b> (all 4)"]
    ACT["<b>Actor</b>"]
    FEAR["<b>VisitorFearMeter</b>"]
    SESS["<b>GameSession</b>"]
    CAM["<b>CameraSwitcher</b>"]
    BUS -.->|"StageStarted(step), CountdownTicked(number)"| UI
    UI -->|"reads Beat, Progress, StatusOf(visitor)"| STORY
    UI -->|"reads CanOrder, CanSend(), State"| ORD
    UI -->|"reads Stamina, IsBusy, Post"| ACT
    UI -->|"reads Value, State"| FEAR
    UI -->|"reads Timer.Remaining"| SESS
    UI -->|"reads Current"| CAM
    linkStyle 0 stroke:#d9480f,stroke-width:2px,stroke-dasharray:9 5
    classDef persists stroke:#2f9e44,stroke-width:4px
    class BUS persists
```

### 2.4 Every event on the bus

| Event | Published by | Heard by |
|---|---|---|
| `StageStarted(step)` | OpeningSequence, PaperStage, BucketStage, MoveOnStage, InfirmaryStage, StepStarter | Steps 2–5, ActorDispatch, BucketHandoff, DoorBang, GameSession, DebugOverlay |
| `StageCompleted(step)` | PaperStage, BucketStage, MoveOnStage, InfirmaryStage | DoorBang, WheelchairPush |
| `ScareEvent(position, strength)` | OpeningSequence, InfirmaryStage, DoorBang, BucketHandoff, WheelchairPush, StepStarter | VisitorFearMeter (uses only the strength) |
| `VisitorsReachedMiddle(step)` | InfirmaryStage | WheelchairPush |
| `CountdownTicked(number)` | OpeningSequence | DebugOverlay |
| `ClueFound(found, total)` | PaperSearch | **Nobody yet** |

## 3. What persists between scenes

| Lifetime | What |
|---|---|
| Whole run | `EventBus`: a static class, cleared when Play mode starts. Listeners remove themselves in `OnDisable`. |
| On disk, shared by scenes | The settings assets. Nothing writes to them at runtime. |
| One scene | Everything else. In `Act1_Shelter`, 15 scripts sit on one `_Managers` object: the steps, orders, fear, session, cameras, keys and overlay. Actors, visitors, doors, props and lights are their own objects. |

Nothing uses `DontDestroyOnLoad`, and no code loads a scene. `Act1_Shelter` is the only scene in the build. The `Boot` and `MainMenu` scenes from the GDD don't exist yet.

## 4. Sequence: the GM lowers the bucket (step 3)

This moment shows the core idea: an order becomes a scare, and the scare slows the visitors. It starts with the actor already at the bucket.

```mermaid
sequenceDiagram
    actor GM
    participant K as GMTestKeys
    participant H as BucketHandoff
    participant C as BucketChain
    participant B as EventBus
    participant F as VisitorFearMeter
    participant S as BucketStage
    participant D as LockedDoor
    participant X as DoorBang
    participant M as MoveOnStage

    GM->>K: presses K
    K->>H: Lower()
    Note over H: only if CanLower is true
    H->>C: Drop()
    Note over C: falls for 0.4 s, then IsDown = true
    par the scare
        H--)B: ScareEvent(position, 20 on time or 5 late)
        B--)F: ScareEvent
        F->>F: FearModel.Add(strength)
    and the visitors, once all have walked in
        S->>C: reads IsDown every frame
        S->>S: the nearest visitor walks to the bucket
    end
    loop until the key is taken, then again until the door is unlocked
        S->>F: reads Value
        S->>S: Work(task, time × SearchEfficiency(fear))
    end
    Note over S: more fear means slower work and more dropped keys
    S->>D: Unlock(), TryOpen()
    S--)B: StageCompleted(3)
    B--)X: StageCompleted(3)
    Note over X: door bangs end, an actor at the door is caught
    S--)B: StageStarted(4)
    B--)M: StageStarted(4)
    M->>M: the visitors walk through Corridor
```

If nobody lowers the bucket, `BucketHandoff` calls `Drop()` by itself 30 seconds into step 3 and publishes no `ScareEvent`. Other `StageStarted(4)` listeners are left out; see 2.4.

## 5. Problems and suggested fixes

### Circular dependencies

**None between namespaces.** Core and Cameras depend on no other game namespace. Rooms, Visitors and Actors use Core. Actions and Story build on those, and UI sits on top. This matches the GDD's one-way rule (§9.1, rule 3).

There is one **runtime** loop between two systems that don't reference each other: `InfirmaryStage` publishes `VisitorsReachedMiddle`, `WheelchairPush` claims the wheelchair, and `InfirmaryStage` then waits for that same wheelchair to stop. It works, and it is safe because the actor's walk has a timeout. No fix needed now.

### Tight coupling

| # | Problem | Where | Suggested fix |
|---|---|---|---|
| 1 | **Step order is spread over many scripts.** Each step publishes `Step + 1`, and other classes hard-code step numbers. Inserting or reordering a step means editing several files. | All step scripts, `BucketHandoff`, `WheelchairPush`, `GameSession`, `DebugOverlay` | Add the planned `StageController`. Steps publish only `StageCompleted`; the controller decides what starts next. Step 2 needs care: it publishes `StageCompleted(2)` before the visitors leave the room. |
| 2 | **The crew list is copied into four scripts, and its order matters.** An actor's index picks his waiting spot, so lists in different orders could send two actors to one spot. All four match today. | `ActorDispatch`, `DoorBang`, `BucketHandoff`, `WheelchairPush` | One scene component that owns the actor list and gives out waiting spots. Do the same for the visitor list, which is copied into five step scripts. |
| 3 | **Anyone can change an actor's state.** `IsBusy` and `Post` have public setters, and setting `IsBusy` also clears `Post` and changes his NavMesh areas. The order of the two lines matters. | `Actor`, set from the orders and `OpeningSequence` | Replace the setters with `BeginOrder()` and `EndOrder(ActorPost post = null)`. |
| 4 | **Three step scripts reference the fear meter's concrete class.** They only need one number. | `PaperStage`, `PaperSearch`, `BucketStage` | Acceptable for now. If a second source of work speed appears, pass a small interface instead. |

### Classes that are growing too large

| Class | Why | Suggested fix |
|---|---|---|
| `DebugOverlay` | The closest to a god class: 13 references to game scripts and an `if` chain with one branch per step. Every new step or order adds more. | Let steps share an interface (step number, status text, progress) and orders share another (label, `CanOrder`, `Order()`). The overlay then loops over two lists, and `GMTestKeys` can use the same order list. |
| `OpeningSequence` | 231 lines that handle visitors, the actor, two doors, lights, sound and the trip back to the GM room. | Leave it: it is one linear script and easy to follow. Move the return to the GM room out when the hidden passage is built. |

The door-shaking code is duplicated in `DoorBang.Knock` and `InfirmaryStage.Bang`. One small `DoorShake` helper in Rooms would replace both.

### Loose ends

- The timer reaches zero and nothing happens: only tests read `GameTimer.IsOver`.
- `ScareEvent.Position` is sent but never read, until `Perception` exists.
- `StageStarted(6)` has no step to start, so the game stops after step 5.

**Fix first:** the shared crew list (2) and the overlay's interfaces, before step 6 adds more actors and orders. The `StageController` (1) can follow.
