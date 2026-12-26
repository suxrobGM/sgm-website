namespace SGM.WebApp.Data.HardPower;

public sealed record GameFact(string Name, string Text);

/// <param name="Shot">Name of a picture in images/hardpower/shots.</param>
public sealed record ShotFact(string Name, string Text, string Shot);

/// <param name="Icon">Name of a picture in images/hardpower/cards/neutral.</param>
public record IconFact(string Name, string Icon, string Text)
{
    /// <summary>Path for <c>HpCard</c>.</summary>
    public string Card => $"neutral/{Icon}";
}
