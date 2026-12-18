namespace SGM.WebApp.Data;

public sealed record GameSystem
{
    public required string Title { get; init; }
    public required string Text { get; init; }

    /// <summary>Path under wwwroot.</summary>
    public required string Image { get; init; }
    public required string Caption { get; init; }
}

public sealed record GameFaction
{
    public required string Name { get; init; }
    public required string Plan { get; init; }

    /// <summary>Path under wwwroot of the faction's flag.</summary>
    public required string Flag { get; init; }

    /// <summary>Null for a faction that isn't playable yet.</summary>
    public GameFactionDetail? Detail { get; init; }
}

/// <summary>What the page says about a playable faction beyond its plan.</summary>
public sealed record GameFactionDetail
{
    public required string Image { get; init; }
    public required string Strength { get; init; }
    public required string Weakness { get; init; }
    public required string Coming { get; init; }
}

public sealed record GameUnit
{
    public required string Name { get; init; }
    public required string Role { get; init; }
    public required string Text { get; init; }

    /// <summary>Path under wwwroot of the unit's studio card, the icon the game shows.</summary>
    public required string Image { get; init; }
}

public sealed record GameShot
{
    public required string Image { get; init; }
    public required string Caption { get; init; }
}

public sealed record GameVideo
{
    public required string Title { get; init; }
    public required string Video { get; init; }
    public required string Poster { get; init; }
    public required string MusicCredit { get; init; }
}

public sealed record GameMilestone
{
    public required string Name { get; init; }
    public required string Goal { get; init; }

    public required MilestoneState State { get; init; }
}

public enum MilestoneState
{
    Done,
    Now,
    Next,
}

public sealed record GameLink
{
    public required string Label { get; init; }
    public required string Icon { get; init; }

    /// <summary>Null until the channel opens; the page shows "Soon" instead of a link.</summary>
    public string? Url { get; init; }
}

/// <summary>Copy for the Hard Power marketing page at /hardpower.</summary>
public static class HardPowerData
{
    public const string Title = "Hard Power | Modern warfare RTS by Volty Games";

    public const string Description =
        "Hard Power is a modern warfare real-time strategy game for PC, built to look real, with base building " +
        "and multiplayer from 1v1 to 4v4 and free-for-all. Play as the United States or Russia. In development.";

    public const string Tagline = "Modern warfare real-time strategy";

    public const string Pitch =
        "Build a base, protect your supply trucks and command tanks, infantry, artillery and helicopters as the " +
        "United States or Russia, on battlefields built to look real. Play 1v1 to 4v4 or free-for-all, online or " +
        "against AI bots.";

    public static readonly GameSystem[] Systems =
    [
        new()
        {
            Title = "Base building",
            Text = "Trucks carry crates from supply fields to your base, and that supply pays for everything. Power " +
                   "plants run the factories, radar and defenses. If you run short of power, production drops to half " +
                   "speed and powered defenses shut down.",
            Image = "images/hardpower/base-building.webp",
            Caption = "A US base with a vehicle factory, from the match camera",
        },
        new()
        {
            Title = "Blind-fire artillery",
            Text = "The M142 HIMARS fires a full pod of rockets at any ground in range, even in the fog of war. It sees " +
                   "almost nothing by itself, so it depends on scouts and observation posts to find targets.",
            Image = "images/hardpower/himars-battery.webp",
            Caption = "Three HIMARS launchers firing",
        },
        new()
        {
            Title = "Destructible cover",
            Text = "Squads garrison houses, and each soldier fires from a window and covers the ground in front of it. " +
                   "Explosives blow holes in the walls and can start a fire that spreads through the house and drives " +
                   "the squad out.",
            Image = "images/hardpower/road-firefight.webp",
            Caption = "A US rifle squad in a firefight on a road",
        },
        new()
        {
            Title = "Dynamic front lines",
            Text = "The minimap draws a front line between the two sides from the units and buildings your team has " +
                   "spotted. Infantry and buildings move the line the most. Tanks count for less, and aircraft don't " +
                   "count.",
            Image = "images/hardpower/tank-battle.webp",
            Caption = "A tank battle, with the front line on the minimap",
        },
        new()
        {
            Title = "No dice rolls",
            Text = "There is no hit chance and no random damage. Shells land where they were aimed, so a moving unit " +
                   "can dodge one, and tanks and infantry fighting vehicles are weaker at the sides and rear.",
            Image = "images/hardpower/t90-platoon.webp",
            Caption = "A platoon of T-90M tanks",
        },
        new()
        {
            Title = "Built to look real",
            Text = "Most RTS games are stylized. Hard Power has true-scale vehicles in real camouflage, buildings that " +
                   "crumble and burn, fields torn up by craters and wrecks, and weather from clear skies to snow and " +
                   "night.",
            Image = "images/hardpower/abrams-dawn.webp",
            Caption = "Abrams tanks fire at first light",
        },
    ];

