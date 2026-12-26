namespace SGM.WebApp.Data.HardPower;

/// <param name="Entries">Ids of the units and buildings that answer it.</param>
public sealed record ArsenalThreat(string Name, string Answer, string[] Entries);

/// <summary>What stops what: the units on the board, and the answers to each kind of threat.</summary>
public static class ArsenalAnswers
{
    /// <summary>The unit that is picked when the page loads.</summary>
    public const string First = "m1a2";

    /// <summary>The units on the board. Everything that stops one of them stands on the board too.</summary>
    public static readonly string[] Usa =
        ["riflesquad", "atteam", "m240bteam", "m252team", "jltv", "m2a3", "m1a2", "m142", "mshorad", "m903", "ah64e", "f35a"];

    public static readonly string[] Russia =
        ["motorriflesquad", "kornetteam", "kordteam", "2b14team", "tigrm", "bmp3", "t90m", "2s19", "pantsirs1", "s400", "ka52", "lancet"];

    public static readonly ArsenalThreat[] Threats =
    [
        new("Infantry in the open", "Fast cannons, machine guns and shells",
            ["m2a3", "bmp3", "m240bteam", "kordteam", "bunker", "pillbox", "m252team", "2b14team"]),
        new("Infantry in a house", "Grenades, shells, and explosives that set the house on fire",
            ["riflesquad", "motorriflesquad", "2s19", "m142"]),
        new("Tanks", "Guided missiles, helicopters, and hits on the sides and the rear",
            ["atteam", "towteam", "rpgteam", "kornetteam", "towposition", "dugintank", "ah64e", "ka52"]),
        new("Artillery", "Something that finds it, and a raid",
            ["jltv", "tigrm", "rq7b", "orlan10", "lancet"]),
        new("Helicopters", "Air defense of every kind, and fighters",
            ["mshorad", "pantsirs1", "m903", "s400", "verbateam", "enduringshield", "zu23", "f22", "su35s"]),
        new("Shells and missiles", "Air defense in the base, and only a Patriot against an Iskander-M",
            ["enduringshield", "zu23", "m903"]),
        new("Drones", "Jamming, machine guns and fast cannons",
            ["ewstation", "m240bteam", "kordteam", "m2a3", "bmp3", "mshorad", "pantsirs1", "enduringshield", "zu23"]),
        new("Jamming", "Weapons without guidance, and a raid on the station",
            ["m1a2", "m252team", "riflesquad"]),
        new("A dug-in base", "Rockets, a nuclear strike, or an end to its supplies",
            ["m142", "b21", "iskander", "launchfacility", "kronashelter"]),
    ];
}
