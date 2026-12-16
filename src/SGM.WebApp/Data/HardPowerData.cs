namespace SGM.WebApp.Data;

/// <summary>One stretch of a match, in the order it happens.</summary>
public sealed record GameMatchStep
{
    /// <summary>Match clock at which it starts, such as "4:00".</summary>
    public required string Time { get; init; }
    public required string Title { get; init; }
    public required string Text { get; init; }
}

public sealed record GameSystem
{
    public required string Title { get; init; }
    public required string[] Text { get; init; }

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
        "A modern-warfare RTS with base building, supply trucks and a front line, for 1v1 to 4v4. " +
        "USA and Russia are playable now. In development for PC by one developer.";

    public const string Tagline = "Base building is back, and so is the front line.";

    public const string Pitch =
        "Hard Power is an RTS for people who still miss Generals. You run supply trucks, put up a power plant and a " +
        "barracks, and send Abrams and T-90s down the road at each other. Multiplayer and bots only, no campaign.";

    public static readonly GameMatchStep[] Match =
    [
        new()
        {
            Time = "0:00",
            Title = "One bulldozer, two trucks",
            Text = "You start with a headquarters and a little supply. Power plant first, then a barracks, " +
                   "while the trucks start hauling crates.",
        },
        new()
        {
            Time = "1:30",
            Title = "First contact",
            Text = "A vehicle factory goes up and scout cars go out. The first fights are small: a JLTV chasing a " +
                   "supply truck, or two squads after the same fuel depot.",
        },
        new()
        {
            Time = "4:00",
            Title = "Tanks and gunships",
            Text = "The second tier brings main battle tanks, rocket artillery and helicopters. If you haven't built " +
                   "air defense by now, you find out.",
        },
        new()
        {
            Time = "7:00",
            Title = "Fighting over the far fields",
            Text = "The supply near your base is running out. The fields that still pay are in the middle of the map, " +
                   "and so is the other player.",
        },
        new()
        {
            Time = "12:00",
            Title = "Someone breaks",
            Text = "A strategic strike can flatten about 80 meters of a base. Everyone gets the warning while it is in " +
                   "the air. Most 1v1s should be over by minute fifteen.",
        },
    ];

    public static readonly GameSystem[] Systems =
    [
        new()
        {
            Title = "Rocket artillery shoots where you tell it",
            Text =
            [
                "A HIMARS never picks its own targets. You choose a piece of ground up to 120 meters away, it turns, " +
                "deploys and empties the whole pod on it. Then comes a long reload.",
                "It can fire into the fog of war, but it only sees 20 meters itself. Put a scout or an observation " +
                "post near the target first, or you are shelling a field.",
            ],
            Image = "images/hardpower/himars-battery.webp",
            Caption = "Three HIMARS on one fire mission",
        },
        new()
        {
            Title = "Houses are worth fighting for",
            Text =
            [
                "Put a squad in a house and each soldier takes a window. They can only shoot out of that side, so " +
                "walking around the back works. After 30 seconds they stack sandbags in the windows.",
                "Shells knock walls out, and a wall that is gone takes its window with it. A hit can also start a " +
                "fire, which climbs room by room until the squad has to run for it.",
            ],
            Image = "images/hardpower/road-firefight.webp",
            Caption = "A rifle squad holding a road out of the village",
        },
        new()
        {
            Title = "You can see who is winning",
            Text =
            [
                "The minimap draws a line where your army's reach ends and theirs begins. Infantry and buildings move " +
                "it. A tank raid on its own hardly does, because a raid isn't the same as holding ground.",
                "It only knows what your team has seen. If the line looks quiet, maybe it is, or maybe nobody has " +
                "looked.",
            ],
            Image = "images/hardpower/tank-battle.webp",
            Caption = "A tank fight from the match camera, with the front line on the minimap",
        },
        new()
        {
            Title = "No dice",
            Text =
            [
                "Weapons don't roll to hit and damage has no random range. A shell misses because the target moved.",
                "Tanks take 50% more damage from the side and rear, so a cheaper force that gets around the flank " +
                "beats a better one that sits still.",
            ],
            Image = "images/hardpower/t90-platoon.webp",
            Caption = "T-90Ms with their fronts to the enemy, as they should be",
        },
    ];

