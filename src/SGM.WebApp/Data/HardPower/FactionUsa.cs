namespace SGM.WebApp.Data.HardPower;

public static class FactionUsa
{
    public static readonly FactionStory Story = new(GameFactions.Usa, GameSide.Usa)
    {
        Reel = "factions-usa",
        Poster = "f35-runway",
        Scenes =
        [
            new("Long range",
                "The HIMARS reaches farther than the Russian howitzers and drives off after it has fired. The Apache attacks tanks " +
                "from beyond the reach of their guns.",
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
            new("Radar", "Built at the edge of a base, the Radar Station warns early.", "radarstation"),
            new("Stealth aircraft", "Enemies only see the F-22A, the F-35A and the B-21 near a detector, or for a moment after a shot.", "f35a"),
            new("Javelin", "The missile climbs and comes down on its target. The AT Team fires it without setting up first.", "atteam"),
            new("Room for three squads", "The Chinook carries three squads. Its Russian counterpart carries two.", "ch47f"),
            new("Supplies by air", "A C-130J drops crates on the Supply Drop Zone.", "supplydropzone"),
        ],
        Weakness =
            "Most American units cost more than Russian ones, so a lost tank is harder to replace. The base also needs more power, " +
            "and without it the radar goes blind and Enduring Shield stops. Shells and aircraft together can empty Enduring " +
            "Shield.",
        Economy =
            "Supply trucks bring crates to the Logistics Centers or to the Headquarters. Later in the match a C-130J drops crates " +
            "on the Supply Drop Zone, even when the fields are empty. Air defense under its route can shoot it down.",
        Base =
            "Steel halls, gray concrete, metal roofs and floodlights. The Command Center is the block without windows and with " +
            "the large dish on the roof.",
        BaseShot = "usa-base-wide",
        Strike = new("Minuteman III",
            "The missile stands in the silo of the Launch Facility. The site charges for several minutes, and the countdown stops " +
            "when it is destroyed. The B-21 Raider flies a smaller nuclear strike against a single strongpoint. If it is shot " +
            "down before the drop, the strike is lost.",
            "strategic-strike"),
    };
}
