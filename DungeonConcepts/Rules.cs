// Our dungeon rules, written down once. Everything is measured in studs.
public static class Rules
{
    public const int CellStuds = 24;        // 1 cell = 24 studs = one trail width
    public const int ArenaMaxStuds = 140;   // arenas (not boss) may not be wider/deeper than this
    public const double MaxRampSlope = 0.2; // rise / run
    public const int FightRoomsPerZone = 4;
    public const int ZoneCount = 3;
}
