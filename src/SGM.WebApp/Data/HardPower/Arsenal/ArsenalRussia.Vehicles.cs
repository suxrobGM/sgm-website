namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalRussia
{
    private static ArsenalEntry[] Vehicles() =>
    [
        New("tigrm", "vehicles", "Tigr-M", "Scout car",
            "Finds hidden units that are close and carries one squad. Russia has no radar, so this car and the drones do the " +
            "scouting.") with
        {
            Also = "car transport detector",
            Against = "Supply trucks, mortars and other targets behind the front",
            StoppedBy =
            [
                new("m2a3", "Has the bigger gun and the thicker armor."),
                new("atteam", "One Javelin does heavy damage to a car."),
            ],
        },
        New("bmp3", "vehicles", "BMP-3", "Infantry fighting vehicle",
            "Carries one squad and has two guns in one turret, a large one and a fast one. It covers the squad after it has " +
            "climbed out.") with
        {
            Also = "ifv apc transport",
            Against = "Infantry, light vehicles and drones",
            StoppedBy =
            [
                new("m1a2", "A tank wins against a lighter vehicle."),
                new("ah64e", "Attacks from the air, out of reach of the guns."),
            ],
        },
        New("t90m", "vehicles", "T-90M", "Main battle tank",
            "The main tank of the army. Its front takes hits that destroy other tanks, and its smoke breaks the lock of guided " +
            "missiles. It is slow, and the sides and the rear are weaker.") with
        {
            Also = "armor",
            Against = "Vehicles of every kind",
            StoppedBy =
            [
                new("atteam", "The Javelin comes down from above."),
                new("ah64e", "Attacks from the air, out of reach of the gun."),
            ],
            Needs = "commandpost",
        },
        New("russia-dozer", "vehicles", "Dozer", "Builder",
            "Puts up every building of the base. Several dozers finish a site sooner. They also repair bridges and drive " +
            "barriers flat.") with
        {
            Card = "excavator",
            Also = "engineer excavator",
            Use = "Building the base and its walls",
            Weakness = "It has no weapon. A player who has lost the Headquarters and the last dozer can't build again.",
            From = ["russia-headquarters"],
        },
        New("russia-truck", "vehicles", "Supply Truck", "Crate transport",
            "Loads crates at a supply field and brings them to a Supply Depot or the Headquarters. Trucks sent to one field " +
            "share its piles between them.") with
        {
            Card = "kamaz4350",
            Also = "economy income",
            Use = "Income",
            Weakness = "Slow and without a weapon. A scout car can hunt it down.",
            From = ["supplydepot"],
        },
    ];

    private static ArsenalEntry[] Guns() =>
    [
        New("2s19", "artillery", "2S19 Msta-S", "Self-propelled artillery",
            "A howitzer on tracks. It shells whatever its own side can see, from far behind the front and over everything in " +
            "between. When the scout is gone, it has no target.") with
        {
            Also = "howitzer gun",
            Against = "Bunkers, launchers and teams that have set up",
            StoppedBy =
            [
                new("m142", "Reaches farther, and drives off after it has fired."),
                new("f35a", "Bombs it behind its own front."),
                new("jltv", "Drives around the front and spots it for others."),
            ],
            Needs = "commandpost",
        },
        New("iskander", "artillery", "Iskander-M", "Tactical missile launcher",
            "Fires one nuclear missile at a chosen point and then reloads for several minutes. A player has one. A lobby can " +
            "turn nuclear strikes off.") with
        {
            Card = "iskander9p78",
            Also = "nuclear nuke launcher ballistic",
            Against = "Strongpoints and dug-in troops",
            StoppedBy =
            [
                new("m903", "Shoots the missile down in flight."),
                new("f35a", "Bombs the launcher while it reloads."),
            ],
            Needs = "commandpost",
            NeedsUpgrade = true,
        },
        New("pantsirs1", "air-defense", "Pantsir-S1", "Mobile air defense",
            "Moves with the front. Its missiles are for helicopters at a distance, its fast guns for drones that come close.") with
        {
            Also = "shorad aa anti-air sam",
            Against = "Helicopters and drones, and jets that come close",
            StoppedBy =
            [
                new("m1a2", "The Pantsir-S1 falls quickly to a tank."),
                new("m142", "Its rockets reach it from far behind the front."),
            ],
        },
        New("s400", "air-defense", "S-400", "Long-range air defense",
            "Shoots down aircraft from farther away than any other launcher. It raises its tubes to fire and lowers them to " +
            "drive, so it stays behind the front.") with
        {
            Also = "sam aa anti-air",
            Against = "Jets and helicopters",
            StoppedBy =
            [
                new("m142", "Its rockets reach it once something has found it."),
                new("m1a2", "The S-400 can't fire at the ground."),
            ],
            Needs = "commandpost",
        },
    ];
}
