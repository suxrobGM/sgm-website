namespace SGM.WebApp.Data;

public static partial class PortfolioData
{
    public static readonly IReadOnlyList<ResearchHighlight> Research =
    [
        new ResearchHighlight
        {
            Title = "MorphoCLIP: Text-Supervised Cell Painting Retrieval",
            ShortName = "MorphoCLIP",
            Icon = "fas fa-dna",
            Summary =
                "Matches microscope images of treated cells to a plain-language description of the drug or gene " +
                "behind the change. The DINOv3 and BioClinical ModernBERT encoders stay frozen and only small heads " +
                "are trained, so one consumer GPU is enough. Tested on CPJUMP1 (51 plates, 3M+ images).",
            Tags = ["PyTorch", "DINOv3", "BioClinical ModernBERT", "Contrastive Learning"],
            RepoUrl = "https://github.com/suxrobgm/morphoclip",
            PaperUrl = "https://arxiv.org/pdf/2608.22690",
        },
        new ResearchHighlight
        {
            Title = "MelanomaNet: Explainable Skin Lesion Classification",
            ShortName = "MelanomaNet",
            Icon = "fas fa-microscope",
            Summary =
                "A nine-class skin-lesion classifier (EfficientNet V2, focal loss) with 0.86 weighted F1 on 25K ISIC " +
                "2019 images. Its GradCAM++ heatmaps are broken down by the ABCDE criteria dermatologists already " +
                "use, so a clinician can see what the model was looking at.",
            Tags = ["PyTorch", "EfficientNet V2", "GradCAM++", "OpenCV"],
            RepoUrl = "https://github.com/suxrobgm/explainable-melanoma",
            PaperUrl = "https://arxiv.org/pdf/2512.09289",
        },
        new ResearchHighlight
        {
            Title = "LightDepth: Lightweight Monocular Depth Estimation",
            ShortName = "LightDepth",
            Icon = "fas fa-eye",
            Summary =
                "Estimates depth from one image with a ResNet18 encoder and U-Net decoder. Next to Depth Anything V2 " +
                "Small it has 42% fewer parameters (14.3M vs. 24.8M), runs 72% faster, and makes smaller errors on NYU " +
                "Depth V2.",
            Tags = ["PyTorch", "ResNet18", "U-Net", "Depth Estimation"],
            RepoUrl = "https://github.com/suxrobgm/lightdepth",
        },
        new ResearchHighlight
        {
            Title = "FSRCNN: Super-Resolution Neural Network",
            ShortName = "FSRCNN",
            Icon = "fas fa-expand",
            Summary =
                "Rebuilt FSRCNN (Dong et al., ECCV 2016) from the paper at 2x, 3x, and 4x. My version reproduced its " +
                "gains over SRCNN on Set5 (+1.78 dB PSNR) and Set14 (+1.26 dB), and I added ablations on the " +
                "shrinking and mapping layers.",
            Tags = ["PyTorch", "Super-Resolution", "Mixed Precision"],
            RepoUrl = "https://github.com/suxrobgm/fsrcnn",
        },
    ];

