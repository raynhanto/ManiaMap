# Dungeon 4: Bone Barrows - layout concepts

Theme: Haunted burial mounds under a grey sky. Boss: The Barrow King. Mini-boss: Grave Knight. Twist: Grave: hits lower healing received by 10% for 3 s.
Hazards: Curse zones (healing -50% inside) until each seal breaks; mist.
Source: Sheet Maps tab room tables (DEC-064) + Notion 'Bone Barrows: Level Design v1'.
Notes: Room names and waves are the sheet's (newer than Notion). '2-03b Skull Gallery' comes from the Notion v1 page so zone 2 has three fights before the event; the sheet has no wave table for it.

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `04-bone-barrows-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Barrow Fields
Feel: grey mist over burial mounds, crooked grave lanterns. **Interaction:** light the 4 grave lanterns (stand 3 s; lit circle stops curse zones and Rattlebone reassembly).

Recommended: seed 1604, route 1752 studs , 528 x 1368 studs.
Alternate: seed 5413, route 1728 studs, side rooms: 1-S1 Hollow Stump Cellar.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Barrow Gate | start | 72 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 4 pack(s), 312 studs |  |
| 1 | 1-02 Mist Gate | arena | 60 | GH:4 / GH:3 GRB:1 | hazard: mist: enemies seen within 40 studs |
|  | -> Trail B | trail | flat | 4 pack(s), 312 studs | curse pool beside the trail |
| 2 | 1-03 Lantern Row | arena | 60 | GRB:2 GH:2 / GLS:2 | Grave lantern 1; Grave lantern 2 |
|  | -> Trail C | trail | down 12 studs (stairs) | 4 pack(s), 312 studs |  |
| 3 | 1-04 Sunken Mounds | arena | 48 | GBR:2 GH:3 / CW:1 GRB:1 | hazard: curse zone |
|  | -> Trail D | trail | flat | 4 pack(s), 264 studs | curse pool beside the trail |
| 4 | 1-05 Lantern Hill | arena | 48 | GSG:1 GRB:2 / GLS:1 GBC:1 GH:2 | Grave lantern 3; Grave lantern 4; exit pad |
| side | 1-T1 Gravedigger's Shed (off 1-03 Lantern Row) | optional | 60 | guarded chest |  |
| side | 1-S1 Hollow Stump Cellar (off 1-04 Sunken Mounds) | secret | 48 |  |  |

Monster zones: 5 room groups, 17 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 4 gate-in, 4 gate-out, 2 open, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 46 points (36 on the main legs, 2 on the exit leg, 8 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Ossuary
Feel: halls of stacked bones, bone piles, curse pools. **Interaction:** smash the bone heaps (each raises a Rattlebone every 10 s until smashed).

Recommended: seed 11485, route 1800 studs , 288 x 1296 studs.
Alternate: seed 15676, route 1656 studs, side rooms: 2-03 Charnel Vault, 2-T1 Skull Vault.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Ossuary Landing | start | 48 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 7 pack(s), 456 studs |  |
| 1 | 2-02 Bone Gallery | arena | 36 | GBC:1 GRB:2 / GH:3 GLS:1 |  |
|  | -> Trail B | trail | flat | 7 pack(s), 456 studs |  |
| 2 | 2-03b Skull Gallery | arena | 36 | Ghouls + Grave Lantern Shades (placeholder) |  |
|  | -> Trail C | trail | down 12 studs (stairs) | 7 pack(s), 456 studs |  |
| 3 | 2-04 Ossuary | event | 24 | GH:5 / GRB:3 GLS:1 / CW:1 GBC:1 GH:3 / GKN:1 GRB:2 | 6 bone heaps (3 hits each); mini-boss:  Grave Knight; exit pad |
| side | 2-03 Charnel Vault (off 2-02 Bone Gallery) | optional | 36 | CW:1 GSG:1 / GBR:2 GH:2 |  |

Monster zones: 4 room groups, 22 trail packs (one about every 60 studs), 0 elite, 1 mini-boss, 0 boss.
Gates: 2 open, 3 gate-in, 3 gate-out. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 36 points (30 on the main legs, 2 on the exit leg, 4 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Royal Tombs
Feel: long royal tombs, banners, sarcophagi, purple seal runes. **Interaction:** break the 3 cursed seals (crystal with HP; immune while a Bonebinder lives).

Recommended: seed 21517, route 1896 studs , 384 x 1392 studs.
Alternate: seed 25400, route 1872 studs, side rooms: 3-S1 Queen's Burial Niche.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Royal Stair | start | 24 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 3 pack(s), 240 studs |  |
| 1 | 3-02 Tomb Stair | arena | 12 | GSG:1 GRB:2 / GLS:2 GH:2 | hazard: curse zone |
|  | -> Trail B | trail | flat | 2 pack(s), 192 studs |  |
| 2 | 3-03 Seal of Bones | arena | 12 | GBC:1 GH:3 / CW:1 GBR:1 | Cursed seal 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 3 pack(s), 240 studs |  |
| 3 | 3-04 Seal of Ash | arena | 0 | GRB:3 GSG:1 / GLS:1 CW:1 GH:2 | Cursed seal 2 |
|  | -> Trail D | trail | flat | 3 pack(s), 216 studs |  |
| 4 | 3-05 Royal Gate | arena | 0 | GH:4 GRB:2 / GBC:1 GSG:1 GLS:1 | Cursed seal 3 |
|  | -> Trail E | trail | down 12 studs (stairs) | 3 pack(s), 240 studs |  |
| 5 | B-01 Throne Hall | boss | -12 |  | boss: The Barrow King; 4 spirit lanterns; exit pad |
| side | 3-T1 Royal Treasury (off 3-03 Seal of Bones) | optional | 12 | elite guard | Barrow Shieldbearer |
| side | 3-S1 Queen's Burial Niche (off 3-04 Seal of Ash) | secret | 0 |  |  |

Monster zones: 5 room groups, 15 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 40 points (29 on the main legs, 2 on the exit leg, 9 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
