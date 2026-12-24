---
type: step
step: 1
from: "[[Welcome area]]"
to: "[[Starting room]]"
through: "[[Corridor]]"
rooms: ["[[Welcome area]]", "[[Corridor]]", "[[Starting room]]"]
mvp: true
actors: [step 1 actor]
papers: []
handoff: false
status: built
---
# Step 1: Welcome area → Starting room

Part of [[Steps Overview]] · map: [[Act I level map]] · next: [[Step 02]]

## Summary
The automatic opening: the blindfolded visitors are led in, a speaker counts down, an actor scares them under a strobe and vanishes through the closet.

**Move:** [[Welcome area]] → [[Starting room]], through [[Corridor]]

## Visitors
- **Entry:** they walk in blindfolded, in single file, through the staff door and [[Corridor]].
- **Line-up:** they stop against the bottom wall. The opening to [[Unnamed room (north)]] is in the middle of that wall, so two visitors stand on each side of it.
- **Countdown:** they wait, still blindfolded.
- **Zero:** they untie their blindfolds and see the actor in flashes.
- They already have their role papers ([[Roles]]), handed out off camera before the game starts.

## Actors and scares
- He walks in with them, locks himself in and locks the door to Corridor.
- He waits in front of the closet (top-left corner) during the countdown.
- At zero he runs at the visitors and scares them. This raises the [[Visitor fear meter]] and costs **no stamina**.
- He slips into the closet in the dark. It closes behind him, and he returns to the [[GM room]] through the hidden passage.
- He uses one of the 2 active slots until he is back in the GM room.

## GM controls
- The GM picks the actor: any basic actor, not a fixed character. Everything else is automatic.
- Send the **second actor** to the [[Dark zone]] to wait, ready for the bucket at [[Step 03]]. He takes the back way, about a minute (see [[Actor#Sending actors ahead]]).

## Lights and sound
- **Entry and line-up:** on.
- **Countdown:** off. A speaker near the closet announces 5, 4, 3, 2, 1.
- **Zero:** a strobe in the middle of the ceiling for 3–4 seconds. It needs a photosensitivity warning and a softer option.
- **Exit:** off, then back on automatically once he is in the closet.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Closet | Top-left corner, about 1.5 × 1.5 m | The actor's way out. Visitors can't use it |
| Door to Corridor | Right wall, a single door about 1.5 m wide | Locked behind the visitors until step 4 |
| Speaker | Near the closet | Announces the countdown |
| Strobe light | Middle of the ceiling | The scare at zero |

## How it ends
- **Ends when:** the closet has shut behind the actor and the lights are back on.
- **Progress bar:** none. The bar and the game timer start with step 2.
- **Leads to:** [[Step 02]], which starts by itself.

## Numbers
| What                       | Value                                                                                               | Where to change it                |
| -------------------------- | --------------------------------------------------------------------------------------------------- | --------------------------------- |
| Countdown                  | from 5, one number per second                                                                       | `OpeningSettings`                 |
| Strobe                     | 4 s, white, hard on/off 2 times a second (Reduce Flashing off; ticking it gives slow fades instead) | `OpeningSettings`                 |
| Fear from the scare        | 30                                                                                                  | `OpeningSettings`                 |
| Time in the hidden passage | 12 s                                                                                                | `OpeningSettings`                 |
| Fear drain                 | 0.3 per second, after a 3 s delay                                                                   | `VisitorFearMeter` on `_Managers` |

## In Unity
- **Scenes:** `Sandbox_Step1` and `Act1_Shelter`, with capsules.
- **Scripts:** `OpeningSequence`, `OpeningSettings`, `RoomLights`, `LockedDoor`.
- **Setup checklist and positions:** [[Step 1 scene setup]].
- **Left:** voice clips, models and animations, the hidden passage, and the GM's choice of actor.

## Open questions
- Is the welcome briefing played in the game, or does the game start in [[Starting room]]?
