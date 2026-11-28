# Dungeon layout concepts - progress (28 Nov 2026)

Dungeon list (Game Design v2 sheet, Maps tab): 0 Lantern Hollow, 1 Mossgate Ruins, 2 Sunken Grotto, 3 Ember Forge,
4 Bone Barrows, 5 Stormspire, 6 Rimeback Peaks, 7 Duneglass Ruins, 8 Crystal Depths, 9 Abyssal Rift, 10 Eclipse Citadel.
Skipped (finished maps in the game): 0, 1, 3.

Run: `export PATH=$HOME/.dotnet:$PATH; dotnet run -c Release -- dungeons out-dungeons <key>`, then
`python3 -I check-layouts.py out-dungeons/<key>` and `./make-dungeon-sheet.sh <key>`. Data: `Dungeons/Catalog.cs`.

Update 28 Nov (late): all 8 regenerated after fixing the 40-stud gap check (diagonal corners) and lowering zone heights so boss floors end at y-12; 48/48 layouts pass `check-layouts.py`.

| # | Dungeon | Status | Sheet |
|---|---|---|---|
| 2 | Sunken Grotto | done: rec + alt per zone, all checks pass | out-dungeons/02-sunken-grotto/02-sunken-grotto-sheet.png |
| 4 | Bone Barrows | done: rec + alt per zone, all checks pass | out-dungeons/04-bone-barrows/04-bone-barrows-sheet.png |
| 5 | Stormspire | done: rec + alt per zone, all checks pass | out-dungeons/05-stormspire/05-stormspire-sheet.png |
| 6 | Rimeback Peaks | done: rec + alt per zone, all checks pass | out-dungeons/06-rimeback-peaks/06-rimeback-peaks-sheet.png |
| 7 | Duneglass Ruins | done: rec + alt per zone, all checks pass | out-dungeons/07-duneglass-ruins/07-duneglass-ruins-sheet.png |
| 8 | Crystal Depths | done: rec + alt per zone, all checks pass | out-dungeons/08-crystal-depths/08-crystal-depths-sheet.png |
| 9 | Abyssal Rift | done: rec + alt per zone, all checks pass | out-dungeons/09-abyssal-rift/09-abyssal-rift-sheet.png |
| 10 | Eclipse Citadel | done: rec + alt per zone, all checks pass | out-dungeons/10-eclipse-citadel/10-eclipse-citadel-sheet.png |
