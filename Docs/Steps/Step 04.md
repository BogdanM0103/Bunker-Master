---
type: step
step: 4
from: "[[Starting room]]"
to: "[[Corridor]]"
through:
rooms: ["[[Starting room]]", "[[Corridor]]"]
mvp: true
actors: [bucket actor, door bang actor (optional)]
papers: []
handoff: false
status: built
---
# Step 4: Starting room → Corridor

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 03]] · next: [[Step 05]]

## Summary
The visitors leave Starting room through the unlocked door and walk through Corridor to the 3Z door. A short step: the unlocking itself is the end of [[Step 03]].

**Move:** [[Starting room]] → [[Corridor]]

## Visitors
- The door has just been unlocked at the end of [[Step 03]].
- They leave together, walk through Corridor and stop in front of the 3Z door.
- The door to Starting room stays open.

## Actors and scares
- The bucket actor waits in the [[Dark zone]].
- **Caught at the door:** an actor still at the door when it opens is seen. That is a small scare, and he walks back to the [[GM room]].

## GM controls
- The door bang (from [[Step 02]]) can be ordered until the door is unlocked, not after.
- Lights, as always.

## Lights and sound
- No scripted cue. Corridor is lit.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Corridor door key | Carried by a visitor since step 3 | Already used; it stays with the visitor |

## How it ends
- **Ends when:** all visitors are in front of the 3Z door.
- **Progress bar:** none. The step is too short; step 3's bar ends when the door is unlocked.
- **Leads to:** [[Step 05]].

## Numbers
| What | Value | Where to change it |
|---|---|---|
| Walk to the 3Z door | about 8 s | walk speed on the Visitor prefab |
| Caught at the door | +5 fear, within 2.5 m of the door (assumption) | `DoorBangSettings` |

## In Unity
- **Scenes:** `Sandbox_Step4` and `Act1_Shelter`, with capsules.
- **Scripts:** `MoveOnStage` (the walk), `DoorBang` (caught at the door). The unlocking is in `BucketStage`.
- **Sandbox start:** it plays step 3 first, since the unlocking belongs to it. `Actor_01` starts near the bucket and `Actor_02` in Corridor, by the marker that stands in for the GM room.
- **Temporary keys:** B bangs on the door, C changes the camera, L cuts the lights of the room on screen.
- **Left:** a door sound, models, and the real buttons.

## Open questions
- None for now.
