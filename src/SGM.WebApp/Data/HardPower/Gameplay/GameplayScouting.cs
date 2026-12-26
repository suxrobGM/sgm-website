namespace SGM.WebApp.Data.HardPower.Gameplay;

/// <summary>Something of the enemy that stands on the cross-section and waits to be found.</summary>
/// <param name="Shape">Name of the drawing in ScoutingShape.razor.</param>
/// <param name="Icon">Name of the class picture under images/hardpower/cards/neutral.</param>
/// <param name="X">Place on the ground.</param>
/// <param name="Y">Height of the ground there.</param>
/// <param name="Top">Height of the thing itself.</param>
/// <param name="Reach">How close a scout has to be. Zero for anything in the open.</param>
public sealed record HiddenEnemy(string Name, string Shape, string Icon, int X, int Y, int Top, int Reach, string Found);

/// <param name="Cards">Studio pictures under images/hardpower/cards, without the extension.</param>
public sealed record Sensor(string Name, string Text, params string[] Cards);

/// <summary>Texts and cross-section of the section about scouting on the gameplay page.</summary>
public static class GameplayScouting
{
    public const string Lead = "Fog of war hides every enemy that no unit or building of the team can see.";

    public const string GroundTitle = "What a scout sees";

    public const string GroundText =
        "Hills, woods and houses block the view, and a scout on high ground sees farther. The two mortars fire at " +
        "every target the scout finds.";

    public const string CarIdle = "Nothing in sight. The mortars wait for a target.";
    public const string DroneIdle = "Nothing in sight. The drone looks down over hills and houses.";

    public const string DroneJammed =
        "The EW Station jams the drone and sends it home. Behind the dotted line only the scout car can look.";

    public const string Hit = "The mortars have hit it. They wait for the next target.";

    public const string AllFound = "Every target is found and hit.";

    /// <summary>Outline of the ground from left to right.</summary>
    public const string Ground =
        "0,424 20,424 40,424 60,425 80,425 100,425 120,425 140,425 160,424 180,424 200,423 220,421 240,417 260,410 280,400 " +
        "300,388 320,375 340,362 360,347 380,330 400,314 420,301 440,293 460,290 480,293 500,300 520,313 540,330 560,349 " +
        "580,366 600,381 620,395 640,408 660,418 680,424 700,428 720,429 740,430 760,431 780,431 800,431 820,430 840,430 " +
        "860,429 880,429 900,428 920,428 940,427 960,427 980,426 1000,424 1020,421 1040,418 1060,414 1080,410 1100,407 " +
        "1120,405 1140,403 1160,396 1180,385 1200,372 1220,354 1240,336 1260,327 1280,329 1300,343 1320,369 1340,392 1360,407 " +
        "1380,416 1400,422 1420,424 1440,424";

    public static readonly HiddenEnemy[] Enemies =
    [
        new("BMP-3", "ifv", "class_ifv", 662, 419, 40, 0,
            "The scout has found a BMP-3 behind the hill, and the mortars fire at it."),
        new("RPG Team", "squad", "class_antitank", 838, 430, 34, 110,
            "Infantry in the woods. It only shows from close by."),
        new("EW Station", "jammer", "class_drone", 1130, 404, 150, 240,
            "The mortars fire at the EW Station. When it is gone, the drone can fly on."),
        new("2S19 Msta-S", "howitzer", "class_artillery", 1384, 417, 46, 0,
            "A howitzer behind the second hill. The mortars reach it even there."),
    ];

    public static readonly Sensor[] Sensors =
    [
        new("Scout cars",
            "The JLTV and the Tigr-M are fast, carry a squad and find hidden units close by.",
            "usa/jltv", "russia/tigrm"),
        new("Recon drones",
            "The RQ-7B Shadow and the Orlan-10 circle high over the map. They see a wide area and find hidden units in it.",
            "usa/rq7b", "russia/orlan10"),
        new("Radar and jamming",
            "The American Radar Station finds hidden units from farther away. Russia has the EW Station instead: near it, enemy " +
            "guided weapons do less damage and recon drones turn back.",
            "usa/radarstation", "russia/ewstation"),
        new("Hidden infantry",
            "A squad that stands still in woods, tall crops, ruins or a trench only shows from close by, or when it fires.",
            "russia/motorriflesquad", "neutral/trench"),
        new("Stealth aircraft",
            "The F-22A, the F-35A and the B-21 stay hidden until a detector covers them. They show for a moment when they fire.",
            "usa/f22", "usa/f35a"),
        new("Recon powers",
            "The first support power of a match is always one for scouting: a satellite scan of a wide area, or a drone that " +
            "watches a small one for longer.",
            "neutral/satellitescan", "neutral/recondrone"),
    ];
}
