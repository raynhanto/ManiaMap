using System.Globalization;
using System.Text;

namespace Grotto;

// Top-down map (north up) with heights as colour, plus a side view unrolled along the walking route.
public static class Render
{
    const int P = 20;
    static string F(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);
    static string Esc(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;");

    static (int, int, int) Lerp((int, int, int) a, (int, int, int) b, double t) => ((int)(a.Item1 + (b.Item1 - a.Item1) * t), (int)(a.Item2 + (b.Item2 - a.Item2) * t), (int)(a.Item3 + (b.Item3 - a.Item3) * t));
    public static string HeightColor(double y)
    {
        double t = Math.Clamp((y + 12) / 108.0, 0, 1);
        var c = Lerp((74, 134, 176), (243, 227, 176), t); // deep sea-glass blue (y -12) -> pale sand (y 96)
        return $"rgb({c.Item1},{c.Item2},{c.Item3})";
    }
    static string TypeColor(string t) => t switch
    {
        "arena" => "#d9534f", "event" => "#b03a8a", "start" => "#2e9e4f", "exit" => "#e0a800", "boss" => "#5b1f1f", "secret" or "secret-trail" => "#7a3fd1", "optional" => "#2d7fd3",
        "bridge" => "#8a5a2b", "spiral" => "#1e7f8c", "junction" => "#777", _ => "#6b7a80",
    };
    static string Chip(string t) => t switch
    {
        "arena" => "FIGHT ROOM", "event" => "EVENT ROOM", "start" => "safe start", "exit" => "exit pad", "boss" => "BOSS + exit pad", "secret" => "secret", "optional" => "optional", "junction" => "path fork", "spiral" => "set piece", _ => "",
    };

    public static string Svg(GZone z)
    {
        int margin = 28, headerH = 112;
        int mapW = z.Width * P, mapH = z.Depth * P;
        int w = Math.Max(mapW + margin * 2, 680);
        int legendH = 200, sideH = 330;
        int h = headerH + mapH + legendH + sideH + 30;
        var sb = new StringBuilder();
        sb.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{w}' height='{h}' viewBox='0 0 {w} {h}' font-family='Helvetica,Arial,sans-serif'>");
        sb.Append("<defs><pattern id='st' width='6' height='6' patternUnits='userSpaceOnUse'><path d='M0 5 L6 5' stroke='#00000070' stroke-width='1.6'/></pattern>" +
                  "<pattern id='wv' width='8' height='6' patternUnits='userSpaceOnUse'><path d='M0 3 Q2 0 4 3 T8 3' fill='none' stroke='#ffffffb0' stroke-width='1'/></pattern></defs>");
        sb.Append($"<rect width='{w}' height='{h}' fill='#faf7f0'/>");
        int fights = z.Parts.Count(p => p.Type is "arena" or "event"), side = z.Parts.Count(p => p.Type is "secret" or "optional");
        sb.Append($"<text x='{margin}' y='26' font-size='18' font-weight='bold' fill='#10323d'>{Esc(z.Spec.Dungeon)} - {Esc(z.Spec.Title)}</text>");
        sb.Append($"<text x='{margin}' y='44' font-size='12' font-weight='bold' fill='{(z.Spec.Role == "Alternate" ? "#8a5a00" : "#1f7a3a")}'>{Esc(z.Spec.Role)} layout  (seed {z.Seed}, route {z.RouteLen:0} studs)</text>");
        sb.Append($"<text x='{margin}' y='60' font-size='10.5' fill='#33505a'>Feel: {Esc(z.Spec.Feel)}</text>");
        string it = "Interaction: " + z.Spec.Interaction; int maxc = Math.Max(60, (w - margin * 2) / 6);
        sb.Append($"<text x='{margin}' y='74' font-size='10.5' fill='#33505a'>{Esc(it.Length > maxc ? it[..maxc] : it)}</text>");
        if (it.Length > maxc) sb.Append($"<text x='{margin}' y='87' font-size='10.5' fill='#33505a'>{Esc(it[maxc..].Length > maxc ? it[maxc..][..maxc] + "..." : it[maxc..])}</text>");
        sb.Append($"<text x='{margin}' y='102' font-size='11' fill='#667'>{fights} fight rooms, {side} side room(s) - {z.Width * Rules.CellStuds} x {z.Depth * Rules.CellStuds} studs - north is up - heights in studs (colour = height)</text>");
        int ox = (w - mapW) / 2, oy = headerH;
        double X(double c) => ox + (c - z.MinCol) * P; double Y(double r) => oy + (r - z.MinRow) * P;
        sb.Append($"<rect x='{ox - 10}' y='{oy - 10}' width='{mapW + 20}' height='{mapH + 20}' rx='10' fill='{z.Spec.Bg}'/>"); // the surroundings
        sb.Append($"<text x='{ox - 4}' y='{oy + 2}' font-size='9' fill='#cfe3e6'>{Esc(z.Spec.BgLabel)}</text>");
        var land = z.Parts.Where(p => !p.Overlay && p.Walkable).ToList();
        var landByRoom = land.GroupBy(p => p.RoomId).ToDictionary(g => g.Key, g => g.SelectMany(p => p.Cells.Select(c => (c.R, c.C))).ToHashSet());
        foreach (var p in z.Parts.Where(p => !p.Overlay && !p.Walkable))
            foreach (var c in p.Cells) sb.Append($"<rect x='{F(X(c.C))}' y='{F(Y(c.R))}' width='{P}' height='{P}' fill='{(c.Kind == "water" ? "#2a8c9a" : "#2A3A44")}'/>");
        foreach (var p in land)
            foreach (var c in p.Cells)
            {
                double x = X(c.C), y = Y(c.R); string fill = HeightColor(c.H);
                sb.Append($"<rect x='{F(x)}' y='{F(y)}' width='{P}' height='{P}' fill='{fill}'/>");
                switch (c.Kind)
                {
                    case "stairs": sb.Append($"<rect x='{F(x)}' y='{F(y)}' width='{P}' height='{P}' fill='url(#st)'/>"); break;
                    case "flooded": case "basin":
                        sb.Append($"<rect x='{F(x)}' y='{F(y)}' width='{P}' height='{P}' fill='#2FB7B0' fill-opacity='.6'/><rect x='{F(x)}' y='{F(y)}' width='{P}' height='{P}' fill='url(#wv)'/>"); break;
                    case "lift": sb.Append($"<rect x='{F(x + 1)}' y='{F(y + 1)}' width='{P - 2}' height='{P - 2}' fill='#ffd400' fill-opacity='.75' stroke='#000' stroke-width='1'/>"); break;
                    case "glass": sb.Append($"<rect x='{F(x + 1.5)}' y='{F(y + 1.5)}' width='{P - 3}' height='{P - 3}' fill='#bff6ff' fill-opacity='.55' stroke='#35c4d6' stroke-width='1.2'/>"); break;
                    case "bridge": sb.Append($"<rect x='{F(x + 3)}' y='{F(y)}' width='{P - 6}' height='{P}' fill='#8a5a2b' fill-opacity='.8'/>"); break;
                }
            }
        // walls
        foreach (var p in land)
        {
            var mine = landByRoom[p.RoomId];
            foreach (var c in p.Cells)
            {
                double x = X(c.C), y = Y(c.R);
                void W(bool open, double x1, double y1, double x2, double y2) { if (!open) sb.Append($"<line x1='{F(x1)}' y1='{F(y1)}' x2='{F(x2)}' y2='{F(y2)}' stroke='#0a232c' stroke-width='1.8'/>"); }
                W(mine.Contains((c.R - 1, c.C)), x, y, x + P, y); W(mine.Contains((c.R + 1, c.C)), x, y + P, x + P, y + P);
                W(mine.Contains((c.R, c.C - 1)), x, y, x, y + P); W(mine.Contains((c.R, c.C + 1)), x + P, y, x + P, y + P);
            }
        }
        // overlays: aqueduct deck and tunnel
        foreach (var p in z.Parts.Where(p => p.Overlay))
            foreach (var c in p.Cells)
            {
                double x = X(c.C), y = Y(c.R);
                if (p.Type == "bridge") sb.Append($"<rect x='{F(x)}' y='{F(y + 4)}' width='{P}' height='{P - 8}' fill='#8a5a2b' stroke='#fff' stroke-width='1' stroke-dasharray='3,2'/>");
                else sb.Append($"<rect x='{F(x + 2)}' y='{F(y + 2)}' width='{P - 4}' height='{P - 4}' fill='#0f5f6b' fill-opacity='.8' stroke='#bff6ff' stroke-width='1' stroke-dasharray='2,2'/>");
            }
        foreach (var p in z.Parts.Where(p => p.Line.Count > 1 && !p.Overlay))
            sb.Append($"<polyline points='{string.Join(" ", p.Line.Select(q => $"{F(X(q.c))},{F(Y(q.r))}"))}' fill='none' stroke='#ffffff' stroke-opacity='.75' stroke-width='1.6' stroke-dasharray='1,3' stroke-linecap='round'/>");
        // doors
        foreach (var d in z.Doors)
        {
            string col = d.Kind switch { "secret" => "#9b59ff", "boss-gate" => "#000", "gate-out" or "gate-in" => "#ff8a00", "valve-gate" => "#ffd400", _ => "#27c24a" };
            string dash = d.Kind == "secret" ? " stroke-dasharray='3,2'" : "";
            foreach (var (px, pz, dir) in new[] { (d.X1, d.Z1, d.D1), (d.X2, d.Z2, d.D2) })
            {
                double cx = ox + px / Rules.CellStuds * P, cy = oy + pz / Rules.CellStuds * P;
                bool horiz = dir is "North" or "South";
                if (horiz) sb.Append($"<line x1='{F(cx - P * 0.42)}' y1='{F(cy)}' x2='{F(cx + P * 0.42)}' y2='{F(cy)}' stroke='{col}' stroke-width='5'{dash}/>");
                else sb.Append($"<line x1='{F(cx)}' y1='{F(cy - P * 0.42)}' x2='{F(cx)}' y2='{F(cy + P * 0.42)}' stroke='{col}' stroke-width='5'{dash}/>");
            }
        }
        // features
        string Halo = "paint-order='stroke' stroke='#ffffff' stroke-width='3' stroke-linejoin='round'";
        foreach (var p in z.Parts)
            foreach (var f in p.Feats)
            {
                double cx = X(f.C), cy = Y(f.R);
                void Dot(string fill, string letter, double r = 6) { sb.Append($"<circle cx='{F(cx)}' cy='{F(cy)}' r='{F(r)}' fill='{fill}' stroke='#fff' stroke-width='1.4'/><text x='{F(cx)}' y='{F(cy + 3.2)}' font-size='8.5' font-weight='bold' text-anchor='middle' fill='#111'>{letter}</text>"); }
                switch (f.Kind)
                {
                    case "group": sb.Append($"<circle cx='{F(cx)}' cy='{F(cy + 12)}' r='7' fill='#d9534f' stroke='#fff' stroke-width='1.5'/><text x='{F(cx)}' y='{F(cy + 15.5)}' font-size='9' font-weight='bold' text-anchor='middle' fill='#fff'>G</text><text x='{F(cx)}' y='{F(cy + 30)}' font-size='7.5' text-anchor='middle' fill='#5a1010' {Halo}>{Esc(f.Label.Length > 34 ? f.Label[..34] + "..." : f.Label)}</text>"); break;
                    case "pack": sb.Append($"<circle cx='{F(cx)}' cy='{F(cy)}' r='3.6' fill='#e0312b' stroke='#fff' stroke-width='1'/>"); break;
                    case "elite": sb.Append($"<path d='M{F(cx)} {F(cy - 8)} l2.4 5.3 5.6 .5 -4.3 3.7 1.3 5.6 -5 -3 -5 3 1.3 -5.6 -4.3 -3.7 5.6 -.5z' fill='#8e44ad' stroke='#fff'/><text x='{F(cx + 9)}' y='{F(cy + 3)}' font-size='8' fill='#4a1a60' {Halo}>elite: {Esc(f.Label)}</text>"); break;
                    case "boss": sb.Append($"<circle cx='{F(cx)}' cy='{F(cy)}' r='{F(P * 1.8)}' fill='#2b0f0f' stroke='#ff5a3c' stroke-width='2.5'/><text x='{F(cx)}' y='{F(cy + 3)}' font-size='9.5' font-weight='bold' text-anchor='middle' fill='#ffb199'>BOSS</text><text x='{F(cx)}' y='{F(cy + P * 1.8 + 11)}' font-size='9' font-weight='bold' text-anchor='middle' fill='#fff'>{Esc(f.Label)}</text>"); break;
                    case "interact": Dot("#ffd400", "I"); sb.Append($"<text x='{F(cx + 8)}' y='{F(cy + 3)}' font-size='7.5' fill='#3a3000' {Halo}>{Esc(f.Label)}</text>"); break;
                    case "hazard": sb.Append($"<path d='M{F(cx)} {F(cy - 7)} l7 12 h-14z' fill='#ff8a00' stroke='#fff'/><text x='{F(cx + 8)}' y='{F(cy + 3)}' font-size='7.5' fill='#5a2a00' {Halo}>{Esc(f.Label)}</text>"); break;
                    case "decor": sb.Append($"<circle cx='{F(cx)}' cy='{F(cy)}' r='6' fill='#5FC9D0' stroke='#fff'/><text x='{F(cx + 8)}' y='{F(cy + 3)}' font-size='7.5' fill='#06303a' {Halo}>{Esc(f.Label)}</text>"); break;
                    case "pad": sb.Append($"<rect x='{F(cx - 12)}' y='{F(cy - 6)}' width='24' height='12' rx='3' fill='#1fbf5a' stroke='#fff'/><text x='{F(cx)}' y='{F(cy + 3)}' font-size='7.5' font-weight='bold' text-anchor='middle' fill='#fff'>EXIT</text>"); break;
                    case "pool": sb.Append($"<ellipse cx='{F(cx)}' cy='{F(cy)}' rx='7' ry='5.5' fill='#2FB7B0' stroke='#fff' stroke-width='1.4'/><path d='M{F(cx - 4)} {F(cy)} q2 -2 4 0 t4 0' stroke='#fff' fill='none'/>"); break;
                    case "eel": Dot("#e35d5d", "E", 5); break;
                    case "valve": Dot("#ffd400", "V"); break;
                    case "diver": Dot("#ff8a3d", "D"); break;
                    case "lantern": Dot("#ffe9a0", "L", 5); break;
                    case "queen": Dot("#ff7fa0", "Q", 7); break;
                    case "siren": Dot("#ff7fa0", "S", 6); break;
                    case "lens": Dot("#cfefff", "T"); break;
                    case "shrine": Dot("#f2eee4", "P", 7); break;
                    case "miniboss": Dot("#c0504d", "M", 8); sb.Append($"<text x='{F(cx + 10)}' y='{F(cy + 3)}' font-size='8' font-weight='bold' fill='#5a1010' {Halo}>mini-boss: {Esc(f.Label)}</text>"); break;
                    case "drain": sb.Append($"<text x='{F(cx)}' y='{F(cy)}' font-size='8' text-anchor='middle' fill='#06303a' {Halo}>drains</text>"); break;
                    case "hydra": sb.Append($"<circle cx='{F(cx)}' cy='{F(cy)}' r='{F(P * 1.7)}' fill='#0B2F3C' stroke='#5FF2E0' stroke-width='2'/><text x='{F(cx)}' y='{F(cy + 3)}' font-size='10' font-weight='bold' text-anchor='middle' fill='#5FF2E0'>HYDRA</text>"); break;
                    case "waterfall": sb.Append($"<rect x='{F(cx - P)}' y='{F(cy - P / 2 - 2)}' width='{P * 2}' height='5' fill='#cfefff' stroke='#fff'/><text x='{F(cx + P + 3)}' y='{F(cy)}' font-size='8.5' fill='#fff'>waterfall</text>"); break;
                    case "plunge-pool": sb.Append($"<ellipse cx='{F(cx)}' cy='{F(cy)}' rx='{F(P * 1.5)}' ry='{F(P * 1.2)}' fill='#5FF2E0' fill-opacity='.7' stroke='#fff'/><text x='{F(cx)}' y='{F(cy + 3)}' font-size='8.5' text-anchor='middle' fill='#06303a'>plunge pool</text>"); break;
                    case "siren-perch": sb.Append($"<path d='M{F(cx)} {F(cy - 5)} l5 5 l-5 5 l-5 -5z' fill='#ff7fa0' stroke='#fff'/>"); break;
                    case "lift-top": case "lift-bottom": sb.Append($"<rect x='{F(cx - 6)}' y='{F(cy - 6)}' width='12' height='12' fill='#ffd400' stroke='#000'/><text x='{F(cx)}' y='{F(cy + 3)}' font-size='7' font-weight='bold' text-anchor='middle'>LIFT</text>"); break;
                    case "note": sb.Append($"<text x='{F(cx + 10)}' y='{F(cy + 3)}' font-size='8.5' font-style='italic' fill='#10323d' {Halo}>{Esc(f.Label)}</text>"); break;
                }
            }
        foreach (var g in z.Guide)
            sb.Append($"<circle cx='{F(X(g.C))}' cy='{F(Y(g.R))}' r='{(g.Kind == "room" ? 3.2 : 2.6)}' fill='{(g.Straight ? "#ffb000" : g.Branch == "main" ? "#ffffff" : "#d9c8ff")}' stroke='#111' stroke-width='1'/>");
        var lt = z.Parts.SelectMany(p => p.Feats).FirstOrDefault(f => f.Kind == "lift-top"); var lb = z.Parts.SelectMany(p => p.Feats).FirstOrDefault(f => f.Kind == "lift-bottom");
        if (lt != null && lb != null) sb.Append($"<line x1='{F(X(lt.C))}' y1='{F(Y(lt.R))}' x2='{F(X(lb.C))}' y2='{F(Y(lb.R))}' stroke='#ffd400' stroke-width='2' stroke-dasharray='4,3'/>");
        // labels
        foreach (var p in z.Parts.Where(p => !p.Overlay && p.Walkable))
        {
            double cr = (p.Cells.Min(c => c.R) + p.Cells.Max(c => c.R) + 1) / 2.0, cc = (p.Cells.Min(c => c.C) + p.Cells.Max(c => c.C) + 1) / 2.0;
            double y0 = p.Cells.Average(c => c.H);
            bool trail = p.Type is "trail" or "secret-trail" or "bridge";
            if (p.Type == "spiral") { cr = p.Cells.Min(c => c.R) + 1.2; cc = (p.Cells.Min(c => c.C) + p.Cells.Max(c => c.C) + 1) / 2.0; }
            if (trail)
            {
                var mid = p.Cells[p.Cells.Count / 2]; double h0 = p.Cells[0].H, h1 = p.Cells[^1].H;
                string hs = Math.Abs(h0 - h1) < 0.5 ? $"y{F(h0)}" : $"y{F(h0)} to y{F(h1)}";
                sb.Append($"<text x='{F(X(mid.C) + P + 2)}' y='{F(Y(mid.R) + P / 2 + 3)}' font-size='8.5' fill='#10323d' {Halo}>{Esc(p.Name)}  {hs}</text>");
            }
            else
            {
                string col = p.Type == "boss" ? "#fff" : "#10323d"; string halo = p.Type == "boss" ? "" : Halo;
                if (p.Type == "boss") cr = p.Cells.Min(c => c.R) + 1.3;
                var cx = X(cc); var cy = Y(cr);
                sb.Append($"<text x='{F(cx)}' y='{F(cy - 4)}' font-size='10' font-weight='bold' text-anchor='middle' fill='{col}' {halo}>{Esc(p.Name)}</text>");
                string chip = Chip(p.Type);
                double lo = p.Cells.Min(c => c.H), hi = p.Cells.Max(c => c.H);
                string yy = hi - lo > 0.5 ? $"y{F(lo)}-{F(hi)}" : $"y{F(hi)}";
                sb.Append($"<text x='{F(cx)}' y='{F(cy + 8)}' font-size='9' text-anchor='middle' fill='{col}' {halo}>{chip}  {yy}</text>");
            }
        }
        // start / exit markers
        var start = z.Parts.First(p => p.Type == "start"); var sc = start.Cells.OrderByDescending(c => c.R).First();
        sb.Append($"<path d='M{F(X(sc.C) + P / 2)} {F(Y(sc.R + 1) + 14)} l-8 -12 l16 0z' fill='#2e9e4f' stroke='#fff'/><text x='{F(X(sc.C) + P / 2 + 12)}' y='{F(Y(sc.R + 1) + 12)}' font-size='10' font-weight='bold' fill='#fff'>START</text>");
        // legend
        int ly = oy + mapH + 52, lx = margin;
        sb.Append($"<text x='{lx}' y='{ly - 6}' font-size='10' font-weight='bold' fill='#333'>height</text>");
        for (int i = 0; i <= 8; i++) { double yv = 96 - i * 13.5; sb.Append($"<rect x='{lx + 44 + i * 26}' y='{ly - 16}' width='26' height='12' fill='{HeightColor(yv)}'/>"); }
        foreach (var (yv, i) in new[] { (96, 0), (72, 1.78), (48, 3.56), (24, 5.33), (0, 7.1), (-12, 8) }) sb.Append($"<text x='{F(lx + 44 + i * 26)}' y='{ly + 8}' font-size='8' fill='#333'>{yv}</text>");
        int lx2 = lx; ly += 24;
        void Key(string label, string svg, int wBox = 22) { sb.Append(svg.Replace("{x}", lx2.ToString()).Replace("{y}", ly.ToString())); sb.Append($"<text x='{lx2 + wBox + 4}' y='{ly + 3}' font-size='9.5' fill='#333'>{label}</text>"); lx2 += wBox + 12 + label.Length * 5; if (lx2 > w - 120) { lx2 = lx; ly += 20; } }
        Key("stairs", "<rect x='{x}' y='{y}' width='16' height='12' fill='#ddd' stroke='#333'/><rect x='{x}' y='{y}' width='16' height='12' fill='url(#st)'/>", 16);
        Key("flooded / basin", "<rect x='{x}' y='{y}' width='16' height='12' fill='#2FB7B0'/><rect x='{x}' y='{y}' width='16' height='12' fill='url(#wv)'/>", 16);
        Key("water lift", "<rect x='{x}' y='{y}' width='16' height='12' fill='#ffd400' stroke='#000'/>", 16);
        Key("air tunnel", "<rect x='{x}' y='{y}' width='16' height='12' fill='#bff6ff' stroke='#35c4d6'/>", 16);
        Key("bridge / aqueduct", "<rect x='{x}' y='{y}' width='16' height='12' fill='#8a5a2b'/>", 16);
        Key("siren pool", "<ellipse cx='{x}' cy='{y}' rx='7' ry='5' fill='#2FB7B0' stroke='#333'/>", 8);
        Key("monster group", "<circle cx='{x}' cy='{y}' r='6' fill='#d9534f'/>", 8);
        Key("trail pack (every ~60 studs)", "<circle cx='{x}' cy='{y}' r='3.6' fill='#e0312b'/>", 6);
        Key("elite", "<circle cx='{x}' cy='{y}' r='5' fill='#8e44ad'/>", 6);
        Key("mini-boss", "<circle cx='{x}' cy='{y}' r='6' fill='#c0504d'/>", 8);
        Key("interaction", "<circle cx='{x}' cy='{y}' r='6' fill='#ffd400'/>", 8);
        Key("hazard", "<path d='M{x} {y} l6 0 l-3 -8z' fill='#ff8a00'/>", 8);
        Key("AutoRun guide point (white main, lilac side branch, amber bridge start)", "<circle cx='{x}' cy='{y}' r='3' fill='#fff' stroke='#111'/>", 6);
        Key("dotted white line = smooth winding path to build", "", 0);
        lx2 = lx; ly += 20;
        int dx = lx;
        foreach (var (lbl, col) in new[] { ("open door", "#27c24a"), ("fight gate (locks until cleared)", "#ff8a00"), ("objective gate (opens after the zone task)", "#ffd400"), ("secret door", "#9b59ff"), ("boss gate", "#000") })
        { sb.Append($"<line x1='{dx}' y1='{ly}' x2='{dx + 16}' y2='{ly}' stroke='{col}' stroke-width='5'/><text x='{dx + 20}' y='{ly + 3}' font-size='9.5' fill='#333'>{lbl}</text>"); dx += 30 + lbl.Length * 5; if (dx > w - 150) { dx = lx; ly += 16; } }
        SideView(sb, z, margin, oy + mapH + legendH, w - margin * 2, sideH);
        sb.Append("</svg>");
        return sb.ToString();
    }

    static void SideView(StringBuilder sb, GZone z, int x0, int y0, int wd, int ht)
    {
        sb.Append($"<text x='{x0}' y='{y0 + 6}' font-size='13' font-weight='bold' fill='#10323d'>Side view: the route unrolled, left = start, right = end (heights stretched 2.4x)</text>");
        double yMax = 100, yMin = -16, sy = (ht - 70) / (yMax - yMin); double top = y0 + 24;
        double sx = (wd - 40) / z.RouteLen; double gx = x0 + 34;
        double YY(double y) => top + (yMax - y) * sy; double XX(double d) => gx + d * sx;
        sb.Append($"<rect x='{x0}' y='{top - 4}' width='{wd}' height='{F((yMax - yMin) * sy + 8)}' rx='8' fill='#e9f3f4'/>");
        foreach (var lv in new[] { 96, 72, 48, 24, 0, -12 })
        {
            sb.Append($"<line x1='{x0 + 28}' y1='{F(YY(lv))}' x2='{x0 + wd - 6}' y2='{F(YY(lv))}' stroke='#9fb8bd' stroke-dasharray='2,4'/><text x='{x0 + 4}' y='{F(YY(lv) + 3)}' font-size='9' fill='#355'>y{lv}</text>");
        }
        int lab = 0;
        foreach (var run in z.Route)
        {
            if (run.Pts.Count < 2) continue;
            string col = TypeColor(run.Type);
            var pts = string.Join(" ", run.Pts.Select(p => $"{F(XX(p.d))},{F(YY(p.y))}"));
            sb.Append($"<polyline points='{pts}' fill='none' stroke='{col}' stroke-width='{(run.Type == "trail" ? 3 : 8)}' stroke-linejoin='round' stroke-linecap='butt' {(run.Type == "bridge" ? "stroke-dasharray='6,2'" : "")}/>");
            for (int i = 1; i < run.Pts.Count; i++) if (run.Pts[i].stairs) sb.Append($"<line x1='{F(XX(run.Pts[i].d))}' y1='{F(YY(run.Pts[i].y) - 5)}' x2='{F(XX(run.Pts[i].d))}' y2='{F(YY(run.Pts[i].y) + 5)}' stroke='#000' stroke-width='1.2'/>");
            if (run.Type != "trail")
            {
                double mx = XX((run.Pts[0].d + run.Pts[^1].d) / 2), my = YY(run.Pts.Max(p => p.y)) - 10 - (lab++ % 3) * 11;
                string nm = Esc(run.Name.Length > 26 ? run.Name[..26] : run.Name);
                sb.Append($"<text x='{F(mx)}' y='{F(my)}' font-size='8.5' text-anchor='middle' fill='#10323d' paint-order='stroke' stroke='#e9f3f4' stroke-width='3'>{nm}</text>");
            }
        }
        if (z.PlazaGhost is { } g)
        {
            double a = XX(g.d0), b = XX(g.d1);
            sb.Append($"<rect x='{F(a)}' y='{F(YY(g.y) - 1)}' width='{F(b - a)}' height='7' fill='#d9534f' fill-opacity='.35' stroke='#d9534f' stroke-dasharray='3,2'/>");
            sb.Append($"<text x='{F((a + b) / 2)}' y='{F(YY(g.y) + 17)}' font-size='8.5' text-anchor='middle' fill='#a02020'>Coral Plaza floor underneath: the aqueduct crosses OVER it</text>");
        }
        if (z.LiftTop is { } lt && z.LiftBottom is { } lb)
        {
            sb.Append($"<line x1='{F(XX(lt.d))}' y1='{F(YY(lt.y))}' x2='{F(XX(lb.d))}' y2='{F(YY(lb.y))}' stroke='#e0a800' stroke-width='2.2' stroke-dasharray='4,3'/>");
            sb.Append($"<text x='{F(XX(lt.d) + 6)}' y='{F((YY(lt.y) + YY(lb.y)) / 2)}' font-size='8.5' fill='#8a6a00'>water lift shortcut</text>");
        }
        // legend
        double lx = x0 + 6, ly = top + (yMax - yMin) * sy + 20;
        foreach (var (lbl, t) in new[] { ("fight", "arena"), ("trail", "trail"), ("bridge", "bridge"), ("set piece", "spiral"), ("start", "start"), ("exit", "exit"), ("boss", "boss"), ("side room", "secret") })
        { sb.Append($"<rect x='{F(lx)}' y='{F(ly - 7)}' width='14' height='6' fill='{TypeColor(t)}'/><text x='{F(lx + 18)}' y='{F(ly)}' font-size='9' fill='#333'>{lbl}</text>"); lx += 28 + lbl.Length * 5.2; }
        sb.Append($"<text x='{F(lx + 6)}' y='{F(ly)}' font-size='9' fill='#333'>| = stair flight (12 up/down)</text>");
    }
}
