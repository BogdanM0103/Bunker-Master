---
status: draft
source: CLAUDE.md §9.1 (Code architecture)
---

# Architecture

Diagrams for the code architecture rules in the GDD (`CLAUDE.md` §9.1). If anything here disagrees with the GDD, the GDD wins.

Legend: solid arrow = "uses / depends on", dashed arrow = "event through the EventBus".

---

## 1. System map: who talks to whom

Rules 2, 3, 8 and 9. Dependencies point one way only. Gameplay systems never call each other directly; they publish and listen to events on the `EventBus`. The UI only listens and reads.

```mermaid
flowchart TB
    subgraph RT["BunkerMaster.Runtime"]
        direction TB

        subgraph IN["Input"]
            SEL["SelectionController"]
        end

        CMD["ActorCommand / HandoffCommand"]

        subgraph GAME["Gameplay systems"]
            direction LR
            subgraph BOOT["Managers (Boot scene)"]
                GM["GameManager"]
                RM["GameSession"]
                RTM["GameTimer"]
            end
            subgraph ACT["Actors + Actions"]
                AC["ActorController"]
                ST["Stamina"]
                BR["GMRoomBehavior"]
                SA["ScareActionBase + subclasses"]
            end
            subgraph VIS["Visitors"]
                PER["Perception"]
                FM["FearModel"]
                VB["VisitorBrain"]
                GC["VisitorCoordinator"]
            end
            subgraph ROOM["Rooms / Stages"]
                SC["StageController"]
                SPB["StageProgressBar"]
                PZ["ClueItem / PuzzleSpot / LockedDoor / KeyItem"]
            end
            subgraph STORY["Story"]
                HR["HandoffRequest"]
                LC["LightCues"]
            end
            subgraph ECO["Economy"]
                RES["ResultsTracker"]
                WAL["Wallet / Reputation / Shop"]
            end
        end

        subgraph UI["UI (listens and reads only)"]
            HUD["HUD / ActorBar / CameraPanel / ResultsScreen / ShopUI"]
        end

        subgraph CORE["Core (knows nothing about the game)"]
            BUS(("EventBus"))
            SAVE["SaveSystem"]
        end
    end

    subgraph DATA["ScriptableObjects (read-only at runtime)"]
        SO["ActorDefinition · ScareAction · VisitorArchetype · StageDefinition · RoomDefinition · Upgrades · Balancing"]
    end

    TESTS["BunkerMaster.Tests (EditMode)"]
    EDITOR["BunkerMaster.Editor"]

    SEL --> CMD
    HUD -- "action buttons" --> CMD
    CMD --> AC
    AC --> SA
    AC --> ST

    GAME --> BUS
    UI --> BUS
    GAME --> SO
    VIS -.->|"ScareEvent / NoiseEvent"| BUS
    ROOM -.->|"ClueFound / StageCompleted"| BUS
    STORY -.->|"HandoffRequested"| BUS
    ACT -.->|"ActorExhausted"| BUS
    ECO -.->|"GameEnded"| BUS

    TESTS --> RT
    EDITOR --> RT
```

---

## 2. One scare, end to end

Rules 2, 5 and 6. The GM's click becomes a command, the action publishes one `ScareEvent`, and every interested system reacts on its own. The actor knows none of the listeners.

```mermaid
sequenceDiagram
    actor GM as GM (mouse / touch)
    participant SEL as SelectionController
    participant AC as ActorController
    participant CJ as ClosetJump (ScareActionBase)
    participant BUS as EventBus
    participant PER as Perception
    participant FM as FearModel
    participant VB as VisitorBrain
    participant SPB as StageProgressBar
    participant RES as ResultsTracker
    participant HUD as HUD

    GM->>SEL: select actor, action, target
    SEL->>AC: ActorCommand(actor, ClosetJump, closet)
    AC->>CJ: CanExecute(actor, target)?
    CJ-->>AC: yes (stamina and cooldown OK)
    AC->>CJ: Execute(actor, target)
    CJ->>BUS: publish ScareEvent(position, strength)
    par listeners react independently
        BUS-->>PER: ScareEvent
        PER->>FM: visitors who noticed it
        FM->>VB: fear rises, state check
        VB->>VB: switch to React
    and
        BUS-->>RES: ScareEvent (combo count)
    and
        BUS-->>HUD: ScareEvent (flash)
    end
    SPB->>FM: read the visitor fear meter each tick
    SPB->>SPB: fill slows (searchEfficiency)
```

