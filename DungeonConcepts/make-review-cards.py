#!/usr/bin/env python3
"""Simple review cards for the owner (phase 1, 28 Nov).

Usage: python3 make-review-cards.py 02-sunken-grotto 04-bone-barrows
Reads out-dungeons/<key>/Z{1,2,3}-Rec.json and writes out-dungeons/<key>/review/:
  Z1-card.png, Z2-card.png, Z3-card.png  one big readable map per zone
  overview.png                           the 3 zones side by side with arrows
Shows only what gets built now: path, side walls, doors/gates, monster spots, AutoRun points.
"""
import json, os, re, subprocess, sys, html

ROOT = os.path.dirname(os.path.abspath(__file__))
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
C = 24  # studs per cell

PATH = "#efe6cf"; BG = "#ffffff"; WALL = "#2b2b2b"; INK = "#222"
RED = "#d62828"; FIGHT = "#e85d04"; TASK = "#1f6fd1"; BOSSC = "#7b2cbf"; SECRET = "#2a9d8f"
EXITC = "#2d9d3a"; GUIDE = "#1d3557"; SIDEG = "#5c7fa3"
W = 1200
FONT = "Helvetica, Arial, sans-serif"


def esc(s): return html.escape(str(s), quote=True)


def short_room(name):
    name = re.sub(r"\s*\(extra\)", " (extra)", name)
    name = re.sub(r"\s*\((?!extra)[^)]*\)", "", name)  # drop "(in a pit)", "(Keel Gate)"
    return name.strip()


def monster_count(label):
    """'GH:4 | GH:3 GRB:1' -> (8, 2 waves). No numbers -> (None, waves)."""
    waves = [w for w in label.split("|") if w.strip()]
    nums = [int(n) for n in re.findall(r":(\d+)", label)]
    if nums: return sum(nums), len(waves)
    m = re.match(r"\s*(\d+) waves", label)
    return None, (int(m.group(1)) if m else 1)


def load(key, z):
    return json.load(open(os.path.join(ROOT, "out-dungeons", key, f"Z{z}-Rec.json")))


def geometry(d):
    cells = {}  # (x,z) -> part index
    order = {}  # trail cell -> its place along the trail (cells are listed in walking order)
    for i, p in enumerate(d["parts"]):
        if not p.get("walkable", True): continue
        for k, c in enumerate(p["cells"]):
            cells[(c["x"], c["z"])] = i
            if "trail" in p["type"]: order[(c["x"], c["z"])] = k
    doors = {}
    for dr in d["doors"]:
        fp = dr["fromPoint"]; doors[(fp["x"], fp["z"])] = dr
    walls, openings = [], []
    for (x, z), i in cells.items():
        for nx, nz, (ax, az, bx, bz), mid in (
            (x, z - C, (x, z, x + C, z), (x + 12, z)),
            (x, z + C, (x, z + C, x + C, z + C), (x + 12, z + C)),
            (x - C, z, (x, z, x, z + C), (x, z + 12)),
            (x + C, z, (x + C, z, x + C, z + C), (x + C, z + 12))):
            j = cells.get((nx, nz))
            if j == i:
                # a trail that bends back beside itself: wall between its two legs
                if (x, z) in order and abs(order[(x, z)] - order[(nx, nz)]) > 1: walls.append((ax, az, bx, bz))
                continue
            if j is not None and mid in doors: continue  # doorway between two parts
            if j is not None and mid not in doors:
                walls.append((ax, az, bx, bz)); continue
            walls.append((ax, az, bx, bz))
    return cells, walls


