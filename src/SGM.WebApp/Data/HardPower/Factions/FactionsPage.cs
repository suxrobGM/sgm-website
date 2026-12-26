namespace SGM.WebApp.Data.HardPower.Factions;

/// <summary>Head tags and chapters of the factions page. The nations are in FactionUsa.cs, FactionRussia.cs and FactionPlans.cs.</summary>
public static class FactionsPage
{
    public static readonly GamePage Page = new("Factions", "hardpower/factions")
    {
        Title = "Factions | Hard Power",
        Description =
            "The United States and Russia in Hard Power: how each army fights, what only it has, its weak side, its base and its " +
            "support powers. China, Ukraine, Iran and North Korea are planned.",
        ImageAlt = "Ka-52 helicopters fire rockets over the trees",
        Shot = "tank-line",
        Chapters =
        [
            new("opening", "Factions"),
            new("usa", "United States"),
            new("russia", "Russia"),
            new("compare", "Side by side"),
            new("planned", "Planned"),
            new("naval", "Naval units"),
        ],
    };
}
