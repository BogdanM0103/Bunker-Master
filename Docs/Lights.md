# Lights

Part of [[Home]] · GDD §6.6, §6.8 · related: [[Visitor fear meter]], [[Characters]], [[Roles]], [[Act I walkthrough]]

## GM light controls
The GM can turn **any light** in the bunker on or off at any time, from an in-game light panel or a button. The exact UI is not decided. Lights are not a room control, so they are always available.

**Built so far** (`Act1_Shelter`): Starting room, First bathroom, Corridor and Infirmary each have their own lights (`RoomLights`). Until the light panel exists, the temporary key **L** cuts the lights of the room on the camera the GM is watching, for 5 seconds.

**Look:** the room lights are weak, warm orange spot lights (about 2700 K) on the ceiling, pointing down. They light pools on the floor and leave the corners dark. The step 1 strobe stays white.

A light the GM turns off comes back on by itself after **5 seconds** (tunable) if the GM has not turned it on already. While the lights are off, the visitors can't read a paper (step 2).

## Scripted light cues
| Step | Cue |
|---|---|
| 1 | Automatic: lights off for the speaker countdown, a strobe for 3–4 seconds while the actor scares the visitors, then lights off again as he slips into the closet. They come back on once he is inside (see [[Starting room]]) |
| 7 | Light guides the visitors back to the Infirmary |
| 10 | The GM cuts the lights in First bathroom as [[Characters#Constantin|Constantin]] swings his ice axe, then turns them back on so he seems to vanish |
| 17 | The tunnel lights come on only if the Prospector enters first (see [[Roles]]) |
| 26 | Lights on: the main visitors move freely through the west block |
| 31–35 | Evacuation: after the evacuation order (a paper on the Infirmary desk, see [[Papers]]) and its alarm, light guides everyone from the Infirmary through Gates to End |

## Darkness
Darkness raises fear on the [[Visitor fear meter]]. The dark zone between Infirmary and Gates is unlit, and actors wait there to pounce on visitors in the Infirmary.
