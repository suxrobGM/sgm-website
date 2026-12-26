namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalRussia
{
    private static ArsenalEntry[] Aircraft() =>
    [
        New("ka52", "helicopters", "Ka-52 Alligator", "Attack helicopter",
            "Hunts tanks with guided missiles from beyond the reach of their guns. It takes more hits than the Apache, but its " +
            "cannon points forward, so the whole helicopter has to turn. It rearms on a pad.") with
        {
            Also = "gunship",
            Against = "Tanks and all other vehicles",
            StoppedBy =
            [
                new("mshorad", "Carries a gun and missiles against helicopters."),
                new("m903", "Fires at it from farther away."),
            ],
        },
        New("mi8amtsh", "helicopters", "Mi-8AMTSh", "Transport helicopter",
            "Carries two squads over rivers and front lines and lands to let them out. If it is shot down, everybody aboard is " +
            "lost.") with
        {
            Also = "landing",
            Use = "Landings behind the front",
            StoppedBy =
            [
                new("mshorad", "Covers the places worth landing at."),
                new("m903", "Reaches it long before it lands."),
            ],
        },
        New("su35s", "planes", "Su-35S", "Fighter",
            "Takes more hits than the Raptor and carries six missiles. It patrols where it is sent and lands to rearm. It " +
            "can't attack the ground.") with
        {
            Also = "jet aircraft",
            Against = "Jets, helicopters and drones",
            StoppedBy =
            [
                new("f22", "Stays hidden until it fires, and fires from farther away."),
                new("m903", "Covers its own base from far away."),
            ],
            Needs = "commandpost",
            NeedsUpgrade = true,
        },
        New("su34", "planes", "Su-34", "Strike aircraft",
            "Lets four glide bombs go from a distance and spreads them over an area, then lands to rearm. It has no stealth, " +
            "so it can be seen coming.") with
        {
            Also = "jet bomber aircraft",
            Against = "Bases and artillery",
            StoppedBy =
            [
                new("m903", "Shoots at it the whole way in."),
                new("f22", "Meets it before the bombs are gone."),
            ],
            Needs = "commandpost",
            NeedsUpgrade = true,
        },
        New("orlan10", "drones", "Orlan-10", "Recon drone",
            "Circles high over one area, spots for the howitzers and finds hidden units. It has no weapon.") with
        {
            Also = "uav scout detector",
            Use = "Finding targets for artillery",
            StoppedBy =
            [
                new("mshorad", "Carries a gun and missiles against drones."),
                new("m240bteam", "Machine guns reach drones too."),
            ],
            From = ["commandpost"],
        },
        New("lancet", "drones", "Lancet", "Loitering munition",
            "Circles until it finds a vehicle, and then dives onto it. Each one flies once. It is fast and flies low, under " +
            "the reach of a Patriot.") with
        {
            Also = "uav kamikaze",
            Against = "Launchers, artillery and other vehicles",
            StoppedBy =
            [
                new("m2a3", "Its cannon also hits drones."),
                new("mshorad", "Carries a gun and missiles against drones."),
                new("m240bteam", "A short burst brings it down."),
            ],
            From = ["commandpost"],
            CounterpartNote = "No loitering munition. The HIMARS hits launchers and artillery from far away.",
        },
    ];
}
