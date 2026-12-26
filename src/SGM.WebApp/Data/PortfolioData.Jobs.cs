namespace SGM.WebApp.Data;

public static partial class PortfolioData
{
    public static readonly IReadOnlyList<Job> Jobs =
    [
        new Job
        {
            Title = "Generative AI Engineer",
            Company = "Sidebench",
            Location = "Los Angeles, CA",
            Period = "Jun 2026 - Present",
            Slug = "sidebench",
            Current = true,
            Summary =
                "I build the proofs of concept that tell a client whether existing models can do the job " +
                "before they commit to building it. One previews cosmetic surgery on a face photo with several " +
                "image-editing models, using landmark masks so the edit stays on the treated area and ArcFace to " +
                "check the person still looks like themselves. Another compared image models and LLMs for " +
                "illustrating and writing social stories for autistic children, with every result shown in the " +
                "report, failures included.",
        },
        new Job
        {
            Title = "Software Engineer",
            Company = "EmTech Care Labs",
            Location = "Portland, ME",
            Period = "Jan 2025 - Jun 2025",
            Slug = "emtech",
            Summary =
                "Lead engineer on an Alzheimer's care platform on AWS, where 200+ caregivers and patients message " +
                "each other and share care plans. I folded three web and mobile codebases into one TypeScript " +
                "monorepo and did the security work (encryption, audit logs, access control) that got us through an " +
                "outside HIPAA readiness review with no critical findings. The ML features were mine too: a " +
                "decline-risk model and an NLP pipeline for clinical notes. I also mentored two junior engineers.",
        },
        new Job
        {
            Title = "Software Engineer",
            Company = "AllFactors",
            Location = "Santa Clara, CA",
            Period = "Oct 2021 - Dec 2023",
            Slug = "allfactors",
            Summary =
                "Moved an old ASP.NET Web Forms real-estate analytics app to Blazor WebAssembly, and pages got about " +
                "twice as fast. I built the live pricing feed (SignalR plus SQL Server change tracking) that pushed " +
                "updates to hundreds of users in under a second, along with the component library all the dashboards " +
                "were built from. The valuation and forecast models behind those dashboards retrained every night on " +
                "the day's transactions.",
        },
        new Job
        {
            Title = "Software Engineer",
            Company = "Smart Meal Service",
            Location = "Russia",
            Period = "Sep 2020 - Jul 2021",
            Slug = "smartmeal",
            Summary =
                "Wrote the C# software that ran a self-service food kiosk and a robotic cashier, payment terminal and " +
                "hardware protocols included. I also built the customer ordering app (Xamarin) and the admin " +
                "dashboard (ASP.NET Core and Angular). A hardware abstraction layer let the same code run on all " +
                "three machine models, and orders went to the right kitchen station automatically.",
        },
        new Job
        {
            Title = "Game Developer",
            Company = "Pentalight Technology",
            Location = "Malaysia",
            Period = "Mar 2020 - Feb 2021",
            Slug = "pentalight",
            Summary =
                "Built multiplayer networking, spatial audio, hand tracking, and the in-world UI for a VR smart-city " +
                "simulation in Unity, plus a desktop client for anyone without a headset. Scene builds used to take " +
                "hours of hands-on work. After I automated the art pipeline (model import, LODs, light baking), an " +
                "artist could start one and walk away.",
        },
    ];
}
