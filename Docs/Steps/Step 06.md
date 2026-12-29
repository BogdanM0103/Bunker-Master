---
type: step
step: 6
from: "[[Infirmary]]"
to: "[[Second bathroom]]"
through: "[[Unnamed room (south)]]"
rooms: ["[[Infirmary]]", "[[Unnamed room (south)]]", "[[Second bathroom]]"]
mvp: true
actors: [Constantin, other actors]
papers: [Meds paper]
handoff: false
status: sandbox
---
# Step 6: Infirmary → Second bathroom

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 05]] · next: [[Step 07]]

## Summary
A second set of 4 paper pieces leads to the meds puzzle. Then the GM sounds an alarm and the visitors retreat to Second bathroom.

**Move:** [[Infirmary]] → [[Second bathroom]], through [[Unnamed room (south)]]

## Visitors
- They search the Infirmary for 4 paper pieces, in the same way as at step 2 ([[AI Visitors#Searching for papers]]).
- The paper tells them to find the meds, put them on the hospital table and retreat to 3Z.
- When the alarm sounds, they can retreat to Second bathroom.

## Actors and scares
- **[[Characters#Constantin|Constantin]]** walks from the GM room through Welcome area and Corridor to the [[Dark zone]] and waits. If he has time, he first closes the padlock on the gate to [[Level 0]].
- Once the visitors reach Second bathroom, other actors leave the GM room with him and hide in [[Starting room]].

## GM controls
- **Sound the alarm** once the meds are on the table and the visitors are at 3Z.
- The clown's orders, if he is in the Infirmary.

## Lights and sound
- The alarm, sounded by the GM.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Paper pieces (4) | Around the Infirmary; exact places not decided | Form the meds paper ([[Papers]]) |
| Meds | In the Infirmary | Go on the hospital table |
| Hospital table | Center-left | Where the meds are placed |
| Padlock | Gate to Level 0 ([[Gates]]) | Constantin may close it; opened at [[Step 14]] |

## How it ends
- **Ends when:** the alarm has sounded and the visitors are in Second bathroom.
- **Progress bar** (assumption): 10% per paper piece, 20% for reading, 25% for finding the meds, 15% for placing them. It is full when the meds are on the table, before the alarm.
- **Leads to:** [[Step 07]].

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| Reading the paper | 10 s when calm | `MedsStageSettings` |
| Finding and placing the meds | 6 s and 3 s when calm | `MedsStageSettings` |
| The alarm sounds by itself | after 30 s | `MedsStageSettings` |
| Red light | 1 blink per second, for 8 s | `AlarmSiren` in the scene |
| Search | as at step 2 | `PaperSearchSettings` |

## In Unity
- **Scene:** `Sandbox_Step6` only, with capsules. Not in `Act1_Shelter` yet.
- **Scripts:** `MedsStage` (the visitors), `AlarmSiren` (the alarm and the GM's order), `ActorsTakePlaces` (Constantin and the other actor, once step 7 starts), `PaperSearch` from step 2.
- **Sandbox start:** a 3-second wait with 30 fear, visitors in the middle of the Infirmary. Constantin and `Actor_01` stand by the staff door, in place of the GM room.
- **Temporary keys:** A sounds the alarm, C changes the camera, L cuts the lights of the room on screen.
- **Tested in play (2026-12-29):** once with the GM's alarm and once without. It took 71 and 74 s up to the alarm, including a 5-second light cut.
- **Assumptions:**
  - The pieces are hidden in a bed, a desk, a locker and a crate. The meds stand on a cabinet by the wall to Corridor.
  - The visitor nearest the meds fetches them. The others go straight to 3Z.
  - The visitors can't leave the Infirmary until the alarm (NavMesh areas `ActorFrontWay` and `InfirmaryExit`).
  - The alarm raises no fear, and it sounds by itself if the GM waits too long, like the bucket at [[Step 03]].
  - Constantin and one other actor leave by themselves, with no GM order.
- **Left:** the padlock (see the open questions), alarm sound, the clown, models, and the real button. Nothing scares the visitors in this sandbox, so their fear only falls.

## Open questions
- The back way goes through the gate between Level 0 and Gates. If Constantin closes its padlock at step 6, how do actors sent to the dark zone or the Infirmary get there until it is opened at step 14?
- Beyond letting the visitors retreat, does the alarm do anything (fear, timer, nothing)?
- Are the bed, desk, locker and crate good places for the 4 pieces?
- Should the GM order Constantin and the other actor, or do they leave by themselves (as built)?
- What does the alarm button look like?
- Real wording of the meds paper (placeholder in [[Papers]]).
- This step calls for "other actors". With an active cap of 2, are they optional, limited by free slots?
