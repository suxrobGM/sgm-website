namespace SGM.WebApp.Data.HardPower;

/// <summary>An old picture that was taken from the same spot as one of today's.</summary>
public sealed record GameSpot(string Name, GameShot Old, GameShot New, GameFact[] Changes);

/// <param name="Old">Name of the old studio picture in images/hardpower/archive/second/units.</param>
/// <param name="New">Path of today's studio picture under images/hardpower/cards.</param>
public sealed record GameModel(string Name, string Old, string New);

/// <param name="Layout">One of the layouts in then-subjects.css.</param>
/// <param name="Pictures">From old to new.</param>
public sealed record GameSubject(string Id, string Title, string Text, string Layout, params GameShot[] Pictures);

/// <param name="Slug">Name of the two pictures in images/hardpower/then-and-now, without "-old" and "-new".</param>
public sealed record GameDetail(string Name, string Text, string Slug, int OldWidth, int OldHeight, int NewWidth, int NewHeight);

/// <param name="File">Name of the video in video/hardpower/archive.</param>
public sealed record GameOldTrailer(string Title, string Text, string File, string Length, GameShot Picture);

/// <summary>Texts and pictures of the page that compares the older versions with today's.</summary>
public static class GameThenAndNow
{
    public const string Title = "Then and now | Hard Power";

    public const string Description =
        "Old and new pictures and trailers of Hard Power side by side: the same places, the same units, the interface, " +
        "the trailers and the logos.";

    public const string FirstVersion = "First pictures";
    public const string LaterVersion = "Later pictures";
    public const string TodayVersion = "Today";

    public static readonly GameChapter[] Chapters =
    [
        new("opening", "Opening"),
        new("same-spot", "Same spot"),
        new("models", "Models"),
        new("subjects", "Side by side"),
        new("interface", "Interface"),
        new("trailers", "Trailers"),
        new("logos", "Logos"),
        new("older", "All older pictures"),
    ];

    /// <summary>Every older picture. The lists below take theirs from here.</summary>
    public static readonly GameShot[] Older =
    [
        .. Archive("archive/first", FirstVersion,
        [
            new("usa-abrams", "Abrams tanks on a village road"),
            new("usa-ifv", "Two Bradley fighting vehicles by a river"),
            new("usa-infantry", "Rifle squads in front of the US Headquarters"),
            new("usa-base-wide", "A US base seen from the air"),
            new("usa-base-play", "A US base from above"),
            new("ru-base-wide", "A Russian base seen from the air"),
            new("ru-hq", "The Tank Repair Plant with three T-90M tanks"),
            new("ru-krona", "The Krona Shelter behind a chimney"),
            new("ru-tanks", "T-90M tanks and a wreck on plowed soil"),
            new("ru-iskander", "Two Iskander-M launchers in front of a sunflower field"),
            new("poster-firepower", "HIMARS launchers raise their rockets in a mown field"),
            new("poster-strike", "A brown cloud over a base"),
            new("hero", "The first title picture, an illustration of tanks on a wet road"),
        ]),
        .. Archive("archive/second", LaterVersion,
        [
            new("himars-battery", "Three HIMARS launchers fire in daylight"),
            new("rocket-impact", "Rockets hit a position next to a tank"),
            new("abrams-platoon", "Two Abrams tanks in the morning mist"),
            new("abrams-dawn", "An Abrams fires in the morning mist"),
            new("poster-firepower-trailer", "A tank blows up in a field"),
            new("apaches", "Two Apache helicopters over a misty river"),
            new("burning-armor", "Dark smoke over burning tanks"),
            new("road-firefight", "A squad fires across a road in the mist"),
            new("tank-battle", "A tank battle by a river with the interface on"),
            new("base-building", "A US base from above with the interface on"),
            new("us-base", "A US base seen from the air"),
            new("russian-base", "A Russian base seen from the air"),
            new("tank-repair-plant", "The Tank Repair Plant with three T-90M tanks"),
            new("t90-platoon", "Three T-90M tanks in front of a misty river"),
            new("poster-strategic-strike", "A red blast below the trail of a missile"),
            new("strike-aftermath", "A mushroom cloud over the ruins of a base"),
        ]),
    ];