    public static readonly GameFaction[] Factions =
    [
        new()
        {
            Name = "United States",
            Flag = "images/hardpower/icons/flag-usa.webp",
            Plan = "Long range, good vision and strong air power. Units are expensive and armies are small.",
            Detail = new()
            {
                Image = "images/hardpower/abrams-platoon.webp",
                Strength = "HIMARS, Patriot, Apache, long vision",
                Weakness = "High unit cost, few infantry, high power use",
                Coming = "Forward observers with laser designators",
            },
        },
        new()
        {
            Name = "Russia",
            Flag = "images/hardpower/icons/flag-russia.webp",
            Plan = "Heavy armor backed by artillery and electronic warfare. Slow, and strongest at close and medium range.",
            Detail = new()
            {
                Image = "images/hardpower/russian-base.webp",
                Strength = "T-90M, 2S19 howitzer, Iskander-M, radar jamming",
                Weakness = "Slow units, shorter vision, weak against flanking",
                Coming = "Reactive armor and anti-drone jamming",
            },
        },
        new()
        {
            Name = "China",
            Flag = "images/hardpower/icons/flag-china.webp",
            Plan = "Fast production. Units near a network node gain range and rate of fire.",
        },
        new()
        {
            Name = "Ukraine",
            Flag = "images/hardpower/icons/flag-ukraine.webp",
            Plan = "Drones, trenches and foreign equipment called in during the match.",
        },
        new()
        {
            Name = "Iran",
            Flag = "images/hardpower/icons/flag-iran.webp",
            Plan = "Ballistic missiles, one-way drones and hidden launch sites.",
        },
        new()
        {
            Name = "North Korea",
            Flag = "images/hardpower/icons/flag-northkorea.webp",
            Plan = "Mass infantry, artillery, bunkers and tunnels.",
        },
    ];

    public static readonly GameUnit[] Units =
    [
        new()
        {
            Name = "M1A2 Abrams", Role = "Main battle tank", Image = "images/hardpower/units/m1a2.webp",
            Text = "120 mm cannon. Can lay a smoke screen.",
        },
        new()
        {
            Name = "M2A3 Bradley", Role = "Infantry fighting vehicle", Image = "images/hardpower/units/m2a3.webp",
            Text = "25 mm autocannon for use against infantry and light vehicles.",
        },
        new()
        {
            Name = "M142 HIMARS", Role = "Rocket artillery", Image = "images/hardpower/units/himars.webp",
            Text = "Fires a pod of rockets at a chosen area, even in the fog of war.",
        },
        new()
        {
            Name = "Patriot", Role = "Long-range air defense", Image = "images/hardpower/units/patriot.webp",
            Text = "Shoots down aircraft and missiles. Must deploy before firing.",
        },
        new()
        {
            Name = "AH-64E Apache", Role = "Attack helicopter", Image = "images/hardpower/units/ah64e.webp",
            Text = "Carries Hellfire missiles for use against tanks.",
        },
        new()
        {
            Name = "M-SHORAD", Role = "Short-range air defense", Image = "images/hardpower/units/mshorad.webp",
            Text = "Protects advancing units from helicopters.",
        },
        new()
        {
            Name = "Rifle Squad", Role = "Infantry", Image = "images/hardpower/units/rifle-squad.webp",
            Text = "Captures points, occupies buildings and digs trenches.",
        },
        new()
        {
            Name = "JLTV", Role = "Scout vehicle", Image = "images/hardpower/units/jltv.webp",
            Text = "Sees far ahead of the army and carries one squad.",
        },
        new()
        {
            Name = "Iskander-M", Role = "Missile launcher", Image = "images/hardpower/units/iskander.webp",
            Text = "Fires a tactical nuclear missile. Limited to one per player.",
        },
        new()
        {
            Name = "Motor Rifle Squad", Role = "Infantry", Image = "images/hardpower/units/motor-rifle-squad.webp",
            Text = "Captures points, occupies buildings and digs trenches.",
        },
        new()
        {
            Name = "Kornet Team", Role = "Anti-tank missile team", Image = "images/hardpower/units/kornet.webp",
            Text = "Guided missile that outranges any tank gun.",
        },
        new()
        {
            Name = "Dug-in Tank", Role = "Anti-tank defense", Image = "images/hardpower/units/dug-in-tank.webp",
            Text = "A T-72 in a fixed position, protected by an earth berm.",
        },
    ];