---

## 3. AI state machines

Rule 4. Each state is a small plain C# class with `Enter / Tick / Exit`. Fear thresholds come from GDD §6.2, stamina behavior from §6.4.

### Visitor (VisitorBrain)

```mermaid
stateDiagram-v2
    [*] --> Search
    Search --> Solve: clue complete, at puzzle spot
    Solve --> Search: stage complete, next stage
    Search --> React: ScareEvent noticed
    Solve --> React: ScareEvent noticed
    React --> Search: fear < 50
    React --> Regroup: fear 50–75
    React --> Hide: fear > 75
    React --> Freeze: fear > 75
    Regroup --> Search: back together, fear falls
    Hide --> Regroup: fear falls below 75
    Freeze --> Regroup: fear falls below 75
    Search --> FollowLight: light cue (§6.8)
    FollowLight --> Search: reached lit room
```

### Actor (ActorController)

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Moving: ActorCommand received
    Moving --> Hiding: target is a hiding spot
    Moving --> Performing: at target
    Hiding --> Performing: visitor close
    Performing --> Idle: action done, stamina > 0
    Performing --> Exhausted: stamina = 0
    Idle --> Exhausted: GM sends on break
    Exhausted --> OnBreak: walks to the GM room
    OnBreak --> Idle: stamina recovered
```

---

## 4. Data vs. state, and the scare action strategy

Rules 1, 6 and 7, plus SOLID. ScriptableObjects hold the tunable data. Plain C# objects hold what changes during a game. Each scare action is one subclass, so a new action never changes existing code. Pure math lives in plain classes that the Tests assembly covers.

```mermaid
classDiagram
    direction LR

    class ActorDefinition {
        <<ScriptableObject>>
        maxStamina
        recoveryPerSecond
        costume
    }
    class ActorState {
        <<plain C#>>
        currentStamina
        cooldowns
    }
    class ScareAction {
        <<ScriptableObject>>
        staminaCost
        cooldown
        fearAmount
        bestConditions
    }
    class ActorCommand {
        actor
        action
        target
    }
    class ScareActionBase {
        <<abstract>>
        CanExecute(actor, target) bool
        Execute(actor, target)
    }
    class ClosetJump
    class Jumpscare
    class Grab
    class Noise
    class StealShoes
    class Throw

    class IScareable {
        <<interface>>
    }
    class IStaminaUser {
        <<interface>>
    }
    class IInteractable {
        <<interface>>
    }

    class FearModel {
        <<pure logic, tested>>
        searchEfficiency(fear) float
    }

    ActorDefinition ..> ActorState : initial values
    ActorCommand --> ScareActionBase : runs
    ScareActionBase --> ScareAction : reads data
    ScareActionBase <|-- ClosetJump
    ScareActionBase <|-- Jumpscare
    ScareActionBase <|-- Grab
    ScareActionBase <|-- Noise
    Grab <|-- StealShoes
    ScareActionBase <|-- Throw
    ScareActionBase ..> IScareable : targets
    ScareActionBase ..> IStaminaUser : spends stamina
    IInteractable <.. ActorCommand : clue, puzzle spot, door
```

In code, visitors implement `IScareable`, actors implement `IStaminaUser`, and clues, puzzle spots and doors implement `IInteractable`. StealShoes and Throw are stretch goals (§10).
