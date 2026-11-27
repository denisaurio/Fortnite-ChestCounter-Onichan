using System.Collections.Concurrent;

namespace ChestCounter;

/// <summary>Point of interest of the editable schematic map (not an official Fortnite map).</summary>
public sealed class MapPoi
{
    public string Name { get; set; } = "";
    /// <summary>Position on the schematic map, in percent (0-100).</summary>
    public double X { get; set; }
    public double Y { get; set; }
    /// <summary>Approximate number of chests in this area.</summary>
    public int Chests { get; set; }
    /// <summary>Approximate number of vaults / bóvedas in this area.</summary>
    public int Vaults { get; set; }
    /// <summary>Danger from 1 (quiet) to 5 (hot drop).</summary>
    public int Risk { get; set; } = 3;
}

/// <summary>
/// Rule-based drop assistant: it does not read the game, it only ranks the areas the player entered in the map.
/// </summary>
public static class DropPlanner
{
    public const string Loot = "loot", Vault = "vault", Safe = "safe", Hot = "hot", Chill = "chill";

    public static string[] MoodIds => new[] { Loot, Vault, Safe, Hot, Chill };

    public static string MoodName(string id) => id switch
    {
        Vault => L.T("Bóvedas", "Vaults", "Bóvedas"),
        Safe => L.T("Tranquilo", "Safe / quiet", "Tranquilo"),
        Hot => L.T("Caliente", "Hot drop", "Caliente"),
        Chill => L.T("Relax", "Chill", "Relax"),
        _ => L.T("Cofres", "Chests", "Cofres"),
    };

    /// <summary>Starting areas. Editable in the app: these are schematic names, not official POI data.</summary>
    public static List<MapPoi> Defaults() => new()
    {
        new MapPoi { Name = "Muelle", X = 18, Y = 62, Chests = 14, Vaults = 2, Risk = 3 },
        new MapPoi { Name = "Mercado", X = 32, Y = 38, Chests = 22, Vaults = 3, Risk = 4 },
        new MapPoi { Name = "Colinas", X = 26, Y = 20, Chests = 11, Vaults = 1, Risk = 2 },
        new MapPoi { Name = "Torre", X = 50, Y = 30, Chests = 18, Vaults = 4, Risk = 5 },
        new MapPoi { Name = "Bosque", X = 60, Y = 67, Chests = 12, Vaults = 1, Risk = 2 },
        new MapPoi { Name = "Fábrica", X = 76, Y = 45, Chests = 20, Vaults = 3, Risk = 4 },
        new MapPoi { Name = "Cueva", X = 84, Y = 74, Chests = 9, Vaults = 2, Risk = 1 },
        new MapPoi { Name = "Pueblo", X = 44, Y = 80, Chests = 16, Vaults = 2, Risk = 3 },
    };

    private static double Score(MapPoi p, string mood) => mood switch
    {
        Vault => p.Vaults * 3.0 + p.Chests * 0.25 - p.Risk * 0.3,
        Safe => p.Chests * 0.5 + (6 - p.Risk) * 4.0 + p.Vaults * 0.4,
        Hot => p.Chests * 1.1 + p.Risk * 2.5 + p.Vaults * 0.8,
        Chill => p.Chests * 0.7 + (6 - p.Risk) * 2.0,
        _ => p.Chests * 1.4 + p.Vaults * 1.2 - p.Risk * 0.4,
    };

    /// <summary>Best area for the chosen mood, plus the two next areas of the suggested route.</summary>
    public static (MapPoi? Best, List<MapPoi> Route) Plan(IReadOnlyList<MapPoi> pois, string mood)
    {
        if (pois.Count == 0)
        {
            return (null, new List<MapPoi>());
        }
        var ranked = pois.OrderByDescending(p => Score(p, mood)).ToList();
        var best = ranked[0];
        // The next stops are nearby (distance penalty) and still good for the mood.
        var route = ranked.Skip(1)
            .OrderBy(p => Distance(best, p) / 12.0 - Score(p, mood) / 10.0)
            .Take(2).ToList();
        return (best, route);
    }

