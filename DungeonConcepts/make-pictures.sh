#!/bin/bash
# Turns out/*.svg into PNGs using Chrome (headless), plus one contact sheet per zone.
cd "$(dirname "$0")/out" || exit 1
CH="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
for f in Z*.svg; do b=${f%.svg}
  w=$(grep -o "width='[0-9]*'" $f | head -1 | tr -dc 0-9); h=$(grep -o "height='[0-9]*'" $f | head -1 | tr -dc 0-9)
  "$CH" --headless=new --disable-gpu --hide-scrollbars --screenshot=$b.png --window-size=$w,$((h+90)) file://$PWD/$f >/dev/null 2>&1
done
for z in 1 2 3; do
  { echo "<body style='margin:0;background:#faf7f0;display:flex;gap:8px;align-items:flex-start'>"; for v in A B C D; do echo "<img src='Z$z-$v.png' style='height:1000px'>"; done; } > sheet$z.html
  "$CH" --headless=new --disable-gpu --hide-scrollbars --screenshot=Zone$z-all-candidates.png --window-size=2400,1010 file://$PWD/sheet$z.html >/dev/null 2>&1; rm sheet$z.html
done
