# Dungeon 2: Sunken Grotto - layout concepts

Theme: Flooded sea caves. Boss: Drowned Hydra. Mini-boss: Coral Crusher. Twist: Tide: faster in water; Sporeling pops leave a slowing puddle.
Hazards: Shallow water slows, deep eel lanes, rising tide.
Source: docs/DUNGEON-SUNKEN-GROTTO-CONCEPT.md + owner rules 23 Nov (no spiral, no stacked levels).
Notes: Picked from the revised 23 Nov set: zone 1 = candidate B's side rooms (Hermit's Nook + extra Shell Shrine), zone 2 = candidate A's (Pearl Diver's Grave only), zone 3 = candidate B's (Strongbox + extra Diver's Stash). Trails are half as long, so every trail shape was re-rolled: these are new maps with the same rooms, not the old pictures shortened. Coral Plaza no longer has the aqueduct; the spiral is a stair beside the waterfall plus a short water lift.

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `02-sunken-grotto-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Drained Caves (Sunlit Grotto)
Feel: bright upper caves open to the sky, quays, small waterfalls. **Interaction:** open 3 sluice valves; each drains the flooded trail ahead, the third drains the Sluice Chamber basin.

Recommended: seed 1272, route 1320 studs , 288 x 1152 studs.
Alternate: seed 5213, route 1344 studs, side rooms: 1-S1 Hermit's Nook.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Harbour Steps | start | 96 |  |  |
|  | -> Trail A (Quay Stair) | trail | down 12 studs (stairs) | 2 pack(s), 168 studs | siren pools (pair); eel hole |
| 1 | 1-02 Tidepool Cave | arena | 84 | Tide Mosslings + Tide Sporelings | hazard: shallow puddles slow 15% |
|  | -> Trail B1 (Sea Stair) | trail | down 12 studs (stairs) | 2 pack(s), 144 studs | siren pools (pair) |
| 2 | Shell Fork | junction | 72 |  |  |
|  | -> Trail B2 | trail | flat | 2 pack(s), 144 studs |  |
| 3 | 1-03 Valve Gallery | arena | 72 | Tide Warriors + Eel Lurker lane | Sluice valve 1 (hold 3 s); hazard: eel lane (west wall) |
|  | -> Trail C | trail | flat | 2 pack(s), 168 studs | flooded until valve 1; siren pools (pair) |
| 4 | 1-04 Kelp Grotto | arena | 72 | Tide Warriors + Tide Sporelings | Sluice valve 2 |
|  | -> Trail D | trail | flat | 2 pack(s), 144 studs | flooded until valve 2 |
| 5 | 1-05 Sluice Chamber | event | 72 (basin 60) | 2 waves while valve 3 is held | Sluice valve 3 (hold 10 s); drain; elite: Reef Guard; exit pad |
| side | 1-S1 Hermit's Nook (off Shell Fork) | secret | 72 |  |  |
| side | Shell Shrine (extra) (off 1-02 Tidepool Cave) | optional | 84 | Tide Mosslings guard a shell chest |  |

Monster zones: 5 room groups, 11 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 0 boss.
Gates: 4 open, 2 gate-in, 2 gate-out, 4 objective-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 35 points (24 on the main legs, 2 on the exit leg, 9 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Pearl Shrine (Drowned Town)
Feel: drowned harbour town, coral, pink and aqua glow. **Interaction:** water machines: ride the water lift down, take the Tide Lens, defend the shrine through the Rising Tide (3 steps).

Recommended: seed 11269, route 1272 studs , 312 x 1032 studs.
Alternate: seed 15305, route 1272 studs, side rooms: 2-S1 Pearl Diver's Grave, Coral Garden (extra).

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Drained Hall | start | 72 |  |  |
|  | -> Grand Stair | trail | down 24 studs (stairs) | 3 pack(s), 216 studs |  |
| 1 | 2-02 Coral Plaza (in a pit) | arena | 48 | Tide Warriors + Reef Guard intro |  |
|  | -> Trail F | trail | flat | 2 pack(s), 144 studs | siren pools (pair) |
| 2 | Cascade Rim | junction | 48 |  | waterfall view |
|  | -> Cascade Stair | trail | down 12 studs (stairs) | 2 pack(s), 192 studs | waterfall beside the stair; siren pools (pair) |
| 3 | 2-03 Plunge Pool Landing | arena | 36 | Pearl Sirens on perch rocks + Tide Warriors | plunge pool; siren perch rocks |
|  | -> Water lift | trail | down 12 studs (lift) | 0 pack(s), 72 studs |  |
| 4 | 2-04 Lens Vault | arena | 24 | ambush from the floor drains | Tide Lens (lift it to start) |
|  | -> Shrine Walk | trail | flat | 1 pack(s), 120 studs |  |
| 5 | 2-05 Pearl Shrine | event | 24 | Rising Tide: 3 steps of Tide Warriors | Pearl Shrine (has HP); mini-boss:  Coral Crusher; hazard: outer ring floods each step; exit pad |
| side | 2-S1 Pearl Diver's Grave (off Cascade Rim) | secret | 48 |  |  |

Monster zones: 4 room groups, 8 trail packs (one about every 60 studs), 0 elite, 1 mini-boss, 0 boss.
Gates: 3 open, 3 gate-out, 4 gate-in, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 28 points (22 on the main legs, 2 on the exit leg, 4 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Shipwreck Halls (Siren Deep)
Feel: air-filled hall under the sea, broken wreck, deep blue light. **Interaction:** light siren lanterns (hold 2 s, calm circle blocks Siren Song) and free 3 trapped divers.

Recommended: seed 21414, route 1296 studs , 312 x 1176 studs.
Alternate: seed 25220, route 1344 studs, side rooms: 3-T1 Captain's Strongbox.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Hull Breach | start | 24 |  |  |
|  | -> Trail H (ship stairs) | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Cargo Hold | arena | 12 | Pearl Siren intro + Tide Warriors | 2 siren lanterns; hull-hole pools |
|  | -> Trail I | trail | flat | 1 pack(s), 96 studs | siren lantern |
| 2 | 3-03 Captain's Deck | arena | 12 | Reef Guard + Tide Oracle + Tide Warriors | Diver 1 (2 s) |
|  | -> Trail J (Chain Bridge) | trail | down 10 studs (ramp) | 2 pack(s), 168 studs | bridge |
| 3 | 3-04 Flooded Gun Deck | arena | 0 | Eel Lurkers + Tide Warriors | Diver 2; hazard: deep eel lanes |
|  | -> Trail K | trail | flat | 0 pack(s), 72 studs | siren pools (pair); siren lantern |
| 4 | 3-05 Siren Hall (Keel Gate) | arena | 0 | Siren Queen calls Tide Warriors every 15 s | Diver 3 + 3 siren lanterns; elite: Siren Queen |
|  | -> Glass Way (air tunnel) | trail | down 10 studs (ramp) | 1 pack(s), 120 studs | air tunnel |
| 5 | B-01 Hydra Lair | boss | -12 |  | boss: Drowned Hydra; 4 tide valves; exit pad |
| side | 3-T1 Captain's Strongbox (off 3-03 Captain's Deck) | optional | 12 | elite guard | Strongbox guard |
| side | Diver's Stash (extra) (off 3-02 Cargo Hold) | optional | 12 | Tide Warriors |  |

Monster zones: 6 room groups, 7 trail packs (one about every 60 studs), 2 elite, 0 mini-boss, 1 boss.
Gates: 3 open, 4 gate-in, 6 gate-out, 1 boss-gate. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 31 points (18 on the main legs, 2 on the exit leg, 11 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
