#!/bin/bash
# Usage: ./make-dungeon-sheet.sh <key>  -> out-dungeons/<key>/*.png + <key>-sheet.png (row 1 recommended, row 2 alternate)
cd "$(dirname "$0")/out-dungeons/$1" || exit 1
CH="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
for f in Z*.svg; do b=${f%.svg}
  w=$(grep -o "width='[0-9]*'" $f | head -1 | tr -dc 0-9); h=$(grep -o "height='[0-9]*'" $f | head -1 | tr -dc 0-9)
  "$CH" --headless=new --disable-gpu --hide-scrollbars --screenshot=$b.png --window-size=$w,$((h+40)) file://$PWD/$f >/dev/null 2>&1
done
{ echo "<body style='margin:0;background:#faf7f0;font-family:Helvetica'>"
  for role in Rec Alt; do
    [ $role = Rec ] && t="RECOMMENDED" || t="ALTERNATE"
    echo "<div style='font-size:28px;font-weight:bold;padding:8px 14px'>$1 - $t</div><div style='display:flex;gap:10px;align-items:flex-start;padding:0 10px'>"
    for z in 1 2 3; do [ -f Z$z-$role.png ] && echo "<img src='Z$z-$role.png' style='height:1350px'>"; done
    echo "</div>"; done; } > sheet.html
"$CH" --headless=new --disable-gpu --hide-scrollbars --screenshot=$1-sheet.png --window-size=2600,2830 file://$PWD/sheet.html >/dev/null 2>&1; rm sheet.html
