namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalRussia
{
    private static ArsenalEntry[] Infantry() =>
    [
        New("motorriflesquad", "infantry", "Motor Rifle Squad", "Rifle infantry",
            "Captures points, holds houses and builds trenches, sandbags and barriers. Once the Barracks has researched the " +
            "RPG-7, one rifleman of every squad carries it.") with
        {
            Also = "soldiers grenades",
            Against = "Infantry. It throws grenades into houses that an enemy holds.",
            StoppedBy =
            [
                new("m240bteam", "Pins the squad down before it comes close."),
                new("m2a3", "Its cannon cuts down soldiers in the open."),
            ],
        },
        New("rpgteam", "infantry", "RPG Team", "Anti-tank team",
            "Fires unguided rockets at short range. A vehicle has to come close first, so the team waits in houses, trenches " +
            "and hedges.") with
        {
            Also = "rocket soldiers",
            Against = "Vehicles that come close",
            StoppedBy =
            [
                new("m240bteam", "Pins the team down before it is in range."),
                new("m2a3", "Its cannon is made for infantry."),
            ],
        },
        New("kordteam", "infantry", "Kord MG Team", "Heavy machine gun team",
            "Sets up in a few seconds and then covers a narrow arc. Its rounds are heavier than those of the M240B and " +
            "reach slightly farther.") with
        {
            Also = "machinegun soldiers",
            Against = "Infantry in the open, and drones",
            StoppedBy =
            [
                new("m252team", "Its shells come from far outside the arc."),
                new("riflesquad", "Walks around the arc and attacks from the side."),
            ],
        },
        New("2b14team", "infantry", "2B14 Mortar Team", "Mortar team",
            "Shells groups in any direction, over houses and trees. It reaches much farther than it sees, so another unit has " +
            "to spot for it. It can't hit what comes close.") with
        {
            Also = "artillery soldiers",
            Against = "Infantry behind cover, and teams that have set up",
            StoppedBy =
            [
                new("jltv", "A fast car gets too close for the mortar to hit."),
                new("m142", "Its rockets reach farther than the mortar."),
            ],
        },
        New("kornetteam", "infantry", "Kornet Team", "Anti-tank missile team",
            "Sets up in a few seconds and then covers a narrow arc. Its guided missile reaches farther than the gun of any " +
            "tank.") with
        {
            Also = "atgm soldiers",
            Against = "Tanks and all other vehicles",
            StoppedBy =
            [
                new("riflesquad", "The missiles are wasted on single soldiers."),
                new("m252team", "Shells the team from behind a house."),
            ],
        },
        New("verbateam", "infantry", "Verba Team", "Anti-air infantry",
            "Fires missiles from the shoulder at helicopters and drones. It hides well, rides in a transport and walks with " +
            "the front.") with
        {
            Also = "manpads aa anti-air soldiers",
            Against = "Helicopters and drones, and jets that come close",
            StoppedBy =
            [
                new("riflesquad", "The team has only its rifles against soldiers."),
                new("m2a3", "Its cannon is made for infantry."),
            ],
            Counterpart = "mshorad",
        },
    ];
}
