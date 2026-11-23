using System.Globalization;
using System.Text;

// Draws a layout as a top-down map (north up). Open it in any browser.
public static class SvgRender
{
    const int P = 22; // pixels per cell
    static readonly Dictionary<string, string> Fill = new()
    {
        ["start"] = "#9be3a0", ["arena"] = "#f4a3a3", ["trail"] = "#d9d9d9", ["secret-trail"] = "#cdbfe6", ["secret"] = "#b79df0",
        ["optional"] = "#9fc8f5", ["exit"] = "#f7d96b", ["boss"] = "#a04a4a",
    };
    static string F(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);

    public static string Render(ZoneLayout z)
    {
        int margin = 30, top = 80, legendH = 56;
        int w = z.Width * P + margin * 2, h = z.Depth * P + top + margin + legendH;
        w = Math.Max(w, 560);
        var sb = new StringBuilder();
        sb.Append($"<svg xmlns='http://www.w3.org/2000/svg' width='{w}' height='{h}' viewBox='0 0 {w} {h}' font-family='Helvetica,Arial,sans-serif'>");
        sb.Append($"<rect width='{w}' height='{h}' fill='#faf7f0'/>");
        int ox = margin + (w - margin * 2 - z.Width * P) / 2, oy = top;
        var rooms = z.Rooms;
        int fights = rooms.Count(r => r.Type == "arena"), side = rooms.Count(r => r.Type is "secret" or "optional");
        sb.Append($"<text x='{margin}' y='28' font-size='20' font-weight='bold' fill='#222'>Candidate {z.Id}  (seed {z.Seed})</text>");
        sb.Append($"<text x='{margin}' y='50' font-size='12' fill='#555'>{fights} fight rooms, {side} side room(s){(rooms.Any(r => r.Type == "boss") ? ", boss" : ", exit pad")}</text>");
        sb.Append($"<text x='{margin}' y='64' font-size='11' fill='#777'>{z.Width * Rules.CellStuds} x {z.Depth * Rules.CellStuds} studs; north is up; every room is entered from its south side</text>");
        double X(int c) => ox + (c - z.MinCol) * P; double Y(int r) => oy + (r - z.MinRow) * P;
        // cells
        foreach (var r in rooms)
        {
            var set = r.Cells.ToHashSet();
            foreach (var (row, col) in r.Cells)
                sb.Append($"<rect x='{F(X(col))}' y='{F(Y(row))}' width='{P}' height='{P}' fill='{Fill[r.Type]}'/>");
            foreach (var (row, col) in r.Cells) // walls only where this room has no neighbour cell
            {
                void Wall(bool open, double x1, double y1, double x2, double y2) { if (!open) sb.Append($"<line x1='{F(x1)}' y1='{F(y1)}' x2='{F(x2)}' y2='{F(y2)}' stroke='#333' stroke-width='2'/>"); }
                double x = X(col), y = Y(row);
                Wall(set.Contains((row - 1, col)), x, y, x + P, y); Wall(set.Contains((row + 1, col)), x, y + P, x + P, y + P);
                Wall(set.Contains((row, col - 1)), x, y, x, y + P); Wall(set.Contains((row, col + 1)), x + P, y, x + P, y + P);
            }
        }
        // doors
        foreach (var d in z.Doors)
        {
            string color = d.Kind switch { "secret" => "#7a3fd1", "boss-gate" => "#000", "gate-out" or "gate-in" => "#e07a00", _ => "#1f9d3a" };
            string dash = d.Kind == "secret" ? " stroke-dasharray='3,2'" : "";
            double x = ox + d.X1 / Rules.CellStuds * P, y = oy + d.Z1 / Rules.CellStuds * P; // north door of the exiting room (horizontal bar)
            double x2 = ox + d.X2 / Rules.CellStuds * P, y2 = oy + d.Z2 / Rules.CellStuds * P;
            foreach (var (px, py) in new[] { (x, y), (x2, y2) })
                sb.Append($"<line x1='{F(px - P * 0.3)}' y1='{F(py)}' x2='{F(px + P * 0.3)}' y2='{F(py)}' stroke='{color}' stroke-width='5'{dash}/>");
        }
        // labels
        foreach (var r in rooms)
        {
            double cx = X(r.Cells.Min(c => c.c)) + (r.Cells.Max(c => c.c) - r.Cells.Min(c => c.c) + 1) * P / 2.0;
            double cy = Y(r.Cells.Min(c => c.r)) + (r.Cells.Max(c => c.r) - r.Cells.Min(c => c.r) + 1) * P / 2.0;
            bool trail = r.Type is "trail" or "secret-trail";
            string name = r.Name.Replace($"Z{z.Zone} ", "");
            string col = r.Type == "boss" ? "#fff" : "#222";
            if (trail)
            {
                double rise = r.ElevExit - r.ElevEntry;
                string t = rise == 0 ? "flat" : (rise > 0 ? "up " : "down ") + F(Math.Abs(rise));
                var mid = r.Cells.OrderBy(c => Math.Abs(c.r - (r.Cells.Min(q => q.r) + r.Cells.Max(q => q.r)) / 2.0)).First();
                sb.Append($"<text x='{F(X(mid.c) + P / 2.0 + 6)}' y='{F(Y(mid.r) + P / 2.0 + 3)}' font-size='9' fill='#555'>{t}</text>");
            }
            else
            {
                sb.Append($"<text x='{F(cx)}' y='{F(cy - 2)}' font-size='11' font-weight='bold' text-anchor='middle' fill='{col}'>{name}</text>");
                sb.Append($"<text x='{F(cx)}' y='{F(cy + 10)}' font-size='9' text-anchor='middle' fill='{col}'>{r.Template}  y={F(r.ElevEntry)}</text>");
            }
        }
        // legend
        int ly = h - legendH + 14; int lx = margin;
        void Sw(string label, string color, bool bar = false)
        {
            if (bar) sb.Append($"<line x1='{lx}' y1='{ly}' x2='{lx + 16}' y2='{ly}' stroke='{color}' stroke-width='5'/>");
            else sb.Append($"<rect x='{lx}' y='{ly - 8}' width='16' height='12' fill='{color}' stroke='#333'/>");
            sb.Append($"<text x='{lx + 22}' y='{ly + 3}' font-size='10' fill='#333'>{label}</text>"); lx += 22 + label.Length * 6 + 14;
        }
        Sw("Start", Fill["start"]); Sw("Fight", Fill["arena"]); Sw("Trail", Fill["trail"]); Sw("Secret", Fill["secret"]); Sw("Optional", Fill["optional"]); Sw("Exit pad", Fill["exit"]); Sw("Boss", Fill["boss"]);
        lx = margin; ly += 22;
        Sw("open door", "#1f9d3a", true); Sw("fight gate (locks until cleared)", "#e07a00", true); Sw("secret door", "#7a3fd1", true); Sw("boss gate", "#000", true);
        sb.Append("</svg>");
        return sb.ToString();
    }
}
