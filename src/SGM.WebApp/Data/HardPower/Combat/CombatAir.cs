namespace SGM.WebApp.Data.HardPower.Combat;

/// <summary>What an air defense weapon can be asked to stop.</summary>
[Flags]
public enum AirThreats
{
    Shells = 1,
    Drones = 2,
    Helicopters = 4,
    Jets = 8,
}

/// <param name="Card">Path under images/hardpower/cards, without the extension.</param>
public sealed record AirThreat(AirThreats Kind, string Name, string Card);

/// <param name="Entry">Id of the unit or building in the arsenal.</param>
/// <param name="Hits">Everything it shoots at.</param>
public sealed record AirDefense(string Entry, AirThreats Hits, string Text)
{
    /// <summary>A shorter name than the one in the arsenal.</summary>
    public string? Name { get; init; }
}

/// <summary>Texts of the aircraft section on the combat page.</summary>
public static class CombatAir
{
    public const string Lead =
        "An airfield has a runway, two shelters for jets and two pads for helicopters. Each aircraft has its own place there.";

    /// <summary>One flight of a jet.</summary>
    public static readonly GameFact[] Sortie =
    [
        new("Shelter", "The jet waits here with full racks."),
        new("Runway", "It taxis out and takes off."),
        new("Attack", "It flies one pass after another over the target."),
        new("Flight home", "It turns back when the rounds or the fuel run out."),
        new("Rearming", "On the ground it can be hit by artillery and tanks."),
    ];

    public static readonly GameFact[] Roles =
    [
        new("Attack helicopters", "They stay low over the trees, hunt tanks with guided missiles and fly to a pad to rearm."),
        new("Transport helicopters", "The Chinook and the Mi-8AMTSh land squads behind rivers and enemy lines. If one is shot down, everyone aboard is lost."),
        new("Fighters", "The F-22A and the Su-35S shoot only at what flies. They patrol, escort or wait on the airfield."),
        new("Strike jets", "The F-35A flies in hidden and drops guided bombs. The Su-34 lets glide bombs go from a distance, and it can be seen coming."),
    ];

    public const string Defense = "No launcher stops everything. Interceptors run out and take time to reload.";

    public static readonly AirThreat[] Threats =
    [
        new(AirThreats.Shells, "Shells and rockets", "usa/m142"),
        new(AirThreats.Drones, "Drones", "russia/lancet"),
        new(AirThreats.Helicopters, "Helicopters", "usa/ah64e"),
        new(AirThreats.Jets, "Jets", "russia/su34"),
    ];

    public static readonly AirDefense[] Defenses =
    [
        new("mshorad", AirThreats.Drones | AirThreats.Helicopters | AirThreats.Jets, "Moves with the front"),
        new("enduringshield", AirThreats.Shells | AirThreats.Drones | AirThreats.Helicopters, "Guards a base, needs power"),
        new("m903", AirThreats.Helicopters | AirThreats.Jets, "Also stops an Iskander-M") { Name = "Patriot" },
        new("verbateam", AirThreats.Drones | AirThreats.Helicopters | AirThreats.Jets, "On foot, fits in a transport"),
        new("pantsirs1", AirThreats.Drones | AirThreats.Helicopters | AirThreats.Jets, "Moves with the front"),
        new("zu23", AirThreats.Shells | AirThreats.Drones | AirThreats.Helicopters, "Guards a base, also hits infantry"),
        new("s400", AirThreats.Helicopters | AirThreats.Jets, "The longest reach in the game"),
    ];

    public const string Drones =
        "Recon drones circle high over an area and report what they see. The Lancet circles until it finds a vehicle, dives onto it " +
        "and is gone.";

    public const string Jamming =
        "The Russian EW Station covers its base with a jamming field. Enemy recon drones turn back there, enemy guided weapons do less " +
        "damage, and Russian units vanish from the enemy's minimap. A power cut switches the field off.";
}
