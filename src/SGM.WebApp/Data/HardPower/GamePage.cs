namespace SGM.WebApp.Data.HardPower;

/// <summary>A page of the game: its entry in the navigation, its head tags and its chapters.</summary>
/// <param name="Name">Short name for the navigation.</param>
/// <param name="Route">Path without the leading slash.</param>
public sealed record GamePage(string Name, string Route)
{
    public required string Title { get; init; }
    public required string Description { get; init; }

    /// <summary>Alt text of the share picture.</summary>
    public required string ImageAlt { get; init; }

    /// <summary>Picture in images/hardpower/shots that leads here from the page before. The start page has none.</summary>
    public string? Shot { get; init; }

    /// <summary>Sections the player bar lists.</summary>
    public required GameChapter[] Chapters { get; init; }

    /// <summary>Share picture under wwwroot, named after the last part of the route.</summary>
    public string Image => $"images/og/hardpower-{(Route == GameSite.Home ? "home" : Route[(GameSite.Home.Length + 1)..])}.jpg";
}

/// <param name="Id">Id of the section on the page.</param>
public record GameChapter(string Id, string Name);

/// <summary>A chapter in the contents list of <c>HpTopicsOpening</c>.</summary>
/// <param name="Picture">Path under images/hardpower, without size and extension.</param>
public sealed record GameTopic(string Id, string Name, string Picture) : GameChapter(Id, Name);
