---
type: step
step: 2
from: "[[Starting room]]"
to: "[[First bathroom]]"
through: "[[Unnamed room (north)]]"
rooms: ["[[Starting room]]", "[[Unnamed room (north)]]", "[[First bathroom]]"]
mvp: true
actors: [any free actor (door bang), bucket actor]
papers: [Lever paper]
handoff: false
status: built
---
# Step 2: Starting room → First bathroom

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 01]] · next: [[Step 03]]

## Summary
The visitors search Starting room for 4 paper pieces, read the paper they form, pull the lever and leave for First bathroom.

**Move:** [[Starting room]] → [[First bathroom]], through [[Unnamed room (north)]]

## Visitors
- **Searching:** each searches alone, wandering in random directions until they go for a hiding place. The more scared they are, the less often that happens (see [[AI Visitors#Searching for papers]]).
- **Staying in the room:** they can't leave Starting room until all 4 pieces are found. The doorway has no door, so the limit is in their navigation; actors are not affected.
- **Assembling:** they put the pieces together on the floor, in a lit spot, and read the paper.
- **Lever:** the visitor nearest the lever pulls it after they have read the paper. Pulling it is required. *Later:* pulling it early.
- **Leaving:** they walk through Unnamed room (north) to First bathroom.

## Actors and scares
- **Door bang:** any free actor bangs on the door from the [[Corridor]] side. It must be an actor. It can be repeated, and each order costs stamina. It is the only scare available in Starting room during this step.
- **Step 1 actor:** he is in the hidden passage at first, so he can only take orders once he is back in the GM room.
- **Bucket actor:** the GM sends him to [[Second bathroom]], ready for [[Step 03]]. From the GM room he takes the short way for now: [[Welcome area]], [[Corridor]], [[Infirmary]], [[Unnamed room (south)]].

## GM controls
- Order the door bang.
- Send an actor ahead to wait in the [[Dark zone]] or the [[Infirmary]], about a minute's walk the back way (see [[Actor#Sending actors ahead]]).
- Send the bucket actor to Second bathroom.
- Cut the lights: the visitors stop reading until they are back.

## Lights and sound
- On. Lights the GM turns off come back by themselves after 5 seconds ([[Lights]]).
- No sounds yet: the door shakes but the bang has no audio.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Paper pieces (4) | Inside the analog clock, the second closet and the luggage, and between the pillar and the back of the doll tied to it | Form the lever paper ([[Papers]]) |
| Lever | Right wall, near the bottom-right corner; visible from the start | Unlocks 3Z, the door from [[Corridor]] to [[Infirmary]] |

## How it ends
- **Ends when:** the paper is read and the lever is pulled.
- **Progress bar:** 15% per paper piece (four pieces), 20% for reading, 20% for the lever. It fills gradually while they work, and fear slows it.
- **Leads to:** [[Step 03]], when the first visitor enters First bathroom. 3Z is unlocked for [[Step 05]].

## Numbers
| What | Value | Where to change it |
|---|---|---|
| Length | about 60–90 s if the visitors stay calm | result of the values below |
| Chance to go to a hiding place, at each stop | 40% when calm, lower with fear | `PaperSearchSettings` |
| Searching one hiding place | 15 s when calm | `PaperSearchSettings` |
| Wandering | 2–5 m, then 1.5 s of looking around | `PaperSearchSettings` |
| Reading / lever | 15 s / 4 s when calm | `PaperStageSettings` |
| Door bang | +10 fear, 20 stamina | `DoorBangSettings` |
| Game timer | 7 minutes | `GameSettings` |

## In Unity
- **Scenes:** `Sandbox_Step2` and `Act1_Shelter`, with capsules.
- **Scripts:** `PaperStage`, `PaperSearch`, `StageProgress`, `ClueItem`, `Lever`, `DoorBang`, `Actor`, `GameSession`.
- **Doorway:** one shared NavMesh. The doorway has its own area, `StartingRoomExit`, which the visitors skip until the last piece is found.
- **Temporary keys:** B bangs on the door, L cuts the lights, F1 shows or hides the overlay.
- **Left:** sounds, models, the real HUD and buttons, the 3Z door, and stamina recovery.

## Open questions
- GM lights: is there a cooldown before the GM can turn the same light off again?
- Real wording of the lever paper (placeholder in [[Papers]]).
