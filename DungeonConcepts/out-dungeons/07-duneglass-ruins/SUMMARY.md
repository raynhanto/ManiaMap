# Dungeon 7: Duneglass Ruins - layout concepts

Theme: Desert sun ruins of glass and sandstone. Boss: The Gilded Sphinx. Mini-boss: Sand Colossus. Twist: Dune: 10% Evasion until first hit (sand veil).
Hazards: Sun beam lanes burn; hot sand -10% speed; wrong rune tile burns.
Source: Sheet Maps tab + Notion 'Sunscorch Ruins: Level Design v1' (old name).
**Placeholders:** room names are from the Notion v1 page; the monster lists per room are placeholders (the sheet has no room tables for this dungeon yet).
Notes: Room names come from the 17 Nov Notion page (old name Sunscorch Ruins). Monster lists are placeholders from the sheet roster (Dune variants, Scarab Swarm, Tomb Mummy).

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `07-duneglass-ruins-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Sand Courts
Feel: buried desert city, sun-baked courts, bronze mirrors. **Interaction:** turn the 4 sun mirrors (3 s; mirrors 3 and 4 within 15 s of each other).

Recommended: seed 1720, route 1152 studs , 360 x 912 studs.
Alternate: seed 5701, route 1104 studs, side rooms: 1-S1 Hidden Cistern.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Gate Steps | start | 60 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 144 studs |  |
| 1 | 1-02 Dust Court | arena | 48 | Dune Mosslings + Scarab Swarm |  |
|  | -> Trail B | trail | flat | 2 pack(s), 168 studs | sun beam lane |
| 2 | 1-03 Mirror Court A | arena | 48 | Dune SlateGuard + Dune SlateSlingers | Sun mirror 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 144 studs |  |
| 3 | 1-04 Serpent Colonnade | arena | 36 | Tomb Mummies + Dune Burrowroots | Sun mirror 2 |
|  | -> Trail D | trail | flat | 2 pack(s), 144 studs | sun beam lane |
| 4 | 1-05 Sundial Court | arena | 36 | Scarab Swarms + Dune Rattlebones + Tomb Mummy | Sun mirrors 3 + 4; exit pad |
| side | 1-T1 Merchant's Stash (off 1-03 Mirror Court A) | optional | 48 | guarded chest |  |
| side | 1-S1 Hidden Cistern (off 1-04 Serpent Colonnade) | secret | 36 |  |  |

Monster zones: 5 room groups, 9 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 4 gate-in, 4 gate-out, 2 open, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 33 points (21 on the main legs, 2 on the exit leg, 10 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Hall of Riddles
Feel: gilded halls, rune floor tiles, mummies. **Interaction:** rune floor puzzle: stand on the tile that matches the symbol (3 rounds, 10 s each).

Recommended: seed 11709, route 1032 studs , 480 x 744 studs.
Alternate: seed 15708, route 1032 studs, side rooms: 2-T1 Gilded Treasury.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Riddle Gate | start | 36 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 3 pack(s), 216 studs |  |
| 1 | 2-02 Mummy Gallery | arena | 24 | Tomb Mummies + Dune Rattlebones |  |
|  | -> Trail B | trail | flat | 2 pack(s), 192 studs | hot sand |
| 2 | 2-03 Rune Antechamber | arena | 24 | Dune SlateGuard + Scarab Swarm | Rune wall (lesson) |
|  | -> Trail C | trail | down 12 studs (stairs) | 3 pack(s), 216 studs |  |
| 3 | 2-04 Hall of Riddles | event | 12 | Rune rounds: Tomb Mummies, Scarab Swarms | Rune floor (3 rounds); hazard: wrong tile burns; mini-boss:  Sand Colossus; exit pad |
| side | 2-T1 Gilded Treasury (off 2-03 Rune Antechamber) | optional | 24 | elite guard | Bronze Sentinel |

Monster zones: 4 room groups, 9 trail packs (one about every 60 studs), 1 elite, 1 mini-boss, 0 boss.
Gates: 3 gate-in, 3 gate-out, 2 open. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 24 points (17 on the main legs, 2 on the exit leg, 5 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Inner Vault
Feel: vault chambers, scarab idols, pulsing beam lanes. **Interaction:** break the 3 scarab idols.

Recommended: seed 21721, route 1248 studs , 312 x 1176 studs.
Alternate: seed 25727, route 1224 studs, side rooms: 3-S1 Beetle Burrow.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Vault Entry | start | 12 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Scarab Hall | arena | 0 | Scarab Swarms + Dune Mosslings |  |
|  | -> Trail B | trail | flat | 1 pack(s), 96 studs | sun beam lane |
| 2 | 3-03 Idol Chamber I | arena | 0 | Tomb Mummies + Dune SlateGuard | Scarab idol 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 3 | 3-04 Idol Chamber II | arena | -12 | Dune Burrowroots + Scarab Swarm | Scarab idol 2 |
|  | -> Trail D | trail | flat | 1 pack(s), 96 studs | sun beam lane |
| 4 | 3-05 Idol Chamber III | arena | -12 | Tomb Mummies + Dune Rattlebones + Dune SlateSlingers | Scarab idol 3 |
|  | -> Trail E | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 5 | B-01 Sphinx Terrace | boss | -24 |  | boss: The Gilded Sphinx; 8 rune plates + 4 sun mirrors; exit pad |
| side | 3-T1 Royal Strongbox (off 3-03 Idol Chamber I) | optional | 0 | elite guard | Bronze Sentinel |
| side | 3-S1 Beetle Burrow (off 3-04 Idol Chamber II) | secret | -12 |  |  |

Monster zones: 5 room groups, 6 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 25 points (13 on the main legs, 2 on the exit leg, 10 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
