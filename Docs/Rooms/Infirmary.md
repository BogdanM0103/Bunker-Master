---
type: room
area: Infirmary
zone: west block
visitor_access: yes
lighting: lit
mvp: true
steps: [5, 6, 7, 8, 13, 14, 25, 26, 30, 31]
connects: ["[[Corridor]]", "[[Dark zone]]", "[[Unnamed room (south)]]"]
props: [paper pieces (4), meds, hospital table, desk, evacuation order]
characters: [clowns, hooded figure, Constantin]
status: basic
---
# Infirmary

Part of [[Act I Overview]] · map: [[Act I level map]] · steps: [[Act I walkthrough]]

## Basics
- **Description:** a lit area where the visitors sit. Its east side is open to the [[Dark zone]]. The visitors come back here more than to any other room, and it is the clown's scenario room.
- **Opens to:** [[Corridor]] (the 3Z door), [[Dark zone]] (open boundary), [[Unnamed room (south)]].
- **Lighting:** lit. Light guides the visitors back here at step 7, and the evacuation starts here at step 31.
- **Size / shape:** not measured yet.
- **Visitors allowed:** yes.

## Steps in this room
| Step | Move | What happens here |
|---|---|---|
| [[Step 05\|5]] | [[Corridor]] → Infirmary | They enter through 3Z. Any actor already waiting in the [[Dark zone]] can push the wheelchair in at them. A clown can be sent here. |
| [[Step 06\|6]] | Infirmary → [[Second bathroom]] | 4 paper pieces (searched for as in [[AI Visitors#Searching for papers]]) → meds on the hospital table → retreat to 3Z → **the GM sounds the alarm** → they retreat to Second bathroom. |
| [[Step 07\|7]] | [[Second bathroom]] → Infirmary | Guided back by light. |
| [[Step 08\|8]] | Infirmary → [[Corridor]] | [[Characters#Constantin\|Constantin]] jumps out of the dark zone and chases them. |
| [[Step 13\|13]] | [[Corridor]] → Infirmary | On the way to Gates. |
| [[Step 14\|14]] | Infirmary → [[Gates]] | Through the dark zone. |
| [[Step 25\|25]] | [[Gates]] → Infirmary | The main visitors return after the split. |
| [[Step 26\|26]] | — | Lights on: free movement through the west block. |
| [[Step 30\|30]] | [[Gates]] → Infirmary | The Communications visitor, chased, rejoins the others. |
| [[Step 31\|31]] | Infirmary → [[Gates]] | The evacuation order, a paper ([[Papers]]): they will hear an evacuation alarm and must head to [[End]] through Gates. Light guides everyone out. |

## Props and items
| Item | Where in the room | Step | Purpose |
|---|---|---|---|
| Paper pieces (4) | Around the room | 6 | Form the paper about the meds and the retreat to 3Z |
| Meds and hospital table | Table center-left | 6 | Placing the meds leads to the GM's alarm |
| Wheelchair | Rolls in from the [[Dark zone]] | 5 | Pushed at the visitors by any actor waiting there |
| Desk | In the room | 20, 31 | Where actors place the evacuation order |
| Evacuation order | On the desk | 20 (placed), 31 (read) | Placed by actors once the Tunnel actor is back in the [[GM room]]. Says they will hear an evacuation alarm and must head to [[End]] through [[Gates]] ([[Papers]]) |

## Actors and scares
- **Hiding spots:** the [[Dark zone]] next door. Actors wait there to pounce.
- **Actor beats here:** the wheelchair rolling in from the dark zone (step 5); "Send Clown" (either clown, see [[Characters]]); other actors coming from the [[GM room]] at step 5; Constantin's jump-out (step 8).
- **Waiting here:** from step 2 the GM can send an actor here to wait ([[Actor#Sending actors ahead]]). He comes the back way, through the [[Dark zone]].
- **Actor routes through here:** the bucket actor (steps 2–3); the Tunnel actor (step 16); the Tunnel actor going home (step 20).

## GM controls
- **Room controls and scenario buttons:** Send Clown (basic scare, including the shoe steal; one-shots); the wheelchair push (one-shot); the alarm button (step 6). See [[Actor]].
- **Lights:** `Light_Infirmary`. The GM can cut it (see [[Lights]]).
- **CCTV cameras:** `Cam_Infirmary`, in the south-west corner.

## Real venue notes (to fill in)
- Typical real-life time spent here:
- Best scare moments in real life:
- Anything too complex to build, and a simpler version:

## Open questions
- During which Infirmary visit is the clown scenario active (steps 5–6, 7–8, 13–14 or 26)?
- Step 5 calls for "other actors" beyond the active cap of 2.
- Does the alarm do anything beyond letting the visitors retreat?
