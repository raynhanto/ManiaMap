# Dungeon layout concepts - progress (28 Nov 2026)

Dungeon list (Game Design v2 sheet, Maps tab): 0 Lantern Hollow, 1 Mossgate Ruins, 2 Sunken Grotto, 3 Ember Forge,
4 Bone Barrows, 5 Stormspire, 6 Rimeback Peaks, 7 Duneglass Ruins, 8 Crystal Depths, 9 Abyssal Rift, 10 Eclipse Citadel.
Skipped (finished maps in the game): 0, 1, 3.

Run: `export PATH=$HOME/.dotnet:$PATH; dotnet run -c Release -- dungeons out-dungeons <key>`, then
`python3 -I check-layouts.py out-dungeons/<key>` and `./make-dungeon-sheet.sh <key>`. Data: `Dungeons/Catalog.cs`.

**Phase 1 (owner decision, 28 Nov): 5 dungeons = 0 Lantern Hollow, 1 Mossgate Ruins, 2 Sunken Grotto, 3 Ember Forge, 4 Bone Barrows.**
Dungeons 5-10 stay on paper for later updates. Phase 1 builds path, side walls, doors/gates, monster spawns and AutoRun guide points only (no dressing yet).
Review cards for 2 and 4 (recommended layout only): `out-dungeons/<key>/review/` = `overview.png` + `Z1-card.png`..`Z3-card.png`,
made with `python3 make-review-cards.py 02-sunken-grotto 04-bone-barrows`.

**Length (owner, 28 Nov evening): phase-1 maps must be the same length as the game's maps or longer.**
In-game routes per zone: Mossgate about 1,630 studs, Ember Forge about 1,970 (Lantern Hollow, 1 zone, about 1,080).
Sunken Grotto and Bone Barrows now use 1,650-2,100 studs per zone (`RouteMin/RouteMax` in Catalog.cs):
Grotto recommended 1,776 / 1,704 / 1,656 (5,136 in all); Barrows 1,752 / 1,800 / 1,896 (5,448). Check with
`python3 -I check-layouts.py --route 1650 2100 out-dungeons/<key>`. New rule in the generator and the check:
a trail may not U-turn beside itself (one cell of rock between its legs). Grotto zone 2 alternate lost the extra
Coral Garden room (with the longer trails it always touched another room).
Dungeons 5-10 still have the old short routes and 16 of their 36 layouts break the new U-turn rule: regenerate them when they come back.

Update 28 Nov (late): all 8 regenerated after fixing the 40-stud gap check (diagonal corners) and lowering zone heights so boss floors end at y-12; 48/48 layouts pass `check-layouts.py`.

| # | Dungeon | Status | Sheet |
|---|---|---|---|
| 2 | Sunken Grotto | PHASE 1. done: rec + alt per zone, all checks pass; review cards in review/ | out-dungeons/02-sunken-grotto/02-sunken-grotto-sheet.png |
| 4 | Bone Barrows | PHASE 1. done: rec + alt per zone, all checks pass; review cards in review/ | out-dungeons/04-bone-barrows/04-bone-barrows-sheet.png |
| 5 | Stormspire | later (on paper). done: rec + alt per zone, all checks pass | out-dungeons/05-stormspire/05-stormspire-sheet.png |
| 6 | Rimeback Peaks | later (on paper). done: rec + alt per zone, all checks pass | out-dungeons/06-rimeback-peaks/06-rimeback-peaks-sheet.png |
| 7 | Duneglass Ruins | later (on paper). done: rec + alt per zone, all checks pass | out-dungeons/07-duneglass-ruins/07-duneglass-ruins-sheet.png |
| 8 | Crystal Depths | later (on paper). done: rec + alt per zone, all checks pass | out-dungeons/08-crystal-depths/08-crystal-depths-sheet.png |
| 9 | Abyssal Rift | later (on paper). done: rec + alt per zone, all checks pass | out-dungeons/09-abyssal-rift/09-abyssal-rift-sheet.png |
| 10 | Eclipse Citadel | later (on paper). done: rec + alt per zone, all checks pass | out-dungeons/10-eclipse-citadel/10-eclipse-citadel-sheet.png |
