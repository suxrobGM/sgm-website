namespace SGM.WebApp.Data.HardPower;

/// <param name="Route">Path without the leading slash.</param>
public sealed record GamePage(string Name, string Route);

/// <param name="Id">Id of the section on the page.</param>
public sealed record GameChapter(string Id, string Name);

public sealed record GameFact(string Name, string Text);

/// <summary>Names, pages and links that every Hard Power page shares.</summary>
public static class GameSite
{
    public const string Studio = "Volty Games";
    public const string Home = "hardpower";
    public const string Discord = "hardpower/discord";
    public const string YouTube = "https://www.youtube.com/@VoltyGamesDev";

    public const string TrailerId = "Zvgba9ReqRE";
    public const string TrailerName = "Announcement trailer";
    public const string TrailerLength = "1:19";

    public const string Keywords =
        "Hard Power, Volty Games, RTS, real-time strategy, base building, modern warfare, military, tanks, artillery, " +
        "drones, multiplayer, PC game";

    public static readonly GamePage[] Pages =
    [
        new("Gameplay", "hardpower/gameplay"),
        new("Arsenal", "hardpower/arsenal"),
        new("Factions", "hardpower/factions"),
        new("Media", "hardpower/media"),
        new("Then and now", "hardpower/then-and-now"),
        new("Status", "hardpower/status"),
    ];
}
