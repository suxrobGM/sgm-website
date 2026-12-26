namespace SGM.WebApp.Data;

public sealed record Job
{
    public required string Title { get; init; }
    public required string Company { get; init; }
    public required string Location { get; init; }
    public required string Period { get; init; }
    public required string Summary { get; init; }

    /// <summary>Short stable key for per-theme assets, e.g. <c>images/vc/mission-{Slug}.webp</c>.</summary>
    public required string Slug { get; init; }

    public bool Current { get; init; }
}

public sealed record SkillGroup
{
    public required string Name { get; init; }

    /// <summary>Font Awesome classes, e.g. "fas fa-brain".</summary>
    public required string Icon { get; init; }

    /// <summary>0 to 100; fills the progress bar on the Windows XP page.</summary>
    public required int Proficiency { get; init; }

    public required string[] Skills { get; init; }
}

/// <summary>Short version of a <see cref="ResearchData"/> entry for the home pages.</summary>
public sealed record ResearchHighlight
{
    public required string Title { get; init; }

    /// <summary>Name short enough for a tape label.</summary>
    public required string ShortName { get; init; }

    public required string Summary { get; init; }
    public required string Icon { get; init; }
    public required string[] Tags { get; init; }
    public string? RepoUrl { get; init; }
    public string? PaperUrl { get; init; }
}

public sealed record Showcase
{
    public required string Title { get; init; }
    public required string Summary { get; init; }

    /// <summary>One-line headline fact, e.g. "50K+ registered players".</summary>
    public required string Highlight { get; init; }

    public required string[] Tags { get; init; }

    /// <summary>Short stable key for per-theme assets, e.g. <c>images/vc/property-{Slug}.webp</c>.</summary>
    public required string Slug { get; init; }

    /// <summary>Font Awesome classes for the folder icon on the Windows XP page.</summary>
    public required string Icon { get; init; }

    public string? Screenshot { get; init; }
    public string? RepoUrl { get; init; }
    public string? SiteUrl { get; init; }
}

public sealed record Degree
{
    public required string Title { get; init; }
    public required string School { get; init; }
    public required string Period { get; init; }
    public string? Note { get; init; }
}

public sealed record ContactLink
{
    public required string Label { get; init; }
    /// <summary>Address shown in the contact lists; not needed for icon-only links.</summary>
    public string? Display { get; init; }
    public required string Url { get; init; }
    public required string Icon { get; init; }
}
