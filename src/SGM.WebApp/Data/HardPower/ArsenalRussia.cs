namespace SGM.WebApp.Data.HardPower;

public static class ArsenalRussia
{
    public static readonly ArsenalEntry[] Entries =
    [
        .. Infantry(), .. Vehicles(), .. Guns(), .. Aircraft(), .. Buildings(), .. Defenses(),
    ];

    private static ArsenalEntry New(string id, string type, string name, string role, string text) =>
        new(id, GameSide.Russia, type, name, role, text);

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
            From = ["russia-barracks"],
            Counterpart = "riflesquad",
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
            From = ["russia-barracks"],
            Counterpart = "atteam",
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
            From = ["russia-barracks"],
            Counterpart = "m240bteam",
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
            From = ["russia-barracks"],
            Counterpart = "m252team",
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
            From = ["russia-barracks"],
            Counterpart = "towteam",
        },
        New("verbateam", "infantry", "Verba Team", "Anti-air infantry",
            "Fires missiles from the shoulder at helicopters and drones. It hides well, rides in a transport and walks with " +
            "the front.") with
        {
            Also = "manpads aa anti-air soldiers",
            Against = "Helicopters and drones",
            StoppedBy =
            [
                new("riflesquad", "The team has only its rifles against soldiers."),
                new("m2a3", "Its cannon is made for infantry."),
            ],
            From = ["russia-barracks"],
            Counterpart = "mshorad",
        },
    ];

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
            From = ["tankrepairplant"],
            Counterpart = "jltv",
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
            From = ["tankrepairplant"],
            Counterpart = "m2a3",
        },
        New("t90m", "vehicles", "T-90M", "Main battle tank",
            "The main tank of the army. Its front takes hits that stop other tanks, and its smoke breaks the lock of guided " +
            "missiles. It is slow, and the sides and the rear are weaker.") with
        {
            Also = "armor",
            Against = "Vehicles of every kind",
            StoppedBy =
            [
                new("atteam", "The Javelin comes down from above."),
                new("ah64e", "Attacks from the air, out of reach of the gun."),
            ],
            From = ["tankrepairplant"],
            Needs = "commandpost",
            Counterpart = "m1a2",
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
            Counterpart = "usa-dozer",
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
            Counterpart = "usa-truck",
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
            From = ["tankrepairplant"],
            Needs = "commandpost",
            Counterpart = "m142",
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
            From = ["tankrepairplant"],
            Needs = "commandpost",
            NeedsUpgrade = true,
            Counterpart = "b21",
        },
        New("pantsirs1", "air-defense", "Pantsir-S1", "Mobile air defense",
            "Moves with the front. Its missiles are for helicopters at a distance, its fast guns for drones that come close.") with
        {
            Also = "shorad aa anti-air sam",
            Against = "Helicopters and drones",
            StoppedBy =
            [
                new("m1a2", "The Pantsir-S1 falls quickly to a tank."),
                new("m142", "Its rockets reach it from far behind the front."),
            ],
            From = ["tankrepairplant"],
            Counterpart = "mshorad",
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
            From = ["tankrepairplant"],
            Needs = "commandpost",
            Counterpart = "m903",
        },
    ];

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
                new("m903", "Reaches it first."),
            ],
            From = ["armyaviationbase"],
            Counterpart = "ah64e",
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
            From = ["armyaviationbase"],
            Counterpart = "ch47f",
        },
        New("su35s", "planes", "Su-35S", "Fighter",
            "Takes more hits than the Raptor and carries six missiles. It patrols where it is sent and lands to rearm. It " +
            "can't attack the ground.") with
        {
            Also = "jet aircraft",
            Against = "Jets, helicopters and drones",
            StoppedBy =
            [
                new("f22", "Fires first and stays hidden while it does."),
                new("m903", "Covers its own base from far away."),
            ],
            From = ["armyaviationbase"],
            Needs = "commandpost",
            NeedsUpgrade = true,
            Counterpart = "f22",
        },
        New("su34", "planes", "Su-34", "Strike aircraft",
            "Lets four glide bombs go from a distance and spreads them over an area, then lands to rearm. It has no stealth, " +
            "so it can be seen coming.") with
        {
            Also = "jet bomber aircraft",
            Against = "Bases and artillery",
            StoppedBy =
            [
                new("m903", "Shoots at it for the whole way in."),
                new("f22", "Meets it before the bombs are gone."),
            ],
            From = ["armyaviationbase"],
            Needs = "commandpost",
            NeedsUpgrade = true,
            Counterpart = "f35a",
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
            Counterpart = "rq7b",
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

    private static ArsenalEntry[] Buildings() =>
    [
        New("russia-headquarters", "buildings", "Headquarters", "Main base building",
            "Stands when the match begins. It builds the dozers, takes in crates from trucks and raises the limit for the size of " +
            "the army.") with
        {
            Card = "headquarters",
            Also = "hq",
            Use = "Dozers and a larger army",
            Weakness = "With no Headquarters and no dozer left, all buildings of a player show to the enemy.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Counterpart = "usa-headquarters",
        },
        New("powerhouse", "buildings", "Power House", "Power",
            "Feeds the other buildings. A Russian base draws less power than an American one.") with
        {
            Also = "energy generator plant",
            Use = "Running the base",
            Weakness = "When power runs short, factories slow down and the EW Station stops jamming.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Upgrade = new("Upgrade", "Second Power Unit", "Doubles the power of one plant and makes it harder to destroy.", "russia/powerhouseupgrade"),
            Counterpart = "powerplant",
        },
        New("supplydepot", "buildings", "Supply Depot", "Supply drop-off",
            "Builds the supply trucks and takes in their crates. Each depot also holds a reserve that is paid out slowly, so a " +
            "raid on the trucks does less harm. Each one raises the limit for the size of the army.") with
        {
            Also = "economy income supplies",
            Use = "Income and a larger army",
            Weakness = "The reserve runs out. The stacks of crates outside show how much is left.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Counterpart = "logisticscenter",
        },
        New("russia-barracks", "buildings", "Barracks", "Infantry production",
            "Trains motor rifle squads and weapon teams. Pillboxes and dug-in tanks can be built once it stands.") with
        {
            Card = "barracks",
            Use = "All infantry",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "powerhouse",
            Upgrade = new("Research", "RPG-7", "Arms one rifleman of every Motor Rifle Squad against vehicles.", "russia/rpg7"),
            Counterpart = "usa-barracks",
        },
        New("tankrepairplant", "buildings", "Tank Repair Plant", "Vehicle production",
            "Builds every ground vehicle. While it has power it also repairs the vehicles parked next to it, those of allies " +
            "too.") with
        {
            Also = "factory",
            Use = "Vehicles, artillery and mobile air defense",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "russia-barracks",
            Counterpart = "vehiclefactory",
        },
        New("ewstation", "buildings", "EW Station", "Electronic warfare",
            "Jams the ground around it. Enemy guided weapons do less damage there and enemy drones turn back or crash. The " +
            "army inside disappears from enemy minimaps.") with
        {
            Also = "jamming jammer electronic",
            Use = "Protection from guided weapons and drones",
            Weakness = "It gives its own place away on every enemy minimap, and weapons without guidance ignore it.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "russia-headquarters",
            Counterpart = "radarstation",
        },
        New("commandpost", "buildings", "Command Post", "Tech building",
            "Opens the way to the T-90M, Msta-S, S-400, ZU-23-2, Rail Depot and Army Aviation Base. It also launches the " +
            "Orlan-10 and the Lancet. A player has one.") with
        {
            Also = "tier drone",
            Use = "Heavy units and drones",
            Weakness = "If it falls, nothing that needs it can be built until it stands again.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "tankrepairplant",
            Upgrade = new("Upgrade", "Strategic Command Post", "Adds jets, the Iskander-M and the Krona Shelter.", "russia/commandpostupgrade"),
            Counterpart = "commandcenter",
        },
        New("raildepot", "buildings", "Rail Depot", "Reserve resupply",
            "Trains bring supplies here, and they fill up the reserve of every Supply Depot. A player has one.") with
        {
            Also = "economy income supplies train",
            Use = "Income without a field",
            Weakness = "Large, expensive and worth a raid.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "commandpost",
            Counterpart = "supplydropzone",
        },
        New("armyaviationbase", "buildings", "Army Aviation Base", "Aircraft production",
            "Builds helicopters on two pads and jets in two hangars, and rearms them. Jets need the Strategic Command Post. A " +
            "player has one.") with
        {
            Also = "airfield airport runway",
            Use = "Helicopters and jets",
            Weakness = "Aircraft on the ground can be hit by artillery and tanks.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "commandpost",
            Counterpart = "airfield",
        },
        New("kronashelter", "buildings", "Krona Shelter", "Strategic missile shelter",
            "A steel shelter between banks of earth with a Yars missile inside. It charges for several minutes, and then the " +
            "roof slides open for the launch. Every player sees the countdown.") with
        {
            Also = "nuclear nuke superweapon",
            Use = "The nuclear strike",
            Weakness = "Once it is destroyed, the countdown is gone.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "commandpost",
            NeedsUpgrade = true,
            Counterpart = "launchfacility",
        },
    ];

    private static ArsenalEntry[] Defenses() =>
    [
        New("pillbox", "defenses", "Pillbox", "Machine gun strongpoint",
            "Concrete with earth banked against it and a Kord on the roof, which covers the front. One squad fits inside and " +
            "fires out of the ports.") with
        {
            Also = "garrison bunker",
            Against = "Infantry and drones",
            StoppedBy =
            [
                new("m142", "Its rockets come from far away."),
                new("riflesquad", "Comes from behind and throws grenades in."),
            ],
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "russia-barracks",
            Counterpart = "bunker",
        },
        New("dugintank", "defenses", "Dug-in Tank", "Anti-tank position",
            "An older tank in a pit, with only the turret above the ground. The gun turns all the way around, but the tank " +
            "can't leave.") with
        {
            Also = "t-72",
            Against = "Vehicles that come from the front",
            StoppedBy =
            [
                new("atteam", "The Javelin comes down from above."),
                new("ah64e", "Fires from farther away."),
            ],
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "russia-barracks",
            Counterpart = "towposition",
        },
        New("zu23", "defenses", "ZU-23-2", "Base air defense",
            "Two fast guns behind a bank of earth. They fire at drones, helicopters, soldiers and also at shells on their way " +
            "in. They need no power.") with
        {
            Also = "aa anti-air flak",
            Against = "Drones, helicopters and infantry",
            StoppedBy =
            [
                new("m1a2", "The guns do nothing to its armor."),
                new("m252team", "Reaches the guns from cover."),
            ],
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Needs = "commandpost",
            Counterpart = "enduringshield",
        },
        New("concretewall", "defenses", "Concrete Wall", "Wall",
            "Concrete slabs along a line drawn on the ground, bends included. Four pieces in a row can become a gate.") with
        {
            Use = "Keeping vehicles and infantry out",
            Weakness = "It lets shots through.",
            FromLabel = "Built by",
            From = ["russia-dozer"],
            Counterpart = "twall",
        },
        New("russia-gate", "defenses", "Gate", "Wall gate",
            "Takes the place of four pieces of wall. It opens for friends who want to pass and shuts before an enemy.") with
        {
            Card = "gate",
            Use = "A way through the wall",
            FromLabel = "Built from",
            From = ["concretewall"],
            Counterpart = "usa-gate",
        },
    ];
}
