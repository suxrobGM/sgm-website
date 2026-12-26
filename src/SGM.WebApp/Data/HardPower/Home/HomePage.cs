namespace SGM.WebApp.Data.HardPower.Home;

/// <param name="Clip">Name of a loop in video/hardpower.</param>
/// <param name="Poster">Name of a picture in images/hardpower/shots that shows the same scene.</param>
/// <param name="Link">Route and anchor of the page that says more.</param>
public sealed record GameScene(string Title, string Text, string Clip, string Poster, string Link, string LinkText);

/// <param name="X">Percent from the left edge of the picture.</param>
/// <param name="Y">Percent from the top edge of the picture.</param>
public sealed record GameSighting(string Name, string Text, int X, int Y);

/// <summary>Texts of the start page.</summary>
public static class HomePage
{
    public static readonly GamePage Page = new("Start", GameSite.Home)
    {
        Title = "Hard Power | Modern war RTS by Volty Games",
        Description =
            "Hard Power is a classic base-building RTS set in modern war, for Windows PC. Supplies pay for a base and an army " +
            "of infantry, armor, artillery, aircraft and drones. Matches run from 1v1 to 4v4. In development.",
        ImageAlt = "A column of tanks crosses a bridge under Apache helicopters",
        Chapters =
        [
            new("opening", "Opening"),
            new("game", "The game"),
            new("trailer", "Trailer"),
            new("match", "A match"),
            new("scouting", "Fog of war"),
            new("strike", "Nuclear strikes"),
            new("factions", "Factions"),
            new("arsenal", "Arsenal"),
            new("pictures", "Pictures"),
            new("follow", "Follow"),
        ],
    };

    /// <summary>What search engines read about the game.</summary>
    public static readonly Dictionary<string, object> StructuredData = new()
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "VideoGame",
        ["name"] = "Hard Power",
        ["description"] = Page.Description,
        ["url"] = $"{SiteLinks.Root}/{Page.Route}",
        ["image"] = $"{SiteLinks.Root}/{Page.Image}",
        ["genre"] = "Real-time strategy",
        ["gamePlatform"] = "Windows PC",
        ["operatingSystem"] = "Windows",
        ["applicationCategory"] = "GameApplication",
        ["playMode"] = new[] { "SinglePlayer", "MultiPlayer", "CoOp" },
        ["inLanguage"] = new[] { "en", "ru" },
        ["publisher"] = new Dictionary<string, object>
        {
            ["@type"] = "Organization",
            ["name"] = GameSite.Studio,
            ["sameAs"] = new[] { GameSite.YouTube },
        },
    };

    public static readonly GameFact[] Facts =
    [
        new("Matches", "1v1 to 4v4, and free-for-all for up to 8"),
        new("Opponents", "Players online or on a local network, and bots with five levels of difficulty"),
        new("Factions", "United States and Russia, with four more planned"),
        new("Weather", "Clear, overcast, haze, rain, snow and night"),
        new("Maps", "A hand-made map of Eastern European farmland, and random maps"),
        new("Replays", "Matches are saved on the host's PC and can be watched again"),
    ];

    public static readonly GameScene[] Scenes =
    [
        new("The base",
            "Dozers put up every building. A site starts with a fence and a crane, and an enemy scout can see how much is done. " +
            "When power runs short, factories slow down and radar goes blind.",
            "base", "base-building",
            "hardpower/gameplay#base", "Building and supplies"),
        new("Infantry",
            "Each soldier in a house takes a window and covers the ground in front of it. Explosives break the walls open, " +
            "and a fire spreads from room to room until the squad has to leave.",
            "garrison", "garrisoned-house",
            "hardpower/combat#infantry", "Infantry and cover"),
        new("Armor",
            "Shells land where they were aimed, so a moving tank can get out of the way. Armor is weaker on the sides and " +
            "the rear. Wrecks stay on the field, and squads take cover behind them.",
            "armor", "abrams-column",
            "hardpower/combat#armor", "Tanks and vehicles"),
        new("Artillery",
            "Howitzers and rocket launchers reach far past their own sight, so a scout or a drone has to find the targets. " +
            "Rockets can also be fired blind into the fog of war.",
            "artillery", "howitzers",
            "hardpower/combat#artillery", "Artillery and scouting"),
        new("Aircraft",
            "Jets take off from an airfield, attack in passes and return there to rearm. Helicopters fly low over the trees. " +
            "Patriot and S-400 launchers shoot at both.",
            "air", "f35-runway",
            "hardpower/combat#air", "Aircraft and air defense"),
        new("Support",
            "Destroying enemy forces earns points for support powers. There are five ranks, and each one offers two powers to " +
            "pick from. One of the American powers is a C-130J that drops paratroopers.",
            "airborne", "airborne-drop",
            "hardpower/combat#support", "Support powers"),
    ];

    /// <summary>What the drone finds on the picture of the Russian base.</summary>
    public static readonly GameSighting[] Sightings =
    [
        new("Power House", "Makes the power. Without it the factories slow down.", 22, 45),
        new("Headquarters", "Builds the dozers that put up every other building.", 33, 58),
        new("Rail Depot", "Fills up the reserve of every Supply Depot.", 58, 34),
        new("Tank Repair Plant", "Builds the vehicles and repairs the ones parked next to it.", 75, 58),
        new("Krona Shelter", "Holds a Yars missile. Without the shelter there is no launch.", 58, 80),
        new("Command Post", "Opens the way to tanks, artillery and drones.", 11, 74),
    ];
}
