namespace SGM.WebApp.Data.HardPower.Home;

/// <param name="Entry">Id of the unit in the arsenal.</param>
public sealed record GameUnit(string Entry, string Text);

/// <summary>The units both armies send for the same job.</summary>
public sealed record GameUnitClass(string Name, GameUnit Usa, GameUnit Russia);

public static class HomeUnits
{
    public static readonly GameUnitClass[] Classes =
    [
        new("Tanks",
            new("m1a2", "Lays smoke that hides it and breaks the lock of guided missiles."),
            new("t90m", "Takes hits from the front that destroy other tanks. Slow, and weak from the side.")),
        new("Infantry",
            new("riflesquad", "Captures points and holds houses. Can carry the AT4 against armor."),
            new("motorriflesquad", "Digs trenches and stacks sandbags. Can carry the RPG-7 against armor.")),
        new("Artillery",
            new("m142", "Fires a full pod of rockets at any ground in reach, even into the fog of war."),
            new("2s19", "Stays far behind the front and shells whatever its own side can see.")),
        new("Air defense",
            new("m903", "Sets up before it fires. The only launcher that stops an Iskander-M."),
            new("s400", "Sets up behind the front and reaches farther than any other launcher.")),
        new("Helicopters",
            new("ah64e", "Hunts armor from beyond the reach of tank guns."),
            new("ka52", "Its cannon points forward, so the whole helicopter turns to aim.")),
        new("Jets",
            new("f35a", "Stays hidden until a detector covers it. Carries two guided bombs."),
            new("su34", "Drops four glide bombs over an area.")),
        new("Drones",
            new("rq7b", "Circles high over the map and finds hidden units."),
            new("lancet", "Dives onto a vehicle. Each one flies once.")),
    ];
}
