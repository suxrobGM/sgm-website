namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalUsa
{
    private static ArsenalEntry[] Aircraft() =>
    [
        New("ah64e", "helicopters", "AH-64E Apache", "Attack helicopter",
            "Flies low over the trees and fires guided missiles from beyond the reach of tank guns. The cannon turns on its own, " +
            "so it can fire to the side. It rearms on a pad.") with
        {
            Also = "gunship",
            Against = "Tanks and all other vehicles",
            StoppedBy =
            [
                new("pantsirs1", "Carries guns and missiles against helicopters."),
                new("verbateam", "Hides in the trees until the helicopter is close."),
                new("s400", "Fires at it from farther away."),
            ],
            Counterpart = "ka52",
        },
        New("ch47f", "helicopters", "CH-47F Chinook", "Transport helicopter",
            "Carries three squads over rivers and front lines and lands to let them out. If it is shot down, everybody aboard " +
            "is lost.") with
        {
            Also = "landing",
            Use = "Landings behind the front",
            StoppedBy =
            [
                new("pantsirs1", "Covers the places worth landing at."),
                new("verbateam", "Shoots from cover near the landing zone."),
            ],
            Counterpart = "mi8amtsh",
        },
        New("f22", "planes", "F-22A Raptor", "Fighter",
            "A stealth fighter whose missiles reach farther than those of any other jet. It stays hidden until a detector " +
            "covers it, and shows for a moment after each shot. It can't attack the ground.") with
        {
            Also = "jet stealth aircraft",
            Against = "Jets, helicopters and drones",
            StoppedBy =
            [
                new("s400", "Shoots it down once something reveals it."),
                new("su35s", "Takes more hits and carries more missiles."),
            ],
            Needs = "commandcenter",
            NeedsUpgrade = true,
            Counterpart = "su35s",
        },
        New("f35a", "planes", "F-35A Lightning II", "Strike aircraft",
            "A stealth jet that drops two guided bombs and flies home to rearm. Air defense sees it only while a detector " +
            "covers it.") with
        {
            Also = "jet stealth bomber aircraft",
            Against = "Buildings and launchers",
            StoppedBy =
            [
                new("s400", "Shoots it down once something reveals it."),
                new("su35s", "Catches it in the air, where the F-35A has nothing to fire back with."),
            ],
            Needs = "commandcenter",
            NeedsUpgrade = true,
            Counterpart = "su34",
        },
        New("b21", "planes", "B-21 Raider", "Stealth bomber",
            "Flies in from the edge of the map with one nuclear bomb for a strongpoint. It is hidden until just before the " +
            "drop. The support power Carpet Bombing sends it with ordinary bombs.") with
        {
            Also = "jet nuclear tactical strike aircraft",
            Against = "Strongpoints and dug-in troops",
            StoppedBy =
            [
                new("s400", "Can shoot it down just before the drop. Then the strike is lost."),
            ],
            FromLabel = "Sent by",
            From = ["commandcenter"],
            Needs = "commandcenter",
            NeedsUpgrade = true,
            Counterpart = "iskander",
        },
        New("c130j", "planes", "C-130J Super Hercules", "Cargo aircraft",
            "Flies in from the edge of the map and drops crates on the Supply Drop Zone. The same aircraft drops the " +
            "paratroopers of the support powers.") with
        {
            Also = "transport supplies paratroopers aircraft",
            Use = "Supplies that don't come from a field",
            StoppedBy =
            [
                new("s400", "Shoots it down over the front, and the drop is lost."),
                new("pantsirs1", "Waits under the route."),
            ],
            FromLabel = "Flies to",
            From = ["supplydropzone"],
            CounterpartNote = "No cargo aircraft. Russia gets its extra supplies through the Rail Depot.",
        },
        New("rq7b", "drones", "RQ-7B Shadow", "Recon drone",
            "Circles high over one area, sees far and finds hidden units. It has no weapon.") with
        {
            Also = "uav scout detector",
            Use = "Finding targets for artillery",
            StoppedBy =
            [
                new("ewstation", "Turns the drone back at the edge of its field."),
                new("pantsirs1", "Its guns are made for drones."),
                new("kordteam", "Heavy machine guns reach drones too."),
            ],
            From = ["commandcenter"],
            Counterpart = "orlan10",
        },
    ];
}
