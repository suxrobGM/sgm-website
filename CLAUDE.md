# CLAUDE.md

Sukhrob Ilyosbekov's portfolio, live at <https://suxrobgm.net>. ASP.NET Core Blazor on .NET 11,
rendered as static SSR; only the form of the admin page `/pay/new` is interactive.

Details for each area are in `.claude/rules/` and load when you open matching files.

## Commands

```powershell
dotnet run --project src/SGM.WebApp            # http://localhost:8000
dotnet build                                   # fails while the site runs, because bin/ is locked
dotnet build src/SGM.WebApp -o <temp dir>      # builds anyway
./resume/build.ps1                             # rebuilds the resume PDFs and copies them into the site
bun run dev                                    # runs the site with hot reload; also start, build, resume
bun run lint                                   # lints the scripts; every if and loop needs braces
bun run format                                 # formats wwwroot css and js; format:check only checks
```

There are no tests. Check UI changes in the browser.

## Layout

```text
src/SGM.WebApp/
  Data/             site content as C# records; HardPower/ has a folder per page
  Components/       Pages/ has the routes; ViceCity/, WindowsXP/, HardPower/, Research/ their parts; Shared/
  Endpoints/        the FreeKassa webhook
  Services/         email (Resend), reCAPTCHA, FreeKassa payments
  wwwroot/          css/<theme>/, js/, images/, resume PDFs; css/hardpower/ and js/hardpower/ have a folder per page
resume/             LaTeX resumes
gh-profile/         source of the suxrobGM/suxrobGM profile repo
deploy/, docs/      docker-compose, nginx config, deployment notes
phd-applications/   optional private submodule
```

| Route | Page |
| --- | --- |
| `/` | Vice City theme (default) |
| `/xp` | Windows XP theme, same content |
| `/research` | Plain academic page for PhD applications |
| `/hardpower/*` | Marketing pages for the Hard Power game |
| `/pay/*` | FreeKassa checkout for meat.gg |

## Conventions

- Edit jobs, projects, papers and other content in `Data/`, not in markup. Both themes read `PortfolioData`.
- Keep comments to one line, and only for what the code doesn't say.
- Never put secrets in `appsettings.json`. Use `appsettings.Development.json` (gitignored) locally and
  `Section__Key` environment variables in production.
- Fetch the submodule with `git submodule update --init --checkout phd-applications`. Commit its
  changes inside it, not here.

## Deployment

Pushing to `prod` deploys the site (see `docs/deployment.md`). Pushing `gh-profile/` changes to
`master` publishes the GitHub profile.
