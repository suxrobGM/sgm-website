namespace SGM.WebApp.Data.HardPower.Combat;

/// <summary>Texts of the combat page: head tags and contents list.</summary>
public static class CombatPage
{
    public const string Lead =
        "Tanks without infantry around them fall to anti-tank teams, and aircraft can't work until the air defense is gone.";

    public static readonly GameTopic[] Topics =
    [
        new("infantry", "Infantry", "shots/garrisoned-house"),
        new("armor", "Armor", "shots/abrams-column"),
        new("artillery", "Artillery", "shots/howitzers"),
        new("air", "Aircraft", "shots/ka52"),
        new("support", "Support powers", "shots/airborne-drop"),
        new("strikes", "Nuclear strikes", "shots/missile-launch"),
    ];

    public static readonly GamePage Page = new("Combat", "hardpower/combat")
    {
        Title = "Combat | Hard Power",
        Description =
            "How the armies of Hard Power fight: infantry and cover, armor, artillery, aircraft and air defense, support powers and " +
            "nuclear strikes.",
        ImageAlt = "Infantry holds a house against a tank in Hard Power",
        Shot = "tank-explosion",
        Chapters = [new("opening", "Opening"), .. Topics],
    };
}
