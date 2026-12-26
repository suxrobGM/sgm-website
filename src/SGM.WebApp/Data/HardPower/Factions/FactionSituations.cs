namespace SGM.WebApp.Data.HardPower.Factions;

/// <param name="Entries">Ids of the units and buildings in the arsenal.</param>
public sealed record FactionAnswer(string Text, string[] Entries);

/// <summary>The same problem, and what each army has for it.</summary>
public sealed record FactionSituation(string Name, FactionAnswer Usa, FactionAnswer Russia);

public static class FactionSituations
{
    public static readonly FactionSituation[] All =
    [
        new("Finding the enemy",
            new("The Radar Station watches the ground around the base. The JLTV and the RQ-7B Shadow look farther out.",
                ["radarstation", "jltv", "rq7b"]),
            new("There is no radar. The Orlan-10 circles over the front, and the Tigr-M drives ahead.",
                ["tigrm", "orlan10"])),
        new("Stopping tanks",
            new("The Javelin comes down on a tank from above. The TOW covers a narrow arc from farther away.",
                ["atteam", "towteam", "ah64e"]),
            new("The Kornet covers a narrow arc from far away. RPG teams are cheap and wait until a tank is close.",
                ["kornetteam", "rpgteam", "ka52"])),
        new("Shelling a position",
            new("The HIMARS fires all its rockets at any ground in reach, seen or not. Then it reloads slowly.",
                ["m142", "m252team"]),
            new("The Msta-S fires shell after shell, but only at what its side can see.",
                ["2s19", "2b14team"])),
        new("Clearing the sky",
            new("The F-22A stays hidden and fires from farther away than other jets. The Patriot also stops the Iskander-M.",
                ["f22", "m903", "mshorad"]),
            new("The S-400 has the longest reach. The Su-35S takes more hits than the F-22A, and Verba teams wait in the trees.",
                ["s400", "su35s", "verbateam"])),
        new("Bombing from the air",
            new("The F-35A stays hidden and drops two guided bombs on one target.",
                ["f35a"]),
            new("The Su-34 can be seen coming. It lets four glide bombs go from a distance and spreads them over an area.",
                ["su34"])),
        new("Protecting the base",
            new("Enduring Shield shoots down shells, rockets and missiles. It needs power, and its missiles run out.",
                ["enduringshield", "bunker", "towposition"]),
            new("The EW Station weakens guided weapons. The ZU-23-2 stops some shells and needs no power.",
                ["ewstation", "zu23", "dugintank"])),
        new("Empty supply fields",
            new("A C-130J drops crates at regular intervals, as long as nothing shoots it down.",
                ["supplydropzone", "c130j"]),
            new("The Rail Depot fills up the reserve of every Supply Depot. It is large and expensive.",
                ["raildepot", "supplydepot"])),
        new("A nuclear strike",
            new("The Minuteman III wrecks a part of a base. The B-21 drops a smaller bomb on a strongpoint and can be shot down on the way.",
                ["launchfacility", "b21"]),
            new("The Yars wrecks a part of a base. The Iskander-M fires a smaller missile, which only a Patriot can stop.",
                ["kronashelter", "iskander"])),
    ];
}
