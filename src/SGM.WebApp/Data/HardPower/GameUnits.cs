namespace SGM.WebApp.Data.HardPower;

/// <param name="Card">Path of the studio picture under images/hardpower/cards, without the extension.</param>
public sealed record GameUnit(string Name, string Role, string Text, string Card);

/// <summary>The units both armies send for the same job.</summary>
public sealed record GameUnitClass(string Name, GameUnit Usa, GameUnit Russia);

public static class GameUnits
{
    public static readonly GameUnitClass[] Classes =
    [
        new("Tanks",
            new("M1A2 Abrams", "Main battle tank", "Lays smoke that hides it and breaks the lock of guided missiles.", "usa/m1a2"),
            new("T-90M", "Main battle tank", "Takes hits from the front that destroy other tanks. Slow, and weak from the side.", "russia/t90m")),
        new("Infantry",
            new("Rifle Squad", "Rifle infantry", "Captures points and holds houses. Can carry the AT4 against armor.", "usa/riflesquad"),
            new("Motor Rifle Squad", "Rifle infantry", "Digs trenches and stacks sandbags. Can carry the RPG-7 against armor.", "russia/motorriflesquad")),
        new("Artillery",
            new("M142 HIMARS", "Rocket artillery", "Fires a full pod of rockets at any ground in reach, even into the fog of war.", "usa/m142"),
            new("2S19 Msta-S", "Self-propelled artillery", "Stays far behind the front and shells whatever its own side can see.", "russia/2s19")),
        new("Air defense",
            new("MIM-104 Patriot", "Long-range air defense", "Sets up before it fires. The only launcher that stops an Iskander-M.", "usa/m903"),
            new("S-400", "Long-range air defense", "Sets up behind the front and reaches farther than any other launcher.", "russia/s400")),
        new("Helicopters",
            new("AH-64E Apache", "Attack helicopter", "Hunts armor from beyond the reach of tank guns.", "usa/ah64e"),
            new("Ka-52 Alligator", "Attack helicopter", "Its cannon points forward, so the whole helicopter turns to aim.", "russia/ka52")),
        new("Jets",
            new("F-35A Lightning II", "Strike aircraft", "Stays hidden until a detector covers it. Carries two guided bombs.", "usa/f35a"),
            new("Su-34", "Strike aircraft", "Drops four glide bombs over an area.", "russia/su34")),
        new("Drones",
            new("RQ-7B Shadow", "Recon drone", "Circles high over the map and finds hidden units.", "usa/rq7b"),
            new("Lancet", "Loitering munition", "Dives onto a vehicle. Each one flies once.", "russia/lancet")),
    ];
}
