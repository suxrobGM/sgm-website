---
paths:
  - "src/SGM.WebApp/Components/ViceCity/**"
  - "src/SGM.WebApp/Components/WindowsXP/**"
  - "src/SGM.WebApp/Components/Pages/Home*.razor"
  - "src/SGM.WebApp/Components/Shared/ThemeSwitcher.razor"
  - "src/SGM.WebApp/Data/PortfolioData.cs"
  - "src/SGM.WebApp/wwwroot/css/vice-city/**"
  - "src/SGM.WebApp/wwwroot/css/windows-xp/**"
  - "src/SGM.WebApp/wwwroot/js/vice-city.js"
---

# Themes

## Vice City

- `ViceCityStations.cs` lists the sections and feeds the pause menu, radar and station banner. Keep it
  in the same order as the sections in `HomeViceCity.razor`; `vice-city.js` matches them by position.
- `Hud.razor` owns the radar geometry. The script and `hud.css` read it from `#radarMap`.
- Each job needs `images/vc/mission-<Slug>.webp` and each project `images/vc/property-<Slug>.webp`.
  Make them with the `generate-art` skill.

## Windows XP

- `XpSections.cs` lists the windows and feeds the desktop icons, quick launch, taskbar and title bars.
- The clock and startup sound are in `initXpPage()` in `site.js`.

## New theme

Add a page that reads `PortfolioData` and uses `PageHead` and `ThemeStyles`, then link
it in `ThemeSwitcher`.
