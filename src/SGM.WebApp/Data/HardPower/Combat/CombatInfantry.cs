namespace SGM.WebApp.Data.HardPower.Combat;

/// <summary>Texts of the infantry section on the combat page.</summary>
public static class CombatInfantry
{
    public const string Lead =
        "A squad takes its orders as one unit, but each soldier has a weapon, a position and health of their own. When the " +
        "soldier with the anti-tank weapon falls, the squad has lost it.";

    public const string Fire =
        "Bullets that hit a squad also hold it down. When the fire stops, the soldiers get up again.";

    /// <summary>What fire does to a squad, from the first hit on.</summary>
    public static readonly GameFact[] FireLevels =
    [
        new("Under fire", "A squad that stands still crouches from the first hit."),
        new("Suppressed", "It stays low on the move as well, walks slower and fires less."),
        new("Pinned", "Everyone lies down, and the squad stops where it is."),
    ];

    public const string Houses =
        "Any house can hold a squad. Each soldier takes a window, so the side without windows is the one to attack from.";

    /// <summary>The three states of the house in the clip.</summary>
    public static readonly string[] HouseStates = ["Intact", "One side gone", "Ruin"];

    public static readonly GameFact[] HouseFacts =
    [
        new("Walls", "Explosives break a house open section by section. When enough of it is gone, the rest falls down."),
        new("Fire", "It moves through a house room by room. When it reaches a soldier's window, the squad has to leave."),
        new("Sandbags", "A squad that stays for a while puts sandbags in the windows."),
        new("Grenades", "Infantry at the door clears the rooms with grenades."),
    ];

    public static readonly GameFact[] Cover =
    [
        new("Heavy cover", "Sandbags, walls, trenches, wrecks and parked tanks"),
        new("Light cover", "Fences, hay, hedges, craters and cars"),
        new("Out of sight", "Woods, tall crops, ruins and trenches hide a squad that stands still, until it fires"),
    ];

    public const string AntiTank =
        "The missile of a Javelin climbs and comes down on the roof of a tank. A TOW or a Kornet needs a few seconds to set up and " +
        "then covers a narrow arc, so it stands behind riflemen. The Russian RPG Team has to get close.";
}