class Card:
    def __init__(s, d, key, z):
        s.d, s.key, s.z = d, key, z
        sw, sd = d["size"]["widthStuds"], d["size"]["depthStuds"]
        s.sc = min(1900 / sd, 640 / sw)
        s.mw, s.mh = sw * s.sc, sd * s.sc
        s.ox = (W - s.mw) / 2; s.oy = 150
        s.o = []

    def P(s, x, z): return s.ox + x * s.sc, s.oy + z * s.sc

    def add(s, t): s.o.append(t)

    def text(s, x, y, t, size=20, fill=INK, weight="bold", anchor="middle", halo=True):
        h = f" stroke='white' stroke-width='{max(3, size // 5)}' paint-order='stroke' stroke-linejoin='round'" if halo else ""
        s.add(f"<text x='{x:.1f}' y='{y:.1f}' font-size='{size}' font-weight='{weight}' fill='{fill}' text-anchor='{anchor}' font-family='{FONT}'{h}>{esc(t)}</text>")

    def pill(s, x, y, t, color, size=20, dashed=False):
        w = len(t) * size * 0.66 + 16; h = size + 12
        da = " stroke-dasharray='6 4'" if dashed else ""
        s.add(f"<rect x='{x - w / 2:.1f}' y='{y - h / 2:.1f}' width='{w:.1f}' height='{h}' rx='{h / 2}' fill='{color}' stroke='white' stroke-width='3'{da}/>")
        s.add(f"<text x='{x:.1f}' y='{y + size * 0.36:.1f}' font-size='{size}' font-weight='bold' fill='white' text-anchor='middle' font-family='{FONT}'>{esc(t)}</text>")

    def build(s):
        d = s.d
        cells, walls = geometry(d)
        # path
        for (x, z) in cells:
            px, py = s.P(x, z)
            s.add(f"<rect x='{px - .6:.1f}' y='{py - .6:.1f}' width='{C * s.sc + 1.2:.1f}' height='{C * s.sc + 1.2:.1f}' fill='{PATH}'/>")
        # stairs hatch + lift word
        for p in d["parts"]:
            for c in p["cells"]:
                if c["kind"] in ("stairs",):
                    px, py = s.P(c["x"], c["z"])
                    for k in range(1, 4):
                        yy = py + k * C * s.sc / 4
                        s.add(f"<line x1='{px + 4:.1f}' y1='{yy:.1f}' x2='{px + C * s.sc - 4:.1f}' y2='{yy:.1f}' stroke='#b9a57a' stroke-width='2'/>")
            if any(c["kind"] == "lift" for c in p["cells"]):
                xs = [c["x"] for c in p["cells"]]; zs = [c["z"] for c in p["cells"]]
                px, py = s.P((min(xs) + max(xs)) / 2 + 12, (min(zs) + max(zs)) / 2 + 12)
                s.text(px, py + 5, "LIFT", 14, "#8a6d2b")
        # walls
        for ax, az, bx, bz in walls:
            x1, y1 = s.P(ax, az); x2, y2 = s.P(bx, bz)
            s.add(f"<line x1='{x1:.1f}' y1='{y1:.1f}' x2='{x2:.1f}' y2='{y2:.1f}' stroke='{WALL}' stroke-width='7' stroke-linecap='square'/>")
        # doors / gates
        kinds = {"gate-in": ("FIGHT", FIGHT, False), "gate-out": ("FIGHT", FIGHT, False),
                 "objective-gate": ("TASK", TASK, False), "boss-gate": ("BOSS", BOSSC, False),
                 "secret": ("SECRET", SECRET, True)}
        for dr in d["doors"]:
            if dr["kind"] not in kinds: continue
            word, col, dashed = kinds[dr["kind"]]
            fp = dr["fromPoint"]; x, z = fp["x"], fp["z"]
            if fp["side"] in ("North", "South"):
                x1, y1 = s.P(x - 12, z); x2, y2 = s.P(x + 12, z)
            else:
                x1, y1 = s.P(x, z - 12); x2, y2 = s.P(x, z + 12)
            da = " stroke-dasharray='8 5'" if dashed else ""
            s.add(f"<line x1='{x1:.1f}' y1='{y1:.1f}' x2='{x2:.1f}' y2='{y2:.1f}' stroke='{col}' stroke-width='11'{da}/>")
            s.gates.append((x1, x2, y2, word, col, dashed))
        for p in d["parts"]:
            for f in p["features"]:
                if f["kind"] == "pad":
                    px, py = s.P(f["x"], f["z"])
                    s.add(f"<rect x='{px - 28:.1f}' y='{py - 24:.1f}' width='56' height='48' rx='6' fill='{EXITC}' stroke='white' stroke-width='3'/>")
                    s.pads.append((px, py)); s.mons.append((px - 50, py)); s.mons.append((px, py))
        # AutoRun guide points: main branch 1..N, side branches a1.., b1..
        n = 0; letters = {}
        for g in d["autorunGuide"]:
            if g["branch"] == "main":
                n += 1; lab, col = str(n), GUIDE
            else:
                L = letters.setdefault(g["branch"], "abcdef"[len(letters)])
                lab, col = f"{L}{g['order']}", SIDEG
            px, py = s.P(g["x"], g["z"])
            r = 15 if len(lab) < 3 else 17
            lx, ly_ = px, py
            if any(abs(px - gx) < 26 and abs(py - gy) < 26 for gx, gy in s.gpts):
                lx = px - 34  # two points at one spot: put the later number beside it with a tick
                s.guide_svg.append(f"<line x1='{px:.1f}' y1='{py:.1f}' x2='{lx:.1f}' y2='{py:.1f}' stroke='{col}' stroke-width='3'/>")
            s.gpts.append((px, py))
            s.guide_svg.append(f"<circle cx='{lx:.1f}' cy='{ly_:.1f}' r='{r}' fill='{col}' stroke='white' stroke-width='2.5'/>")
            s.guide_svg.append(f"<text x='{lx:.1f}' y='{ly_ + 5.5:.1f}' font-size='15' font-weight='bold' fill='white' text-anchor='middle' font-family='{FONT}'>{lab}</text>")
        s.guide_count = n
        # monster spots
        for p in d["parts"]:
            for f in p["features"]:
                k = f["kind"]; px, py = s.P(f["x"], f["z"])
                if k == "pad":
                    pass
                elif k == "pack":
                    if any(abs(px - gx) < 22 and abs(py - gy) < 22 for gx, gy in s.gpts): px += 17; py -= 17
                else:
                    if k in ("elite", "miniboss"):
                        xs = [c["x"] for c in p["cells"]]; zs = [c["z"] for c in p["cells"]]
                        x0, y0 = s.P(min(xs), min(zs)); x1, y1 = s.P(max(xs) + C, max(zs) + C)
                        px = min(max(px, x0 + 44), x1 - 44); py = min(max(py, y0 + 44), y1 - 60)
                    rr = {"group": 30, "boss": 44}.get(k, 26)
                    xs = [c["x"] for c in p["cells"]]; zs = [c["z"] for c in p["cells"]]
                    bx0, by0 = s.P(min(xs), min(zs)); bx1, by1 = s.P(max(xs) + C, max(zs) + C)
                    def bad(qx, qy):
                        sc_ = 0
                        sc_ += 4 * sum(1 for gx, gy in s.gpts if abs(qx - gx) < rr + 16 and abs(qy - gy) < rr + 16)
                        sc_ += 3 * sum(1 for ox, oy in s.mons if abs(qx - ox) < rr + 34 and abs(qy - oy) < rr + 34)
                        if not (bx0 <= qx <= bx1 and by0 <= qy <= by1): sc_ += 20
                        elif not (bx0 + rr <= qx <= bx1 - rr and by0 + rr <= qy <= by1 - rr): sc_ += 2
                        return sc_
                    if bad(px, py):
                        best = (bad(px, py), 0, 0)
                        for dx in (0, -40, 40, -70, 70):
                            for dy in (0, 40, -40, 70, -70):
                                b = bad(px + dx, py + dy) + (abs(dx) + abs(dy)) / 1000
                                if b < best[0]: best = (b, dx, dy)
                        px += best[1]; py += best[2]
                    s.mons.append((px, py))
                if k == "pack":
                    s.add(f"<circle cx='{px:.1f}' cy='{py:.1f}' r='9' fill='{RED}' stroke='white' stroke-width='2'/>")
                elif k == "group" and f["label"] == "elite guard":
                    pass
                elif k == "group":
                    n, waves = monster_count(f["label"])
                    s.add(f"<circle cx='{px:.1f}' cy='{py:.1f}' r='27' fill='{RED}' stroke='white' stroke-width='3'/>")
                    s.add(f"<text x='{px:.1f}' y='{py + 9:.1f}' font-size='26' font-weight='bold' fill='white' text-anchor='middle' font-family='{FONT}'>{'?' if n is None else n}</text>")
                    if waves > 1: s.text(px, py + 47, f"{waves} waves", 18, RED)
                elif k == "elite":
                    r = 20
                    s.add(f"<polygon points='{px},{py - r} {px + r},{py} {px},{py + r} {px - r},{py}' fill='{RED}' stroke='{INK}' stroke-width='3'/>")
                    s.text(px, py + r + 22, "Elite", 18, RED)
                elif k == "miniboss":
                    r = 26
                    s.add(f"<polygon points='{px},{py - r} {px + r},{py + r * .8} {px - r},{py + r * .8}' fill='{RED}' stroke='{INK}' stroke-width='3'/>")
                    s.text(px, py + r + 26, "Mini-boss", 18, RED)
                elif k == "boss":
                    import math
                    pts = []
                    for i in range(10):
                        rr = 40 if i % 2 == 0 else 17; a = -math.pi / 2 + i * math.pi / 5
                        pts.append(f"{px + rr * math.cos(a):.1f},{py + rr * math.sin(a):.1f}")
                    s.add(f"<polygon points='{' '.join(pts)}' fill='{RED}' stroke='{INK}' stroke-width='3'/>")
                    s.text(px, py + 62, "BOSS", 22, RED)
                elif k == "pad":
                    pass
        s.o.extend(s.guide_svg)  # guide numbers drawn on top of monster icons
        for px, py in s.pads:
            s.pill(px - 74, py, "EXIT", EXITC, 20)
        # gate words on top
        for x1, x2, y, word, col, dashed in s.gates:
            w = len(word) * 18 * 0.66 + 16
            def hits(cx): return any(abs(cx - gx) < w / 2 + 14 and abs(y - gy) < 30 for gx, gy in s.gpts)
            cx = x2 + 6 + w / 2
            if hits(cx) and not hits(x1 - 6 - w / 2): cx = x1 - 6 - w / 2
            s.pill(cx, y, word, col, 18, dashed)
        # start + room names + heights (in the side gutters with leader lines)
        labels = []
        for p in d["parts"]:
            if p["type"] in ("trail", "secret-trail", "junction"): continue
            xs = [c["x"] for c in p["cells"]]; zs = [c["z"] for c in p["cells"]]
            cx, cz = (min(xs) + max(xs) + C) / 2, (min(zs) + max(zs) + C) / 2
            y = p["cells"][0]["y"]
            nm = short_room(p["name"])
            if p["type"] == "start": nm = "START  " + nm
            if p["type"] == "secret": nm += " (secret)"
            labels.append([cx, cz, nm, y, p["type"], max(xs) + C, min(xs), p["name"]])
        sides = {"L": [], "R": []}
        mid = s.d["size"]["widthStuds"] / 2
        def blocked(L, side):
            cx, cz, xmax, xmin = L[0], L[1], L[5], L[6]
            for (x, z), i in cells.items():
                if d["parts"][i]["name"] == L[7]: continue
                if not (z <= cz < z + C): continue
                if (side == "L" and x + C <= xmin) or (side == "R" and x >= xmax): return True
            return False
        for L in labels:
            side = "L" if L[0] < mid else "R"
            other = "R" if side == "L" else "L"
            if blocked(L, side) and not blocked(L, other): side = other
            sides[side].append(L)
        for side, Ls in sides.items():
            Ls.sort(key=lambda L: L[1])
            lasty = -1e9
            for L in Ls:
                cx, cz, nm, y, typ, xmax, xmin, _ = L
                tx = s.ox - 24 if side == "L" else s.ox + s.mw + 24
                ty = max(s.P(cx, cz)[1], lasty + 92); lasty = ty
                ax, ay = s.P(xmin if side == "L" else xmax, cz)
                s.add(f"<line x1='{ax:.1f}' y1='{ay:.1f}' x2='{tx:.1f}' y2='{ty - 8:.1f}' stroke='#999' stroke-width='2' stroke-dasharray='4 4'/>")
                anchor = "end" if side == "L" else "start"
                col = EXITC if typ == "start" else INK
                words = nm.split(" ")
                # wrap long names into 2 lines within the gutter
                gut = s.ox - 40; maxch = max(10, int(gut / 15))
                lines, cur = [], ""
                for w in words:
                    if len(cur) + len(w) + 1 > maxch and cur: lines.append(cur); cur = w
                    else: cur = (cur + " " + w).strip()
                lines.append(cur)
                for k, ln in enumerate(lines[:3]):
                    s.text(tx, ty + k * 28, ln, 25, col, anchor=anchor)
                s.text(tx, ty + len(lines[:3]) * 28, f"h {y}", 18, "#666", weight="normal", anchor=anchor)
                lasty = ty + (len(lines[:3]) - 1) * 28

    def svg(s, dname):
        s.gates = []; s.gpts = []; s.pads = []; s.mons = []; s.guide_svg = []
        s.build()
        d = s.d
        H = s.oy + s.mh + 60 + 262
        head = [f"<text x='40' y='62' font-size='42' font-weight='bold' fill='{INK}' font-family='{FONT}'>{esc(dname)}: Zone {s.z}</text>",
                f"<text x='40' y='104' font-size='26' fill='#444' font-family='{FONT}'>{esc(re.sub(r'^Zone \d+: ', '', d['title']))}   ·   route {d['routeLengthStuds']} studs   ·   north is up</text>"]
        ly = s.oy + s.mh + 60
        items = [("path", "Walkable path"), ("wall", "Wall: player cannot leave"),
                 ("gate", "Gate: FIGHT locks until room is clear, TASK opens after the task, BOSS, SECRET"),
                 ("group", "Room monster group (number = monsters; ? = not set yet)"),
                 ("pack", "Trail monster pack"), ("elite", "Elite / Mini-boss / Boss"),
                 ("exit", "START room (green) and EXIT pad"), ("guide", "AutoRun point in walking order (a, b = side room)")]
        leg = [f"<rect x='20' y='{ly - 20}' width='{W - 40}' height='262' rx='14' fill='#f5f5f5'/>"]
        for i, (k, t) in enumerate(items):
            x = 50; y = ly + 14 + i * 27
            sym = ""
            if k == "path": sym = f"<rect x='{x}' y='{y - 9}' width='36' height='18' fill='{PATH}' stroke='#ccc'/>"
            if k == "wall": sym = f"<line x1='{x}' y1='{y}' x2='{x + 36}' y2='{y}' stroke='{WALL}' stroke-width='7'/>"
            if k == "gate": sym = f"<line x1='{x}' y1='{y}' x2='{x + 36}' y2='{y}' stroke='{FIGHT}' stroke-width='10'/>"
            if k == "group": sym = f"<circle cx='{x + 18}' cy='{y}' r='11' fill='{RED}'/>"
            if k == "pack": sym = f"<circle cx='{x + 18}' cy='{y}' r='6' fill='{RED}'/>"
            if k == "elite": sym = f"<polygon points='{x + 8},{y - 9} {x + 17},{y} {x + 8},{y + 9} {x - 1},{y}' fill='{RED}'/><polygon points='{x + 30},{y - 9} {x + 39},{y + 8} {x + 21},{y + 8}' fill='{RED}'/>"
            if k == "exit": sym = f"<rect x='{x + 2}' y='{y - 10}' width='34' height='20' rx='4' fill='{EXITC}'/>"
            if k == "guide": sym = f"<circle cx='{x + 18}' cy='{y}' r='11' fill='{GUIDE}'/><text x='{x + 18}' y='{y + 5}' font-size='13' fill='white' text-anchor='middle' font-weight='bold' font-family='{FONT}'>1</text>"
            leg.append(sym + f"<text x='{x + 52}' y='{y + 8}' font-size='22' fill='{INK}' font-family='{FONT}'>{esc(t)}</text>")
        leg.append(f"<text x='50' y='{ly + 14 + 8 * 27 + 4}' font-size='19' fill='#666' font-family='{FONT}'>h = floor height in studs. Lines across the path = stairs down.</text>")
        body = "\n".join(head + s.o + leg)
        return int(W), int(H), f"<svg xmlns='http://www.w3.org/2000/svg' width='{W}' height='{int(H)}' viewBox='0 0 {W} {int(H)}'><rect width='100%' height='100%' fill='{BG}'/>{body}</svg>"


