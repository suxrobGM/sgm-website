namespace SGM.WebApp.Data.HardPower;

public static class FactionRussia
{
    public static readonly FactionStory Story = new(GameFactions.Russia, GameSide.Russia)
    {
        InText = "Russia",
        Reel = "factions-russia",
        Poster = "tank-in-mist",
        Scenes =
        [
            new("Heavy armor",
                "The T-90M takes hits from the front that stop other tanks. The BMP-3 brings a squad along and covers it with two " +
                "guns.",
                "tank-line"),
            new("Artillery",
                "The Msta-S and the mortars shell what stands in the way. They fire on their own at everything their side can see.",
                "howitzers"),
            new("Guided missiles",
                "The missile of a Kornet Team reaches farther than the gun of any tank. The Ka-52 fires its missiles from the air " +
                "and takes more hits than an Apache.",
                "kornet-hit"),
        ],
        Own =
        [
            new("Jamming", "Around the EW Station enemy guided weapons do less damage, and enemy recon drones turn back.", "ewstation"),
            new("A nuclear launcher on wheels", "The Iskander-M drives to its firing position. Only a Patriot stops the missile.", "iskander"),
            new("Anti-air infantry", "The Verba Team hides well and shoots at helicopters and drones.", "verbateam"),
            new("Attack drones", "The Lancet circles until it finds a vehicle, and then dives onto it.", "lancet"),
            new("Supplies by rail", "The Rail Depot fills up the reserves of the Supply Depots.", "raildepot"),
        ],
        Weakness =
            "Most of the army is slower than the American one, and that makes raids and attacks from the side dangerous. There is " +
            "no radar either. The Orlan-10, the Tigr-M and two of the support powers have to find the enemy.",
        Economy =
            "Supply trucks bring crates to the Supply Depots or to the Headquarters. Every depot also holds a reserve that is paid " +
            "out slowly, so lost trucks do less harm. The Rail Depot fills the reserves up again, and that makes it worth a raid.",
        Base =
            "An older garrison that is still in use, with cream-colored blocks, gray halls, green metal roofs and some rust. The " +
            "Tank Repair Plant has a yellow crane in front of its doors.",
        BaseShot = "ru-hq",
        Ranks =
        [
            new(new("Satellite Scan", "Shows a wide area for a moment, hidden units too.", "satellitescan"),
                new("Orlan-10", "A drone watches a small area for longer.", "orlan10")),
            new(new("Artillery Barrage", "Shells fall across an area. Every player sees the warning first.", "firemission"),
                new("Smoke Barrage", "A wide smoke screen hides units and breaks the lock of guided missiles.", "smokescreen")),
            new(new("EW Blackout", "Weakens enemy guided weapons in an area. Russian units there vanish from enemy minimaps.", "ewblackout"),
                new("Glide Bomb", "One heavy bomb glides in from off the map.", "glidebomb")),
            new(new("Reaction Force", "A Tigr-M and two BMP-3s drive in from the edge of the map.", "reactionforce"),
                new("Field Repair", "Repairs every vehicle in a wide area, those of allies too.", "fieldrepair")),
            new(new("Massed Barrage", "The largest barrage, with shells across a wide area.", "massedbarrage"),
                new("Tank Reinforcements", "Two T-90Ms drive in from the edge of the map.", "tankreinforcements")),
        ],
        Strike = new("Yars",
            "The missile waits inside the Krona Shelter. The shelter charges for several minutes, and then the roof slides open for " +
            "the launch. If the shelter is destroyed, the countdown stops. The Iskander-M fires a smaller nuclear missile at a " +
            "single strongpoint.",
            "missile-launch"),
    };
}
