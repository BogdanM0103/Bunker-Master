---
type: room
area: Starting room
zone: west block
visitor_access: yes
lighting: changes (dark and strobe during step 1, lights on at step 26)
mvp: true
steps: [1, 2, 3, 4, 9, 10, 11, 12, 26]
connects: ["[[Corridor]]", "[[Unnamed room (north)]]"]
props: [paper pieces (4), lever, closet, second closet, luggage, doll on a pillar, speaker, strobe light, analog clock, vault, vault paper, door to Corridor]
characters: []
status: basic
---
# Starting room

Part of [[Act I Overview]] · map: [[Act I level map]] · steps: [[Act I walkthrough]]

## Basics
- **Description:** where the visitors start, locked in. They come back here several times.
- **Opens to:** [[Corridor]] (door locked from step 1 until the bucket key at step 4), [[Unnamed room (north)]] (open doorway, no door).
- **Lighting:** lit for the entry, then dark, strobe and dark again during step 1. Lights on at step 26. See [[Lights]].
- **Size / shape:** about 12 m north to south and 8 m east to west in the blockout.
- **Visitors allowed:** yes.

## Steps in this room
| Step | Move | What happens here |
|---|---|---|
| 1 | [[Welcome area]] → Starting room | The automatic opening sequence: blindfolded entry, speaker countdown, strobe scare, exit through the closet. See below. |
| 2 | Starting room → [[First bathroom]] | The visitors find the 4 paper pieces and pull the lever, which unlocks 3Z. Any free actor bangs on this room's door from the Corridor side (this must be an actor). |
| 3 | [[First bathroom]] → Starting room | They return with the bucket key. |
| 4 | Starting room → [[Corridor]] | They open the door to Corridor with the key. |
| 9 | [[Corridor]] → Starting room | [[Characters#Constantin\|Constantin]] chases them in. Hidden actors lie in wait. |
| 10 | Starting room → [[First bathroom]] | The chase continues. The hidden actors go back to the [[GM room]]. |
| 11 | [[First bathroom]] → Starting room | The chest key opens the vault. The vault paper says to move the arms of an analog clock to a specific hour to advance to [[Gates]]; that hour is the gate padlock code (see [[Papers]]). No actor is defined. |
| 12 | Starting room → [[Corridor]] | They leave for Gates. |
| 26 | — | Lights on: the visitors move freely through the west block. |

## Step 1 in detail
| Beat | Visitors | Actor | Lights |
|---|---|---|---|
| 1. Entry | Walk in blindfolded, in single file, through the door from Corridor | Walks in with them, then locks himself in and locks that door | On |
| 2. Line-up | Stop at the bottom of the room, lined up against the wall | Goes to stand in front of the closet (top-left corner) | On |
| 3. Countdown | Wait, still blindfolded | Waits in front of the closet | Off. A speaker in the room announces the start of the round: 5, 4, 3, 2, 1 |
| 4. Zero | Untie their blindfolds and see him in flashes | Runs at them and scares them | Strobe for 3–4 seconds |
| 5. Exit | Left in the dark | Sneaks into the closet, which closes behind him, and leaves through the hidden passage | Off, then back on automatically once he is in the closet |

- The whole sequence is **automatic**. The game timer and the progress bar start with step 2.
- **The GM picks the actor.** It can be any basic actor, not a fixed character. He uses one of the 2 active slots until he is back in the GM room.
- The scare **raises the [[Visitor fear meter]]** but costs the actor **no stamina**.
- The visitors already have their **role papers ([[Roles]])**: they get them off camera, before the game starts.
- The strobe needs a photosensitivity warning and an option to replace it with a softer effect.
- The **speaker** is near the closet. The **strobe** is in the middle of the ceiling.
- **Line-up:** the opening to Unnamed room (north) is in the middle of the bottom wall, so two visitors stand on each side of it.
- **Corridor door:** a single door, about 1.5 m wide.
- **Closet:** about 1.5 × 1.5 m, in the north-west corner.
- **Fear drain:** 0.3 per second (tunable), so the scare still slows the start of step 2.
- The way to Unnamed room (north) is an **open doorway with no door**, so it is never closed. The visitors still can't leave through it until they have found all 4 paper pieces (step 2).

## Step 2 in detail
- **Searching:** the visitors spread out and each searches alone, wandering in random directions until they go for a hiding place (see [[AI Visitors#Searching for papers]]).
- **Progress bar:** it fills from what the visitors really do: 15% per paper piece (four pieces), 20% for reading the paper, 20% for the lever. It fills gradually while they work, and fear slows it.
- **Length:** about 60–90 seconds if the visitors stay calm (tunable in `PaperStageSettings`).
- **Staying in the room:** until all 4 paper pieces are found, the visitors can only move around in Starting room. The doorway to Unnamed room (north) has no door, so the limit is in their navigation; actors are not affected. Once the last piece is found the way is open, but they still read the paper and pull the lever before they go.
- **How it is built:** one shared NavMesh, no separate one for this step. The doorway gets its own NavMesh area, `StartingRoomExit` (a NavMesh Modifier Volume), which the visitors' NavMeshAgents leave out of their Area Mask until the last piece is found.
- **Paper pieces:** hidden inside the analog clock, inside a second closet (not the actor's closet), inside a piece of luggage, and behind a doll tied with a rope to a pillar (between the doll's back and the pillar).
- **Assembling:** they put the pieces together on the floor, in a lit spot, so they can read the paper. If the GM turns the lights off, they stop reading until the lights are back (5 seconds at most, see [[Lights]]).
- **Lever:** visible from the start, on the right wall near the bottom-right corner. Pulling it is **required**: the visitors can't finish the stage without it. After they read the paper, the visitor nearest the lever pulls it. *Later:* pulling it early, before reading the paper.
- **End of the step:** the bar is complete once the paper is read and the lever is pulled. Step 3 starts when the first visitor enters First bathroom.
- **Door bang:** the GM orders it, and any free actor can do it, not only the step 1 actor. It can be repeated, and each use costs stamina. It is the only scare available in Starting room during step 2.
- **Bucket actor:** the GM sends him to Second bathroom during this step. He is late if he reaches the bucket after the visitors have arrived in First bathroom. He still lowers it, so they get the key, but the scare is weak or fails completely.

## Props and items
| Item | Where in the room | Step | Purpose |
|---|---|---|---|
| Paper pieces (4) | Inside the analog clock, the second closet and the luggage, and behind the doll on the pillar | 2 | Form the paper about the lever and [[First bathroom]] |
| Lever | Right wall, near the bottom-right corner | 2 | Unlocks the 3Z door from [[Corridor]] to [[Infirmary]] |
| Closet | Top-left corner | 1–2 | Actor-only exit. It opens before the actor goes in and closes after him. Visitors can't use it. |
| Second closet | Right wall, in the middle (about 4 m wide and 0.5 m deep in the blockout) | 2 | Hides a paper piece. Visitors can open it; it is not the actor's closet |
| Luggage | By the right wall, near the bottom-right corner | 2 | Hides a paper piece |
| Doll on a pillar | Pillar in the middle right of the room | 2 | Tied to the pillar with a rope; a paper piece is hidden between its back and the pillar |
| Analog clock | North wall, right of the closet, between the closet and the door to Corridor | 11–14 | Its arms are set to the hour from the vault paper; that hour is the gate padlock code |
| Vault | Middle-left | 11 | Opened with the chest key; holds the vault paper ([[Papers]]) |
| Speaker | Near the closet | 1 | Announces the start of the round with a 5-4-3-2-1 countdown |
| Strobe light | Middle of the ceiling | 1 | Flickers for 3–4 seconds at zero |
| Door to Corridor | Corridor wall | 1–4 | Locked at step 1, banged on at step 2, opened with the bucket key at step 4 |

## Actors and scares
- **Hiding spots:** the closet (top-left). The actors who hide here during steps 6–9 also wait in this room.
- **Actor beats here:** the step 1 lock-in and strobe scare; the step 2 door bang from the Corridor side; the ambush at step 9.
- **Actor routes through here:** the closet leads to a hidden passage around [[Welcome area]].

## GM controls
- **Room controls and scenario buttons:** none yet.
- **Lights:** any light can be switched by the GM (see [[Lights]]).
- **CCTV cameras:** `Cam_StartingRoom_01`, high on the west wall at the north end, next to the closet, looking south-east.

## Real venue notes (to fill in)
- Typical real-life time spent here:
- Best scare moments in real life:
- Anything too complex to build, and a simpler version:

## Open questions
- GM lights: is there a cooldown before the GM can turn the same light off again?
- What does setting the analog clock unlock on the way to [[Gates]]?
