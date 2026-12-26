---
paths:
  - "src/SGM.WebApp/Components/ViceCity/**"
  - "src/SGM.WebApp/Components/WindowsXP/**"
  - "src/SGM.WebApp/Components/Pages/Home*.razor"
  - "src/SGM.WebApp/Components/Shared/ThemeSwitcher.razor"
  - "src/SGM.WebApp/Data/Portfolio*.cs"
  - "src/SGM.WebApp/wwwroot/css/vice-city/**"
  - "src/SGM.WebApp/wwwroot/css/windows-xp/**"
  - "src/SGM.WebApp/wwwroot/js/vice-city/**"
  - "src/SGM.WebApp/wwwroot/js/windows-xp.js"
---

# Themes

## Vice City

- `ViceCityStations.cs` lists the sections and feeds the pause menu, radar and station banner. Keep it
  in the same order as the sections in `HomeViceCity.razor`; `hud.js` matches them by position.
- `Hud.razor` owns the radar geometry and `hud.css` places the map with it. The script only sets
  `--place`.
- The scripts in `js/vice-city/` are named like the stylesheets. `reveals.js` is for what happens when
  something scrolls into view, also in the HUD, and has to be the first one on the page.
- Each job needs `images/vc/mission-<Slug>.webp` and each project `images/vc/property-<Slug>.webp`.
  Make them with the `generate-art` skill.

## Windows XP

- `XpSections.cs` lists the windows and feeds the desktop icons, quick launch, taskbar and title bars.
- The clock and startup sound are in `windows-xp.js`.

## New theme

Add a page that reads `PortfolioData` and uses `PageHead`, `ThemeStyles` and `PageScripts`, then link
it in `ThemeSwitcher`.
