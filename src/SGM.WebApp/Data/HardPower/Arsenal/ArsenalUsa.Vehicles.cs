namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalUsa
{
    private static ArsenalEntry[] Vehicles() =>
    [
        New("jltv", "vehicles", "JLTV", "Scout car",
            "The fastest vehicle on the ground. It sees far, finds hidden units that are close and carries one squad.") with
        {
            Also = "car transport detector",
            Against = "Supply trucks, mortars and other targets behind the front",
            StoppedBy =
            [
                new("bmp3", "Has the bigger gun and the thicker armor."),
                new("rpgteam", "Waits next to the road."),
            ],
            Counterpart = "tigrm",
        },
        New("m2a3", "vehicles", "M2A3 Bradley", "Infantry fighting vehicle",
            "Brings one squad to the front and stays to fight. The cannon is for infantry and light vehicles, the guided " +
            "missiles are for tanks.") with
        {
            Also = "ifv apc transport",
            Against = "Infantry, light vehicles and drones",
            StoppedBy =
            [
                new("t90m", "A tank wins against a lighter vehicle."),
                new("kornetteam", "One of its missiles does heavy damage."),
            ],
            Counterpart = "bmp3",
        },
        New("m1a2", "vehicles", "M1A2 Abrams", "Main battle tank",
            "The main tank of the army. Its smoke hides it and breaks the lock of guided missiles. The armor is weaker on the " +
            "sides and the rear.") with
        {
            Also = "armor",
            Against = "Vehicles of every kind",
            StoppedBy =
            [
                new("kornetteam", "The missile reaches farther than the gun of a tank."),
                new("ka52", "Attacks from the air, out of reach of the gun."),
            ],
            Needs = "commandcenter",
            Counterpart = "t90m",
        },
        New("usa-dozer", "vehicles", "Dozer", "Builder",
            "Puts up every building of the base. Several dozers finish a site sooner. They also repair bridges and drive " +
            "barriers flat.") with
        {
            Card = "hmee",
            Also = "engineer hmee",
            Use = "Building the base and its walls",
            Weakness = "It has no weapon. A player who has lost the Headquarters and the last dozer can't build again.",
            From = ["usa-headquarters"],
            Counterpart = "russia-dozer",
        },
        New("usa-truck", "vehicles", "Supply Truck", "Crate transport",
            "Loads crates at a supply field and brings them to a Logistics Center or the Headquarters. Trucks sent to one field " +
            "share its piles between them.") with
        {
            Card = "m1078",
            Also = "economy income",
            Use = "Income",
            Weakness = "Slow and without a weapon. A scout car can hunt it down.",
            From = ["logisticscenter"],
            Counterpart = "russia-truck",
        },
    ];

    private static ArsenalEntry[] Guns() =>
    [
        New("m142", "artillery", "M142 HIMARS", "Rocket artillery",
            "Fires all its rockets at one piece of ground, seen or not, and drives off before the answer arrives. It sees " +
            "almost nothing itself, so a scout or a drone has to find the target.") with
        {
            Also = "mlrs launcher",
            Against = "Artillery, air defense and dug-in troops",
            StoppedBy =
            [
                new("lancet", "Finds the launcher far behind the front."),
                new("tigrm", "Drives around the front and catches it alone."),
                new("zu23", "Shoots some of the rockets down."),
            ],
            Needs = "commandcenter",
            Counterpart = "2s19",
        },
        New("mshorad", "air-defense", "M-SHORAD", "Short-range air defense",
            "Drives with the tanks and keeps helicopters and drones away from them. It has a gun and missiles.") with
        {
            Also = "shorad aa anti-air sam",
            Against = "Helicopters and drones, and jets that come close",
            StoppedBy =
            [
                new("t90m", "The M-SHORAD has little armor against the gun of a tank."),
                new("kornetteam", "Hits it from beyond the reach of its gun."),
            ],
            Counterpart = "pantsirs1",
        },
        New("m903", "air-defense", "MIM-104 Patriot", "Long-range air defense",
            "Shoots down aircraft from far away, and also the missile of an Iskander-M. The launcher has to set up before it " +
            "fires and pack up before it drives.") with
        {
            Also = "sam aa anti-air",
            Against = "Jets, helicopters and the Iskander-M",
            StoppedBy =
            [
                new("lancet", "Flies too low for the Patriot."),
                new("t90m", "The Patriot can't fire at the ground."),
            ],
            Needs = "commandcenter",
            Counterpart = "s400",
        },
    ];
}
