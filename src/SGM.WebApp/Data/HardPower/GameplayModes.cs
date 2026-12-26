namespace SGM.WebApp.Data.HardPower;

/// <param name="Slug">Name of the picture, images/hardpower/gameplay/modes-{Slug}.webp.</param>
public sealed record GameplayWeather(string Name, string Slug);

/// <param name="Slug">Name of the picture, images/hardpower/gameplay/modes-map-{Slug}.webp.</param>
public sealed record GameplayMap(string Name, string Slug, string Text);

/// <param name="Icon">Name of a unit class in images/hardpower/cards/neutral.</param>
public sealed record BotPlan(string Name, string Icon, string Text);

public sealed record BotNation(PlayableFaction Faction, BotPlan[] Plans);

/// <summary>Texts of the modes section on the gameplay page.</summary>
public static class GameplayModes
{
    public const string Lead = "Matches run online, on a local network or offline against bots.";

    public static readonly GameFact[] Formats =
    [
        new("1v1 to 4v4", "Two teams. Any place can go to a bot."),
        new("Free-for-all", "Up to eight players, each for themselves. The last one standing wins."),
        new("Sector Control", "An option for team matches. The team that holds more points on the map runs the other team's score down to zero."),
    ];

    public const string Weather = "The same fight in every weather. The host picks one in the lobby.";

    public static readonly GameplayWeather[] Weathers =
    [
        new("Clear", "clear"),
        new("Overcast", "overcast"),
        new("Morning haze", "haze"),
        new("After rain", "after-rain"),
        new("Rain", "rain"),
        new("Snow", "snow"),
        new("Night", "night"),
    ];

    public const string Maps =
        "Chornozem is built by hand. The other three are random and come out different each time. A number in the lobby decides the map, " +
        "and the same number gives the same map again.";

    public static readonly GameplayMap[] MapList =
    [
        new("Chornozem", "chornozem", "A river with five crossings and a village at the bridge"),
        new("Open Farmland", "open-farmland", "Fields and straight roads"),
        new("River Valley", "river-valley", "A river through the middle"),
        new("Megarandom", "megarandom", "Rivers, villages, ravines or woods, picked at random"),
    ];

    public const string Bots =
        "All but the hardest bots play under fog of war and have to scout. Each bot follows one of five plans for its faction. Openings, " +
        "routes and targets change from match to match, and a bot whose attacks keep failing changes its plan.";

    /// <summary>The five levels, from the easiest on.</summary>
    public static readonly GameFact[] Levels =
    [
        new("Easy", "Attacks before it is ready and never falls back"),
        new("Normal", "Raids supply trucks and falls back from a lost fight"),
        new("Hard", "Defends behind barriers and a second row of cover"),
        new("Expert", "Attacks in more places at once"),
        new("Brutal", "Sees the whole map and earns more"),
    ];

    public static readonly BotNation[] Nations =
    [
        new(GameFactions.Usa,
        [
            new("Rapid Assault", "class_rifle", "An early rush"),
            new("Armored Fist", "class_tank", "Tanks"),
            new("Air Dominance", "class_plane", "Aircraft"),
            new("Precision Siege", "class_rocketartillery", "Rockets from a distance"),
            new("War Chest", "class_supply", "Supplies first, army later"),
        ]),
        new(GameFactions.Russia,
        [
            new("Rifle Storm", "class_rifle", "An early rush"),
            new("Tank Front", "class_tank", "Tanks"),
            new("Frontal Aviation", "class_plane", "Aircraft"),
            new("Fire Curtain", "class_artillery", "Artillery from a distance"),
            new("Steel Raiders", "class_scout", "Raids with light vehicles"),
        ]),
    ];

    public static readonly GameFact[] Facts =
    [
        new("Observers",
            "Up to eight people can watch a match while it runs. They see both armies and all battle plans. The camera can find the fights by itself."),
        new("Replays",
            "The host's PC saves the match. A replay runs from half speed to eight times the speed, and a timeline marks the big fights."),
        new("Lost connection",
            "A player has three minutes to come back. Until then the units defend themselves, and trucks and factories keep working."),
        new("Settings", "The host sets the teams, the starting supplies, fog of war and how many may watch."),
        new("Pause", "Against bots, time can be stopped to look around and give orders."),
        new("Languages", "Menus and texts are in English and Russian. Each army speaks its own language."),
    ];
}
