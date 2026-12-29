---
type: step
step: 10
from: "[[Starting room]]"
to: "[[First bathroom]]"
through: "[[Unnamed room (north)]]"
rooms: ["[[Starting room]]", "[[Unnamed room (north)]]", "[[First bathroom]]"]
mvp: false
actors: [Constantin, hidden actors]
papers: []
handoff: false
status: sandbox
---
# Step 10: Starting room → First bathroom

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 09]] · next: [[Step 11]]

## Summary
Constantin chases the visitors into First bathroom, where they open the chest. He returns with an ice axe and vanishes when the GM cuts the lights.

**Move:** [[Starting room]] → [[First bathroom]], through [[Unnamed room (north)]]

## Visitors
- They run into First bathroom.
- They break the lock on the chest using the paper from [[Step 07]] and take the vault key.

## Actors and scares
- [[Characters#Constantin|Constantin]] chases them in, goes back to the [[GM room]], picks up an **ice axe** and returns to swing at them.
- He slips out in the dark and goes back to the GM room.
- If the GM doesn't cut the lights, he walks out in plain sight. There is no extra scare: the visitors laugh or cringe.
- The actors hiding in Starting room also go back to the GM room.

## GM controls
- Cut the lights in First bathroom as Constantin swings, then turn them back on so he seems to have vanished.

## Lights and sound
- The GM light cut in First bathroom ([[Lights]]).

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Chest | First bathroom | Holds the vault key; placeholder code 417 |
| Vault key | In the chest | Opens the vault at [[Step 11]] |

## How it ends
- **Ends when:** the chest is open and the visitors have the vault key.
- **Progress bar** (assumption): 50% for working out the code, 50% for opening the lock.
- **Leads to:** [[Step 11]].

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| Working out the code, opening the lock | 12 s each when calm | `ChestStageSettings` |
| Ice axe swing | +25 fear | `AxeSwingSettings` |
| Time to cut the lights | 5 s, from the first swing | `AxeSwingSettings` |
| He seems to have vanished | +10 fear, when the lights come back | `AxeSwingSettings` |

## In Unity
- **Scene:** `Sandbox_Step10` only, with capsules. Not in `Act1_Shelter` yet.
- **Scripts:** `ChestStage` (visitors), `AxeSwing` (Constantin), `ItemBox` (the chest). Key L cuts the lights on screen.
- **Sandbox start:** a 2-second wait with 45 fear, everyone in Starting room. The GM room stand-in is the north end of Corridor.
- **Tested in play (2026-12-29):** about 74 s with the light cut and 65 s without. Without it, the visitors show "Laugh" or "Cringe" while he walks out, and fear doesn't rise. After the cut he is out of the room in 1 s, and the lights come back at 5 s. If the chest is open first, he turns around.
- **Assumptions:** the chest stands in the south-west corner, one visitor works on it, all of them flee during the swing, and neither the chase nor the swing costs stamina.
- **For `Act1_Shelter`:** the CCTV camera has to show the chest and the swing. The sandbox one is in the south-east corner.
- **Left:** sounds, models, a real code lock.

## Open questions
- Does the 5-second light limit also apply to the light cut that lets Constantin slip away? As drafted it does: he is out of the room in about 2 seconds.
- If the chest is open before he is back with the ice axe, should he still come? As drafted, he turns back, like the clown on a rushed visit.
