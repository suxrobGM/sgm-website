namespace SGM.WebApp.Data;

/// <summary>Content of the themed home pages.</summary>
public static partial class PortfolioData
{
    public const string FullName = "Sukhrob Ilyosbekov";
    public const string Tagline = "Software Engineer · ML & Computer Vision Researcher";
    public const string Location = "Portland, ME";
    public const string YearsOfExperience = "9+";
    public const string ProjectsCompleted = "50+";

    public const string Keywords =
        "Sukhrob Ilyosbekov, Full Stack Developer, AI Researcher, Computer Vision, Deep Learning, .NET Developer, " +
        "React, Python, Machine Learning, Software Engineer";

    public const string PageDescription =
        "Sukhrob Ilyosbekov is a software engineer and computer vision researcher in Portland, " +
        "Maine. Projects, papers, and a way to get in touch.";

    /// <summary>Trusted HTML.</summary>
    public static readonly string[] About =
    [
        "I'm a software engineer and ML researcher. I build web products in .NET and TypeScript and train models in " +
        "PyTorch, and I like owning both halves so the model ships instead of staying in a notebook.",
        "My research is in computer vision for medicine and biology, focused on models whose decisions a doctor or " +
        "biologist can verify. Papers and code are on the <a href=\"/research\">research page</a>.",
    ];

    public static readonly string[] Services = ["Full-Stack Development", "Machine Learning", "Game Development"];

    public static readonly IReadOnlyList<Degree> Education =
    [
        new Degree
        {
            Title = "M.S. Computer Science",
            School = "Northeastern University, Boston, MA",
            Period = "January 2024 - May 2026",
            Note = "GPA: 4.0/4.0",
        },
        new Degree
        {
            Title = "B.S. Computer Science",
            School = "Suffolk University, Boston, MA",
            Period = "September 2021 - May 2023",
            Note = "Cum Laude | GPA: 3.5/4.0",
        },
        new Degree
        {
            Title = "B.S. Computer Science",
            School = "INTI International College, Malaysia",
            Period = "September 2019 - July 2021",
        },
        new Degree
        {
            Title = "B.S. Software Engineering",
            School = "TUIT, Uzbekistan",
            Period = "September 2017 - June 2019",
        },
    ];

    // Declared before the lists: static fields initialize in order.
    private static readonly ContactLink GitHub = new() { Label = "GitHub", Display = "github.com/suxrobgm", Url = SiteLinks.GitHub, Icon = "fab fa-github" };
    private static readonly ContactLink LinkedIn = new() { Label = "LinkedIn", Display = "linkedin.com/in/suxrobgm", Url = SiteLinks.LinkedIn, Icon = "fab fa-linkedin" };
    private static readonly ContactLink Telegram = new() { Label = "Telegram", Display = "@suxrobgm", Url = SiteLinks.Telegram, Icon = "fab fa-telegram" };

    public static readonly IReadOnlyList<ContactLink> Contacts =
    [
        new ContactLink { Label = "Email", Display = "silyosbekov@gmail.com", Url = "mailto:silyosbekov@gmail.com", Icon = "fas fa-envelope" },
        LinkedIn,
        GitHub,
        Telegram,
    ];

    public static readonly IReadOnlyList<ContactLink> Socials =
    [
        GitHub,
        LinkedIn,
        new ContactLink { Label = "Instagram", Url = SiteLinks.Instagram, Icon = "fab fa-instagram" },
        Telegram,
    ];
}
