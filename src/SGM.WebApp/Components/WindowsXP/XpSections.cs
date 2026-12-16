namespace SGM.WebApp.Components.WindowsXP;

/// <summary>A window on the XP page: drives the desktop icons, quick launch, taskbar and title bar icon.</summary>
/// <param name="Id">Window element id and anchor.</param>
/// <param name="Label">Desktop icon label and quick launch tooltip.</param>
/// <param name="Icon">Font Awesome classes.</param>
/// <param name="IconClass">Optional desktop icon color, e.g. "xp-icon-gold".</param>
/// <param name="TaskLabel">Taskbar button text. Null leaves the window off the taskbar.</param>
public sealed record XpSection(
    string Id,
    string Label,
    string Icon,
    string? IconClass = null,
    string? TaskLabel = null)
{
    /// <summary>Includes the page path because the base href would send a bare "#id" to the home page.</summary>
    public string Href => $"xp#{Id}";
}

public static class XpSections
{
    public static readonly IReadOnlyList<XpSection> All =
    [
        new("about", "About Me", "fas fa-user", TaskLabel: "System Properties"),
        new("skills", "My Skills", "fas fa-code", TaskLabel: "Add/Remove Programs"),
        new("experience", "Experience", "fas fa-briefcase", "xp-icon-gold", "Explorer"),
        new("research", "Research", "fas fa-microscope", "xp-icon-sky"),
        new("projects", "My Projects", "fas fa-folder", "xp-icon-gold", "My Documents"),
        new("education", "Education", "fas fa-graduation-cap", "xp-icon-sky"),
        new("hire", "Hire Me", "fas fa-shield-halved", "xp-icon-blue", "Windows Update"),
        new("contact", "Contact Me", "fas fa-envelope", TaskLabel: "Send Message"),
    ];

    public static XpSection Get(string id) => All.First(s => s.Id == id);
}
