namespace SGM.WebApp.Data.HardPower.Arsenal;

/// <summary>Everything a player can build. The entries are in ArsenalUsa, ArsenalRussia and ArsenalFieldWorks.</summary>
public static class GameArsenal
{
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

    private static readonly Dictionary<string, ArsenalEntry> ById = All.ToDictionary(entry => entry.Id);

    public static ArsenalEntry Find(string id) => ById[id];

    /// <summary>The entry that does the same job on the other side.</summary>
    public static ArsenalEntry? FindCounterpart(ArsenalEntry entry) =>
        entry.Counterpart is { } id ? Find(id) : All.FirstOrDefault(other => other.Counterpart == entry.Id);
}
