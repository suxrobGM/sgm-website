namespace SGM.WebApp.Data.HardPower.Factions;

/// <summary>Something the other side doesn't have.</summary>
/// <param name="Entry">Id of the unit or building in the arsenal.</param>
public sealed record FactionOwn(string Name, string Text, string Entry);

/// <summary>Everything the factions page tells about a nation that is in the game.</summary>
public sealed record FactionStory(PlayableFaction Faction)
{
    /// <summary>Name of a loop in video/hardpower.</summary>
    public required string Reel { get; init; }

    /// <summary>Name of a picture in images/hardpower/shots that shows the start of the loop.</summary>
    public required string Poster { get; init; }

    public required ShotFact[] Scenes { get; init; }
    public required FactionOwn[] Own { get; init; }
    public required string Weakness { get; init; }
    public required string Economy { get; init; }
    public required string Base { get; init; }
    public required string BaseShot { get; init; }
    public required ShotFact Strike { get; init; }
}
