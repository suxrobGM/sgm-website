using Microsoft.AspNetCore.Diagnostics;

namespace SGM.WebApp.Data.HardPower;

/// <param name="Route">Path without the leading slash.</param>
/// <param name="Shot">Picture in images/hardpower/shots that leads to the page from the one before it.</param>
public sealed record GamePage(string Name, string Route, string Shot);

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
        new("Gameplay", GameplayStart.Path, "base-ready"),
        new("Combat", CombatStart.Path, "tank-explosion"),
        new("Arsenal", "hardpower/arsenal", "abrams-factory"),
        new("Factions", "hardpower/factions", "tank-line"),
        new("Media", "hardpower/media", "silos-fall"),
        new("Then and now", "hardpower/then-and-now", "usa-ifv"),
        new("Status", "hardpower/status", "crater-rim"),
    ];

    /// <summary>The page after this one in the navigation; null after the last one and for the start page.</summary>
    public static GamePage? FindNext(string route)
    {
        var index = Array.FindIndex(Pages, page => page.Route == route);
        return index >= 0 && index + 1 < Pages.Length ? Pages[index + 1] : null;
    }

    /// <summary>Whether the visitor asked for a page of the game, also for one that doesn't exist.</summary>
    public static bool Holds(HttpContext context)
    {
        var missing = context.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
        var path = missing is null ? context.Request.Path : new PathString(missing);
        return path.StartsWithSegments($"/{Home}");
    }
}