    public static readonly IReadOnlyList<Showcase> Projects =
    [
        new Showcase
        {
            Title = "LogisticsX",
            Slug = "logisticsx",
            Icon = "fas fa-truck",
            Highlight = "LLM dispatch agent, 4 portals, live app",
            Screenshot = "images/portfolio/logisticsx.jpg",
            Summary =
                "Software for running a trucking company. A multi-provider LLM agent with custom tools matches loads to trucks, " +
                "checks drivers' federal hours-of-service limits, and plans multi-stop routes. The rest of the system " +
                "is four web portals, a Kotlin Multiplatform driver app, a multi-tenant .NET backend (DDD/CQRS), " +
                "Stripe payments, and integrations with DAT, Truckstop, Samsara, and Motive.",
            Tags = ["ASP.NET Core", "Angular", "Blazor", "Kotlin Multiplatform", "SignalR", "LLM Agents"],
            RepoUrl = "https://github.com/suxrobgm/logistics-app",
            SiteUrl = "https://logisticsx.app",
        },
        new Showcase
        {
            Title = "JobPilot",
            Slug = "jobpilot",
            Icon = "fas fa-paper-plane",
            Highlight = "Runs on your Claude Code or Codex plan",
            Screenshot = "images/portfolio/jobpilot.jpg",
            Summary =
                "An AI agent that applies to jobs for you. It searches LinkedIn, Indeed, and other boards, scores each " +
                "posting against your resume, tailors the resume, and fills in the application in a real browser on " +
                "your own machine. It runs inside Claude Code or Codex, so there's no API key or usage bill. A web " +
                "dashboard tracks every application from applied to offer, and a small .NET host links the agent to it.",
            Tags = ["Next.js", "ElysiaJS", "PostgreSQL", "Prisma", ".NET 10", "Playwright", "Claude Code"],
            RepoUrl = "https://github.com/suxrobGM/jobpilot",
            SiteUrl = "https://jobpilot.suxrobgm.net",
        },
        new Showcase
        {
            Title = "Meat.gg",
            Slug = "meatgg",
            Icon = "fas fa-gamepad",
            Highlight = "50K+ registered players",
            Screenshot = "images/portfolio/meatgg.jpg",
            Summary =
                "Community site for Counter-Strike 2 servers, with 50K+ registered players and over 1K active on a " +
                "typical day. Players get profiles, friends, messaging, and a cosmetics shop (Stripe). A C++ " +
                "Metamod:Source 2 plugin ties the game servers to the backend, so admins can ban, handle reports, and " +
                "moderate without leaving the game.",
            Tags = ["ElysiaJS", "Next.js", "PostgreSQL", "Prisma", "Bun", "Docker", "Stripe"],
            SiteUrl = "https://meat.gg",
        },
        new Showcase
        {
            Title = "DepVault",
            Slug = "depvault",
            Icon = "fas fa-lock",
            Highlight = "Git-style push and pull for secret files",
            Screenshot = "images/portfolio/depvault.jpg",
            Summary =
                "Keeps a team's .env files, configs, certificates, and keys in sync without committing them to the " +
                "repo. A .NET AOT CLI pushes and pulls them much like git, with status, conflict checks, and version " +
                "history per environment. Every file is encrypted (AES-256-GCM), and CI/CD pipelines pull secrets " +
                "with short-lived tokens. It also scans dependencies for known vulnerabilities via OSV.dev.",
            Tags = ["Next.js", "ElysiaJS", "PostgreSQL", "Prisma", "Bun", ".NET AOT", "Docker"],
            RepoUrl = "https://github.com/suxrobGM/depvault",
            SiteUrl = "https://depvault.com",
        },
        new Showcase
        {
            Title = "Med Image Scanner",
            Slug = "medscanner",
            Icon = "fas fa-heartbeat",
            Highlight = "X-ray, CT and MRI from hospital PACS",
            Screenshot = "images/portfolio/med-image-scanner.jpg",
            Summary =
                "Pulls X-ray, CT, and MRI studies from hospital PACS over DICOM and runs PyTorch detectors on them, " +
                "for example pneumonia on chest X-rays and brain bleeds on head CTs. Results show up as overlays in " +
                "the OHIF viewer. Scans are de-identified on the fly, and access is role-based and logged. Built with " +
                "FastAPI and Next.js.",
            Tags = ["Python", "FastAPI", "Next.js", "PyTorch", "OHIF"],
            RepoUrl = "https://github.com/suxrobgm/med-image-scanner",
        },
        new Showcase
        {
            Title = "Bookshelf Scanner",
            Slug = "bookshelf",
            Icon = "fas fa-book",
            Highlight = "Spine detection + VLM title reading",
            Summary =
                "Snap a photo of a bookshelf and get back a list of the books. YOLO picks out each spine, Moondream2 " +
                "(via llama.cpp) reads the title and author, and an Angular UI lets you fix mistakes and export.",
            Tags = ["Python", "YOLO", "Moondream2", "FastAPI"],
            RepoUrl = "https://github.com/suxrobgm/bookshelf-scanner",
        },
    ];
}
