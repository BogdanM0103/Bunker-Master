# Step 1 scene setup

Part of [[Home]] · design: [[Starting room]] (Step 1 in detail) · code: `Assets/_Project/Scripts/Story/OpeningSequence.cs`

Everything below goes in `Act1_Shelter`. Positions are as seen on the level map, north up. In Unity, **map north is +X, south is -X, west is +Z and east is -Z**. Names follow GDD §9.2.

## Status
- **Working in `Act1_Shelter`:** the whole sequence, with capsules for the characters. Open the scene and press Play.
- **Test room:** `Sandbox_Step1` plays the same sequence in a made-up room.
- **Left:** countdown voice clips, real models and animations, the hidden passage (the actor disappears in the closet and returns to the GM room 12 seconds later), and the GM's choice of actor (set on `_Managers` for now).

## Where things are
- `_Managers`: `OpeningSequence`, `VisitorFearMeter`, `DebugOverlay`.
- `Characters`: 4 visitors and the actor, made from the `Visitor` and `Actor` prefabs.
- `Level/StartingRoom`: `Props` (both doors, speaker), `Lights` (room lights, strobe, `RoomLights`), `Markers`, `Cameras`.
- Timing, scare strength and Reduce Flashing: `ScriptableObjects/Balancing/OpeningSettings`.
- The Directional Light is switched off, so the other rooms are dark until they have their own lights.

## Measurements from the blockout
- Starting room: about 12 m north to south, 8 m east to west. The floor is at height 1.9.
- The gap to Corridor, in `DoorHole_StartingRoom`, was 2 m wide. `Wall_StartingRoom_DoorFiller` narrows it to 1.5 m.
- The opening to Unnamed room (north), in `DoorHole_StartingRoom_South`, is 1.5 m wide, with 3.25 m of wall on each side.

## Decided
- [x] Line-up: two visitors on each side of the opening in the bottom wall.
- [x] Corridor door: narrow the gap to about 1.5 m (`LockedDoor` handles single doors only).
- [x] Closet: about 1.5 × 1.5 m in the north-west corner.
- [x] Fear drain: 0.3 per second instead of 1.

The rest of this note is the checklist that was followed. It is useful as a pattern for the next steps.

## 1. Settings asset
- [x] Use a separate asset from the sandbox one, `OpeningSettings_Sandbox`. In `ScriptableObjects/Balancing`: right-click → Create → BunkerMaster → Opening Settings.

## 2. Characters
- [x] **Visitor prefab:** Capsule + NavMeshAgent + `CharacterMotor`. Remove the Capsule Collider. Agent radius 0.3, height 1.8; scale the capsule to fit. Add a small black cube at eye height as a child, named `Blindfold`.
- [x] Place 4 visitors in a row in Corridor, on the NavMesh, the leader closest to the Starting room door.
- [x] **Actor prefab:** the same without the blindfold, in another colour. Place him behind the visitors. Both prefabs have a NavMeshModifier set to Remove Object, or the bake cuts holes under their feet.

## 3. Corridor door
- [x] Empty object `Door_StartingRoom_Corridor` at the hinge side of the doorway, with `LockedDoor`. Starts Open: on.
- [x] Child Cube `Panel`, sized to fill the doorway, offset so its edge sits on the hinge. Remove its Box Collider.
- [x] On `Panel`: NavMeshObstacle, Shape Box, **Carve on**. Drag it into the door's Obstacle field.
- [x] If it swings into a wall, use -90 for Open Angle.
- [x] Don't include the door in the NavMesh bake: the NavMeshObstacle on `Panel` already takes care of that.

## 4. Closet (top-left corner)
- [x] Walls about 1.5 m wide and deep inside, so the NavMesh reaches in.
- [x] `Door_StartingRoom_Closet`, made like the Corridor door, with Starts Open: **off**.
- [x] Bake the NavMesh again and check that the blue area continues into the closet.

## 5. Lights
- [x] Empty object `StartingRoomLights` with `RoomLights`.
- [x] 1–2 Point Lights in the room → Lights list.
- [x] `Strobe`: a bright white Point Light in the middle of the ceiling → Strobe field.
- [x] This affects the whole level, so the other rooms stay dark until they have lights of their own. For real darkness, disable the Directional Light and set Window → Rendering → Lighting → Environment → Intensity Multiplier close to 0.

## 6. Markers (empty objects; the blue arrow is where the character faces)
- [x] `LineUp1`–`LineUp4`: along the bottom wall, about 0.9 m apart, facing the closet. `LineUp1` is the farthest from the door, because the leader takes it.
- [x] `ActorEntry`: just inside the Corridor door, clear of the door's swing.
- [x] `ClosetFront`: about 2 m out from the closet door, facing the visitors. He waits here during the countdown, so he must clearly be in the room, not in the doorway.
- [x] `ClosetInside`: inside the closet.
- [x] `ScareSpot`: about 1 m in front of the middle of the line-up, facing the visitors.
- [x] `GMRoomSpot`: in the GM room, on the NavMesh.

- [x] Camera high on the west wall at the north end, looking south-east, so the closet, the line-up and the run are all in view.

## 7. Speaker and managers
- [x] `Speaker` near the closet, with an Audio Source (Play On Awake off). The clips can wait.
- [x] Empty object `_Managers` with `OpeningSequence`, `VisitorFearMeter` and `DebugOverlay`.
- [x] Fill every field of `OpeningSequence` and the two fields of `DebugOverlay`.

## 8. Test
- [x] Window → General → Test Runner → EditMode → Run All: all green.
- [x] Press Play. The overlay (F1) shows Entry → LineUp → Countdown → Scare → Exit → Finished.
- [x] The door locks behind the actor, fear rises by 30, the lights come back on only after the closet has shut behind him, and the Console ends with "[Step 1] Finished. Step 2 starts".
- [x] No "could not reach" warnings. One of those means a gap in the NavMesh near that marker.
- [ ] Try it with Reduce Flashing off (it is on now), if nobody watching is sensitive to flashing lights.
