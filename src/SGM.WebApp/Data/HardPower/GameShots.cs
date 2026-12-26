namespace SGM.WebApp.Data.HardPower;

/// <param name="Name">File name without the extension.</param>
/// <param name="Kinds">Slugs of the filters on the media page that show it, from MediaPage.Kinds.</param>
public sealed record GameShot(string Name, string Caption, params string[] Kinds)
{
    /// <summary>Folder in images/hardpower.</summary>
    public string Folder { get; init; } = "shots";

    /// <summary>The label on the picture where two or more versions stand side by side.</summary>
    public string? Version { get; init; }

    /// <summary>What stays in view when the picture is cut narrow, in percent from the left.</summary>
    public int Focus { get; init; } = 50;

    public string File => $"images/hardpower/{Folder}/{Name}.webp";
}

/// <summary>Every picture from today's game with its caption, which also serves as the alt text.</summary>
public static class GameShots
{
    /// <summary>In the order of the gallery on the media page. Positions 1 and 7 of every eleven are shown large.</summary>
    public static readonly GameShot[] All =
    [
        new("night-battle", "A tank battle at night with the interface on", "interface", "battle", "vehicles", "night"),
        new("battle-plan", "A battle plan on the ground", "interface", "battle", "vehicles", "infantry"),
        new("silos-fall", "Grain silos collapse behind an Abrams tank", "battle", "vehicles", "night"),
        new("ka52", "Ka-52 helicopters fire rockets over the trees", "aircraft", "battle"),
        new("base-building", "A base under construction, with tanks in the selection box", "interface", "bases", "vehicles"),
        new("wheat-fire", "Soldiers run through a burning wheat field", "infantry", "battle"),
        new("bridge-crossing", "A column crosses a bridge under Apache helicopters", "vehicles", "aircraft"),
        new("javelin", "A soldier fires a Javelin missile", "infantry", "battle"),
        new("pantsir-night", "An air defense missile hits a helicopter over a Russian base", "aircraft", "bases", "vehicles", "night"),
        new("base-at-sunrise", "A US base at sunrise with a Chinook over the field", "bases", "aircraft"),
        new("garrisoned-house", "Soldiers hold a house while a fire burns next to it", "infantry", "battle"),

        new("strategic-strike", "A missile comes down on a base inside the red strike ring", "strikes", "bases", "night"),
        new("nuclear-blast", "A nuclear blast in the middle of a base", "strikes", "bases"),
        new("strike-aftermath", "Smoke and burning wrecks after a nuclear strike", "strikes", "bases"),
        new("tank-attack", "Abrams tanks attack across a field", "interface", "battle", "vehicles"),
        new("drone-dive", "A Lancet drone dives onto a rocket launcher", "aircraft", "vehicles", "battle"),
        new("jets-over-roofs", "Two jets low over the roofs of a village", "aircraft", "night"),
        new("abrams-column", "Abrams tanks drive down a forest road", "vehicles"),
        new("sandbag-firefight", "A squad behind sandbags as a shell lands", "infantry", "battle"),
        new("himars-night", "A HIMARS launcher fires at night", "vehicles", "battle", "night"),
        new("paratroopers", "Paratroopers land by a river", "infantry", "aircraft"),
        new("tank-at-dawn", "A T-90M at dawn with the sun behind it", "vehicles"),

        new("battle-plan-map", "A battle plan on the command map", "interface"),
        new("battle-plan-ring", "The ring with the six marks of a battle plan", "interface", "vehicles", "infantry"),
        new("base-ready", "A finished base with a row of Abrams tanks", "interface", "bases", "vehicles"),
        new("air-defence", "An M-SHORAD shoots down a helicopter", "aircraft", "vehicles", "battle"),
        new("howitzers", "Howitzers fire from the edge of a forest at night", "vehicles", "night"),
        new("house-blast", "A house blows apart", "battle", "night"),
        new("f35-runway", "An F-35A on the runway in morning haze", "aircraft", "bases"),
        new("airborne-drop", "Paratroopers jump from a C-130J", "aircraft", "infantry"),
        new("gunship-overhead", "A Ka-52 helicopter seen from right below", "aircraft"),
        new("crater-rim", "A soldier at the rim of a crater after a nuclear strike", "infantry", "strikes"),
        new("missile-launch", "Soldiers watch a missile leave its shelter at night", "strikes", "infantry", "night"),

        new("ru-base-wide", "A Russian base between wheat fields", "bases"),
        new("ru-hq", "The Tank Repair Plant with three T-90M tanks", "bases", "vehicles"),
        new("ru-iskander", "Two Iskander-M launchers in a field", "vehicles"),
        new("tank-explosion", "A tank explodes in a sunflower field", "battle", "vehicles", "night"),
        new("machine-gun", "A machine gun team fires in the evening light", "infantry", "battle"),
        new("tank-in-mist", "A T-90M and infantry on a hill in the mist", "vehicles", "infantry"),
        new("house-falls", "A house with a US flag falls down", "battle"),
        new("windows", "Soldiers fire from the windows of a house", "infantry", "battle", "night"),
        new("bomb-run", "Bombs hit a field in front of a village", "battle"),
        new("mushroom-cloud", "The cloud over the site of a nuclear strike", "strikes"),
        new("depot-blast", "A BMP-3 in front of a large explosion", "battle", "vehicles", "night"),

        new("usa-base-wide", "A US base with its power plants running", "bases"),
        new("usa-ifv", "Two Bradley fighting vehicles by a river", "vehicles"),
        new("usa-infantry", "Rifle squads in front of the US Headquarters", "infantry", "bases"),
        new("tank-line", "Two T-90M tanks on a ridge in front of an explosion", "vehicles", "battle"),
        new("kornet-hit", "A guided missile hits a vehicle in a US column", "battle", "vehicles"),
        new("battle-from-above", "Missiles cross a battlefield seen from above", "battle", "vehicles"),
        new("abrams-factory", "An Abrams tank leaves the Vehicle Factory", "vehicles", "bases"),
        new("usa-patriot", "Two Patriot launchers in a wheat field", "vehicles"),
        new("apache-over-village", "An Apache helicopter and an F-35A fly over a village", "aircraft", "battle"),
    ];

    private static readonly Dictionary<string, GameShot> ByName = All.ToDictionary(shot => shot.Name);

    /// <summary>Pictures on the start page.</summary>
    public static readonly GameShot[] Start = Array.ConvertAll(
    [
        "night-battle", "silos-fall", "ka52", "base-building", "wheat-fire", "pantsir-night",
        "tank-attack", "drone-dive", "javelin", "strategic-strike", "jets-over-roofs", "bridge-crossing",
    ], Find);

    public static GameShot Find(string name) => ByName[name];
}
