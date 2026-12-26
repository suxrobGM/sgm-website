namespace SGM.WebApp.Data.HardPower;

/// <param name="Name">File name in images/hardpower/shots, without the extension.</param>
public sealed record GameShot(string Name, string Caption);

/// <summary>Every picture from the game with its caption, which also serves as the alt text.</summary>
public static class GameShots
{
    public static readonly GameShot[] All =
    [
        new("night-battle", "A tank battle at night with the interface on"),
        new("base-building", "A base under construction, with tanks in the selection box"),
        new("base-ready", "A finished base with a row of Abrams tanks"),
        new("tank-attack", "Abrams tanks attack across a field"),
        new("strategic-strike", "A missile comes down on a base inside the red strike ring"),
        new("base-at-sunrise", "A US base at sunrise with a Chinook over the field"),
        new("battle-from-above", "Missiles cross a battlefield seen from above"),
        new("nuclear-blast", "A nuclear blast in the middle of a base"),
        new("strike-aftermath", "Smoke and burning wrecks after a nuclear strike"),
        new("ru-base-wide", "A Russian base between wheat fields"),
        new("ru-hq", "The Tank Repair Plant with three T-90M tanks"),
        new("ru-iskander", "Two Iskander-M launchers in a field"),
        new("ru-tanks", "T-90M tanks in a sunflower field"),
        new("usa-base-wide", "A US base with its power plants running"),
        new("usa-ifv", "Two Bradley fighting vehicles by a river"),
        new("usa-infantry", "Rifle squads in front of the US Headquarters"),
        new("usa-patriot", "A Patriot launcher at the edge of a base"),
        new("silos-fall", "Grain silos collapse behind an Abrams tank"),
        new("garrisoned-house", "Soldiers hold a house while a fire burns next to it"),
        new("air-defence", "An M-SHORAD shoots down a helicopter"),
        new("tank-at-dawn", "A T-90M at dawn with the sun behind it"),
        new("airborne-drop", "Paratroopers jump from a C-130J"),
        new("abrams-column", "Abrams tanks drive down a forest road"),
        new("abrams-factory", "An Abrams tank leaves the Vehicle Factory"),
        new("bomb-run", "Bombs land in a field behind a village"),
        new("bridge-crossing", "A column crosses a bridge under Apache helicopters"),
        new("crater-rim", "A soldier at the rim of a crater after a nuclear strike"),
        new("depot-blast", "A BMP-3 in front of a large explosion"),
        new("drone-dive", "A Lancet drone dives onto a rocket launcher"),
        new("f35-runway", "An F-35A on the runway in morning haze"),
        new("gunship-overhead", "An Apache helicopter seen from right below"),
        new("himars-night", "A HIMARS launcher fires at night"),
        new("house-blast", "A house blows apart"),
        new("house-falls", "A house with a US flag falls down"),
        new("howitzers", "Howitzers fire from the edge of a forest at night"),
        new("javelin", "A soldier fires a Javelin missile"),
        new("jets-over-roofs", "Two jets low over the roofs of a village"),
        new("ka52", "Ka-52 helicopters fire rockets over the trees"),
        new("kornet-hit", "A guided missile hits a Bradley in a column"),
        new("machine-gun", "A machine gun team fires in the evening light"),
        new("missile-launch", "Soldiers watch a missile leave its shelter at night"),
        new("mushroom-cloud", "The cloud over the site of a nuclear strike"),
        new("paratroopers", "Paratroopers land by a river"),
        new("patriot-night", "A Patriot missile hits a helicopter over a base"),
        new("sandbag-firefight", "A squad behind sandbags as a shell lands"),
        new("tank-explosion", "A tank explodes in a sunflower field"),
        new("tank-in-mist", "A T-90M and infantry on a hill in the mist"),
        new("tank-line", "Two T-90M tanks fire from a ridge"),
        new("wheat-fire", "Soldiers run through a burning wheat field"),
        new("windows", "Soldiers fire from the windows of a house"),
    ];

    /// <summary>Pictures on the start page.</summary>
    public static readonly GameShot[] Start =
    [
        Find("night-battle"), Find("silos-fall"), Find("ka52"), Find("base-building"), Find("wheat-fire"), Find("patriot-night"),
        Find("tank-attack"), Find("drone-dive"), Find("javelin"), Find("strategic-strike"), Find("jets-over-roofs"), Find("bridge-crossing"),
    ];

    public static GameShot Find(string name) => All.First(shot => shot.Name == name);
}
