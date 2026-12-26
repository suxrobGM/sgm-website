namespace SGM.WebApp.Data.HardPower;

/// <param name="Units">Some of the planned units.</param>
public sealed record FactionPlan(GameFaction Faction, string Text, string Weakness, string[] Units);

/// <summary>The four nations that are planned, and naval units.</summary>
public static class FactionPlans
{
    public static readonly FactionPlan[] All =
    [
        new(Find("china"),
            "An army that is built fast and in large numbers. Command posts, relay towers and command vehicles form a network. " +
            "Units inside it share what they see and fight better than units outside. Drone swarms and rocket artillery fire more " +
            "than the other side can shoot down.",
            "Jamming and raids can break the network.",
            ["ZTZ-99A", "ZBD-04A", "PHL-16", "J-20"]),
        new(Find("ukraine"),
            "An army built around drones, and most of its anti-tank weapons are small drones flown by infantry teams. Trenches, " +
            "mines and dug-in vehicles hold the ground. Equipment from abroad is called in as packages, such as a pair of tanks or " +
            "a Patriot. A convoy of trucks brings extra supplies.",
            "Strong jamming, and large groups of infantry.",
            ["FPV Drone Team", "2S22 Bohdana", "T-64BV", "Leopard 2A6"]),
        new(Find("iran"),
            "An army of missiles and one-way drones. Launch sites and other buildings can be hidden until a detector finds them, " +
            "and a hidden site that fires shows for a few seconds. The ground forces are light and fast.",
            "Good scouting finds the hidden sites, and what stands there is fragile.",
            ["Shahed-136 launcher", "Fateh-110", "Karrar", "F-14A Tomcat"]),
        new(Find("northkorea"),
            "An army of infantry, artillery and bunkers with old equipment in large numbers. Squads and light vehicles that enter a " +
            "tunnel can leave it at any other entrance. Long-range guns shell whatever comes close.",
            "The weakest air force, and air defense with a short reach.",
            ["Conscript Squad", "M1989 Koksan", "Pokpung-ho", "MiG-29"]),
    ];

    public const string Naval =
        "Ships are planned for maps with water, as a second way around the front on land. They come from a naval yard on the " +
        "shore. Every nation can also build a coastal battery and hold the coast without a fleet.";

    public static readonly GameFact[] Ships =
    [
        new("Patrol boats", "Fast and cheap, for scouting and against drones and small boats"),
        new("Missile corvettes", "Missiles against ships and the shore, and air defense"),
        new("Landing craft", "Bring infantry and vehicles to a beach"),
        new("Sea drones", "Used up in one attack on a ship or a building on the shore"),
    ];

    private static GameFaction Find(string slug) => GameFactions.Planned.First(faction => faction.Slug == slug);
}
