namespace SGM.WebApp.Data;

public sealed record GameFeature
{
    /// <summary>Path under wwwroot of the feature's steel emblem, from the game's order icons.</summary>
    public required string Icon { get; init; }
    public required string Title { get; init; }
    public required string Text { get; init; }
}

public sealed record GameFaction
{
    public required string Name { get; init; }
    public required string Tagline { get; init; }
    public required string Signature { get; init; }
    public required string[] Traits { get; init; }

    /// <summary>Path under wwwroot of the faction's flag.</summary>
    public required string Flag { get; init; }

    /// <summary>Path under wwwroot, or null for a faction with no footage yet.</summary>
    public string? Image { get; init; }
}

public sealed record GameUnit
{
    public required string Name { get; init; }
    public required string Role { get; init; }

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
        "Hard Power is a multiplayer modern-warfare RTS: Generals-style base building and support powers, " +
        "Company of Heroes-style front lines and strategic points, from 1v1 to 4v4. In development for PC.";

    public const string Tagline = "Build the base. Hold the line. Break theirs.";

    public const string Pitch =
        "A multiplayer RTS for today's battlefield. Build a base, keep your supply trucks alive and push a front " +
        "line you can read on the map. Drones, electronic warfare, air defense and armor decide every fight.";

    public static readonly GameFeature[] Features =
    [
        new()
        {
            Icon = "images/hardpower/icons/build.webp",
            Title = "Build and expand",
            Text = "Raise a full base, run supply trucks to the fields and fight over every crate. " +
                   "Killing the enemy's supply line is always a valid plan.",
        },
        new()
        {
            Icon = "images/hardpower/icons/front.webp",
            Title = "A living front line",
            Text = "The map draws where your influence ends and theirs begins, built only from what your " +
                   "team has seen. Push it, hold it and read the whole match at a glance.",
        },
        new()
        {
            Icon = "images/hardpower/icons/points.webp",
            Title = "Take strategic points",
            Text = "Infantry capture fuel depots, observation posts, comms towers and repair yards. " +
                   "In Sector Control, holding more of them bleeds the enemy team out.",
        },
        new()
        {
            Icon = "images/hardpower/icons/ew.webp",
            Title = "Drones, EW and air defense",
            Text = "FPV and recon drones, jamming fields and layered air defense are core, not extras. " +
                   "Every threat has a counter any faction can field.",
        },
        new()
        {
            Icon = "images/hardpower/icons/strike.webp",
            Title = "Support powers and strategic strikes",
            Text = "Call artillery, air strikes and ballistic missiles. Strategic strikes break stalemates, " +
                   "and every player sees the warning for the whole flight.",
        },
        new()
        {
            Icon = "images/hardpower/icons/compete.webp",
            Title = "Built for competition",
            Text = "Server-authoritative matches, ranked 1v1 and 2v2, team games up to 4v4, FFA and AI bots " +
                   "in any slot. No hit chance and no random damage: skill decides.",
        },
    ];

    public static readonly GameFaction[] Factions =
    [
        new()
        {
            Name = "United States",
            Flag = "images/hardpower/icons/flag-usa.webp",
            Tagline = "Quality over quantity",
            Signature = "Target designation",
            Traits = ["The best sensors and precision weapons", "Strikes first and from range", "Air power"],
            Image = "images/hardpower/abrams-platoon.webp",
        },
        new()
        {
            Name = "Russia",
            Flag = "images/hardpower/icons/flag-russia.webp",
            Tagline = "Heavy armor behind an EW umbrella",
            Signature = "EW dominance and reactive armor",
            Traits = ["Tanks that survive the unsurvivable", "Massed artillery", "Makes drones and guided weapons unreliable"],
            Image = "images/hardpower/t90-platoon.webp",
        },
        new()
        {
            Name = "China",
            Flag = "images/hardpower/icons/flag-china.webp",
            Tagline = "An army that fights as one network",
            Signature = "Battle network",
            Traits = ["Fast, numerous production", "Drone swarms", "The heaviest rocket artillery"],
        },
        new()
        {
            Name = "Ukraine",
            Flag = "images/hardpower/icons/flag-ukraine.webp",
            Tagline = "The drone army",
            Signature = "FPV warfare",
            Traits = ["Recon and strike drones at scale", "Trenches, mines and dug-in vehicles", "Foreign aid at key moments"],
        },
        new()
        {
            Name = "Iran",
            Flag = "images/hardpower/icons/flag-iran.webp",
            Tagline = "Missiles, drones and hidden bases",
            Signature = "Hidden sites",
            Traits = ["Underground launchers", "One-way drone saturation", "Fast, light ground forces"],
        },
        new()
        {
            Name = "North Korea",
            Flag = "images/hardpower/icons/flag-northkorea.webp",
            Tagline = "The fortress state",
            Signature = "Tunnel network",
            Traits = ["Mass conscript infantry", "The largest artillery park", "Hardened bunkers"],
        },
    ];

    public static readonly GameUnit[] Units =
    [
        new() { Name = "M1A2 Abrams", Role = "Main battle tank", Image = "images/hardpower/units/m1a2.webp" },
        new() { Name = "M2A3 Bradley", Role = "Infantry fighting vehicle", Image = "images/hardpower/units/m2a3.webp" },
        new() { Name = "M142 HIMARS", Role = "Rocket artillery", Image = "images/hardpower/units/himars.webp" },
        new() { Name = "Patriot", Role = "Long-range air defense", Image = "images/hardpower/units/patriot.webp" },
        new() { Name = "AH-64E Apache", Role = "Attack helicopter", Image = "images/hardpower/units/ah64e.webp" },
        new() { Name = "M-SHORAD", Role = "Short-range air defense", Image = "images/hardpower/units/mshorad.webp" },
        new() { Name = "Rifle Squad", Role = "Line infantry", Image = "images/hardpower/units/rifle-squad.webp" },
        new() { Name = "JLTV", Role = "Scout car", Image = "images/hardpower/units/jltv.webp" },
        new() { Name = "Iskander-M", Role = "Tactical missile launcher", Image = "images/hardpower/units/iskander.webp" },
        new() { Name = "Motor Rifle Squad", Role = "Line infantry", Image = "images/hardpower/units/motor-rifle-squad.webp" },
        new() { Name = "Kornet Team", Role = "Anti-tank missile team", Image = "images/hardpower/units/kornet.webp" },
        new() { Name = "Dug-in Tank", Role = "Anti-tank defense", Image = "images/hardpower/units/dug-in-tank.webp" },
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

    public static readonly GameMilestone[] Roadmap =
    [
        new() { Name = "Prototype", Goal = "The core loop: bases, supply, power, bots", State = MilestoneState.Done },
        new() { Name = "Network prototype", Goal = "Dedicated servers, player hosts, reconnects", State = MilestoneState.Done },
        new() { Name = "Vertical slice", Goal = "Final look, drones and EW, bots that build", State = MilestoneState.Now },
        new() { Name = "Closed alpha", Goal = "Ranked 1v1 for invited testers, replays", State = MilestoneState.Next },
        new() { Name = "Early Access", Goal = "USA, Russia and China on Steam", State = MilestoneState.Next },
    ];

    public static readonly GameLink[] Links =
    [
        new() { Label = "Steam", Icon = "fab fa-steam" },
        new() { Label = "YouTube", Icon = "fab fa-youtube" },
        new() { Label = "Discord", Icon = "fab fa-discord" },
    ];
}
