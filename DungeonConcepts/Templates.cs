using MPewsey.ManiaMap;

// Room shapes. Doors: every room is ENTERED through its South door and left through North doors,
// so the camera (looking from the south) always sees the party walk "into" a room.
public static class Templates
{
    static int nextId = 1;
    static Cell Plain() => Cell.New;

    static Cell[,] Block(int rows, int cols)
    {
        var c = new Cell[rows, cols];
        for (int i = 0; i < rows; i++) for (int j = 0; j < cols; j++) c[i, j] = Plain();
        return c;
    }

    // Room with one entrance (south, centre) and optional exits on the north wall.
    static RoomTemplate Room(string name, int rows, int cols, bool northCentre, bool northCorners)
    {
        var c = Block(rows, cols);
        int mid = cols / 2;
        c[rows - 1, mid].SetDoors("S", Door.TwoWayEntrance);
        if (northCentre) c[0, mid].SetDoors("N", Door.TwoWayExit);
        if (northCorners && cols >= 3)
        {
            c[0, 0].SetDoors("N", Door.TwoWayExit);
            c[0, cols - 1].SetDoors("N", Door.TwoWayExit);
        }
        return new RoomTemplate(nextId++, name, c);
    }

    // Straight trail, 1 cell wide, `len` cells long.
    static RoomTemplate Straight(int len)
    {
        var c = Block(len, 1);
        c[len - 1, 0].SetDoors("S", Door.TwoWayEntrance);
        c[0, 0].SetDoors("N", Door.TwoWayExit);
        return new RoomTemplate(nextId++, $"Trail straight {len}", c);
    }

    // Z-shaped trail: up, sideways `run` cells (dir -1 west / +1 east), up again. Still south-in, north-out.
    static RoomTemplate Jog(int run, int dir, int lead = 1, int tail = 1)
    {
        int rows = lead + 1 + tail, cols = run + 1;
        var c = new Cell[rows, cols];
        int startCol = dir > 0 ? 0 : run, endCol = dir > 0 ? run : 0;
        for (int i = 0; i < lead; i++) c[rows - 1 - i, startCol] = Plain();           // up from the entrance
        for (int j = 0; j < cols; j++) c[tail, j] = Plain();                          // sideways run
        for (int i = 0; i < tail; i++) c[i, endCol] = Plain();                        // up to the exit
        c[rows - 1, startCol].SetDoors("S", Door.TwoWayEntrance);
        c[0, endCol].SetDoors("N", Door.TwoWayExit);
        return new RoomTemplate(nextId++, $"Trail jog {(dir > 0 ? "E" : "W")}{run}", c);
    }

    public static TemplateGroups Build()
    {
        var g = new TemplateGroups();
        // Fight arenas: all <= 5 cells = 120 studs (limit 140).
        g.Add("Arena", Room("Arena 4x4", 4, 4, true, true));
        g.Add("Arena", Room("Arena 5x5", 5, 5, true, true));
        g.Add("Arena", Room("Arena 4x5", 4, 5, true, true));
        g.Add("Arena", Room("Arena 5x4", 5, 4, true, true));
        g.Add("Arena", Room("Arena 3x5", 3, 5, true, true));
        // Trails
        for (int len = 2; len <= 4; len++) g.Add("Trail", Straight(len));
        for (int run = 2; run <= 5; run++) { g.Add("Trail", Jog(run, 1)); g.Add("Trail", Jog(run, -1)); }
        g.Add("Trail", Jog(4, 1, 2, 1)); g.Add("Trail", Jog(4, -1, 2, 1));
        g.Add("Trail", Jog(6, 1, 1, 2)); g.Add("Trail", Jog(6, -1, 1, 2));
        // Start room (safe), exit pad room, optional + secret rooms (dead ends), boss.
        g.Add("Start", Room("Start 3x3", 3, 3, true, false));
        g.Add("Exit", Room("Exit pad 3x3", 3, 3, false, false));
        g.Add("Optional", Room("Optional 4x4", 4, 4, false, false));
        g.Add("Optional", Room("Optional 3x5", 3, 5, false, false));
        g.Add("Secret", Room("Secret 3x3", 3, 3, false, false));
        g.Add("Secret", Room("Secret 3x4", 3, 4, false, false));
        g.Add("Boss", Room("Boss 7x7", 7, 7, false, false));   // boss is exempt from the 140 limit (168 studs)
        return g;
    }
}