def overview(key, dname, zones):
    ZH = 1000; gap = 110; top = 140
    maps = []
    for d in zones:
        sw, sd = d["size"]["widthStuds"], d["size"]["depthStuds"]
        maps.append((d, sw, sd))
    sc = min(ZH / max(m[2] for m in maps), (W - 80 - 2 * gap) / sum(m[1] for m in maps))
    o = [f"<text x='40' y='62' font-size='42' font-weight='bold' fill='{INK}' font-family='{FONT}'>{esc(dname)}: the 3 zones</text>",
         f"<text x='40' y='104' font-size='24' fill='#444' font-family='{FONT}'>Walk in at START, leave from EXIT; the exit pad takes you to the next zone.</text>"]
    total = sum(m[1] for m in maps) * sc + 2 * gap
    x0 = (W - total) / 2
    boxes = []
    for i, (d, sw, sd) in enumerate(maps):
        oy = top + 50 + (ZH - sd * sc)
        cells, walls = geometry(d)
        for (x, z) in cells:
            o.append(f"<rect x='{x0 + x * sc - .5:.1f}' y='{oy + z * sc - .5:.1f}' width='{C * sc + 1:.1f}' height='{C * sc + 1:.1f}' fill='{PATH}'/>")
        for ax, az, bx, bz in walls:
            o.append(f"<line x1='{x0 + ax * sc:.1f}' y1='{oy + az * sc:.1f}' x2='{x0 + bx * sc:.1f}' y2='{oy + bz * sc:.1f}' stroke='{WALL}' stroke-width='3'/>")
        st = [p for p in d["parts"] if p["type"] == "start"][0]["cells"]
        sx = sum(c["x"] for c in st) / len(st) + 12; sz = sum(c["z"] for c in st) / len(st) + 12
        pad = [f for p in d["parts"] for f in p["features"] if f["kind"] == "pad"][0]
        for (fx, fz, w, col) in ((sx, sz, "START", EXITC), (pad["x"], pad["z"], "EXIT", EXITC)):
            px, py = x0 + fx * sc, oy + fz * sc
            o.append(f"<rect x='{px - 34:.1f}' y='{py - 14:.1f}' width='68' height='28' rx='14' fill='{col}' stroke='white' stroke-width='2'/><text x='{px:.1f}' y='{py + 6:.1f}' font-size='16' font-weight='bold' fill='white' text-anchor='middle' font-family='{FONT}'>{w}</text>")
        cxm = x0 + sw * sc / 2
        o.append(f"<text x='{cxm:.1f}' y='{top + 20}' font-size='30' font-weight='bold' fill='{INK}' text-anchor='middle' font-family='{FONT}'>Zone {d['zone']}</text>")
        nm = re.sub(r"^Zone \d+: ", "", d["title"]); nm = re.sub(r"\s*\(.*\)", "", nm)
        o.append(f"<text x='{cxm:.1f}' y='{top + ZH + 90}' font-size='24' fill='{INK}' text-anchor='middle' font-family='{FONT}'>{esc(nm)}</text>")
        o.append(f"<text x='{cxm:.1f}' y='{top + ZH + 120}' font-size='20' fill='#666' text-anchor='middle' font-family='{FONT}'>{d['routeLengthStuds']} studs</text>")
        boxes.append((x0, x0 + sw * sc, oy + (pad['z']) * sc))
        x0 += sw * sc + gap
    for i in range(2):
        a = boxes[i][1] + 14; b = boxes[i + 1][0] - 14; y = top + 50 + ZH / 2
        o.append(f"<line x1='{a:.1f}' y1='{y}' x2='{b - 18:.1f}' y2='{y}' stroke='{INK}' stroke-width='8'/><polygon points='{b:.1f},{y} {b - 26:.1f},{y - 18} {b - 26:.1f},{y + 18}' fill='{INK}'/>")
    H = top + ZH + 150
    return W, H, f"<svg xmlns='http://www.w3.org/2000/svg' width='{W}' height='{H}' viewBox='0 0 {W} {H}'><rect width='100%' height='100%' fill='{BG}'/>{''.join(o)}</svg>"


def png(svgtext, w, h, out):
    tmp = out[:-4] + ".svg"
    open(tmp, "w").write(svgtext)
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", f"--screenshot={out}",
                    f"--window-size={w},{h}", "file://" + tmp], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)


if __name__ == "__main__":
    for key in sys.argv[1:]:
        out = os.path.join(ROOT, "out-dungeons", key, "review"); os.makedirs(out, exist_ok=True)
        zones = [load(key, z) for z in (1, 2, 3)]
        dname = zones[0]["dungeon"]
        for z, d in zip((1, 2, 3), zones):
            w, h, t = Card(d, key, z).svg(dname)
            png(t, w, h, os.path.join(out, f"Z{z}-card.png"))
        w, h, t = overview(key, dname, zones)
        png(t, w, h, os.path.join(out, "overview.png"))
        print("wrote", out)
