namespace SGM.WebApp.Data.HardPower;

public static class FactionRussia
{
    public static readonly FactionStory Story = new(GameFactions.Russia, GameSide.Russia)
    {
        Reel = "factions-russia",
        Poster = "tank-in-mist",
        Scenes =
        [
            new("Heavy armor",
                "The T-90M takes hits from the front that destroy other tanks. The BMP-3 brings a squad along and covers it with " +
                "two guns.",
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
            new("Anti-air infantry", "The Verba Team hides well and shoots at helicopters, drones and jets that come close.", "verbateam"),
            new("Attack drones", "The Lancet circles until it finds a vehicle, and then dives onto it.", "lancet"),
            new("Supplies by rail", "The Rail Depot fills up the reserves of the Supply Depots.", "raildepot"),
        ],
        Weakness =
            "Most of the army is slower than the American one, and that makes raids and attacks from the side dangerous. There is " +
            "no radar either. The Orlan-10, the Tigr-M and the first support power have to find the enemy.",
        Economy =
            "Supply trucks bring crates to the Supply Depots or to the Headquarters. Every depot also holds a reserve that is paid " +
            "out slowly, so lost trucks do less harm. The Rail Depot fills the reserves up again, and that makes it worth a raid.",
        Base =
            "An older garrison that is still in use, with cream-colored blocks, gray halls, green metal roofs and some rust. The " +
            "Tank Repair Plant has a yellow crane in front of its doors.",
        BaseShot = "ru-hq",
        Strike = new("Yars",
            "The missile waits inside the Krona Shelter. The shelter charges for several minutes, and then the roof slides open for " +
            "the launch. If the shelter is destroyed, the countdown stops. The Iskander-M fires a smaller nuclear missile at a " +
            "single strongpoint.",
            "missile-launch"),
    };
}
