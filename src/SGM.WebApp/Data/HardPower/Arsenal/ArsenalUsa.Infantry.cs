namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalUsa
{
    private static ArsenalEntry[] Infantry() =>
    [
        New("riflesquad", "infantry", "Rifle Squad", "Rifle infantry",
            "Captures points, holds houses and builds sandbags, trenches and barriers. Once the Barracks has researched the " +
            "AT4, one rifleman of every squad carries it.") with
        {
            Also = "soldiers grenades",
            Against = "Infantry. It throws grenades into houses that an enemy holds.",
            StoppedBy =
            [
                new("kordteam", "Pins the squad down before it comes close."),
                new("bmp3", "Its cannon cuts down soldiers in the open."),
            ],
            Counterpart = "motorriflesquad",
        },
        New("atteam", "infantry", "AT Team", "Anti-tank team",
            "Fires the Javelin, a guided missile that climbs and then comes down on its target. The team needs no time to set " +
            "up, so it can fire and move on.") with
        {
            Also = "javelin missile soldiers",
            Against = "Tanks and all other vehicles",
            StoppedBy =
            [
                new("kordteam", "Pins the team down."),
                new("bmp3", "Its cannon is made for infantry."),
            ],
            Counterpart = "rpgteam",
        },
        New("m240bteam", "infantry", "M240B MG Team", "Machine gun team",
            "Sets up in a few seconds and then covers a narrow arc. A squad under its fire crouches, slows down and in the end " +
            "lies flat and stays there.") with
        {
            Also = "machinegun soldiers",
            Against = "Infantry in the open, and drones",
            StoppedBy =
            [
                new("2b14team", "Its shells come from far outside the arc."),
                new("motorriflesquad", "Walks around the arc and attacks from the side."),
            ],
            Counterpart = "kordteam",
        },
        New("m252team", "infantry", "M252 Mortar Team", "Mortar team",
            "Shells groups in any direction, over houses and trees. It reaches much farther than it sees, so another unit has " +
            "to spot for it. Whatever comes close is safe from it.") with
        {
            Also = "artillery soldiers",
            Against = "Infantry behind cover, and teams that have set up",
            StoppedBy =
            [
                new("tigrm", "A fast car gets too close for the mortar to hit."),
                new("2s19", "Reaches farther than the mortar."),
            ],
            Counterpart = "2b14team",
        },
        New("towteam", "infantry", "TOW Team", "Anti-tank missile team",
            "Carries a heavy launcher, sets it up in a few seconds and then covers a narrow arc. The missile reaches farther " +
            "than the gun of a tank.") with
        {
            Also = "atgm soldiers",
            Against = "Tanks and all other vehicles",
            StoppedBy =
            [
                new("motorriflesquad", "The missiles are wasted on single soldiers."),
                new("2b14team", "Shells the team from behind a house."),
            ],
            Counterpart = "kornetteam",
        },
    ];
}
