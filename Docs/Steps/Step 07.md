---
type: step
step: 7
from: "[[Second bathroom]]"
to: "[[Infirmary]]"
through: "[[Unnamed room (south)]]"
rooms: ["[[Second bathroom]]", "[[Unnamed room (south)]]", "[[Infirmary]]"]
mvp: true
actors: [Constantin, other actors]
papers: [Chest paper]
handoff: false
status: sandbox
---
# Step 7: Second bathroom → Infirmary

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 06]] · next: [[Step 08]]

## Summary
The visitors find the plastic tag and the chest paper, and light guides them back to the Infirmary.

**Move:** [[Second bathroom]] → [[Infirmary]], through [[Unnamed room (south)]]

## Visitors
- They find a plastic tag in a bucket in the top-left corner.
- They find a paper that sends them back to [[First bathroom]] and holds the information for the chest lock.
- They follow the light back to the Infirmary.

## Actors and scares
- [[Characters#Constantin|Constantin]] waits in the [[Dark zone]].
- The other actors stay hidden in [[Starting room]].

## GM controls
- Nothing specific to this step.

## Lights and sound
- Light guides the visitors back to the Infirmary ([[Lights]]).

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Plastic tag | Bucket in the top-left corner of Second bathroom | Traded for the Tunnel key at [[Step 18]] |
| Chest paper | Second bathroom | Opens the chest at [[Step 10]] ([[Papers]]) |

## How it ends
- **Ends when:** the visitors are back in the Infirmary.
- **Progress bar** (assumption): 35% for the tag, 35% for the paper, 30% for reading. It is full before they leave.
- **Leads to:** [[Step 08]]. This is the last step of the MVP.

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| Finding the tag, finding the paper | 8 s and 6 s when calm | `TagStageSettings` |
| Reading the paper | 8 s when calm | `TagStageSettings` |
| Darkness before the light shows the way | 1.5 s | `TagStageSettings` |
| The Infirmary lights up | when the first visitor is 2.5 m from its doorway | `TagStageSettings` |

## In Unity
- **Scene:** `Sandbox_Step7` only, with capsules. Not in `Act1_Shelter` yet.
- **Scripts:** `TagStage` (the visitors and the light path), `ActorsTakePlaces` (Constantin to the Dark zone, `Actor_01` to Starting room).
- **Sandbox start:** a 3-second wait with 30 fear, visitors in Second bathroom, both actors by the staff door.
- **Temporary keys:** C changes the camera, L cuts the lights of the room on screen.
- **Tested in play (2026-12-29):** 38 s without a light cut, 43 s with one. A cut in the passage doesn't stop anyone. Both actors are in place about 14 s after the step starts, before the visitors come back.
- **Assumptions:**
  - The tag is in a separate bucket, not the one on the step 3 chain. The paper lies on a sink.
  - One visitor looks for the tag and one for the paper, at the same time. The other two wait.
  - All three rooms on the way go dark, then the unnamed room lights up, then the Infirmary. The visitors never stop in the unnamed room.
- **For `Act1_Shelter`:** Second bathroom and Unnamed room (south) have no lights of their own there yet. The lamps need shadows, or light from the next room shines through the walls.
- **Left:** `Cam_Infirmary` doesn't show the doorway the visitors come in by, sounds, models. Nothing scares the visitors in this step.

## Open questions
- Constantin can be seen on `Cam_Infirmary` while he waits in the dark zone. Is that fine for the GM, or should he stand deeper in the dark?
- Is the bucket with the plastic tag the Second bathroom end of the step 3 chain, or a separate bucket?
- Real wording of the chest paper (placeholder in [[Papers]]).
