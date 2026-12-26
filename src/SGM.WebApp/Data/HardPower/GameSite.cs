using SGM.WebApp.Data.HardPower.Arsenal;
using SGM.WebApp.Data.HardPower.Combat;
using SGM.WebApp.Data.HardPower.Factions;
using SGM.WebApp.Data.HardPower.Gameplay;
using SGM.WebApp.Data.HardPower.Media;
using SGM.WebApp.Data.HardPower.Status;
using SGM.WebApp.Data.HardPower.ThenAndNow;

namespace SGM.WebApp.Data.HardPower;

/// <summary>Names, pages and links that every Hard Power page shares.</summary>
public static class GameSite
{
    public const string Studio = "Volty Games";
    public const string Home = "hardpower";
    public const string Discord = "hardpower/discord";
    public const string DiscordInvite = "https://discord.gg/BzwDYsNxaM";
    public const string YouTube = "https://www.youtube.com/@VoltyGamesDev";

    public const string TrailerId = "Zvgba9ReqRE";
    public const string TrailerName = "Announcement trailer";
    public const string TrailerLength = "1:19";

    public const string Keywords =
        "Hard Power, Volty Games, RTS, real-time strategy, base building, modern warfare, military, tanks, artillery, " +
        "drones, multiplayer, PC game";

    /// <summary>The navigation. The start page is not in it, since the logo leads there.</summary>
    public static readonly GamePage[] Pages =
    [
        GameplayPage.Page, CombatPage.Page, ArsenalPage.Page, FactionsPage.Page, MediaPage.Page, ThenAndNowPage.Page, StatusPage.Page,
    ];

    /// <summary>The page after this one in the navigation; null after the last one and for the start page.</summary>
    public static GamePage? FindNext(GamePage page)
    {
        var index = Array.IndexOf(Pages, page);
        return index >= 0 && index + 1 < Pages.Length ? Pages[index + 1] : null;
    }
}
