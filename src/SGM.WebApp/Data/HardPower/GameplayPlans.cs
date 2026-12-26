namespace SGM.WebApp.Data.HardPower;

/// <summary>One of the six marks of a battle plan.</summary>
/// <param name="Id">Name of the badge under images/hardpower/cards/neutral, without "plan_".</param>
/// <param name="Shape">"arrow", "line", "circle" or "point".</param>
/// <param name="Answer">What the bots on the map do about it.</param>
/// <param name="From">Where the example on the map starts.</param>
/// <param name="To">Where the example ends. A point has no end.</param>
public sealed record PlanMark(string Id, string Name, string Shape, string Text, string Answer, (int X, int Y) From, (int X, int Y) To);

/// <param name="Side">"green" or "violet" for the two allied bots, "enemy" for the other side.</param>
/// <param name="Kind">"tank", "squad" or "antiair".</param>
/// <param name="Icon">Name of the class picture under images/hardpower/cards/neutral.</param>
public sealed record PlanUnit(string Side, string Kind, string Icon, int X, int Y);

/// <summary>Texts and map of the section about battle plans on the gameplay page. Places are on a map of 1600 by 800.</summary>
public static class GameplayPlans
{
    public const string Lead =
        "Players draw a plan on the ground, on the minimap or on the command map. Allies see it, the enemy doesn't, and allied " +
        "bots follow it.";

    public const string TryText =
        "In the game a held key opens a ring of six marks around the pointer. On this map the mouse button does it. Letting go on " +
        "a badge places it, and moving on through the arrow, the line or the circle draws one. The green and the violet units " +
        "belong to two allied bots.";

    public const string TouchText =
        "On this map a tap opens the ring, a second one picks a mark, and a third one sets the end of an arrow, a line or a " +
        "circle. The green and the violet units belong to two allied bots.";

    public static readonly PlanMark[] Marks =
    [
        new("attackaxis", "Attack axis", "arrow",
            "An arrow. Bots attack along it.",
            "The green bot attacks along the arrow.",
            (655, 340), (850, 175)),
        new("defendline", "Defend line", "line",
            "A line with teeth toward the enemy. Bots hold it.",
            "The violet bot sends its squads to the line.",
            (850, 505), (1085, 425)),
        new("objective", "Objective", "point",
            "A point to take or to hold.",
            "The violet bot sends its squads to the flag.",
            (1068, 190), (0, 0)),
        new("dangerzone", "Danger zone", "circle",
            "Air defense, artillery or mines. Bots go around it.",
            "Bots avoid the circle as long as another way is open.",
            (632, 420), (722, 445)),
        new("enemy", "Enemy", "point",
            "An enemy was seen here. A note for players.",
            "Allies see the mark. Bots don't act on it.",
            (1190, 105), (0, 0)),
        new("needaa", "Need air defense", "point",
            "Bots send something that shoots at aircraft.",
            "The green bot sends its M-SHORAD.",
            (800, 570), (0, 0)),
    ];

    public static readonly PlanUnit[] Units =
    [
        new("green", "tank", "class_tank", 520, 545),
        new("green", "tank", "class_tank", 575, 600),
        new("green", "tank", "class_tank", 500, 630),
        new("green", "antiair", "class_antiair", 560, 690),
        new("violet", "squad", "class_rifle", 925, 590),
        new("violet", "squad", "class_rifle", 1000, 640),
        new("violet", "squad", "class_machinegun", 1070, 575),
        new("enemy", "tank", "class_tank", 800, 115),
        new("enemy", "tank", "class_tank", 960, 160),
        new("enemy", "squad", "class_rifle", 870, 235),
        new("enemy", "squad", "class_antitank", 700, 215),
        new("enemy", "squad", "class_rifle", 1130, 150),
        new("enemy", "antiair", "class_antiair", 1190, 85),
    ];

    public static readonly GameFact[] Facts =
    [
        new("Seen by", "Allies and observers. In a 1v1 the marks are notes for the player alone."),
        new("Color", "The rim of a badge and every arrow, line and circle have the color of the player who drew them."),
        new("Time", "A mark fades after a minute. A player can have five, and the sixth replaces the oldest."),
        new("Bots", "Attack arrows, objectives, defend lines, danger zones and calls for air defense change what allied bots do."),
        new("Settings", "Marks can be hidden. Then they only show while the key is held."),
        new("Replays", "Keep every mark of both sides."),
    ];
}
