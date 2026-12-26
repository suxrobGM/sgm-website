namespace SGM.WebApp.Data.HardPower.Combat;

/// <summary>Texts of the artillery section on the combat page.</summary>
public static class CombatArtillery
{
    public const string Lead =
        "Howitzers, mortars and rocket launchers reach far past their own sight, so somebody else has to find the target.";

    public const string Shell =
        "A shell lands where the gun was aimed. It flies over houses and trees, and it takes a while to come down.";

    public const string Hit = "The tank stood still, and the shell came down on it.";

    public const string Missed = "The tank was gone. The shell hit the ground it was aimed at.";

    public const string Stopped =
        "Enduring Shield met the shell in the air. It carries a limited number of missiles, so a large salvo still gets through.";

    public static readonly GameFact[] Facts =
    [
        new("Spotters", "Scout cars, drones and observation posts find targets. When the spotter is lost, the guns go blind."),
        new("Howitzers and mortars", "They fire by themselves at anything their team can see. A mortar can't hit what is close to it."),
        new("Rocket launchers",
            "A HIMARS waits for an order. It empties its rockets over a chosen area, seen or not, drives off and reloads slowly."),
        new("Interceptors", "Enduring Shield and the ZU-23-2 shoot down shells, rockets and missiles."),
    ];
}
