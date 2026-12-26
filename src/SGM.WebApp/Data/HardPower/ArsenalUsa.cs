namespace SGM.WebApp.Data.HardPower;

public static class ArsenalUsa
{
    public static readonly ArsenalEntry[] Entries =
    [
        .. Infantry(), .. Vehicles(), .. Guns(), .. Aircraft(), .. Buildings(), .. Defenses(),
    ];

    private static ArsenalEntry New(string id, string type, string name, string role, string text) =>
        new(id, GameSide.Usa, type, name, role, text);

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
            From = ["usa-barracks"],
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
            From = ["usa-barracks"],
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
            From = ["usa-barracks"],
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
            From = ["usa-barracks"],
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
            From = ["usa-barracks"],
            Counterpart = "kornetteam",
        },
    ];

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
            From = ["vehiclefactory"],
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
            From = ["vehiclefactory"],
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
            From = ["vehiclefactory"],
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
            From = ["vehiclefactory"],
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
            From = ["vehiclefactory"],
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
            From = ["vehiclefactory"],
            Needs = "commandcenter",
            Counterpart = "s400",
        },
    ];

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
            From = ["airfield"],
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
            From = ["airfield"],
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
            From = ["airfield"],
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
            From = ["airfield"],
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

    private static ArsenalEntry[] Buildings() =>
    [
        New("usa-headquarters", "buildings", "Headquarters", "Main base building",
            "Stands when the match begins. It builds the dozers, takes in crates from trucks and raises the limit for the size of " +
            "the army.") with
        {
            Card = "headquarters",
            Also = "hq",
            Use = "Dozers and a larger army",
            Weakness = "With no Headquarters and no dozer left, all buildings of a player show to the enemy.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Counterpart = "russia-headquarters",
        },
        New("powerplant", "buildings", "Power Plant", "Power",
            "Feeds the other buildings. An American base draws more power than a Russian one, so it needs more plants.") with
        {
            Also = "energy generator",
            Use = "Running the base",
            Weakness = "When power runs short, factories slow down, the radar goes blind and Enduring Shield stops.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Upgrade = new("Upgrade", "Extra Generators", "Doubles the power of one plant and makes it harder to destroy."),
            Counterpart = "powerhouse",
        },
        New("logisticscenter", "buildings", "Logistics Center", "Supply drop-off",
            "Builds the supply trucks and takes in their crates. A new one goes up next to every field the trucks work on. Each " +
            "one raises the limit for the size of the army.") with
        {
            Also = "economy income supplies",
            Use = "Income and a larger army",
            Weakness = "It stands where the fields are, often far from the guns of the base.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Counterpart = "supplydepot",
        },
        New("usa-barracks", "buildings", "Barracks", "Infantry production",
            "Trains rifle squads and weapon teams. Bunkers and TOW Positions can be built once it stands.") with
        {
            Card = "barracks",
            Use = "All infantry",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "powerplant",
            Upgrade = new("Research", "AT4", "Arms one rifleman of every Rifle Squad against vehicles."),
            Counterpart = "russia-barracks",
        },
        New("vehiclefactory", "buildings", "Vehicle Factory", "Vehicle production",
            "Builds every ground vehicle. While it has power it also repairs the vehicles parked next to it, those of allies " +
            "too.") with
        {
            Also = "repair",
            Use = "Vehicles, artillery and mobile air defense",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "usa-barracks",
            Counterpart = "tankrepairplant",
        },
        New("radarstation", "buildings", "Radar Station", "Detection radar",
            "Sees a wide area around it and finds hidden units there. Built at the edge of a base, it warns early.") with
        {
            Also = "detector",
            Use = "Early warning",
            Weakness = "Goes blind when power runs short.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "usa-headquarters",
            Counterpart = "ewstation",
        },
        New("commandcenter", "buildings", "Command Center", "Tech building",
            "Opens the way to the Abrams, HIMARS, Patriot, Enduring Shield, Supply Drop Zone and Airfield. It also launches the " +
            "RQ-7B Shadow. A player has one.") with
        {
            Also = "tier drone",
            Use = "Heavy units and drones",
            Weakness = "If it falls, nothing that needs it can be built until it stands again.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "vehiclefactory",
            Upgrade = new("Upgrade", "Strategic Ops Center", "Adds jets, the strike of the B-21 and the Launch Facility."),
            Counterpart = "commandpost",
        },
        New("supplydropzone", "buildings", "Supply Drop Zone", "Supply airdrops",
            "A C-130J drops crates here at regular intervals, even when the fields are empty. A player has one.") with
        {
            Also = "economy income supplies",
            Use = "Income without a field",
            Weakness = "Air defense under the route shoots the aircraft down. Drops pause when power runs short.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "commandcenter",
            Counterpart = "raildepot",
        },
        New("airfield", "buildings", "Airfield", "Aircraft production",
            "Builds helicopters on two pads and jets in two shelters, and rearms them. Jets need the Strategic Ops Center. A " +
            "player has one.") with
        {
            Also = "airport runway",
            Use = "Helicopters and jets",
            Weakness = "Aircraft on the ground can be hit by artillery and tanks.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "commandcenter",
            Counterpart = "armyaviationbase",
        },
        New("launchfacility", "buildings", "Launch Facility", "Strategic missile silo",
            "A silo with a Minuteman III missile. It charges for several minutes, and then the strike can be launched. Every " +
            "player sees the countdown.") with
        {
            Also = "nuclear nuke superweapon",
            Use = "The nuclear strike",
            Weakness = "Once it is destroyed, the countdown is gone.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "commandcenter",
            NeedsUpgrade = true,
            Counterpart = "kronashelter",
        },
    ];

    private static ArsenalEntry[] Defenses() =>
    [
        New("bunker", "defenses", "Bunker", "Machine gun strongpoint",
            "A machine gun on the roof covers the front without a crew. One squad fits inside and fires out of the ports.") with
        {
            Also = "garrison",
            Against = "Infantry and drones",
            StoppedBy =
            [
                new("2s19", "Shells it from far away."),
                new("motorriflesquad", "Comes from behind and throws grenades in."),
            ],
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "usa-barracks",
            Counterpart = "pillbox",
        },
        New("towposition", "defenses", "TOW Position", "Anti-tank position",
            "A missile launcher behind walls of earth and wire. It covers the ground in front of it and never fires at infantry.") with
        {
            Also = "atgm",
            Against = "Vehicles that come from the front",
            StoppedBy =
            [
                new("motorriflesquad", "Walks up to it without being shot at."),
                new("ka52", "Fires from farther away."),
            ],
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "usa-barracks",
            Counterpart = "dugintank",
        },
        New("enduringshield", "defenses", "Enduring Shield", "Base air defense",
            "Shoots down shells, rockets and missiles before they reach the base. It keeps its last missiles back for " +
            "helicopters and drones.") with
        {
            Also = "aa anti-air interceptor",
            Against = "Shells, rockets, missiles, helicopters and drones",
            StoppedBy =
            [
                new("2s19", "A long barrage empties the launcher."),
                new("t90m", "The launcher can't fire at the ground."),
            ],
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Needs = "commandcenter",
            Counterpart = "zu23",
        },
        New("twall", "defenses", "T-Wall", "Wall",
            "Concrete slabs along a line drawn on the ground, bends included. Four pieces in a row can become a gate.") with
        {
            Use = "Keeping vehicles and infantry out",
            Weakness = "It lets shots through.",
            FromLabel = "Built by",
            From = ["usa-dozer"],
            Counterpart = "concretewall",
        },
        New("usa-gate", "defenses", "Gate", "Wall gate",
            "Takes the place of four pieces of wall. It opens for friends who want to pass and shuts before an enemy.") with
        {
            Card = "gate",
            Use = "A way through the wall",
            FromLabel = "Built from",
            From = ["twall"],
            Counterpart = "russia-gate",
        },
    ];
}
