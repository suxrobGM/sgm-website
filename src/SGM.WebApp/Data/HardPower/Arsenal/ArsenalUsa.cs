namespace SGM.WebApp.Data.HardPower.Arsenal;

public static partial class ArsenalUsa
{
    public static readonly ArsenalEntry[] Entries =
    [
        .. ArsenalEntry.MadeBy("usa-barracks", Infantry()),
        .. ArsenalEntry.MadeBy("vehiclefactory", [.. Vehicles(), .. Guns()]),
        .. ArsenalEntry.MadeBy("airfield", Aircraft()),
        .. ArsenalEntry.MadeBy("usa-dozer", [.. Buildings(), .. Defenses()]),
    ];

    private static ArsenalEntry New(string id, string type, string name, string role, string text) =>
        new(id, GameFactions.Usa, type, name, role, text);
}
