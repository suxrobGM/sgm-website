namespace SGM.WebApp.Data.HardPower.Arsenal;

public static class ArsenalPage
{
    public static readonly GamePage Page = new("Arsenal", "hardpower/arsenal")
    {
        Title = "Arsenal | Hard Power",
        Description =
            "Every unit and building in Hard Power, with what it does, what it is good against, what stops it and where it is " +
            "built. The list can be filtered by army and class.",
        ImageAlt = "An Abrams tank leads a column down a forest road",
        Shot = "abrams-factory",
        Chapters =
        [
            new("opening", "Arsenal"),
            new("armory", "Units and buildings"),
            new("stops", "What stops what"),
            new("threats", "Threats"),
        ],
    };
}