    private static double Distance(MapPoi a, MapPoi b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

/// <summary>
/// Anime-style companions requested for this edition. The pictures are the ones supplied with the project;
/// the lines are original and the voices are generated locally with Windows TTS (no original voice clips).
/// </summary>
public static class WaifuThemes
{
    public sealed record Theme(string Id, string Name, string Hair, string Accent, string Glow);

    public static readonly Theme[] All =
    {
        new("bocchi", "Bocchi", "#ff8fb1", "#ffe0ea", "#ff6f9c"),
        new("ryo", "Ryo", "#6f9be0", "#dbe8ff", "#4f7fd0"),
        new("nijika", "Nijika", "#f0a23c", "#ffe6b8", "#e88924"),
        new("teto", "Kasane Teto", "#e94b5b", "#ffd7dc", "#d8364c"),
        new("kita", "Kita Ikuyo", "#4aa3df", "#d6ecff", "#2f87c4"),
        new("kanon", "Kanon Shibuya", "#5fbf9f", "#d9f5e9", "#3fa385"),
    };

    public static Theme Get(string? id) => All.FirstOrDefault(t => t.Id == id) ?? All[0];

    /// <summary>A short line said when chests are opened. Deliberately original.</summary>
    public static string Line(string? id, int chests)
    {
        var n = L.N(chests);
        return id switch
        {
            "ryo" => L.T($"Registro actualizado: {n} cofres más. Bien hecho.",
                $"Log updated: {n} more chests. Nice work.",
                $"Registro actualizado: {n} cofres más. Bien hecho."),
            "nijika" => L.T($"¡Radio Chest Counter! ¡{n} cofres! ¡Vamos a por más!",
                $"Chest Counter radio! {n} chests! Let's keep going!",
                $"¡Radio Chest Counter! ¡{n} cofres! ¡Vamos a por más!"),
            "teto" => L.T($"Teto-chan dice: {n} cofres. ¡Vamos a por el dorado!",
                $"Teto-chan says: {n} chests. Let's get the golden one!",
                $"Teto-chan dice: {n} cofres. ¡Vamos a por el dorado!"),
            "kita" => L.T($"¡Kita al mando! {n} cofres más, equipo.",
                $"Kita in charge! {n} more chests, team.",
                $"¡Kita al mando! {n} cofres más, equipo."),
            "kanon" => L.T($"Kanon anotó {n} cofres. Bonito trabajo.",
                $"Kanon logged {n} chests. Nice work.",
                $"Kanon anotó {n} cofres. Bonito trabajo."),
            _ => L.T($"E-Eh… {n} cofres más. No me mires, solo estoy contando…",
                $"U-Um… {n} more chests. Don't look at me, I'm just counting…",
                $"E-Eh… {n} cofres más. No me mires, solo estoy contando…"),
        };
    }

    /// <summary>Voice settings: the same system voice with a different tone for each character.</summary>
    public sealed record Voice(string Pitch, double Rate, double Volume);

    public static Voice VoiceOf(string? id) => id switch
    {
        "ryo" => new Voice("0.8", 0.95, 0.9),     // calm, low
        "nijika" => new Voice("1.4", 1.18, 1.0),  // lively, high
        "teto" => new Voice("1.5", 1.22, 1.0),    // bright, fast
        "kita" => new Voice("1.15", 1.12, 0.95),  // cheerful, mid-high
        "kanon" => new Voice("0.95", 1.0, 0.9),   // gentle, low-mid
        _ => new Voice("1.25", 1.05, 0.85),       // shy, soft
    };
}

/// <summary>Chest-open events, shared by the main loop, the page and the in-game overlay.</summary>
public static class WaifuEvents
{
    private static int _pulse;
    private static int _delta;
    private static DateTime _at;

    public static void Chests(int count)
    {
        if (count <= 0) return;
        Interlocked.Add(ref _delta, count);
        Interlocked.Increment(ref _pulse);
        _at = DateTime.UtcNow;
    }

    public static (int Pulse, int Delta, DateTime At) Snapshot() => (Volatile.Read(ref _pulse), Volatile.Read(ref _delta), _at);
}
