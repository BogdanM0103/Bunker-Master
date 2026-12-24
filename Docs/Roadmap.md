# Roadmap

Part of [[Home]] · matches GDD v0.29 §10–§11

Tick items off as you go. Rules and details live in the GDD (`CLAUDE.md`); section numbers are in brackets.
Every script and object to build, in build order: [[Scripts and Objects]].
**How each step gets built (§0.1):** first in its own isolated scene (`Sandbox_StepN`), then in `Act1_Shelter` once it works as intended. Tick a step off only when it works in `Act1_Shelter`, and set the status in its step note ([[Steps Overview]]).
**Current position:** finishing Week 3 → next up Week 4 (CCTV).

## Week 1 – Pre-production
- [x] GDD written (now v0.29)
- [x] Act I details: [[Act I walkthrough]] steps 1–21 and [[Act I level map]] (§6.5)
- [x] Floor plan of Act I
- [x] Decide: visitor count (4) and max active actors (2 of 3 hired)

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

## Week 3 – Greybox level ([[Act I Overview]], [[Act I level map]])
- [x] Blockout of rooms in ProBuilder
- [x] Blockout pieces named by room (GDD §9.2)
- [x] GM room floor and east wall
- [x] Hierarchy: one root per area (the 16 areas, ServiceCorridors, [[GM room]]). Tunnel and ServiceCorridors are still empty
- [ ] Fix blockout gaps: bucket hole between the bathrooms, where Bars stops, the Tunnel east of Screw
- [ ] Markers per area: ClueSpots, PuzzleSpot, CameraSpots, HidingSpots, CorridorEntrances
- [ ] Prop markers: lever, vault, closet (top-left), analog clock (north wall, between the closet and the Corridor door), second closet (right wall), luggage (right wall, near the bottom-right corner) and pillar with the doll in Starting room; bucket (First bathroom); tag bucket (Second bathroom); hospital table and desk (Infirmary); wheelchair (Dark zone); panel (Screw)
- [x] Starting room: 4 clue spots for the paper pieces
- [x] Bake NavMesh; check rooms and the GM room are reachable (all except the Tunnel and the service corridors, which are not built yet)

## Week 4 – CCTV system (§6.6, §8.1)
- [ ] CCTVCamera rendering to RenderTexture
- [ ] CameraSwitcher (panel click + number keys), inactive cams at low rate
- [ ] CCTV post effect: grain, scanlines, vignette, green tint
- [ ] Overview map (Cinemachine top-down, pan/zoom)
- [ ] Placeholder HUD: feed center, camera list right (1920×1080 scaler)
- [ ] Room control strip under each CCTV feed (§6.3, §6.6)

## Week 5 – Stage system (§6.1)
- [ ] Stage progress bar 0–100% with fill-speed indicator
- [x] Step 1: automatic opening sequence, playing in `Act1_Shelter` with capsules. Voice clips, models and the hidden passage come later: [[Step 1 scene setup]]
- [x] Step 2: 4 paper pieces in Starting room and the lever, playing in `Act1_Shelter` with capsules. The 3Z door itself comes with step 5
- [x] Step 2: visitors can't leave Starting room until all 4 pieces are found (`StartingRoomExit` NavMesh area on the doorway)
- [ ] Stage complete → next stage unlocks, bar resets
- [ ] Game timer 5–10 min, win/lose

## Week 6 – Visitor AI v1 ([[AI Visitors]], §6.2)
- [ ] Search behavior (random wandering; fear lowers the chance of going to a hiding place)
- [ ] Pick up clues
- [ ] Move between rooms
- [ ] Role papers ([[Roles]])

## Week 7 – Perception + fear ([[Visitor fear meter]], §6.1, §6.2, §8.3)
- [ ] Sight cone + hearing radius (actors noticed only when they step out of the dark)
- [ ] Visitor fear meter (one shared meter) with decay
- [ ] Fear states: Calm / Nervous / Scared / Terrified
- [ ] Fear → progress fill speed
- [ ] Forfeit → "You win" screen
- [ ] 1–2 archetypes (names and effects not decided yet)

## Week 8 – ⭐ Playable prototype
- [ ] Full game of steps 1–7 with 1 actor and 2 actions, placeholder art

## Week 9 – Actor actions ([[Actor]], [[Characters]], §6.3)
- [x] Sending actors ahead to the Dark zone and the Infirmary, the back way through End, Radio, Bars, Level 0 and Gates ([[Actor#Sending actors ahead]])
- [ ] Closet jump-out
- [ ] Jumpscare approach
- [ ] Grab & abduct
- [ ] Make noises (including the actor bangs on the Starting room door, step 2)
- [x] Scripted staff door bangs (step 5, no actor), playing in `Act1_Shelter` with capsules
- [ ] Off-mesh links for closets and doors
- [x] Bucket handoff, step 3: GM button, weak scare if late, comes down by itself if the GM does nothing ([[Story handoffs]])
- [ ] Scenario buttons: Send Clown lifecycle (waiting, basic scare with shoe steal, one-shot actions, idle timeout, exhaustion, re-send after full stamina)
- [x] Wheelchair push (any actor waiting in the Dark zone), playing in `Act1_Shelter` with capsules
- [ ] GM alarm button (step 6)
- [ ] GM light controls ([[Lights]]; panel or button, to be decided), lights back on after 5 seconds
- [ ] Constantin in steps 6–7 (padlock, waits in the dark zone)

## Week 10 – Stamina + GM room ([[GM room]], §6.4)
- [ ] Stamina cost per action, weaker when tired
- [ ] Auto-return to the GM room at 0 stamina
- [ ] Idle activities (soda, cigarette, phone)
- [ ] Send on break early
- [ ] Active cap 2, crew of 3

## Week 11 – Results screen (§6.7)
- [ ] Results screen: win, forfeit or escape, and how far the visitors got

## Week 12 – Art pass (§12)
- [ ] Low-poly models, monster costumes ([[Characters]])
- [ ] Lighting: dark zones, flicker
- [ ] Audio: ambience, scare stingers, screams

## Week 13 – Polish + balance
- [ ] Debug overlay (visitor fear, fill rate)
- [ ] Balance tuning in ScriptableObjects
- [ ] Playtests
- [ ] Bug fixing

## Week 14 – Final
- [ ] PC build
- [ ] Gameplay video
- [ ] Presentation slides

## Stretch (§10)
- [ ] Steal shoes as a standalone action for any actor
- [ ] Throw object
- [ ] Steps 8–21: Constantin's chase, Gates → Level 0 → Bars → Screw → Tunnel → Radio, handoffs at 16 and 18
- [ ] Steps 22–35 (on hold, not designed yet): the split, the Communications chase, the evacuation
- [ ] More archetypes / harder visitors
- [ ] Android build
- [ ] Localization EN / RO

## Later
- [ ] Tended room controls (actor nerves), anti-stall rule
- [ ] Money, reputation, shop, save/load
