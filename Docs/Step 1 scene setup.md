# Step 1 scene setup

Part of [[Home]] · design: [[Starting room]] (Step 1 in detail) · code: `Assets/_Project/Scripts/Story/OpeningSequence.cs`

Everything below goes in `Act1_Shelter`. Positions are as seen on the level map, north up.

## 1. Settings asset
- [ ] In `ScriptableObjects/Balancing`: right-click → Create → BunkerMaster → Opening Settings.

## 2. Characters
- [ ] **Visitor prefab:** Capsule + NavMeshAgent + `CharacterMotor`. Remove the Capsule Collider. Agent radius 0.3, height 1.8; scale the capsule to fit. Add a small black cube at eye height as a child, named `Blindfold`.
- [ ] Place 4 visitors in a row in Corridor, on the NavMesh, the leader closest to the Starting room door.
- [ ] **Actor prefab:** the same without the blindfold, in another colour. Place him behind the visitors.

## 3. Corridor door
- [ ] Empty object `CorridorDoor` at the hinge side of the doorway, with `LockedDoor`. Starts Open: on.
- [ ] Child Cube `Panel`, sized to fill the doorway, offset so its edge sits on the hinge. Remove its Box Collider.
- [ ] On `Panel`: NavMeshObstacle, Shape Box, **Carve on**. Drag it into the door's Obstacle field.
- [ ] If it swings into a wall, use -90 for Open Angle.
- [ ] Don't include the door in the NavMesh bake: add a NavMeshModifier to `CorridorDoor` with Mode set to Remove Object.

## 4. Closet (top-left corner)
- [ ] Walls about 1.5 m wide and deep inside, so the NavMesh reaches in.
- [ ] `ClosetDoor`, made like the Corridor door, with Starts Open: **off**.
- [ ] Bake the NavMesh again and check that the blue area continues into the closet.

## 5. Lights
- [ ] Empty object `StartingRoomLights` with `RoomLights`.
- [ ] 1–2 Point Lights in the room → Lights list.
- [ ] `Strobe`: a bright white Point Light in the middle of the ceiling → Strobe field.
- [ ] For real darkness, disable the Directional Light and set Window → Rendering → Lighting → Environment → Intensity Multiplier close to 0.

## 6. Markers (empty objects; the blue arrow is where the character faces)
- [ ] `LineUp1`–`LineUp4`: along the bottom wall, about 0.9 m apart, facing the closet. `LineUp1` is the farthest from the door, because the leader takes it.
- [ ] `ActorEntry`: just inside the Corridor door, clear of the door's swing.
- [ ] `ClosetFront`: about 2 m out from the closet door, facing the visitors. He waits here during the countdown, so he must clearly be in the room, not in the doorway.
- [ ] `ClosetInside`: inside the closet.
- [ ] `ScareSpot`: about 1 m in front of the middle of the line-up, facing the visitors.
- [ ] `GMRoomSpot`: in the GM room, on the NavMesh.

## 7. Speaker and managers
- [ ] `Speaker` near the closet, with an Audio Source (Play On Awake off). The clips can wait.
- [ ] Empty object `_Managers` with `OpeningSequence`, `VisitorFearMeter` and `DebugOverlay`.
- [ ] Fill every field of `OpeningSequence` and the two fields of `DebugOverlay`.

## 8. Test
- [ ] Window → General → Test Runner → EditMode → Run All: all green.
- [ ] Press Play. The overlay (F1) shows Entry → LineUp → Countdown → Scare → Exit → Finished.
- [ ] The door locks behind the actor, fear rises by 30, the lights come back on once he is in the closet, and the Console logs "Step 2 started".
- [ ] No "could not reach" warnings. One of those means a gap in the NavMesh near that marker.
- [ ] Try Reduce Flashing in the settings asset.
