---
type: step
step: 3
from: "[[First bathroom]]"
to: "[[Starting room]]"
through: "[[Unnamed room (north)]]"
rooms: ["[[First bathroom]]", "[[Unnamed room (north)]]", "[[Starting room]]"]
mvp: true
actors: [bucket actor]
papers: []
handoff: true
status: built
---
# Step 3: First bathroom → Starting room

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 02]] · next: [[Step 04]]

## Summary
A bucket crashes down through the hole in the wall. It holds the key to the door between Starting room and Corridor.

**Move:** [[First bathroom]] → [[Starting room]], through [[Unnamed room (north)]]

## Visitors
- They enter First bathroom, and the falling bucket usually scares them.
- One visitor takes the key from the bucket.
- They go back to the door in Starting room, and the visitor with the key unlocks it.
- **Fumbling:** scared visitors can drop the key while unlocking and have to pick it up again. The more scared they are, the more often it happens; calm visitors never drop it.
- If the GM cuts the Starting room lights, the unlocking pauses until they are back.

## Actors and scares
- **Handoff** ([[Story handoffs]]): the bucket actor, in [[Second bathroom]], lowers the bucket when the GM gives the order.
- The bucket comes crashing down on its chain as if a ghost moved it. The visitors never see the actor.
- **If he is late** (he reaches the bucket after the visitors have arrived), he still lowers it, but the scare is weak or fails completely.
- Afterwards he goes through [[Unnamed room (south)]] and the [[Infirmary]] to the [[Dark zone]].
- No other scares in First bathroom during this step for now.

## GM controls
- Send an actor ahead to the [[Dark zone]] (from the start of the game) or the [[Infirmary]] (after step 1), then on to the bucket (from step 2).
- Press the button that lowers the bucket, once the actor is in Second bathroom.
- Order the door bang, until the door is unlocked.
- **If the GM does nothing:** the bucket comes down by itself, with no scare.

## Lights and sound
- No scripted cue.
- The bucket's crash on its chain is the scare.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Two buckets on one chain | Through the hole in the wall: one in First bathroom, one in Second bathroom | Bring the key down |
| Corridor door key | In the bucket | Opens the door from Starting room to Corridor at the end of this step |

## How it ends
- **Ends when:** the door to Corridor is unlocked. It opens and stays open.
- **Progress bar:** fills when the key is taken, brought back to the door and used to unlock it.
- **Leads to:** [[Step 04]].

## Numbers
| What | Value | Where to change it |
|---|---|---|
| Bucket comes down by itself | after 30 s | `BucketHandoffSettings` |
| Crash, actor on time | +20 fear (assumption) | `BucketHandoffSettings` |
| Crash, actor late | +5 fear (assumption) | `BucketHandoffSettings` |
| Taking the key | 4 s when calm | `BucketStageSettings` |
| Unlocking the door | 4 s when calm, slower with fear | `BucketStageSettings` |
| Dropping the key | per second: calm 0%, nervous 7%, scared 14%, terrified 20% (assumption) | `BucketStageSettings` |
| Picking the key up | 1.5 s when calm, slower with fear (assumption) | `BucketStageSettings` |
| Progress bar | 40% taking the key, 30% the way back, 30% unlocking (assumption) | `BucketStageSettings` |
| Walk to the bucket | about 32 s from the GM room, 14 s from the Dark zone, 8 s from the Infirmary | walk speed on the Actor prefab |
| How far the bucket falls | 0.9 m in 0.4 s | `BucketChain` |

## In Unity
- **Scenes:** `Sandbox_Step3` and `Act1_Shelter`, with capsules.
- **In `Act1_Shelter`:** the buckets stay where they were placed, as they hang after the crash. The game raises the key bucket when it starts. `Actor_02` waits in the GM room.
- **Scripts:** `BucketStage` (visitors), `BucketHandoff` (actor and GM orders), `BucketChain`, `KeyItem`, `ActorDispatch` and `ActorPost` (sending actors ahead), `ActorCrew`, `CameraSwitcher`.
- **Sandbox start:** it waits 15 seconds as the end of step 2 (countdown in the overlay), so the GM can send the actor early. Then the visitors walk in. The actors start in the Infirmary, closer than in the real game.
- **Temporary keys:** D sends an actor to the Dark zone, I to the Infirmary (both only in `Act1_Shelter`), N sends the bucket actor, K lowers the bucket, C changes the camera, L cuts the lights of the room on screen (Starting room or First bathroom), F1 shows or hides the overlay.
- **Left:** the crash sound, models, and the real buttons.

## Open questions
- Which character is the bucket actor? See [[Characters]]. Built as any free actor (assumption).
- How much fear does the bucket scare add, on time and late? Built as 20 and 5 (assumption).
- Does lowering the bucket cost stamina? Built as free (assumption).
- Which way should he walk in the end? For now the short way through [[Corridor]]. The real route is the long way (End, Radio, Bars, Level 0, Gates, Infirmary).
