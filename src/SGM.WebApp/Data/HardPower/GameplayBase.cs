namespace SGM.WebApp.Data.HardPower;

/// <param name="Card">Path of the studio picture under images/hardpower/cards, without the extension.</param>
/// <param name="WeakSpot">What an enemy can do about it.</param>
public sealed record SupplySource(string Name, string Card, string Text, string WeakSpot);

/// <summary>A building on the plan of the base, in the order of the numbers.</summary>
/// <param name="WithoutPower">What becomes of it when the power is off, for buildings that need power.</param>
public sealed record BasePlace(string Name, string Text, string? WithoutPower = null);

/// <param name="Before">Path of the studio picture under images/hardpower/cards, without the extension.</param>
/// <param name="After">What the upgrade adds, the same way.</param>
public sealed record BaseUpgrade(string Name, string Text, string Before, string After);

/// <param name="Usa">Name of the American building.</param>
/// <param name="Russia">Name of the Russian building.</param>
public sealed record BaseDefense(
    string Name, string Text, string Usa, string UsaCard, string Russia, string RussiaCard, string? BeatenBy = null);

/// <summary>Texts of the section about bases on the gameplay page.</summary>
public static class GameplayBase
{
    public const string Lead =
        "Supplies pay for every building and every unit, and most buildings need power. A dozer puts up each building, and " +
        "several dozers finish one sooner.";

    public const string SliderText =
        "The same base with its Vehicle Factory and Barracks under construction and finished. An enemy scout can see how much " +
        "of a building is done, and an unfinished one can be sold for all it has cost.";

    public static readonly SupplySource[] Sources =
    [
        new("Supply fields", "usa/m1078",
            "Trucks carry crates from a field to a drop-off building next to it. The fields near a base run dry in the " +
            "middle of a match.",
            "Trucks are slow, and a raid on them costs the owner income."),
        new("Remote fields", "neutral/supplies",
            "Grow back slowly, enough to keep about one truck busy.",
            "They lie well outside every base."),
        new("Fuel depots", "neutral/fueldepot",
            "Pay a sum when infantry captures them for the first time, and a little all the time after that.",
            "They stand in the open, and enemy infantry can capture them back."),
        new("Supply Drop Zone", "usa/supplydropzone",
            "United States. A C-130J flies in from the edge of the map and drops crates on it.",
            "Air defense below its path. When the plane is shot down, the drop is lost."),
        new("Rail Depot", "russia/raildepot",
            "Russia. Every Supply Depot has a reserve that pays out by itself, and the Rail Depot fills it up again.",
            "Large and expensive, so it draws raids."),
    ];

    public const string PowerText =
        "Power plants feed the base. When one is destroyed and the rest can't keep up, factories slow down, radar goes blind " +
        "and powered defenses stop. The switch shows what happens.";

    public static readonly BasePlace[] Places =
    [
        new("Supply field", "Trucks load crates here until it runs dry."),
        new("Logistics Center", "Takes the crates in and builds more trucks."),
        new("Headquarters", "Builds the dozers."),
        new("Power Plant", "Feeds every building on the orange line.", "Out of action."),
        new("Barracks", "Trains infantry.", "Trains infantry slowly."),
        new("Vehicle Factory", "Builds vehicles and repairs the ones next to it.", "Builds slowly and repairs nothing."),
        new("Radar Station", "Sees far and finds hidden units.", "Sees nothing."),
        new("Enduring Shield", "Shoots down shells, rockets and drones.", "Doesn't fire."),
    ];

    public static readonly BaseUpgrade[] Upgrades =
    [
        new("More power from one plant",
            "The upgrade is cheaper than a second plant and takes no more ground. The plant also gets harder to destroy.",
            "usa/powerplant", "usa/powerplantupgrade"),
        new("Jets and nuclear weapons",
            "The Command Center and the Russian Command Post open them up with an upgrade. Scaffolding goes up around the " +
            "building, and everyone in sight can see it.",
            "usa/commandcenter", "usa/commandcenterupgrade"),
        new("A launcher in every squad",
            "The barracks researches the AT4 for Americans or the RPG-7 for Russians. One soldier in each rifle squad then " +
            "carries it against armor.",
            "usa/riflesquad", "usa/at4"),
    ];

    public static readonly BaseDefense[] Defenses =
    [
        new("Machine gun strongpoint",
            "Covers the ground in front of it. A squad inside adds its own fire through the ports.",
            "Bunker", "usa/bunker", "Pillbox", "russia/pillbox",
            "Artillery, grenades and an attack from the side"),
        new("Anti-tank position",
            "Beats a single tank that comes from the front. The gun of the dug-in tank turns all the way around.",
            "TOW Position", "usa/towposition", "Dug-in Tank", "russia/dugintank",
            "Two tanks, infantry and shots from the side or the rear"),
        new("Air defense",
            "Shoots down shells, rockets, missiles, drones and helicopters. The ZU-23-2 needs no power and also fires at infantry.",
            "Enduring Shield", "usa/enduringshield", "ZU-23-2", "russia/zu23",
            "A long barrage and tanks"),
        new("Walls and gates",
            "Drawn in one line, bends included. A wall stops units and lets shots through. Four pieces in a row can become a " +
            "gate, which opens for its own side and shuts before an enemy.",
            "T-Wall", "usa/twall", "Gate", "russia/gate"),
    ];
}
