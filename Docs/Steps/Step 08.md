---
type: step
step: 8
from: "[[Infirmary]]"
to: "[[Corridor]]"
through:
rooms: ["[[Infirmary]]", "[[Corridor]]"]
mvp: false
actors: [Constantin]
papers: []
handoff: false
status: sandbox
---
# Step 8: Infirmary → Corridor

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 07]] · next: [[Step 09]]

## Summary
Constantin jumps out of the dark zone with his shovel and chases the visitors into Corridor.

**Move:** [[Infirmary]] → [[Corridor]]

## Visitors
- They run from Constantin to Corridor.

## Actors and scares
- [[Characters#Constantin|Constantin]] jumps out of the [[Dark zone]] with his shovel and chases them (Chase action).
- Other actors are still hidden in [[Starting room]].

## GM controls
- **Jump-out:** the GM orders Constantin to jump out of the Dark zone (key H in the sandbox). If the GM doesn't, he jumps out by himself after 30 s (assumption).

## Lights and sound
- No scripted cue.

## Items and papers
- None.

## How it ends
- **Ends when:** the visitors are in Corridor.
- **Progress bar:** none (assumption). While chased, the visitors run instead of searching.
- **Leads to:** [[Step 09]].

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| He jumps out by himself after | 30 s without an order | `ChaseStageSettings` |
| Jump-out | +20 fear | `ChaseStageSettings` |
| Chase | +2 fear per second | `ChaseStageSettings` |
| Head start of the visitors | 0.8 s | `ChaseStageSettings` |

## In Unity
- **Scene:** `Sandbox_Step8` only, with capsules. Not in `Act1_Shelter` yet.
- **Script:** `ChaseStage`, one per chase step.
- **Sandbox start:** a 3-second wait with 20 fear, visitors in the middle of the Infirmary, Constantin in the Dark zone, `Actor_01` hidden in Starting room.
- **Tested in play (2026-12-29):** with the order (key H) and without it. The step lasts about 6 s from the order. Constantin runs as fast as the visitors, so he never catches them.
- **Assumption:** the chase costs him no stamina.
- **For `Act1_Shelter`:** the wheelchair from step 5 needs a NavMesh Obstacle, or he runs through it.
- **Left:** the visitors don't turn towards him, sounds, models.

## Open questions
- None for now.
