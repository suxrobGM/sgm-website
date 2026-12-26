namespace SGM.WebApp.Data.HardPower;

/// <param name="Slug">Name of the flag picture and of the anchor on the factions page.</param>
public record GameFaction(string Name, string Slug, string Text)
{
    public string Flag => $"images/hardpower/icons/flag-{Slug}.webp";
    public string Link => $"hardpower/factions#{Slug}";
}

/// <param name="Shot">Name of a picture in images/hardpower/shots.</param>
public sealed record PlayableFaction(string Name, string Slug, string Text, string Shot, string Strong, string Weak)
    : GameFaction(Name, Slug, Text)
{
    /// <summary>The name in the middle of a sentence.</summary>
    public string InText => Slug == "usa" ? "the United States" : Name;
}

public static class GameFactions
{
    public static readonly PlayableFaction Usa = new(
        "United States", "usa",
        "Sees far and hits from a distance, with a small and expensive army.",
        "abrams-column",
        "Radar, stealth jets and long-range rockets",
        "Every loss is expensive, and the base needs a lot of power");

    public static readonly PlayableFaction Russia = new(
        "Russia", "russia",
        "Heavy armor, artillery and jamming, strongest up close.",
        "tank-at-dawn",
        "Thick front armor, and a jamming station that turns enemy drones away",
        "Slow units that are open to flanking, and no radar");

    public static readonly GameFaction[] Planned =
    [
        new("China", "china", "Drone swarms and rocket artillery"),
        new("Ukraine", "ukraine", "Drones, and equipment sent from abroad"),
        new("Iran", "iran", "Ballistic missiles and hidden launch sites"),
        new("North Korea", "northkorea", "Mass infantry and tunnels"),
    ];
}
