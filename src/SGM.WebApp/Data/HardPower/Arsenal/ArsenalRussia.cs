namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalRussia
{
    public static readonly ArsenalEntry[] Entries =
    [
        .. ArsenalEntry.MadeBy("russia-barracks", Infantry()),
        .. ArsenalEntry.MadeBy("tankrepairplant", [.. Vehicles(), .. Guns()]),
        .. ArsenalEntry.MadeBy("armyaviationbase", Aircraft()),
        .. ArsenalEntry.MadeBy("russia-dozer", [.. Buildings(), .. Defenses()]),
    ];

    private static ArsenalEntry New(string id, string type, string name, string role, string text) =>
        new(id, GameFactions.Russia, type, name, role, text);
}
