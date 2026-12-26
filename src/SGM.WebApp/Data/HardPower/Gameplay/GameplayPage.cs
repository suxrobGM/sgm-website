namespace SGM.WebApp.Data.HardPower.Gameplay;

/// <summary>Something that goes on during a part of the match. Start and End count quarters of a stage.</summary>
public sealed record MatchSpan(string Name, int Start, int End);

public sealed record MatchTrack(string Name, MatchSpan[] Spans);

/// <summary>Texts of the gameplay page: head tags, contents list and the timeline of a match.</summary>
public static class GameplayPage
{
    public const string Lead =
        "Each player builds a base, brings in supplies and sends out an army. A player without buildings and dozers is out.";

    public static readonly GameTopic[] Topics =
    [
        new("match", "A match", "shots/usa-base-wide"),
        new("base", "Base and supplies", "shots/base-ready"),
        new("front", "The front line", "shots/tank-attack"),
        new("scouting", "Scouting", "gameplay/recon-drone"),
        new("plans", "Battle plans", "shots/night-battle"),
        new("modes", "Match modes", "shots/base-at-sunrise"),
    ];

    public static readonly GamePage Page = new("Gameplay", "hardpower/gameplay")
    {
        Title = "Gameplay | Hard Power",
        Description =
            "How a match of Hard Power goes: base building and supplies, the front line, scouting, battle plans, match modes, maps " +
            "and bots.",
        ImageAlt = "A tank battle at night with the interface of Hard Power",
        Shot = "base-ready",
        Chapters = [new("opening", "Opening"), .. Topics],
    };

    public static readonly ShotFact[] Stages =
    [
        new("First trucks",
            "Each player starts with a Headquarters, a dozer and supply trucks. The trucks drive to the nearest supply field, and " +
            "the dozer puts up a power plant and the barracks. Fog of war covers the rest of the map.",
            "usa-base-wide"),
        new("First fights",
            "A vehicle factory follows, and more trucks go to a second field. Squads and scout cars fight over the next " +
            "fields and fuel depots.",
            "sandbag-firefight"),
        new("Captured points",
            "Infantry captures fuel depots for extra supplies and observation posts for a wide view. Destroyed enemies earn " +
            "the first support powers, and units that win their fights gain ranks.",
            "tank-attack"),
        new("Heavy weapons",
            "The US Command Center and the Russian Command Post open up tanks, artillery, helicopters, drones and long-range " +
            "air defense.",
            "ru-hq"),
        new("Upgrades",
            "An upgrade of the same building brings jets and the first nuclear weapons. The fields next to the bases run dry, and " +
            "the side that holds more of the map can still pay for new units.",
            "f35-runway"),
        new("Launch sites",
            "A launch site charges a nuclear missile. Every player sees the countdown, and it stops when the site is destroyed.",
            "missile-launch"),
        new("The end",
            "A team loses when its last player is out, and a free-for-all goes to the last one standing. When a player can no " +
            "longer rebuild, the buildings that are left show through the fog, so nobody has to search for them.",
            "strike-aftermath"),
    ];

    public static readonly MatchTrack[] Tracks =
    [
        new("Supplies",
        [
            new("First supply fields", 0, 19),
            new("Fields farther out, fuel depots", 6, 28),
            new("US supply drops, Russian Rail Depot", 13, 28),
        ]),
        new("Buildings",
        [
            new("Power, barracks", 0, 5),
            new("Vehicle factory", 5, 12),
            new("Command Center, Command Post", 12, 18),
            new("Its upgrade", 18, 22),
            new("Launch site", 22, 28),
        ]),
        new("Army",
        [
            new("Infantry", 2, 28),
            new("Scout cars, infantry fighting vehicles", 6, 28),
            new("Tanks, artillery, helicopters, drones", 13, 28),
            new("Jets", 19, 28),
        ]),
        new("Support powers",
        [
            new("Rank 1", 6, 10),
            new("Rank 2", 10, 14),
            new("Rank 3", 14, 18),
            new("Rank 4", 18, 23),
            new("Rank 5", 23, 28),
        ]),
    ];
}
