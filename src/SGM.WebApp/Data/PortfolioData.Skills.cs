namespace SGM.WebApp.Data;

public static partial class PortfolioData
{
    public static readonly IReadOnlyList<SkillGroup> Skills =
    [
        new SkillGroup
        {
            Name = "AI & Deep Learning",
            Icon = "fas fa-brain",
            Proficiency = 90,
            Skills = ["PyTorch", "TensorFlow", "OpenCV", "YOLO", "CNNs", "Vision Transformers", "GradCAM++"],
        },
        new SkillGroup
        {
            Name = "Backend Development",
            Icon = "fas fa-server",
            Proficiency = 95,
            Skills = ["ASP.NET Core", "Node.js", "NestJS", "FastAPI", "Spring Boot", "Bun", "ElysiaJS", "Prisma"],
        },
        new SkillGroup
        {
            Name = "Frontend Development",
            Icon = "fas fa-laptop-code",
            Proficiency = 92,
            Skills = ["React", "Angular", "Next.js", "Blazor", "TypeScript", "Tailwind"],
        },
        new SkillGroup
        {
            Name = "Mobile & Desktop",
            Icon = "fas fa-mobile-alt",
            Proficiency = 85,
            Skills = ["MAUI", "React Native", "WPF", "Avalonia"],
        },
        new SkillGroup
        {
            Name = "Game Development",
            Icon = "fas fa-gamepad",
            Proficiency = 80,
            Skills = ["Unity", "Godot", "PhaserJS", "Colyseus"],
        },
        new SkillGroup
        {
            Name = "Cloud & DevOps",
            Icon = "fas fa-cloud",
            Proficiency = 88,
            Skills = ["AWS", "Azure", "Docker", "Kubernetes", "CI/CD"],
        },
    ];
}
