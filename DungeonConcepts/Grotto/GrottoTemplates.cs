using MPewsey.ManiaMap;

namespace Grotto;

// Extra facts about a template that ManiaMap itself does not store (heights, set pieces, winding paths).
public class TInfo
{
    public string Kind = "room";                                   // room | trail | composite
    public List<(int r, int c)> Path = new();                      // walking order (local cells)
    public List<double> PathH = new();                             // composite: height of each Path cell (relative to entry)
    public int Tail;                                               // trail: cells of straight bridge at the end
    public Dictionary<(int, int), string> PartOf = new();          // composite: cell -> part name
    public Dictionary<(int, int), double> HRel = new();            // composite: cell -> height relative to entry
    public Dictionary<(int, int), string> CellKind = new();        // composite: floor | water | rock
    public List<(int r, int c)> Overlay = new();                   // composite: aqueduct / tunnel cells that cross another cell
    public Dictionary<(int, int), string> OverlayKind = new();
    public List<(string kind, int r, int c, string label)> Feats = new();
    public double ExitDrop;                                        // composite: exit height minus entry height
    public string Variant = "";
}

public static class Reg
{
    public static Dictionary<int, TInfo> Info = new();
    static int next = 1;
    public static int NextId() => next++;
}

public static class Tpl
{
    static Cell P() => Cell.New;

    static Cell[,] Block(int rows, int cols)
    {
        var c = new Cell[rows, cols];
        for (int i = 0; i < rows; i++) for (int j = 0; j < cols; j++) c[i, j] = P();
        return c;
    }

    // Plain room: south entrance in the middle, optional north exits (centre + corners).
    public static RoomTemplate Room(string name, int rows, int cols, bool northCentre, bool northCorners)
    {
        var c = Block(rows, cols);
        int mid = cols / 2;
        c[rows - 1, mid].SetDoors("S", Door.TwoWayEntrance);
        if (northCentre) c[0, mid].SetDoors("N", Door.TwoWayExit);
        if (northCorners && cols >= 3) { c[0, 0].SetDoors("N", Door.TwoWayExit); c[0, cols - 1].SetDoors("N", Door.TwoWayExit); }
        var t = new RoomTemplate(Reg.NextId(), name, c);
        Reg.Info[t.Id] = new TInfo();
        return t;
    }

    // Round boss cave (boss is exempt from the 140-stud limit).
    public static RoomTemplate BossRound(int d)
    {
        var c = new Cell[d, d];
        double mid = (d - 1) / 2.0;
        for (int i = 0; i < d; i++) for (int j = 0; j < d; j++)
            if (Math.Sqrt((i - mid) * (i - mid) + (j - mid) * (j - mid)) <= d / 2.0 - 0.3) c[i, j] = P();
        int sc = d / 2; c[d - 1, sc].SetDoors("S", Door.TwoWayEntrance);
        var t = new RoomTemplate(Reg.NextId(), $"Boss round {d}x{d}", c);
        Reg.Info[t.Id] = new TInfo();
        return t;
    }

    // ---------- winding trails ----------
    static readonly (int dr, int dc)[] Dirs = { (-1, 0), (0, 1), (1, 0), (0, -1) };

    static int Turns(List<(int, int)> p)
    {
        int t = 0;
        for (int i = 2; i < p.Count; i++) if ((p[i].Item1 - p[i - 1].Item1, p[i].Item2 - p[i - 1].Item2) != (p[i - 1].Item1 - p[i - 2].Item1, p[i - 1].Item2 - p[i - 2].Item2)) t++;
        return t;
    }

