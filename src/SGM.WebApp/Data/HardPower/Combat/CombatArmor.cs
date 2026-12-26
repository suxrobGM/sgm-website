namespace SGM.WebApp.Data.HardPower.Combat;

/// <param name="Id">Name of the side in combat/armor.js.</param>
public sealed record ArmorSide(string Id, string Name, string Text);

/// <summary>Texts of the armor section on the combat page.</summary>
public static class CombatArmor
{
    public const string Lead =
        "A shot goes where the gun points. There is no hit chance, and the side of the tank it reaches decides how much it does.";

    public const string Hint = "The T-90M can be moved with the mouse, a finger or the arrow keys.";

    public static readonly ArmorSide[] Sides =
    [
        new("front", "Front", "The armor is strongest here."),
        new("side", "Side", "The same shot does more damage."),
        new("rear", "Rear", "No thicker than the sides."),
    ];

    public static readonly GameFact[] Facts =
    [
        new("Reverse", "Vehicles can be ordered to back up. A tank that does keeps its front to the enemy."),
        new("Smoke", "Tanks lay smoke. It blocks sight and breaks the lock of guided missiles that fly through it."),
        new("Weight", "A tank at speed crushes enemy soldiers and rolls over sandbags."),
        new("Wrecks", "A wreck stays for the whole match. It blocks the way and gives infantry heavy cover."),
        new("Repairs", "The US Vehicle Factory and the Russian Tank Repair Plant repair vehicles parked next to them."),
        new("Ranks", "A crew that destroys enemies rises to Veteran, Elite and Heroic. It gains health and fires faster."),
    ];
}
