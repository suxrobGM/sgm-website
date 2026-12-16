# CLAUDE.md

## What this is

Sukhrob Ilyosbekov's portfolio, live at <https://suxrobgm.net>. ASP.NET Core Blazor on .NET 10,
rendered as static SSR (no interactive circuit except the admin `/pay/new` page). The repo also
holds the LaTeX resumes (`resume/`) and the source of the GitHub profile README (`gh-profile/`).

## Commands

```bash
dotnet run --project src/SGM.WebApp     # local dev
dotnet build                            # fails if a running instance locks bin/; stop it or build with -o <dir>
```

Local-only settings go in `src/SGM.WebApp/appsettings.Development.json` (gitignored).

## Layout

```text
src/SGM.WebApp/
  Program.cs, Setup.cs        services and middleware pipeline
  Data/                       site content as C# records (edit copy here, not in markup)
    PortfolioData.cs          jobs, skills, research highlights, projects, education, about, contacts
    ResearchData.cs           papers with summaries and BibTeX for /research
    HardPowerData.cs          copy for the Hard Power game page
    SiteLinks.cs              profile URLs and resume file names
  Components/
    Pages/                    HomeViceCity (/), HomeWindowsXP (/xp), Research, HardPower, NotFound, Error, Payment/*
    ViceCity/                 Vice City sections, HUD, pause menu; ViceCityStations.cs lists the sections
    WindowsXP/                one component per window, desktop, taskbar; XpSections.cs lists the windows
    HardPower/                Hp* sections of the game page
    Research/                 ProjectCard
    Shared/                   PageHead, ThemeStyles, ExternalLink, ResumeLink, IconLink, TagList, ContactForm,
                              ThemeSwitcher, GameOver
  Services/                   email (Resend), reCAPTCHA Enterprise, FreeKassa, StaticAssetVersion
  Controllers/                FreeKassa webhook (api/freekassa/notify)
  wwwroot/
    css/vice-city/, css/windows-xp/, css/hardpower/   one stylesheet per component, with its media queries
    js/site.js                classic script: cassette music, XP clock/sound, reCAPTCHA and contact form submit
    js/vice-city.js           ES module: HUD, radar, station banner, pause menu, reveals
    images/vc/                Vice City art (WebP), named by each item's Slug
resume/                       LaTeX resumes and build script
gh-profile/                   mirror of the suxrobGM/suxrobGM profile repo
deploy/, docs/                docker-compose and deployment notes
phd-applications/             private submodule with PhD application materials (see its README)
```

`phd-applications/` is optional (`update = none`, `ignore = all`), so clones and CI skip it. To
fetch it: `git submodule update --init --checkout phd-applications`. Commit inside it, not here.

## Pages and themes

- **`/` Vice City** (default). `HomeViceCity.razor` only composes components from `Components/ViceCity/`.
  Each section is a radio "station" in `ViceCityStations.cs`, which drives the pause menu (Esc),
  the radar blips and the station banner. `Hud.razor` owns the radar map geometry and
  passes it to the script and stylesheet on `#radarMap`.
- **`/xp` Windows XP.** `HomeWindowsXP.razor` composes the windows in `Components/WindowsXP/`.
  `XpSections.cs` drives the desktop icons, quick launch, taskbar and title bar icons; `initXpPage()`
  in `site.js` starts the taskbar clock and the startup sound.
- **`/research`.** Plain academic page for PhD applications, fed by `ResearchData`.
- **`/hardpower`.** Marketing page for the Hard Power game (Volty Games), built from `HpSection` blocks.
- **404 and errors.** Unknown URLs re-execute to `/not-found` ("Wasted"); exceptions go to
  `/Error` ("Busted"). Both use `Shared/GameOver.razor`.
- **Payments.** `/pay/freekassa`, `/pay/status` and the passphrase-locked `/pay/new` link
  generator proxy FreeKassa checkouts for meat.gg; the webhook relays confirmations back.

To add a theme, add a page that reads `PortfolioData`, with `PageHead` for its metadata and `ThemeStyles`
for its stylesheets, and a link in `ThemeSwitcher`.

## Things that are easy to get wrong

