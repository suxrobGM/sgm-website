namespace SGM.WebApp.Data.HardPower;

public enum GameSide
{
    Both,
    Usa,
    Russia,
}

/// <param name="Id">Value of the filter in the address, "?class=infantry".</param>
public sealed record ArsenalClass(string Id, string Name);

/// <summary>A unit or building of the other side that stops this one.</summary>
/// <param name="Entry">Id of that unit or building.</param>
public sealed record ArsenalAnswer(string Entry, string Reason);

/// <summary>Research or an upgrade that a building offers.</summary>
/// <param name="Card">Path under images/hardpower/cards, without the extension.</param>
public sealed record ArsenalUpgrade(string Label, string Name, string Text, string Card);

/// <param name="Id">Anchor of the entry on the page, "#m1a2", and the name of its card unless Card is set.</param>
public sealed record ArsenalEntry(string Id, GameSide Side, string Class, string Name, string Role, string Text)
{
    /// <summary>File name of the studio picture when it differs from the id.</summary>
    public string? Card { get; init; }

    /// <summary>More words the search finds it by.</summary>
    public string Also { get; init; } = "";

    public string? Against { get; init; }
    public string? Use { get; init; }

    public ArsenalAnswer[] StoppedBy { get; init; } = [];
    public string? Weakness { get; init; }

    public string FromLabel { get; init; } = "Built in";

    /// <summary>Ids of the buildings or units that make it.</summary>
    public string[] From { get; init; } = [];

    /// <summary>Id of the building that has to stand first.</summary>
    public string? Needs { get; init; }

    /// <summary>True when it needs the upgrade of that building too.</summary>
    public bool NeedsUpgrade { get; init; }

    public ArsenalUpgrade? Upgrade { get; init; }

    /// <summary>Id of the unit or building that does the same job on the other side.</summary>
    public string? Counterpart { get; init; }

    /// <summary>Why there is no counterpart, or what does the job there instead.</summary>
    public string? CounterpartNote { get; init; }

    public string Picture => $"images/hardpower/arsenal/{Folder}/{Card ?? Id}.webp";
    public string Link => $"{GameArsenal.Path}#{Id}";

    private string Folder => Side switch
    {
        GameSide.Usa => "usa",
        GameSide.Russia => "russia",
        _ => "neutral",
    };
}

/// <summary>Everything a player can build. The entries are in ArsenalUsa.cs, ArsenalRussia.cs and ArsenalFieldWorks.cs.</summary>
public static class GameArsenal
{
    public const string Path = "hardpower/arsenal";
    public const string Title = "Arsenal | Hard Power";

    public const string Description =
        "Every unit and building in Hard Power, with what it does, what it is good against, what stops it and where it is " +
        "built. The list can be filtered by army and class.";

    public static readonly GameChapter[] Chapters =
    [
        new("opening", "Arsenal"),
        new("armory", "Units and buildings"),
        new("stops", "What stops what"),
        new("threats", "Threats"),
    ];

    public static readonly ArsenalClass[] Classes =
    [
        new("infantry", "Infantry"),
        new("vehicles", "Vehicles"),
        new("artillery", "Artillery"),
        new("air-defense", "Air defense"),
        new("helicopters", "Helicopters"),
        new("planes", "Planes"),
        new("drones", "Drones"),
        new("buildings", "Buildings"),
        new("defenses", "Defenses"),
        new("field-works", "Field works"),
    ];

    public static readonly ArsenalEntry[] All = [.. ArsenalUsa.Entries, .. ArsenalRussia.Entries, .. ArsenalFieldWorks.Entries];

    public static ArsenalEntry Find(string id) => All.First(entry => entry.Id == id);

    public static IEnumerable<ArsenalEntry> In(string classId, GameSide side) =>
        All.Where(entry => entry.Class == classId && entry.Side == side);
}
