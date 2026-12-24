---
type: step
step: 5
from: "[[Corridor]]"
to: "[[Infirmary]]"
through:
rooms: ["[[Corridor]]", "[[Infirmary]]", "[[Dark zone]]"]
mvp: true
actors: [any actor in the Dark zone, either clown]
papers: []
handoff: false
status: built
---
# Step 5: Corridor → Infirmary

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 04]] · next: [[Step 06]]

## Summary
Bangs on the staff door drive the visitors through 3Z into the Infirmary, where an actor in the dark zone can push a wheelchair at them.

**Move:** [[Corridor]] → [[Infirmary]]

## Visitors
- They are scared by the bangs on the staff door.
- They run through 3Z (assumption), which the lever unlocked at [[Step 02]].

## Actors and scares
- **Staff door bangs:** scripted. They need no actor and use no active slot.
- **Wheelchair:** it stands in the [[Dark zone]]. Any actor already waiting there when the visitors reach the middle of the Infirmary can push it out of the dark at them. The bucket actor is there after [[Step 03]].
- **Clown:** either clown can be sent to the Infirmary (see [[Actor#Scenario actions (Infirmary)]]).
- Other actors come from the [[GM room]] the back way, which takes about a minute (see [[Actor#Sending actors ahead]]).
- Actors in the [[Dark zone]] can move into [[Unnamed room (south)]], watch from there and jump at the visitors.

## GM controls
- Wheelchair push (one-shot).
- Send Clown, then his basic scare (repeatable).

## Lights and sound
- The bangs on the staff door to [[Welcome area]] play by themselves.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| 3Z door | Between Corridor and Infirmary | Already unlocked by the lever |
| Wheelchair | [[Dark zone]] | Pushed into the Infirmary, at the visitors |

## How it ends
- **Ends when:** the visitors have stood in the middle of the Infirmary for a moment, or have been scared by the wheelchair.
- **Progress bar:** none (assumption).
- **Leads to:** [[Step 06]].

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| Quiet moment at the 3Z door | 1.5 s | `InfirmaryStageSettings` |
| Staff door bangs | 6 knocks, +10 fear | `InfirmaryStageSettings` |
| Time to order the wheelchair push | 8 s, from when the visitors reach the middle | `InfirmaryStageSettings` |
| Wheelchair push | +20 fear, 20 stamina | `WheelchairPushSettings` |

## In Unity
- **Scenes:** `Sandbox_Step5` and `Act1_Shelter`, with capsules. The clown is not built yet.
- **Scripts:** `InfirmaryStage` (visitors and the scripted bangs), `WheelchairPush` (actor and GM order), `Wheelchair`.
- **Sandbox start:** a 5-second wait, then the step 4 walk, then step 5. The only actor, `Actor_01`, starts in the Dark zone, ready to push the wheelchair, as the bucket actor is after [[Step 03]].
- **Temporary keys:** I sends an actor to the Infirmary, D to the Dark zone, W pushes the wheelchair, C changes the camera, L cuts the lights of the room on screen.
- **Assumptions:** the visitors run after the bangs; the step has no progress bar; an actor who reaches the Dark zone after the visitors have stopped is too late to push; he lets go of the wheelchair and stays in the dark.
- **Cameras:** in the sandbox, `Cam_Corridor` stands at the 3Z end, because the staff door can't be seen from its corner in `Act1_Shelter`. `Cam_Infirmary` is in the south-east corner in the sandbox. In `Act1_Shelter` it is in the south-west corner, because the pillar would hide the wheelchair.
- **Staff door:** in `Act1_Shelter` it stands open until step 5 starts, so the visitors can come in at step 1. Then it shuts, just before the bangs. Actors still walk through the shut door for now.
- **Left:** the 3Z door (an open doorway for now), the clown, jumps from [[Unnamed room (south)]], sounds, models, and the real buttons.

## Open questions
- Does the actor let go of the wheelchair (as built) or run out with it?
- Can `Cam_Corridor` in `Act1_Shelter` move to the 3Z end?
- Do the numbers above feel right in play?
- 3Z has no door yet. If it is closed until the visitors come, how does the bucket actor get through it at [[Step 02]], on the short way through [[Corridor]]? (Actors sent to wait take the back way, so they don't need it.)
- This step calls for "other actors". With an active cap of 2, are they optional, limited by free slots?
- During which Infirmary visit is the clown scenario active (steps 5–6, 7–8, 13–14 or 26)?
- Is "Send Clown" alone a scare, or only a deployment? The GDD says deployment only.
