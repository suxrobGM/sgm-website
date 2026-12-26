namespace SGM.WebApp.Data.HardPower;

/// <param name="Icon">Name of the picture under images/hardpower/cards/neutral.</param>
public sealed record FrontRule(string Name, string Icon, string Text);

/// <param name="Kind">What it does on the map: "infantry", "tank" or "truck".</param>
/// <param name="Side">"usa" or "russia".</param>
/// <param name="X">Percent from the left edge of the map.</param>
/// <param name="Y">Percent from the top edge of the map.</param>
public sealed record FrontUnit(string Kind, string Side, double X, double Y);

/// <summary>A point on the map that infantry captures.</summary>
/// <param name="Badge">Name of the badge under images/hardpower/cards/neutral.</param>
/// <param name="Side">Who holds it at the start, or empty.</param>
public sealed record FrontPoint(string Name, string Badge, string Side, double X, double Y);

public sealed record StrategicPoint(string Name, string Badge, string Text, string WeakSpot);

/// <param name="Card">Name of the studio picture under images/hardpower/cards/neutral.</param>
public sealed record NeutralBuilding(string Name, string Card);

/// <summary>Texts and map of the section about the front line on the gameplay page.</summary>
public static class GameplayFront
{
    public const string Lead =
        "The minimap draws the front between the two sides. It moves with the infantry.";

    public static readonly FrontRule[] Rules =
    [
        new("Infantry", "class_rifle", "Takes the ground around it and holds it, on foot or in a house."),
        new("Tanks", "class_tank", "Keep the enemy off the ground they stand on, but never take any."),
        new("Trucks", "class_supply", "Do nothing for the front, and neither do artillery and aircraft."),
        new("Points and buildings", "point_fuel", "Hold the ground around them for their owner."),
    ];

    public const string BuildingsText =
        "Villages and farms belong to nobody. Squads can hold every building in them and fire from the windows, and each one " +
        "can be destroyed.";

    public static readonly FrontUnit[] Units =
    [
        new("infantry", "usa", 33, 66),
        new("infantry", "usa", 62, 61),
        new("tank", "usa", 47, 65),
        new("truck", "usa", 80, 74),
        new("infantry", "russia", 21, 37),
        new("infantry", "russia", 47, 29),
        new("infantry", "russia", 78, 27),
        new("tank", "russia", 62, 33),
    ];

    /// <summary>Where the points stand on the map of the game.</summary>
    public static readonly FrontPoint[] Points =
    [
        new("Fuel Depot", "point_fuel", "usa", 13.1, 68.2),
        new("Fuel Depot", "point_fuel", "", 33.3, 59.5),
        new("Fuel Depot", "point_fuel", "usa", 68.6, 69.8),
        new("Fuel Depot", "point_fuel", "", 76.4, 59.9),
        new("Fuel Depot", "point_fuel", "russia", 31.5, 31.5),
        new("Fuel Depot", "point_fuel", "", 24.6, 42.7),
        new("Fuel Depot", "point_fuel", "", 65.8, 42.4),
        new("Fuel Depot", "point_fuel", "russia", 87.6, 30.2),
        new("Observation Post", "point_observation", "usa", 59.7, 64.3),
        new("Observation Post", "point_observation", "", 85.6, 54.9),
        new("Observation Post", "point_observation", "russia", 38.5, 37.2),
        new("Observation Post", "point_observation", "", 12.2, 44.7),
    ];

    public static readonly StrategicPoint[] Strategic =
    [
        new("Fuel Depot", "point_fuel",
            "Pays supplies, and Command Points for support powers.", "It stands in the open."),
        new("Observation Post", "point_observation",
            "Sees a wide area around it.", "Artillery can wreck it, and enemy infantry can take it."),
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
