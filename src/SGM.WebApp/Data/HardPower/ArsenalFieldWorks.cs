namespace SGM.WebApp.Data.HardPower;

/// <summary>What the rifle squads of both armies build.</summary>
public static class ArsenalFieldWorks
{
    public static readonly ArsenalEntry[] Entries =
    [
        New("sandbags", "Sandbags", "Infantry cover",
            "Heavy cover along a line drawn on the ground. Soldiers climb over it slowly.") with
        {
            Use = "A line that infantry can hold",
            Weakness = "Tanks drive over it, and explosives break it.",
        },
        New("sandbagnest", "Sandbag Nest", "Infantry cover",
            "A horseshoe of sandbags that covers one squad in front and on both sides. A player can have six.") with
        {
            Card = "mgnest",
            Use = "Machine guns and missile teams",
            Weakness = "It is open to the rear. Tanks drive over it, and explosives break it.",
        },
        New("barrier", "Barrier", "Ground obstacle",
            "Steel hedgehogs in razor wire. They stop everybody, the side that built them too.") with
        {
            Also = "wire hedgehog",
            Use = "Closing a road or a gap between houses",
            Weakness = "Dozers drive it flat, and explosives break it.",
        },
        New("trench", "Trench", "Infantry cover",
            "Soldiers inside have heavy cover and are hard to see until they fire. Vehicles can cross it.") with
        {
            Use = "Holding open ground",
            Weakness = "Artillery fills it in.",
        },
    ];

    private static ArsenalEntry New(string id, string name, string role, string text) =>
        new(id, GameSide.Both, "field-works", name, role, text)
        {
            FromLabel = "Built by",
            From = ["riflesquad", "motorriflesquad"],
        };
}
