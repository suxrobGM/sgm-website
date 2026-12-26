namespace SGM.WebApp.Data.HardPower.Arsenal;

/// <param name="Id">Value of the filter in the address, "?class=infantry".</param>
public sealed record ArsenalClass(string Id, string Name);

/// <summary>A unit or building of the other side that stops this one.</summary>
/// <param name="Entry">Id of that unit or building.</param>
public sealed record ArsenalAnswer(string Entry, string Reason);

/// <summary>Research or an upgrade that a building offers.</summary>
public sealed record ArsenalUpgrade(string Label, string Name, string Text);

/// <param name="Id">Anchor of the entry on the page, "#m1a2", and the name of its card unless Card is set.</param>
/// <param name="Army">Null for what both armies build.</param>
/// <param name="Class">Id of one of <see cref="GameArsenal.Classes"/>.</param>
public sealed record ArsenalEntry(string Id, PlayableFaction? Army, string Class, string Name, string Role, string Text)
{
    /// <summary>File name of the studio picture when it differs from the id.</summary>
    public string? Card { get; init; }

    /// <summary>More words the search finds it by.</summary>
    public string Also { get; init; } = "";

    public string? Against { get; init; }
    public string? Use { get; init; }

    public ArsenalAnswer[] StoppedBy { get; init; } = [];
    public string? Weakness { get; init; }

    public string FromLabel { get; init; } = Class is "buildings" or "defenses" or "field-works" ? "Built by" : "Built in";

    /// <summary>Ids of the buildings or units that make it.</summary>
    public string[] From { get; init; } = [];

    /// <summary>Id of the building that has to stand first.</summary>
    public string? Needs { get; init; }

    /// <summary>True when it needs the upgrade of that building too.</summary>
    public bool NeedsUpgrade { get; init; }

    public ArsenalUpgrade? Upgrade { get; init; }

    /// <summary>Id of the unit or building that does the same job on the other side. Pairs are named in ArsenalUsa alone.</summary>
    public string? Counterpart { get; init; }

    /// <summary>Why there is no counterpart, or what does the job there instead.</summary>
    public string? CounterpartNote { get; init; }

    /// <summary>"usa", "russia" or "both".</summary>
    public string Side => Army?.Slug ?? "both";
    public string ArmyName => Army?.Name ?? "Both armies";

    /// <summary>Path of its picture under images/hardpower/arsenal, and under cards for the ones that have one there.</summary>
    public string CardPath => $"{Army?.Slug ?? "neutral"}/{Card ?? Id}";
    public string Picture => $"images/hardpower/arsenal/{CardPath}.webp";
    public string SmallPicture => $"images/hardpower/arsenal/{CardPath}-192.webp";
    public string Link => $"hardpower/arsenal#{Id}";

    /// <summary>Fills in who makes the entries that don't say it themselves.</summary>
    public static IEnumerable<ArsenalEntry> MadeBy(string id, params IEnumerable<ArsenalEntry> entries) =>
        entries.Select(entry => entry.From.Length > 0 ? entry : entry with { From = [id] });
}
