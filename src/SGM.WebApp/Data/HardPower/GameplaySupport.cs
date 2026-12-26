namespace SGM.WebApp.Data.HardPower;

/// <param name="Icon">Name of a picture in images/hardpower/cards/neutral.</param>
public sealed record SupportPower(string Name, string Icon, string Text);

/// <summary>The two powers a rank offers. One of them is picked.</summary>
public sealed record SupportRank(SupportPower First, SupportPower Second);

public sealed record SupportTree(PlayableFaction Faction, SupportRank[] Ranks);

/// <summary>Texts of the support section on the gameplay page. The factions page shows the powers too.</summary>
public static class GameplaySupport
{
    public const string Lead =
        "Destroying enemy forces earns Command Points. Fuel depots bring a few more, and so do losses. Each of the five ranks offers " +
        "two powers. The player picks one and keeps it for the rest of the match.";

    public const string Use =
        "A power costs no supplies, but it needs time before it can be used again. Planes that bring a power can be shot down.";

    public static readonly SupportTree[] Trees =
    [
        new(GameFactions.Usa,
        [
            new(new("Satellite Scan", "satellitescan", "Shows a wide area for a few seconds, hidden units included."),
                new("Recon Drone", "recondrone", "Watches a smaller area for a minute.")),
            new(new("Precision Strike", "precisionstrike", "Six guided rockets land close together. Air defense can shoot them down."),
                new("Airborne Infantry", "airborneinfantry", "A C-130J drops two rifle squads.")),
            new(new("Gun Run", "gunrun", "A C-130J gunship rakes a strip of ground."),
                new("Cruise Missile", "cruisemissile", "One heavy warhead for one target.")),
            new(new("EW Aircraft", "ewaircraft", "Jams drones and guided weapons in an area and switches off enemy jamming."),
                new("Emergency Repair", "fieldrepair", "Repairs vehicles and buildings in an area, those of allies too.")),
            new(new("Carpet Bombing", "carpetbombing", "A B-21 lays a row of bombs across an area."),
                new("Rapid Deployment", "rapiddeployment", "Two rifle squads, an AT team and a Bradley come down by parachute.")),
        ]),
        new(GameFactions.Russia,
        [
            new(new("Satellite Scan", "satellitescan", "Shows a wide area for a few seconds, hidden units included."),
                new("Orlan-10", "orlan10", "Watches a smaller area for a minute.")),
            new(new("Artillery Barrage", "firemission", "Shells fall across an area after a warning that everyone sees."),
                new("Smoke Barrage", "smokescreen", "A wide smoke screen hides units and breaks the lock of guided missiles.")),
            new(new("EW Blackout", "ewblackout", "Jams drones and guided weapons in an area and takes Russian units there off the enemy's minimap."),
                new("Glide Bomb", "glidebomb", "One heavy bomb glides in from off the map.")),
            new(new("Reaction Force", "reactionforce", "A Tigr-M and two BMP-3s drive in from the edge of the map."),
                new("Field Repair", "fieldrepair", "Repairs all vehicles in a wide area, those of allies too.")),
            new(new("Massed Barrage", "massedbarrage", "A longer barrage over a wider area."),
                new("Tank Reinforcements", "tankreinforcements", "Two T-90Ms drive in from the edge of the map.")),
        ]),
    ];
}
