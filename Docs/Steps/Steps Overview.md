# Steps Overview

Part of [[Home]] · GDD §6.5 · as one story: [[Act I walkthrough]] · map: [[Act I level map]]

Act I has 35 steps, and each step has its own note in the same format (see `Templates/Step.md`). Each step is one move from one room to the next, numbered as on the level map. Step 26 is a light cue, not a move.

**Which note holds what:** a step note says what happens, in order. A room note says what is in the room. If they conflict, the GDD wins.

**Status:** *built* = plays in `Act1_Shelter` · *sandbox* = plays in its sandbox scene, not approved yet · *designed* = details decided, not built · *outline* = main beats known, details open · *on hold* = route only.

## Arrival and the first loop (the MVP)
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 01]] | [[Welcome area]] → [[Starting room]] | The automatic opening: the blindfolded visitors are led in, a speaker counts down, an actor scares them under a strobe and vanishes through the closet. | built |
| [[Step 02]] | [[Starting room]] → [[First bathroom]] | The visitors search Starting room for 4 paper pieces, read the paper they form, pull the lever and leave for First bathroom. | built |
| [[Step 03]] | [[First bathroom]] → [[Starting room]] | A bucket crashes down through the hole in the wall. It holds the key to the door between Starting room and Corridor. | built |
| [[Step 04]] | [[Starting room]] → [[Corridor]] | The door is unlocked, and the visitors walk through Corridor to the 3Z door. | built |
| [[Step 05]] | [[Corridor]] → [[Infirmary]] | Bangs on the staff door drive the visitors through 3Z into the Infirmary, where an actor in the dark zone can push a wheelchair at them. | built |
| [[Step 06]] | [[Infirmary]] → [[Second bathroom]] | A second set of 4 paper pieces leads to the meds puzzle. Then the GM sounds an alarm and the visitors retreat to Second bathroom. | sandbox |
| [[Step 07]] | [[Second bathroom]] → [[Infirmary]] | The visitors find the plastic tag and the chest paper, and light guides them back to the Infirmary. | sandbox |

## The chase
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 08]] | [[Infirmary]] → [[Corridor]] | Constantin jumps out of the dark zone with his shovel and chases the visitors into Corridor. | sandbox |
| [[Step 09]] | [[Corridor]] → [[Starting room]] | The chase goes on into Starting room, where one hidden actor lies in wait. | sandbox |
| [[Step 10]] | [[Starting room]] → [[First bathroom]] | Constantin chases the visitors into First bathroom, where they open the chest. He returns with an ice axe and vanishes when the GM cuts the lights. | sandbox |
| [[Step 11]] | [[First bathroom]] → [[Starting room]] | The chest key opens the vault. The vault paper gives the clock hour, which is also the gate code. | sandbox |

## Down to Level 0
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 12]] | [[Starting room]] → [[Corridor]] | The visitors set off for Gates while an actor takes his place in Level 0. | sandbox |
| [[Step 13]] | [[Corridor]] → [[Infirmary]] | The visitors pass through the Infirmary on their way to Gates. | outline |
| [[Step 14]] | [[Infirmary]] → [[Gates]] | At Gates the visitors open the padlock with the clock hour while an actor bangs on the gate from the inside. | outline |
| [[Step 15]] | [[Gates]] → [[Level 0]] | The visitors enter Level 0 and find the screwing device. | outline |
| [[Step 16]] | [[Level 0]] → [[Bars]] | An actor pounces at the barred door to Radio and passes a paper through a hole in it. | outline |

## Screw, Tunnel and Radio
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 17]] | [[Bars]] → [[Screw]] | The visitors mount the screwing device on the panel, and the tunnel lights come on if the Prospector goes in first. | outline |
| [[Step 18]] | [[Screw]] → [[Tunnel]] | The visitors crawl almost to the end of the Tunnel, where an actor trades them a key for the plastic tag. | outline |
| [[Step 19]] | [[Tunnel]] → [[Screw]] | The visitors crawl back out, and the Tunnel actor grabs the last one by the leg. | outline |
| [[Step 20]] | [[Screw]] → [[Bars]] | The Tunnel key opens the barred door while the Tunnel actor zombie-walks toward the visitors. | outline |
| [[Step 21]] | [[Bars]] → [[Radio]] | The Radio paper splits the visitors: the Communications visitor stays, the others go back. | outline |

## After the split: main visitors
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 22]] | [[Radio]] → [[Bars]] | The visitors split. The main visitors leave Radio while the Communications visitor stays behind. | on hold |
| [[Step 23]] | [[Bars]] → [[Level 0]] | The main visitors go on to Level 0. | on hold |
| [[Step 24]] | [[Level 0]] → [[Gates]] | The main visitors go on to Gates. | on hold |
| [[Step 25]] | [[Gates]] → [[Infirmary]] | The main visitors return to the Infirmary through the dark zone. | on hold |
| [[Step 26]] | [[Infirmary]] → West block | The lights come on and the main visitors move freely through the west block. This step is a light cue, not a move. | on hold |

## After the split: Communications visitor
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 27]] | [[Radio]] → [[Bars]] | The Communications visitor is chased out of Radio. | on hold |
| [[Step 28]] | [[Bars]] → [[Level 0]] | The chase goes on to Level 0. | on hold |
| [[Step 29]] | [[Level 0]] → [[Gates]] | The chase goes on to Gates. | on hold |
| [[Step 30]] | [[Gates]] → [[Infirmary]] | The Communications visitor reaches the Infirmary and rejoins the others. | on hold |

## Evacuation
| Step | Move | What happens | Status |
|---|---|---|---|
| [[Step 31]] | [[Infirmary]] → [[Gates]] | The visitors read the evacuation order, and light guides them out to Gates. | on hold |
| [[Step 32]] | [[Gates]] → [[Level 0]] | Light guides the visitors on to Level 0. | on hold |
| [[Step 33]] | [[Level 0]] → [[Bars]] | Light guides the visitors on to Bars. | on hold |
| [[Step 34]] | [[Bars]] → [[Radio]] | Light guides the visitors on to Radio. | on hold |
| [[Step 35]] | [[Radio]] → [[End]] | Light guides the visitors to End. If they get there before the timer runs out, they escape. | on hold |

## Dataview query (optional)
If the Dataview plugin is installed, this table lists every step:

```dataview
TABLE from, to, actors, papers, status
FROM "Steps"
WHERE type = "step"
SORT step ASC
```
