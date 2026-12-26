namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalUsa
{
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
            Counterpart = "russia-headquarters",
        },
        New("powerplant", "buildings", "Power Plant", "Power",
            "Feeds the other buildings. An American base draws more power than a Russian one, so it needs more plants.") with
        {
            Also = "energy generator",
            Use = "Running the base",
            Weakness = "When power runs short, factories slow down, the radar goes blind and Enduring Shield stops.",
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
            Counterpart = "supplydepot",
        },
        New("usa-barracks", "buildings", "Barracks", "Infantry production",
            "Trains rifle squads and weapon teams. Bunkers and TOW Positions can be built once it stands.") with
        {
            Card = "barracks",
            Use = "All infantry",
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
            Needs = "usa-barracks",
            Counterpart = "tankrepairplant",
        },
        New("radarstation", "buildings", "Radar Station", "Detection radar",
            "Sees a wide area around it and finds hidden units there. Built at the edge of a base, it warns early.") with
        {
            Also = "detector",
            Use = "Early warning",
            Weakness = "Goes blind when power runs short.",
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
            Needs = "commandcenter",
            Counterpart = "zu23",
        },
        New("twall", "defenses", "T-Wall", "Wall",
            "Concrete slabs along a line drawn on the ground, bends included. Four pieces in a row can become a gate.") with
        {
            Use = "Keeping vehicles and infantry out",
            Weakness = "It lets shots through.",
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
