namespace SGM.WebApp.Data.HardPower.Gameplay;

/// <param name="Id">Its name in gameplay/front.js.</param>
/// <param name="Card">Path under images/hardpower/cards, without the extension.</param>
public sealed record FrontKind(string Id, string Name, string Card);

/// <param name="X">Percent from the left edge of the map.</param>
/// <param name="Y">Percent from the top edge of the map.</param>
public sealed record FrontUnit(FrontKind Kind, PlayableFaction Army, double X, double Y);

/// <summary>A point on the map that infantry captures.</summary>
public sealed record StrategicPoint(string Name, string Icon, string Text, string WeakSpot) : IconFact(Name, Icon, Text);

/// <param name="Holder">Who holds it at the start.</param>
public sealed record FrontPoint(StrategicPoint Point, PlayableFaction? Holder, double X, double Y);

/// <param name="Card">Name of the studio picture under images/hardpower/cards/neutral.</param>
public sealed record NeutralBuilding(string Name, string Card);

/// <summary>Texts and map of the section about the front line on the gameplay page.</summary>
public static class GameplayFront
{
    public const string Lead =
        "The minimap draws the front between the two sides. It moves with the infantry.";

    public static readonly IconFact[] Rules =
    [
        new("Infantry", "class_rifle", "Takes the ground around it and holds it, on foot or in a house."),
        new("Tanks", "class_tank", "Keep the enemy off the ground they stand on, but never take any."),
        new("Trucks", "class_supply", "Do nothing for the front, and neither do artillery and aircraft."),
        new("Points and buildings", "point_fuel", "Hold the ground around them for their owner."),
    ];

    public const string BuildingsText =
        "Villages and farms belong to nobody. Squads can hold every building in them and fire from the windows, and each one " +
        "can be destroyed.";

    private static readonly FrontKind Infantry = new("infantry", "Rifle squad", "neutral/class_rifle");
    private static readonly FrontKind Tank = new("tank", "Tank", "neutral/class_tank");
    private static readonly FrontKind Truck = new("truck", "Supply truck", "neutral/class_supply");

    private static readonly StrategicPoint FuelDepot = new("Fuel Depot", "point_fuel",
        "Pays supplies, and Command Points for support powers.", "It stands in the open.");

    private static readonly StrategicPoint ObservationPost = new("Observation Post", "point_observation",
        "Sees a wide area around it.", "Artillery can wreck it, and enemy infantry can take it.");

    public static readonly FrontUnit[] Units =
    [
        new(Infantry, GameFactions.Usa, 33, 66),
        new(Infantry, GameFactions.Usa, 62, 61),
        new(Tank, GameFactions.Usa, 47, 65),
        new(Truck, GameFactions.Usa, 80, 74),
        new(Infantry, GameFactions.Russia, 21, 37),
        new(Infantry, GameFactions.Russia, 47, 29),
        new(Infantry, GameFactions.Russia, 78, 27),
        new(Tank, GameFactions.Russia, 62, 33),
    ];

    /// <summary>Where the points stand on the map of the game.</summary>
    public static readonly FrontPoint[] Points =
    [
        new(FuelDepot, GameFactions.Usa, 13.1, 68.2),
        new(FuelDepot, null, 33.3, 59.5),
        new(FuelDepot, GameFactions.Usa, 68.6, 69.8),
        new(FuelDepot, null, 76.4, 59.9),
        new(FuelDepot, GameFactions.Russia, 31.5, 31.5),
        new(FuelDepot, null, 24.6, 42.7),
        new(FuelDepot, null, 65.8, 42.4),
        new(FuelDepot, GameFactions.Russia, 87.6, 30.2),
        new(ObservationPost, GameFactions.Usa, 59.7, 64.3),
        new(ObservationPost, null, 85.6, 54.9),
        new(ObservationPost, GameFactions.Russia, 38.5, 37.2),
        new(ObservationPost, null, 12.2, 44.7),
    ];

    public static readonly StrategicPoint[] Strategic =
    [
        FuelDepot,
        ObservationPost,
        new("Comms Tower", "point_comms",
            "Lets support powers recharge faster. A second tower adds nothing.", "Enemy jamming over it switches it off."),
        new("Repair Yard", "point_repair",
            "Repairs the holder's units next to it.", "The enemy knows where to look for damaged tanks."),
        new("Forward Airstrip", "point_airstrip",
            "Has two pads where aircraft rearm close to the front.", "It has no air defense of its own."),
    ];

    public static readonly NeutralBuilding[] Buildings =
    [
        new("Village House", "renovatedhouse_01"),
        new("Two-Storey Cottage", "cottagehouse"),
        new("Roadside Store", "roadsidestore"),
        new("Mansard House", "mansardhouse"),
        new("Unfinished House", "blockhouse"),
        new("Private House", "modernhouse"),
        new("Farm Hangar", "farmhangar"),
        new("Veranda House", "renovatedhouse_02"),
        new("Fuel Canopy", "fuelcanopy"),
        new("Grain Silos", "grainsilos"),
    ];
}
