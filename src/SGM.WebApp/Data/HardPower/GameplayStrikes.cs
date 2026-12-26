namespace SGM.WebApp.Data.HardPower;

/// <param name="Shot">Name of a picture in images/hardpower/shots. All of them show the same base.</param>
public sealed record StrikeMoment(string Name, string Text, string Shot);

/// <param name="Card">Path under images/hardpower/cards, without the extension.</param>
public sealed record LaunchSite(string Name, string Text, string Card);

/// <summary>Texts of the strikes section on the gameplay page.</summary>
public static class GameplayStrikes
{
    public const string Lead = "A nuclear strike sets a player back, but it doesn't end the match on its own. The pictures show one base before and after.";

    public const string Off = "With strikes off, no nuclear weapon can be fired, and bots build no launch sites.";

    public static readonly StrikeMoment[] Moments =
    [
        new("Before", "A launch site needs the upgrade of the Command Center or the Command Post. Then it charges for several minutes.",
            "base-at-sunrise"),
        new("Missile in the air", "Every player sees where it will land. There is time to drive the units out of the ring.", "strategic-strike"),
        new("Impact", "The blast wrecks the buildings in the middle. No soldier or vehicle inside the ring survives.", "nuclear-blast"),
        new("After", "The rest of the base stands, and so does a Headquarters that was undamaged. Part of the price of the destroyed buildings comes back.",
            "strike-aftermath"),
    ];

    public static readonly LaunchSite[] Sites =
    [
        new("Launch Facility", "The American silo. Its door slides open for a Minuteman III.", "usa/launchfacility"),
        new("Krona Shelter", "The Russian shelter. The roof opens and a Yars missile rises out of it.", "russia/kronashelter"),
        new("B-21 Raider", "Flies one smaller nuclear bomb to a strongpoint.", "usa/b21"),
        new("Iskander-M", "Fires one smaller nuclear missile. Reloading takes minutes.", "russia/iskander9p78"),
    ];

    public static readonly GameFact[] Answers =
    [
        new("Destroy the launch site", "The countdown is gone with it, and a new site starts from zero."),
        new("Air defense over the target", "It shrinks the blast of the large missiles. A Patriot can stop an Iskander-M, and a B-21 can be shot down before it drops its bomb."),
        new("Drive away", "The ring on the ground shows how far the blast reaches."),
    ];
}
