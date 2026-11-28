# Dungeon 5: Stormspire - layout concepts

Theme: Lightning-struck sky tower. Boss: Storm Roc. Mini-boss: Gale Matron. Twist: Storm: hits arc a small shock to the nearest other player.
Hazards: Lightning strike circles, wind gusts push 6 studs (railings, no fall death).
Source: Sheet Maps tab room tables (DEC-064) + Notion 'Stormspire: Level Design v1'.
Notes: HEIGHT CONFLICT: a sky tower naturally climbs UP (the lift rises), but the standing rule is one-way step-DOWNS, so these layouts descend. If the owner wants the tower to climb, the same layouts can be flipped to one-way step-ups (still no stacking). Zone 2 bridges are straight decks across open air (no room under them).

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `05-stormspire-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Lower Spire
Feel: cracked brass dynamos, storm coils, tower base. **Interaction:** charge the 3 storm coils (stand within 6 studs for 6 s) to start the lift.

Recommended: seed 1506, route 1128 studs , 288 x 912 studs.
Alternate: seed 5501, route 1200 studs, side rooms: 1-S1 Rooftop Nook.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Foyer Landing | start | 60 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 1 | 1-02 Spire Foot | arena | 48 | SML:3 HP:2 / SSS:2 | hazard: lightning circles every 10 s |
|  | -> Trail B | trail | flat | 2 pack(s), 144 studs | lightning circle |
| 2 | 1-03 Coil Hall | arena | 48 | SSG:1 SML:2 / SMM:1 SLS:1 | Storm coil 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 3 | 1-04 Cable Stair | arena | 36 | HP:4 / SW:1 SML:2 | hazard: harpy dives |
|  | -> Trail D | trail | flat | 2 pack(s), 168 studs | lightning circle |
| 4 | 1-05 Twin Coils | arena | 36 | SSG:1 SSS:2 / HP:3 SW:1 / SMM:1 SML:2 | Storm coil 2; Storm coil 3 + lift; exit pad |
| side | 1-T1 Lightning Cache (off 1-03 Coil Hall) | optional | 48 | guarded chest |  |
| side | 1-S1 Rooftop Nook (off 1-04 Cable Stair) | secret | 36 |  |  |

Monster zones: 5 room groups, 9 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 4 gate-in, 4 gate-out, 2 open, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 33 points (22 on the main legs, 2 on the exit leg, 9 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Wind Bridges
Feel: open wind bridges with rails, sky, harpy roosts. **Interaction:** cross the spans while gusts push (crank the windvane to lower the last span).

Recommended: seed 11516, route 984 studs , 264 x 864 studs.
Alternate: seed 15500, route 1008 studs, side rooms: 2-03 Rookery.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Gate Landing | start | 36 |  |  |
|  | -> Trail A | trail | down 11 studs (ramp) | 2 pack(s), 168 studs | bridge |
| 1 | 2-02 First Bridge | arena | 24 | HP:4 SSS:1 / SLS:2 | hazard: gust every 10 s |
|  | -> Trail B | trail | flat | 2 pack(s), 192 studs | bridge; wind gust lane |
| 2 | 2-03 Anchor Platform (Notion v1) | arena | 24 | Harpies + Skyhook Warden (placeholder) | Windvane crank (hold 6 s) |
|  | -> Trail C | trail | down 11 studs (ramp) | 3 pack(s), 216 studs | bridge |
| 3 | 2-04 Matron's Perch | event | 12 | HP:4 / SW:1 SSS:2 / SSG:1 SMM:1 HP:3 / GM:1 | mini-boss:  Gale Matron; hazard: gusts on the perch; exit pad |
| side | 2-03 Rookery (off 2-02 First Bridge) | optional | 24 | SFO:1 SML:2 / HP:3 | Storm Overseer |
| side | 2-S1 Windmill Loft (off 2-03 Anchor Platform (Notion v1)) | secret | 24 |  |  |

Monster zones: 4 room groups, 8 trail packs (one about every 60 studs), 1 elite, 1 mini-boss, 0 boss.
Gates: 2 open, 3 gate-in, 3 gate-out, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 27 points (15 on the main legs, 2 on the exit leg, 10 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Spire Crown
Feel: crown of lightning rods, wind lanes. **Interaction:** ground the 4 lightning rods (stand on the rod plate 4 s).

Recommended: seed 21526, route 1272 studs , 312 x 1176 studs.
Alternate: seed 25535, route 1248 studs, side rooms: 3-S1 Lightning Archive.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Crown Stair | start | 12 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Crown Gallery | arena | 0 | SSG:1 SLS:2 / SML:3 | hazard: ungrounded rods strike every 12 s |
|  | -> Trail B | trail | flat | 0 pack(s), 72 studs |  |
| 2 | 3-03 West Rod Terrace | arena | 0 | SW:1 HP:3 / SMM:1 SSS:2 | Lightning rod 1; Lightning rod 2 |
|  | -> Trail C | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 3 | 3-04 East Rod Terrace | arena | -12 | SFO:1 SLS:1 / SSG:1 SML:2 HP:2 | Lightning rod 3; Lightning rod 4; elite: Storm Overseer |
|  | -> Trail D | trail | flat | 0 pack(s), 72 studs |  |
| 4 | 3-05 Sky Gate | arena | -12 | SML:3 SW:1 / SSS:2 SMM:1 / HP:4 SLS:1 |  |
|  | -> Trail E | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 5 | B-01 Eye of the Storm | boss | -24 |  | boss: Storm Roc; 4 lightning rods at the edges; exit pad |
| side | 3-T1 Thunder Vault (off 3-03 West Rod Terrace) | optional | 0 | elite guard | Thunder Elemental |
| side | 3-S1 Lightning Archive (off 3-04 East Rod Terrace) | secret | -12 |  |  |

Monster zones: 5 room groups, 4 trail packs (one about every 60 studs), 2 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 24 points (13 on the main legs, 2 on the exit leg, 9 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
