---
type: step
step: 9
from: "[[Corridor]]"
to: "[[Starting room]]"
through:
rooms: ["[[Corridor]]", "[[Starting room]]"]
mvp: false
actors: [Constantin, hidden actors]
papers: []
handoff: false
status: sandbox
---
# Step 9: Corridor → Starting room

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 08]] · next: [[Step 10]]

## Summary
The chase goes on into Starting room, where hidden actors lie in wait.

**Move:** [[Corridor]] → [[Starting room]]

## Visitors
- They run into Starting room.

## Actors and scares
- [[Characters#Constantin|Constantin]] chases them in.
- The actors hiding in Starting room ambush them.

## GM controls
- **Ambush** (assumption): once the visitors are in the middle of Starting room, the GM can order the hidden actor to jump out. It works once.

## Lights and sound
- No scripted cue.

## Items and papers
- None.

## How it ends
- **Ends when:** the visitors are in Starting room.
- **Progress bar:** none (assumption).
- **Leads to:** [[Step 10]].

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| Fear while chased | 2 per second | `ChaseStageSettings` |
| Time to order the ambush | 5 s, from when the visitors stop | `ChaseStage` in the scene |
| Ambush | +15 fear, 20 stamina | `AmbushSettings` |

## In Unity
- **Scene:** `Sandbox_Step9` only, with capsules. Not in `Act1_Shelter` yet.
- **Scripts:** `ChaseStage` (step 9, with a pause at the end) and `Ambush`. Key J orders the ambush.
- **Sandbox start:** a 2-second wait with 40 fear, visitors in Corridor with Constantin behind them, `Actor_01` hidden in Starting room.
- **Tested in play (2026-12-29):** with and without the ambush. The step lasts about 8.5 s. An order given late in the pause still finishes after the step has ended.
- **Added in the sandbox:** crates by the south wall for the actor to hide behind, and an obstacle where the open Corridor door stands, or everyone runs through the door leaf.
- **For `Act1_Shelter`:** it needs both of those, and `Cam_StartingRoom_01` doesn't show the hiding actor.
- **Left:** sounds, models, the real J button on the CCTV feed.

## Open questions
- Is one hidden actor enough? With Constantin on the chase, the active cap of 2 leaves room for only one.
- Should the ambush be the GM's order (as drafted), or happen by itself?
