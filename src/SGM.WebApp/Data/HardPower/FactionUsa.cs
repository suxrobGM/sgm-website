namespace SGM.WebApp.Data.HardPower;

public static class FactionUsa
{
    public static readonly FactionStory Story = new(GameFactions.Usa, GameSide.Usa)
    {
        InText = "the United States",
        Reel = "factions-usa",
        Poster = "f35-runway",
        Scenes =
        [
            new("Long range",
                "The HIMARS reaches farther than the Russian howitzers and drives off after it has fired. The Apache attacks tanks " +
                "out of reach of their guns.",
                "himars-night"),
            new("Scouting",
                "The Radar Station watches a wide area and finds hidden units in it. The JLTV scouts on the ground and the RQ-7B " +
                "from the air.",
                "base-at-sunrise"),
            new("Air defense",
                "The M-SHORAD drives with the tanks. The Patriot covers the base, and Enduring Shield stops shells and rockets on " +
                "their way in.",
                "air-defence"),
        ],
        Own =
        [
            new("Radar", "The Radar Station shows a wide area, hidden units too. Russia has no building like it.", "radarstation"),
            new("Stealth aircraft", "The F-22A, the F-35A and the B-21 stay hidden until a detector covers them.", "f35a"),
            new("Javelin", "The missile climbs and comes down on its target. The AT Team fires it without setting up first.", "atteam"),
            new("Room for three squads", "The Chinook carries three squads. Its Russian counterpart carries two.", "ch47f"),
            new("Supplies by air", "A C-130J drops crates on the Supply Drop Zone.", "supplydropzone"),
        ],
        Weakness =
            "American units cost more than Russian ones, so a lost tank is harder to replace. The base draws the most power, and " +
            "without power the radar goes blind and Enduring Shield stops. Enduring Shield also carries only a few missiles. One " +
            "that hits a shell is missing when a helicopter comes.",
        Economy =
            "Supply trucks bring crates to the Logistics Centers, which stand next to the fields. Later in the match a C-130J " +
            "drops crates on the Supply Drop Zone, also when the fields are empty. Air defense under its route can shoot it down.",
        Base =
            "Steel halls, gray concrete, metal roofs and floodlights. The Command Center is the block without windows and with " +
            "the large dish on the roof.",
        BaseShot = "usa-base-wide",
        Ranks =
        [
            new(new("Satellite Scan", "Shows a wide area for a moment, hidden units too.", "satellitescan"),
                new("Recon Drone", "Watches a small area for longer.", "recondrone")),
            new(new("Precision Strike", "Guided rockets land close together. Air defense can shoot them down.", "precisionstrike"),
                new("Airborne Infantry", "A C-130J drops two rifle squads by parachute.", "airborneinfantry")),
            new(new("Gun Run", "A C-130J gunship fires its cannon along a strip of ground.", "gunrun"),
                new("Cruise Missile", "One missile with a heavy warhead for a single target.", "cruisemissile")),
            new(new("EW Aircraft", "Weakens enemy guided weapons in an area and ends enemy jamming there.", "ewaircraft"),
                new("Emergency Repair", "Repairs vehicles and buildings in an area, those of allies too.", "fieldrepair")),
            new(new("Carpet Bombing", "A B-21 drops bombs across an area.", "carpetbombing"),
                new("Rapid Deployment", "A C-130J drops two rifle squads, an AT team and a Bradley.", "rapiddeployment")),
        ],
        Strike = new("Minuteman III",
            "The missile stands in the silo of the Launch Facility. The site charges for several minutes, and the countdown stops " +
            "when it is destroyed. The B-21 Raider flies a smaller nuclear strike against a single strongpoint. If it is shot " +
            "down before the drop, the strike is lost.",
            "strategic-strike"),
    };
}