    public static readonly GameVideo[] Videos =
    [
        new()
        {
            Title = "Firepower",
            Video = "video/hardpower-firepower-trailer.mp4",
            Poster = "images/hardpower/poster-firepower-trailer.webp",
            MusicCredit = "\"Juggernaut\" by Scott Buckley (scottbuckley.com.au), CC BY 4.0",
        },
        new()
        {
            Title = "Strategic strike",
            Video = "video/hardpower-strategic-strike.mp4",
            Poster = "images/hardpower/poster-strategic-strike.webp",
            MusicCredit = "\"Red\" by Scott Buckley (scottbuckley.com.au), CC BY 4.0",
        },
    ];

    public static readonly GameShot[] Shots =
    [
        new() { Image = "images/hardpower/himars-battery.webp", Caption = "A HIMARS battery opens fire" },
        new() { Image = "images/hardpower/abrams-dawn.webp", Caption = "Abrams tanks fire at first light" },
        new() { Image = "images/hardpower/apaches.webp", Caption = "Apaches cross the front line after rain" },
        new() { Image = "images/hardpower/rocket-impact.webp", Caption = "Rockets land on dug-in armor" },
        new() { Image = "images/hardpower/road-firefight.webp", Caption = "Rifle squads hold a road" },
        new() { Image = "images/hardpower/strike-aftermath.webp", Caption = "The aftermath of a strategic strike" },
        new() { Image = "images/hardpower/tank-battle.webp", Caption = "A tank battle from the match camera" },
        new() { Image = "images/hardpower/base-building.webp", Caption = "Base building from the match camera" },
        new() { Image = "images/hardpower/us-base.webp", Caption = "A US base on the steppe" },
        new() { Image = "images/hardpower/russian-base.webp", Caption = "A Russian base after rain" },
        new() { Image = "images/hardpower/tank-repair-plant.webp", Caption = "T-90M tanks at their repair plant" },
        new() { Image = "images/hardpower/burning-armor.webp", Caption = "What an air strike leaves behind" },
    ];

    public static readonly string[] Working =
    [
        "United States and Russia, with bases and units",
        "1v1 to 4v4 and free-for-all, online, on LAN or against bots",
        "Strategic points, occupied buildings, trenches and wire",
        "Artillery, smoke, missile defense and nuclear strikes",
        "Destructible buildings and fire",
    ];

    public static readonly string[] Missing =
    [
        "Drones",
        "Support powers",
        "China, Ukraine, Iran and North Korea",
        "Ranked matches",
        "More maps (one so far)",
        "Mods, with a map editor, Steam Workshop and a Mod SDK",
    ];

    public static readonly GameMilestone[] Roadmap =
    [
        new() { Name = "Prototype", Goal = "Bases, supply, power and bots", State = MilestoneState.Done },
        new() { Name = "Online play", Goal = "Dedicated servers, hosting and reconnecting", State = MilestoneState.Done },
        new() { Name = "Vertical slice", Goal = "Final look, drones and China", State = MilestoneState.Now },
        new() { Name = "Closed alpha", Goal = "Ranked 1v1 with invited testers", State = MilestoneState.Next },
        new() { Name = "Early Access", Goal = "Three nations on Steam", State = MilestoneState.Next },
    ];

    public static readonly GameLink[] Links =
    [
        new() { Label = "Steam", Icon = "fab fa-steam" },
        new() { Label = "YouTube", Icon = "fab fa-youtube" },
        new() { Label = "Discord", Icon = "fab fa-discord" },
    ];
}