    public static readonly GameShot[] Abrams =
    [
        First("usa-abrams") with { Focus = 82 },
        Later("abrams-dawn"),
        Today("abrams-column") with { Focus = 62 },
    ];

    public static readonly GameSpot[] Spots =
    [
        new("Bradley", First("usa-ifv"), Today("usa-ifv"),
            [
                new("Vehicle", "The hull was a few flat plates. Now it has headlights, hatches, grilles, tow hooks and worn paint."),
                new("Trees", "The willows were dark and dense. Light comes through their leaves now."),
                new("Ground", "The grass stood in stiff tufts. Now the meadow is shorter and more even."),
            ]),
        new("US base", Later("us-base"), Today("usa-base-wide"),
            [
                new("Ground", "The grass was dry and patchy. Now there are meadows, crops and dirt between the buildings."),
                new("Buildings", "The power plants smoke. A large dish stands where the two white domes were."),
                new("Light", "The shadows are softer and the colors calmer."),
            ]),
        new("Russian base", Later("russian-base"), Today("ru-base-wide"),
            [
                new("Ground", "The base stood on bare soil. Now wheat grows up to the walls."),
                new("Buildings", "Some buildings moved, and the chimneys smoke."),
                new("Trees", "Thin pines stood at the edge of the base. Now there is a dense forest."),
            ]),
        new("Tank Repair Plant", First("ru-hq"), Today("ru-hq"),
            [
                new("Tanks", "The T-90M was a box covered in square tiles. Now it has a wedge-shaped turret, hatches, headlights and tow hooks."),
                new("Ground", "The plowed strip is gone. There is bare dirt by the wall and wheat behind the plant."),
                new("Walls", "There are more streaks of dirt on the walls and the gates."),
            ]),
        new("US Headquarters",
            First("usa-infantry") with { Folder = "then-and-now", Name = "usa-headquarters" }, Today("usa-infantry"),
            [
                new("Trees", "The poplars were smooth columns. Now they have branches with gaps between them."),
                new("Ground", "A dirt road leads to the gate."),
                new("Background", "The supply truck has a new cab, and the village has other houses with green roofs."),
            ]),
    ];

    /// <summary>The first one is shown large.</summary>
    public static readonly GameModel[] Models =
    [
        new("M1A2 Abrams", "m1a2", "usa/m1a2"),
        new("M2A3 Bradley", "m2a3", "usa/m2a3"),
        new("Iskander-M", "iskander", "russia/iskander9p78"),
        new("M142 HIMARS", "himars", "usa/m142"),
        new("AH-64E Apache", "ah64e", "usa/ah64e"),
        new("M-SHORAD", "mshorad", "usa/mshorad"),
        new("JLTV", "jltv", "usa/jltv"),
        new("Dug-in Tank", "dug-in-tank", "russia/dugintank"),
        new("MIM-104 Patriot", "patriot", "usa/m903"),
    ];

    /// <summary>Studio pictures that are the same today.</summary>
    public static readonly GameModel[] SameModels =
    [
        new("Rifle Squad", "rifle-squad", "usa/riflesquad"),
        new("Motor Rifle Squad", "motor-rifle-squad", "russia/motorriflesquad"),
        new("Kornet Team", "kornet", "russia/kornetteam"),
    ];

