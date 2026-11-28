#!/usr/bin/env python3
"""Independent re-check of exported layouts (does not reuse the generator's code).
Usage: python3 check-layouts.py [--route MIN MAX] out-dungeons/<key>   (or several dirs; default route 950-1350). Exit code 1 on any failure."""
import json, glob, math, sys
CELL = 24
fails = 0
args = sys.argv[1:]; RMIN, RMAX = 950, 1350
if args[:1] == ['--route']: RMIN, RMAX = float(args[1]), float(args[2]); args = args[3:]
for d in args:
    for f in sorted(glob.glob(d + '/Z*.json')):
        j = json.load(open(f)); probs = []
        parts = [p for p in j['parts'] if p['walkable'] and not p['overlay']]
        cells = [(p['id'], p['name'], i, c) for p in parts for i, c in enumerate(p['cells'])]
        seen = set()
        for _, _, _, c in cells:
            k = (c['x'], c['z'])
            if k in seen: probs.append('overlapping cells at %s' % (k,))
            seen.add(k)
        # separation: edge gap >= 40 studs between areas whose floors differ by more than 6 studs
        mind = 1e9
        for a in range(len(cells)):
            A = cells[a]
            for b in range(a + 1, len(cells)):
                B = cells[b]
                if abs(A[3]['y'] - B[3]['y']) <= 6: continue
                if A[1] == B[1] and abs(A[2] - B[2]) <= 4: continue          # along the same trail / stair
                if A[0] == B[0] and 'basin' in (A[3]['kind'], B[3]['kind']): continue  # draining basin inside its room
                gap = math.hypot(max(0, abs(A[3]['x'] - B[3]['x']) - CELL), max(0, abs(A[3]['z'] - B[3]['z']) - CELL))  # nearest edge/corner gap
                mind = min(mind, gap)
        if mind < 40: probs.append('areas at different heights only %d studs apart' % mind)
        # arenas <= 140
        for p in parts:
            if p['type'] in ('arena', 'event'):
                xs = [c['x'] for c in p['cells']]; zs = [c['z'] for c in p['cells']]
                if max(xs) - min(xs) + CELL > 140 or max(zs) - min(zs) + CELL > 140: probs.append('arena too big: ' + p['name'])
        # a trail may not bend back beside itself (U-turn with one cell between the legs)
        for p in parts:
            if 'trail' in p['type']:
                cs = p['cells']
                for a in range(len(cs)):
                    for b in range(a + 3, len(cs)):
                        if abs(cs[a]['x'] - cs[b]['x']) + abs(cs[a]['z'] - cs[b]['z']) <= 2 * CELL: probs.append('trail touches itself: ' + p['name'])
        # one-way down + slopes (lifts exempt)
        pts = [(q['distance'], q['y']) for r in j['routeProfile'] for q in r['points']]
        for (d0, y0), (d1, y1) in zip(pts, pts[1:]):
            if y1 > y0 + 0.01: probs.append('route climbs at %d' % d0)
            if d1 > d0 and (y0 - y1) / (d1 - d0) > 0.2 + 1e-6:
                lift = any(c['kind'] == 'lift' for p in parts for c in p['cells'])
                if not lift: probs.append('slope %.2f at %d' % ((y0 - y1) / (d1 - d0), d0))
        # south entry: every door pair is a north/south pair
        for dr in j['doors']:
            if {dr['fromPoint']['side'], dr['toPoint']['side']} != {'North', 'South'}: probs.append('door not north/south: %s' % dr['kind'])
        L = j.get('routeLengthStuds', 0)
        if not (RMIN <= L <= RMAX): probs.append('route %d studs (want %d-%d)' % (L, RMIN, RMAX))
        if not j.get('autorunGuide'): probs.append('no AutoRun guide points')
        print('%-40s route %5d  min gap %4d  %s' % (f[-40:], L, mind if mind < 1e9 else -1, 'OK' if not probs else 'FAIL: ' + '; '.join(sorted(set(probs)))))
        fails += bool(probs)
sys.exit(1 if fails else 0)
