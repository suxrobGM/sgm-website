namespace SGM.WebApp.Data.HardPower;

/// <param name="Shot">Name of a picture in images/hardpower/shots that shows it.</param>
public sealed record GameFeature(string Name, string Text, string Shot);

/// <param name="Link">Route and anchor of the page that says more.</param>
/// <param name="Flag">Path of a flag under wwwroot.</param>
public sealed record GamePlan(string Name, string Text, string? Link = null, string? Flag = null);

/// <summary>Texts of the status page. What is in the game and what is planned comes from the game's own design.</summary>
public static class GameStatus
{
    public const string Title = "Status: what works and what is planned | Hard Power";

    public const string Description =
        "Hard Power is in development for Windows PC. What is in the game today, what is planned, and short answers on platform, " +
        "languages, bots, players and maps. No release date yet.";

    public static readonly GameChapter[] Chapters =
    [
        new("status", "Status"),
        new("works", "In the game"),
        new("planned", "Planned"),
        new("answers", "Short answers"),
    ];

    public static readonly GameFeature[] Works =
    [
        new("Two factions",
            "The United States and Russia, each with its own units, buildings and support powers.",
            "tank-at-dawn"),
        new("Bases and supplies",
            "Dozers put up the buildings, trucks bring in the supplies, and power plants feed the factories. Walls and gates can " +
            "close a base off.",
            "usa-base-wide"),
        new("Ground combat",
            "Infantry takes cover, digs trenches and holds houses. Tanks, howitzers and rocket launchers fight with it. " +
            "Buildings and bridges collapse, and fire spreads.",
            "sandbag-firefight"),
        new("Aircraft and drones",
            "Helicopters, jets and transport aircraft, air defense against them, drones that scout or attack, and a jamming " +
            "station that stops drones.",
            "ka52"),
        new("Support powers and nuclear strikes",
            "Five ranks with two powers to choose from at each. Every player sees the countdown of a nuclear strike.",
            "strategic-strike"),
        new("Matches",
            "Online, on a local network, or offline against bots. Matches are saved as replays, and up to 8 people can watch " +
            "one live.",
            "night-battle"),
        new("Team play",
            "Allies draw battle plans on the ground and on the map, and allied bots follow them. In Sector Control two teams " +
            "fight over the points on the map.",
            "battle-plan"),
        new("Bots",
            "Five levels of difficulty. Bots scout, raid supply trucks, defend their base and change a plan that keeps failing.",
            "tank-attack"),
        new("Maps and weather",
            "A hand-made map of Eastern European farmland, and random maps. The weather can be clear, overcast, haze, rain, snow " +
            "or night.",
            "ru-base-wide"),
    ];

    public static readonly GamePlan[] Plans =
    [
        .. GameFactions.Planned.Select(nation => new GamePlan(nation.Name, nation.Text, nation.Link, nation.Flag)),
        new("Naval units", "Ships and landing craft, on maps with a coast"),
        new("Ranked matches", "For 1v1 and 2v2"),
        new("Mods", "Made and shared by players"),
        new("Map editor", "For maps made by players"),
        new("More maps", "In other regions and climates"),
    ];

    public static readonly GameFact[] Answers =
    [
        new("Platform", "Windows PC, with mouse and keyboard."),
        new("Release", "No release date yet."),
        new("Steam", "The page on Steam opens soon."),
        new("Languages",
            "All texts are in English and Russian. American units speak English, and Russian units speak Russian."),
        new("Number of players",
            "Up to 8 in one match. Teams go from 1v1 to 4v4, and in free-for-all everyone fights alone."),
        new("Playing alone",
            "Matches against bots run without an internet connection. Bots can also fill free places in an online match."),
        new("Lost connection",
            "A player has three minutes to come back, and finds the base and the army as they are by then."),
        new("Map making",
            "Players can't make maps yet. An editor is planned."),
        new("Nuclear strikes",
            "A setting in the lobby turns them off."),
        new("Chat",
            "Text chat in the lobby and in the match. There is no voice chat."),
        new("Interface",
            "It can be enlarged to 150%. There are three settings for color blindness, and one that reduces motion."),
        new("Keys",
            "The keys for the camera, for selecting and for orders can be changed."),
    ];
}
