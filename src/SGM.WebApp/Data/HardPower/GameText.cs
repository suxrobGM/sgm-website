using System.Text.RegularExpressions;

namespace SGM.WebApp.Data.HardPower;

public static class GameText
{
    private const string NoBreak = "\u2060";

    private static readonly Regex NameHyphen = new("(?<=-)(?=[A-Z0-9])");

    /// <summary>Keeps names such as F-35A and M-SHORAD on one line. Browsers may break them after the hyphen.</summary>
    public static string KeepNames(string text) => NameHyphen.Replace(text, NoBreak);
}
