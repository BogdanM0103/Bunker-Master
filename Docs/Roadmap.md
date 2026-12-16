# Roadmap

Tick items off as you go. Rules and details live in the GDD (`CLAUDE.md`); section numbers in brackets.
**Current position:** finishing Week 3 → next up Week 4 (CCTV).

## Week 1 – Pre-production
- [x] GDD written (v0.2)
- [x] Act I room details: clues, puzzles, layout for every room (§6.5, §14)
- [x] Floor plan of Act I
- [x] Decide: visitors per group, max active actors (§14)

## Week 2 – Project setup
- [x] Unity + URP project
- [x] Git + Git LFS
- [x] Input System
- [x] ProBuilder
- [x] Obsidian vault (Docs/)
- [x] Install AI Navigation package
- [x] Install Cinemachine package
- [x] Create `Assets/_Project/` folder structure (§9)
- [x] Move/rename SampleScene → `_Project/Scenes/Act1_Shelter.unity`

## Week 3 – Greybox level
- [x] Blockout of rooms in ProBuilder
- [ ] Hierarchy: one root per area (Room_01…, ServiceCorridors, GMRoom)
- [ ] Markers per room: ClueSpots, PuzzleSpot, CameraSpots, HidingSpots, CorridorEntrances
- [ ] Room 1: 4 clue spots for the paper pieces
- [ ] Bake NavMesh; check rooms, corridors, GM room are reachable

## Week 4 – CCTV system (§6.6, §8.1)
- [ ] CCTVCamera rendering to RenderTexture
- [ ] CameraSwitcher (panel click + number keys), inactive cams at low rate
- [ ] CCTV post effect: grain, scanlines, vignette, green tint
- [ ] Overview map (Cinemachine top-down, pan/zoom)
- [ ] Placeholder HUD: feed center, camera list right (1920×1080 scaler)
- [ ] Room control strip under each CCTV feed (§6.3, §6.6)

## Week 5 – Room progress (§6.1)
- [ ] Room progress bar 0–100% with fill-speed indicator
- [ ] Clue items: 4 paper pieces in Room 1
- [ ] Room complete → next room, bar resets
- [ ] Round timer 5–10 min, win/lose

## Week 6 – Visitor AI v1 ([[AI Visitors]], §6.2)
- [ ] Search behavior
- [ ] Pick up clues
- [ ] Move between rooms

## Week 7 – Perception + fear (§6.2, §8.3)
- [ ] Sight cone + hearing radius
- [ ] Fear model with decay
- [ ] Fear states: Calm / Nervous / Scared / Terrified
- [ ] Fear → progress fill speed
- [ ] 1–2 archetypes: Brave, Coward

## Week 8 – ⭐ Playable prototype
- [ ] Full round with 1 actor and 2 actions, placeholder art

## Week 9 – Actor actions ([[Actor]], §6.3)
- [ ] Closet jump-out
- [ ] Jumpscare approach
- [ ] Grab & abduct
- [ ] Make noises
- [ ] Off-mesh links for closets and doors
- [ ] Scenario buttons: Send Clown lifecycle (waiting, one-shot actions, idle timeout, exhaustion, re-send after full stamina)

## Week 10 – Stamina + GM room (§6.4)
- [ ] Stamina cost per action, weaker when tired
- [ ] Auto-return to GM room at 0 stamina
- [ ] Idle activities (soda, cigarette, phone)
- [ ] Send on break early
- [ ] Tended room control: actor nerves meter (§6.3)

## Week 11 – Tycoon layer (§6.7)
- [ ] Results screen
- [ ] Money + reputation
- [ ] Shop: hire, train, costumes
- [ ] Save/load

## Week 12 – Art pass (§12)
- [ ] Low-poly models, monster costumes
- [ ] Lighting: dark zones, flicker
- [ ] Audio: ambience, scare stingers, screams

## Week 13 – Polish + balance
- [ ] Debug overlay (fear, fill rate)
- [ ] Balance tuning in ScriptableObjects
- [ ] Playtests
- [ ] Bug fixing

## Week 14 – Final
- [ ] PC build
- [ ] Gameplay video
- [ ] Presentation slides

## Stretch (§10)
- [ ] Steal shoes
- [ ] Throw object
- [ ] All Act I rooms with real puzzles
- [ ] More archetypes / harder groups
- [ ] Android build
- [ ] Localization EN / RO
