namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalRussia
{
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
        },
        New("powerhouse", "buildings", "Power House", "Power",
            "Feeds the other buildings. A Russian base draws less power than an American one.") with
        {
            Also = "energy generator plant",
            Use = "Running the base",
            Weakness = "When power runs short, factories slow down, and the Rail Depot and the EW Station stop.",
            Upgrade = new("Upgrade", "Second Power Unit", "Doubles the power of one plant and makes it harder to destroy."),
        },
        New("supplydepot", "buildings", "Supply Depot", "Supply drop-off",
            "Builds the supply trucks and takes in their crates. Each depot also holds a reserve that is paid out slowly, so a " +
            "raid on the trucks does less harm. Each one raises the limit for the size of the army.") with
        {
            Also = "economy income supplies",
            Use = "Income and a larger army",
            Weakness = "The reserve runs out. The stacks of crates outside show how much is left.",
        },
        New("russia-barracks", "buildings", "Barracks", "Infantry production",
            "Trains motor rifle squads and weapon teams. Pillboxes and dug-in tanks can be built once it stands.") with
        {
            Card = "barracks",
            Use = "All infantry",
            Needs = "powerhouse",
            Upgrade = new("Research", "RPG-7", "Arms one rifleman of every Motor Rifle Squad against vehicles."),
        },
        New("tankrepairplant", "buildings", "Tank Repair Plant", "Vehicle production",
            "Builds every ground vehicle. While it has power it also repairs the vehicles parked next to it, those of allies " +
            "too.") with
        {
            Also = "factory",
            Use = "Vehicles, artillery and mobile air defense",
            Needs = "russia-barracks",
        },
        New("ewstation", "buildings", "EW Station", "Electronic warfare",
            "Jams the ground around it. Enemy guided weapons do less damage there and enemy drones turn back or crash. The " +
            "army inside disappears from enemy minimaps.") with
        {
            Also = "jamming jammer electronic",
            Use = "Protection from guided weapons and drones",
            Weakness = "It gives its own place away on every enemy minimap, and weapons without guidance ignore it.",
            Needs = "russia-headquarters",
        },
        New("commandpost", "buildings", "Command Post", "Tech building",
            "Opens the way to the T-90M, Msta-S, S-400, ZU-23-2, Rail Depot and Army Aviation Base. It also launches the " +
            "Orlan-10 and the Lancet. A player has one.") with
        {
            Also = "tier drone",
            Use = "Heavy units and drones",
            Weakness = "If it falls, nothing that needs it can be built until it stands again.",
            Needs = "tankrepairplant",
            Upgrade = new("Upgrade", "Strategic Command Post", "Adds jets, the Iskander-M and the Krona Shelter."),
        },
        New("raildepot", "buildings", "Rail Depot", "Reserve resupply",
            "Slowly fills up the reserve of every Supply Depot. A player has one.") with
        {
            Also = "economy income supplies train",
            Use = "Income without a field",
            Weakness = "Large, expensive and worth a raid.",
            Needs = "commandpost",
        },
        New("armyaviationbase", "buildings", "Army Aviation Base", "Aircraft production",
            "Builds helicopters on two pads and jets in two hangars, and rearms them. Jets need the Strategic Command Post. A " +
            "player has one.") with
        {
            Also = "airfield airport runway",
            Use = "Helicopters and jets",
            Weakness = "Aircraft on the ground can be hit by artillery and tanks.",
            Needs = "commandpost",
        },
        New("kronashelter", "buildings", "Krona Shelter", "Strategic missile shelter",
            "A steel shelter between banks of earth with a Yars missile inside. It charges for several minutes, and then the " +
            "roof slides open for the launch. Every player sees the countdown.") with
        {
            Also = "nuclear nuke superweapon",
            Use = "The nuclear strike",
            Weakness = "Once it is destroyed, the countdown is gone.",
            Needs = "commandpost",
            NeedsUpgrade = true,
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
            Needs = "russia-barracks",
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
            Needs = "russia-barracks",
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
            Needs = "commandpost",
        },
        New("concretewall", "defenses", "Concrete Wall", "Wall",
            "Concrete slabs along a line drawn on the ground, bends included. Four pieces in a row can become a gate.") with
        {
            Use = "Keeping vehicles and infantry out",
            Weakness = "It lets shots through.",
        },
        New("russia-gate", "defenses", "Gate", "Wall gate",
            "Takes the place of four pieces of wall. It opens for friends who want to pass and shuts before an enemy.") with
        {
            Card = "gate",
            Use = "A way through the wall",
            FromLabel = "Built from",
            From = ["concretewall"],
        },
    ];
}
