namespace SGM.WebApp.Data.HardPower;

/// <param name="Shot">Name of a picture in images/hardpower/shots.</param>
public sealed record FactionScene(string Title, string Text, string Shot);

/// <summary>Something the other side doesn't have.</summary>
/// <param name="Entry">Id of the unit or building in the arsenal.</param>
public sealed record FactionOwn(string Name, string Text, string Entry);

/// <param name="Card">Name of a picture in images/hardpower/cards/neutral.</param>
public sealed record FactionPower(string Name, string Text, string Card);

/// <summary>The two support powers of a rank. A player picks one of them.</summary>
public sealed record FactionRank(FactionPower First, FactionPower Second);

/// <summary>Everything the factions page tells about a nation that is in the game.</summary>
public sealed record FactionStory(PlayableFaction Faction, GameSide Side)
{
    /// <summary>"the United States" in the middle of a sentence.</summary>
    public required string InText { get; init; }

    /// <summary>Name of a loop in video/hardpower.</summary>
    public required string Reel { get; init; }

    /// <summary>Name of a picture in images/hardpower/shots that shows the start of the loop.</summary>
    public required string Poster { get; init; }

    public required FactionScene[] Scenes { get; init; }
    public required FactionOwn[] Own { get; init; }
    public required string Weakness { get; init; }
    public required string Economy { get; init; }
    public required string Base { get; init; }
    public required string BaseShot { get; init; }
    public required FactionRank[] Ranks { get; init; }
    public required FactionScene Strike { get; init; }
}

/// <summary>Head tags and chapters of the factions page. The nations are in FactionUsa.cs, FactionRussia.cs and FactionPlans.cs.</summary>
public static class FactionStories
{
    public const string Path = "hardpower/factions";
    public const string Title = "Factions | Hard Power";

    public const string Description =
        "The United States and Russia in Hard Power: how each army fights, what only it has, its weak side, its base and its " +
        "support powers. China, Ukraine, Iran and North Korea are planned.";

    public static readonly GameChapter[] Chapters =
    [
        new("opening", "Factions"),
        new("usa", "United States"),
        new("russia", "Russia"),
        new("compare", "Side by side"),
        new("planned", "Planned"),
        new("naval", "Naval units"),
    ];
}