    public static readonly GameSubject[] Subjects =
    [
        new("himars", "HIMARS",
            "The older launcher had a square cab and a closed box for its rockets. Today's has a sloped cab and an open frame " +
            "around the pod. The burning rocket lights up the truck, the smoke and the hill.",
            "is-column",
            First("poster-firepower"),
            Later("himars-battery"),
            Today("himars-night")),
        new("iskander", "Iskander-M",
            "The first model was a box on eight wheels with a glass cab. Today's has a sloped back, doors, grilles and a number " +
            "on its side.",
            "is-overlap",
            First("ru-iskander"),
            Today("ru-iskander")),
        new("t-90m", "T-90M",
            "The older T-90M was a flat box covered in square tiles, with large red panels on the sides. Today's has rounded " +
            "skirts, netting around the turret and a steel grille at the rear.",
            "is-column is-mirrored",
            First("ru-tanks"),
            Later("t90-platoon"),
            Today("tank-at-dawn")),
        new("nuclear-strike", "Nuclear strike",
            "The older blasts were a small red ball of fire that turned into a brown cloud. Now the fire covers the whole base and " +
            "lights the smoke from inside.",
            "is-panels",
            First("poster-strike"),
            Later("poster-strategic-strike"),
            Today("nuclear-blast")),
        new("after-the-strike", "After the strike",
            "The older ground was plain brown soil. Now it is burnt black, with fires across the base and smoke over the wrecks.",
            "is-overlap is-mirrored",
            Later("strike-aftermath"),
            Today("strike-aftermath")),
        new("infantry", "Infantry",
            "The older soldiers wore bright blue bands on their helmets and knelt on the open road. The bands are gray-blue now, " +
            "the packs have pouches and straps, and the squad fights from behind sandbags.",
            "is-half",
            Later("road-firefight"),
            Today("sandbag-firefight")),
        new("apache", "AH-64E Apache",
            "The older helicopter was a slim hull with small pods under its wings. Today's is broader and carries missile racks and " +
            "rocket pods.",
            "is-half",
            Later("apaches"),
            Today("apache-over-village")),
        new("explosions", "Explosions",
            "An explosion used to be a round flash with sparks. Now the fire rolls upward, the turret flies off and glowing " +
            "splinters shoot in all directions.",
            "is-column is-mirrored",
            Later("poster-firepower-trailer"),
            Later("burning-armor"),
            Today("tank-explosion")),
    ];

    public static readonly GameShot[] Screens =
    [
        Later("tank-battle"),
        Today("night-battle"),
    ];

    public static readonly GameDetail[] Details =
    [
        new("Minimap",
            "The land was almost all one green, and the points were gray diamonds. Now fields, forest and roads have their own " +
            "colors, a solid red and blue line marks the front, and badges show fuel depots and observation posts.",
            "minimap", 310, 310, 310, 310),
        new("Unit tags",
            "Every unit had a thin health bar. Now an emblem next to the bar shows what kind of unit it is.",
            "tags", 480, 270, 480, 270),
        new("Selected units",
            "One picture stood for the whole group, with a number on it. Now every unit has its own picture and health bar.",
            "selection", 76, 82, 592, 142),
        new("Orders",
            "The orders stood in a grid with empty fields. Now they are in one row, and each shows its key.",
            "orders", 412, 178, 632, 66),
        new("Supplies and support powers",
            "The line on top now also shows the income per minute. Below it stand the rank, the support powers with their keys, " +
            "and the two powers of the next rank.",
            "supplies", 500, 62, 560, 122),
    ];

    public static readonly GameOldTrailer[] FirstTrailers =
    [
        new("Firepower", "Rocket launchers, a tank fight and a falling building.", "first-firepower", "0:32",
            First("poster-firepower")),
        new("Strategic strike", "A missile leaves its silo and hits a Russian base.", "first-strategic-strike", "0:37",
            First("poster-strike")),
    ];

    public static readonly GameOldTrailer[] LaterTrailers =
    [
        new("Firepower", "The same launchers, then tanks, helicopters and infantry in the mist.", "second-firepower", "0:29",
            Later("poster-firepower-trailer")),
        new("Strategic strike", "The same strike, with the launch seen from close up.", "second-strategic-strike", "0:23",
            Later("poster-strategic-strike")),
    ];

    private static IEnumerable<GameShot> Archive(string folder, string version, GameShot[] shots) =>
        shots.Select(shot => shot with { Folder = folder, Version = version });

    private static GameShot First(string name) => Older.First(shot => shot.Name == name && shot.Version == FirstVersion);

    private static GameShot Later(string name) => Older.First(shot => shot.Name == name && shot.Version == LaterVersion);

    private static GameShot Today(string name) => GameShots.Find(name) with { Version = TodayVersion };
}