    // Random self-avoiding walk, 1 cell wide, never touching itself, never more than 3 cells straight.
    static List<(int, int)> Walk(Random rnd, int R, int C, char side, int len, int tail)
    {
        int term = tail; // terminal row
        int r0 = side == 'S' ? R - 1 : rnd.Next(term + 2, R);
        int c0 = side == 'S' ? rnd.Next(C) : side == 'W' ? 0 : C - 1;
        if (r0 <= term) return null;
        var path = new List<(int, int)> { (r0, c0) };
        var set = new HashSet<(int, int)> { (r0, c0) };
        int budget = 20000, want = len - tail;
        bool Dfs(int dirLast, int run)
        {
            if (--budget < 0) return false;
            var (r, c) = path[^1];
            if (r == term) { int total = path.Count + tail; return total >= len - 1 && total <= len + 1 && Turns(path) >= (len - tail <= 3 ? 0 : len - tail <= 5 ? 1 : Math.Max(3, (len - tail) * 2 / 7)); }
            var order = Enumerable.Range(0, 4).OrderBy(_ => rnd.Next()).ToArray();
            foreach (int d in order)
            {
                int nr = r + Dirs[d].dr, nc = c + Dirs[d].dc;
                if (nr < term || nr >= R || nc < 0 || nc >= C || set.Contains((nr, nc))) continue;
                int nrun = d == dirLast ? run + 1 : 1; if (nrun > 3) continue;
                if (nr == term && d != 0) continue; // must arrive at the terminal row heading north
                bool touch = false;
                foreach (var (dr, dc) in Dirs) { var n = (nr + dr, nc + dc); if (n != (r, c) && set.Contains(n)) { touch = true; break; } }
                if (touch) continue;
                if (path.Count + 1 + Math.Abs(nr - term) > want + 1) continue; // too long already
                if (nr == term && path.Count + 1 + tail < len - 1) continue;
                path.Add((nr, nc)); set.Add((nr, nc));
                if (Dfs(d, nrun)) return true;
                path.RemoveAt(path.Count - 1); set.Remove((nr, nc));
            }
            return false;
        }
        if (!Dfs(-1, 0)) return null;
        var (er, ec) = path[^1];
        for (int r = tail - 1; r >= 0; r--) { path.Add((r, ec)); }
        return path;
    }

    // side: 'S' (entered from the south), 'W' / 'E' (entered through its west / east side, used after set pieces).
    public static RoomTemplate Trail(Random rnd, char side, int len, int tail, string name)
    {
        for (int attempt = 0; attempt < 5000; attempt++)
        {
            int R = rnd.Next(Math.Max(3, tail + 2), Math.Max(5, len / 2 + 4)), C = rnd.Next(4, 9);
            var path = Walk(rnd, R, C, side, len, tail);
            if (path == null) continue;
            int minR = path.Min(p => p.Item1), minC = path.Min(p => p.Item2), maxR = path.Max(p => p.Item1), maxC = path.Max(p => p.Item2);
            var local = path.Select(p => (p.Item1 - minR, p.Item2 - minC)).ToList();
            var cells = new Cell[maxR - minR + 1, maxC - minC + 1];
            foreach (var (r, c) in local) cells[r, c] = P();
            var e = local[0]; var x = local[^1];
            cells[e.Item1, e.Item2].SetDoors(side.ToString(), Door.TwoWayEntrance);
            cells[x.Item1, x.Item2].SetDoors("N", Door.TwoWayExit);
            var t = new RoomTemplate(Reg.NextId(), name, cells);
            Reg.Info[t.Id] = new TInfo { Kind = "trail", Path = local, Tail = tail };
            return t;
        }
        throw new Exception("could not make trail " + name);
    }

    // Short straight shaft for the water lift (a lift between two neighbouring rooms, no overlap).
    public static RoomTemplate LiftShaft(int len)
    {
        var c = Block(len, 1);
        c[len - 1, 0].SetDoors("S", Door.TwoWayEntrance);
        c[0, 0].SetDoors("N", Door.TwoWayExit);
        var t = new RoomTemplate(Reg.NextId(), $"Lift shaft {len}", c);
        Reg.Info[t.Id] = new TInfo { Kind = "trail", Path = Enumerable.Range(0, len).Select(i => (len - 1 - i, 0)).ToList() };
        return t;
    }
}
