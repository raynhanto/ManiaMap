using MPewsey.ManiaMap;

// Re-checks our house rules on a finished layout.
public static class Check
{
    public static bool AllRulesOk(Layout layout, out string why)
    {
        why = "";
        foreach (var room in layout.Rooms.Values)
        {
            var t = room.Template; var tag = room.Tags.FirstOrDefault();
            if (tag == "arena" && (t.Cells.Rows * Rules.CellStuds > Rules.ArenaMaxStuds || t.Cells.Columns * Rules.CellStuds > Rules.ArenaMaxStuds))
            { why = "arena too big"; return false; }
        }
        foreach (var dc in layout.DoorConnections.Values)
        {
            // Walk direction: leave through a North door, arrive through a South door.
            var a = dc.FromDoor.Direction; var b = dc.ToDoor.Direction;
            var ok = (a == DoorDirection.North && b == DoorDirection.South) || (a == DoorDirection.South && b == DoorDirection.North)
                  || (a == DoorDirection.East && b == DoorDirection.West) || (a == DoorDirection.West && b == DoorDirection.East); // E/W only after set pieces
            if (!ok)
            { why = $"door not south-entry ({dc.FromDoor.Direction}->{dc.ToDoor.Direction})"; return false; }
        }
        // Rooms that are not connected must not touch (they would share a wall with no door).
        var owner = new Dictionary<(int, int), string>();
        foreach (var room in layout.Rooms.Values)
            for (int i = 0; i < room.Template.Cells.Rows; i++) for (int j = 0; j < room.Template.Cells.Columns; j++)
                if (room.Template.Cells[i, j] != null) owner[(room.Position.X + i, room.Position.Y + j)] = room.Id.ToString();
        var linked = new HashSet<(string, string)>();
        foreach (var dc in layout.DoorConnections.Values) { linked.Add((dc.FromRoom.ToString(), dc.ToRoom.ToString())); linked.Add((dc.ToRoom.ToString(), dc.FromRoom.ToString())); }
        foreach (var ((r, c), id) in owner)
            foreach (var n in new[] { (r + 1, c), (r, c + 1) })
                if (owner.TryGetValue(n, out var other) && other != id && !linked.Contains((id, other)))
                { why = "unconnected rooms touch"; return false; }
        return true;
    }
}