- **In-page links** need the page path (`xp#about`, `hardpower#media`) everywhere but the home page:
  `<base href="/">` sends a bare `#about` to `/#about`.
- **One `HeadContent` per page.** Blazor renders only one and silently drops the rest. `PageHead` and
  `GameOver` each have one, so pages using them pass extra tags as `PageHead` child content.
- **Stylesheet order** is the cascade order: the `Styles` list in each page. Add new files there.
- **Contact form** is a static form with an enhanced POST. `site.js` catches the submit in the
  capture phase, fetches a reCAPTCHA token into the hidden field, then resubmits. The server
  verifies the token and HTML-encodes the message. Don't give it an interactive render mode.
- **Links do full page loads.** `data-enhance-nav="false"` on `<body>` turns off Blazor's in-place navigation,
  which kept the last page's scripts (and the Vice City music) running. Enhanced form posts still work.
- **reCAPTCHA** is loaded by `site.js` once the contact form is within a screen of the viewport. Blazor's
  page merge after an enhanced form post deletes elements it didn't render, so the widget lives in a
  `data-permanent` container; without it the second submit hangs. The badge is hidden in `App.razor`; `ContactForm` shows
  the required notice instead.
- **Comments** stay short: one line, only what the code doesn't say.
- **Caching.** `StaticAssetVersion.Url()` adds a content hash (`?v=`), and `Setup.cs` lets browsers cache
  those URLs for good. Unversioned `.css`, `.js` and `.pdf` are revalidated. Always version stylesheets
  and scripts, and don't use `@import`. Inject it as `AssetVersion` (`Assets` would hide
  `ComponentBase.Assets`).
- **Resume PDFs** are served from `wwwroot/`, so always rebuild them with the script below.

## Resumes (LaTeX)

`resume/build.ps1` compiles the `.tex` resumes with latexmk and copies each PDF into
`src/SGM.WebApp/wwwroot/`. Compiling without that copy leaves the site serving a stale PDF.
All three share `resume/resume.sty` (fonts, colors, spacing, entry macros); the `.tex` files hold
content only. It uses XCharter: if pdflatex reports "Font XCharter-... not found", run
`initexmf --mkmaps` once to register the MiKTeX font maps.

```powershell
./resume/build.ps1              # all three resumes, then sync to wwwroot
./resume/build.ps1 phd          # partial name match: resume-phd only
./resume/build.ps1 aiml -NoSync # compile without touching wwwroot
```

## GitHub profile

`gh-profile/` mirrors the `suxrobGM/suxrobGM` repo; `.github/workflows/sync-profile.yml` copies it
there on every push to `master` that touches it (needs the `PROFILE_SYNC_TOKEN` secret).

`gh-profile/scripts/activity_chart.py` renders two charts from the GraphQL API as
`assets/<name>-{light,dark}.svg`: `timeline` and `languages`. Drawing code
lives in `scripts/charts/`. The profile repo reruns it daily. Locally:

```powershell
$env:GITHUB_TOKEN = gh auth token
python gh-profile/scripts/activity_chart.py --user suxrobGM --out gh-profile/assets   # --charts timeline for a subset
```

The profile README uses one-column blockquote cards so it reads on phones; use `<small>`, not
`<sub>`, for captions that may wrap. Card thumbnails float with `align="right"`, so each card's
last line ends in `<br clear="right"/>` to keep the image from spilling into the next card. The
intro terminal has a phone variant picked by `<picture media="(max-width: 600px)">`.

## Configuration

`appsettings.json` holds non-secret config; secrets come from env vars (`Section__Key`):

- `EmailConfig` (SenderMail, SenderName, ApiKey) for Resend
- `GoogleRecaptcha` (SiteKey, ProjectId, KeyPath to the service-account JSON); scores below 0.5 fail
- `FreeKassa` (merchant, secrets, meat.gg callback URL, admin key for `/pay/new`)
- `Serilog` writes compact JSON logs to `logs/`

## Deployment

Push to `prod`. `.github/workflows/deploy-ssh.yml` builds the Docker image, pushes it to GHCR, and
runs `docker compose up -d` on the VPS behind nginx. Details in `docs/deployment.md`.