    public static readonly GameFaction[] Factions =
    [
        new()
        {
            Name = "United States",
            Flag = "images/hardpower/icons/flag-usa.webp",
            Plan = "A small, expensive army that wants to see you first and hit you from far away. Losing one Abrams hurts.",
            Detail = new()
            {
                Image = "images/hardpower/abrams-platoon.webp",
                Strength = "Range, air power and the best vision. HIMARS, Patriot and Apache are all in the game.",
                Weakness = "Everything costs more, there is never enough infantry, and the base eats power.",
                Coming = "Forward observers who mark a target with a laser, so guided weapons hit it harder.",
            },
        },
        new()
        {
            Name = "Russia",
            Flag = "images/hardpower/icons/flag-russia.webp",
            Plan = "Heavy armor and a lot of artillery, moving forward slowly. It wants a head-on fight at medium range.",
            Detail = new()
            {
                Image = "images/hardpower/russian-base.webp",
                Strength = "The toughest tanks, howitzers behind them, and jamming that hides units from the minimap.",
                Weakness = "The slowest army. It sees less, and it hates being flanked or raided.",
                Coming = "Reactive armor that stops a set number of missiles, and jamming that brings down drones.",
            },
        },
        new()
        {
            Name = "China",
            Flag = "images/hardpower/icons/flag-china.webp",
            Plan = "Builds faster than anyone. Units fight better near a network node, so you go after the nodes.",
        },
        new()
        {
            Name = "Ukraine",
            Flag = "images/hardpower/icons/flag-ukraine.webp",
            Plan = "More drones than anyone, good trenches, and foreign equipment called in when it counts.",
        },
        new()
        {
            Name = "Iran",
            Flag = "images/hardpower/icons/flag-iran.webp",
            Plan = "Hides its launchers until they fire. You have to find the base before you can hit it.",
        },
        new()
        {
            Name = "North Korea",
            Flag = "images/hardpower/icons/flag-northkorea.webp",
            Plan = "Cheap infantry, bunkers, and tunnels that move a squad across the map.",
        },
    ];

    public static readonly GameUnit[] Units =
    [
        new()
        {
            Name = "M1A2 Abrams", Role = "Main battle tank", Image = "images/hardpower/units/m1a2.webp",
            Text = "Reaches 42 meters and carries smoke for when that goes wrong. Keep the front toward the enemy.",
        },
        new()
        {
            Name = "M2A3 Bradley", Role = "Infantry fighting vehicle", Image = "images/hardpower/units/m2a3.webp",
            Text = "Its 25 mm gun shreds infantry and light vehicles. Tanks barely notice it.",
        },
        new()
        {
            Name = "M142 HIMARS", Role = "Rocket artillery", Image = "images/hardpower/units/himars.webp",
            Text = "One pod, one patch of ground, 120 meters away. Nearly blind, so it needs a spotter.",
        },
        new()
        {
            Name = "Patriot", Role = "Long-range air defense", Image = "images/hardpower/units/patriot.webp",
            Text = "Has to deploy before it can fire and pack up before it can leave. Guard it.",
        },
        new()
        {
            Name = "AH-64E Apache", Role = "Attack helicopter", Image = "images/hardpower/units/ah64e.webp",
            Text = "Kills tanks with Hellfires. One M-SHORAD in the wrong place ruins its day.",
        },
        new()
        {
            Name = "M-SHORAD", Role = "Short-range air defense", Image = "images/hardpower/units/mshorad.webp",
            Text = "Travels with the tanks and keeps helicopters off them. No good against the tanks themselves.",
        },
        new()
        {
            Name = "Rifle Squad", Role = "Line infantry", Image = "images/hardpower/units/rifle-squad.webp",
            Text = "Captures points, holds houses, and digs trenches or strings wire while it waits.",
        },
        new()
        {
            Name = "JLTV", Role = "Scout car", Image = "images/hardpower/units/jltv.webp",
            Text = "Sees 50 meters, farther than it can shoot. Carries a squad and hunts supply trucks.",
        },
        new()
        {
            Name = "Iskander-M", Role = "Tactical missile launcher", Image = "images/hardpower/units/iskander.webp",
            Text = "One nuclear missile aimed at one strongpoint, then four minutes of reloading. You only get one launcher.",
        },
        new()
        {
            Name = "Motor Rifle Squad", Role = "Line infantry", Image = "images/hardpower/units/motor-rifle-squad.webp",
            Text = "Russia's answer to the rifle squad. It digs the same trenches and takes the same houses.",
        },
        new()
        {
            Name = "Kornet Team", Role = "Anti-tank missile team", Image = "images/hardpower/units/kornet.webp",
            Text = "Outranges a tank by three meters, which is enough if it is already set up and facing the right way.",
        },
        new()
        {
            Name = "Dug-in Tank", Role = "Anti-tank defense", Image = "images/hardpower/units/dug-in-tank.webp",
            Text = "An old T-72 parked in a hole behind a berm. Only the turret shows, and it isn't going anywhere.",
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
        "USA and Russia, each with a full base and its own units",
        "Matches online, on a LAN or against bots that build and attack",
        "Capturing points, garrisons, trenches, wire and tank traps",
        "Fire missions, smoke, missile interception and strategic strikes",
        "Houses that lose walls, burn and collapse",
    ];

    public static readonly string[] Missing =
    [
        "Drones. The jammers are in, but there is nothing to jam yet",
        "Support powers you earn by fighting",
        "China, then Ukraine, Iran and North Korea",
        "Ranked play",
        "More maps. There is one so far",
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
