namespace SGM.WebApp.Data.HardPower.Media;

/// <param name="Slug">Value in <see cref="GameShot.Kinds"/>.</param>
public sealed record GameShotKind(string Slug, string Name);

/// <param name="File">Name in images/hardpower/media, there as PNG and WebP.</param>
/// <param name="OnPicture">Shows the logo over a picture of the game.</param>
public sealed record GameLogo(string Name, string File, int Width, int Height, bool OnPicture = false);

/// <summary>A part of the long description: a paragraph, a list or both under a heading.</summary>
public sealed record GameTextPart(string? Title, string? Text, params string[] Items);

/// <summary>Texts, logos and facts of the media page. Its pictures are in <see cref="GameShots"/>.</summary>
public static class MediaPage
{
    public static readonly GamePage Page = new("Media", "hardpower/media")
    {
        Title = "Trailer, screenshots and logos | Hard Power",
        Description =
            "The announcement trailer, screenshots in 1920 x 1080, logos, descriptions and facts about Hard Power for articles and videos.",
        ImageAlt = "Grain silos collapse behind an Abrams tank",
        Shot = "silos-fall",
        Chapters =
        [
            new("trailer", "Trailer"),
            new("screenshots", "Screenshots"),
            new("logos", "Logos"),
            new("texts", "Texts and facts"),
        ],
    };

    public static readonly GameShotKind[] Kinds =
    [
        new("interface", "With the interface"),
        new("battle", "Battle"),
        new("bases", "Bases"),
        new("vehicles", "Vehicles"),
        new("infantry", "Infantry"),
        new("aircraft", "Aircraft"),
        new("strikes", "Nuclear strikes"),
        new("night", "Night"),
    ];

    public static readonly GameLogo[] Logos =
    [
        new("Hard Power", "hard-power-logo", 1674, 785, OnPicture: true),
        new("Hard Power, mark", "hard-power-mark", 1024, 1024),
        new(GameSite.Studio, "volty-games-logo", 1476, 320),
    ];

    public const string ShortText =
        "Hard Power is a classic base-building RTS set in modern war. Supplies pay for a base and an army of infantry, armor, " +
        "artillery, aircraft and drones. Buildings and bridges come down, and fire spreads. Online, LAN and bot matches from " +
        "1v1 to 4v4.";

    public static readonly GameTextPart[] LongText =
    [
        new(null,
            "Hard Power brings back the classic base-building RTS in a modern war setting. It's inspired by Command & Conquer: " +
            "Generals and Company of Heroes."),
        new("Base and supplies",
            "Supply trucks carry crates from the fields to the base, and those supplies pay for everything. Buildings need power " +
            "to run at full speed. The first fields run dry, and then the fight moves to the ones farther out."),
        new("Combat", null,
            "Infantry takes cover, gets pinned down and holds houses and trenches",
            "Shells land where they were aimed, so a moving tank can get out of the way",
            "Armor is weaker on the sides and rear",
            "Artillery reaches far but needs scouts or drones to find the target",
            "Drones can be jammed",
            "Jets take off from an airfield and return there to rearm",
            "Buildings and bridges can be destroyed, and fire spreads from room to room"),
        new("Support powers and nuclear strikes",
            "Destroying enemy forces earns points for support powers, such as a paratrooper drop or an artillery barrage. Late in " +
            "a match both sides can launch a nuclear missile. Everyone sees the countdown, and the launch site can be destroyed " +
            "before it ends. Nuclear strikes can be turned off."),
        new("Factions",
            "China, Ukraine, Iran and North Korea are planned, and so are naval units.",
            "United States: sees far and hits from a distance, with a small and expensive army",
            "Russia: heavy armor, artillery and jamming, strongest up close"),
        new("Matches", null,
            "Online, LAN and bot matches from 1v1 to 4v4, free-for-all for up to 8",
            "Sector Control for team matches",
            "Battle plans drawn on the map for the whole team, and allied bots follow them",
            "Bots with five levels of difficulty",
            "Random maps, rain, snow, haze and night",
            "Replays and observers",
            "Three minutes to come back after a lost connection"),
    ];

    public static readonly GameFact[] Facts =
    [
        new("Name", "Hard Power"),
        new("Genre", "Real-time strategy with base building"),
        new("Setting", "Modern war"),
        new("Developer", GameSite.Studio),
        new("Platform", "Windows PC"),
        new("State", "In development"),
        new("Release", "No release date yet"),
        new("Steam", "Soon"),
        new("Players", "1v1 to 4v4, and free-for-all for up to 8"),
        new("Factions", "United States and Russia"),
        new("Languages", "English and Russian"),
    ];
}
