---
paths:
  - "src/SGM.WebApp/wwwroot/css/**"
  - "src/SGM.WebApp/wwwroot/js/**"
  - "src/SGM.WebApp/Components/Pages/**"
  - "src/SGM.WebApp/Services/StaticAssetVersion.cs"
  - "src/SGM.WebApp/Setup.cs"
---

# Stylesheets, scripts and caching

- Link every stylesheet and script through `StaticAssetVersion.Url()`. It adds a content hash (`?v=`),
  and browsers cache hashed URLs for a year. `ThemeStyles` does this for theme stylesheets.
- Don't use `@import`; the imported file gets no hash.
- Inject the service as `AssetVersion`. The name `Assets` would hide `ComponentBase.Assets`.
- Each component has its own stylesheet in `css/<theme>/`, including its media queries. Add new files
  to the page's `Styles` list, which is also the cascade order.
- Payment pages use scoped `.razor.css` files instead.
- `site.js` (classic script) and `vice-city.js` (module) load on every page but the game's, so their
  code must do nothing when its elements are missing.
- Pages under `/hardpower` load neither these two nor Blazor's script and Font Awesome (`App.razor`).
  Their icons are in `HpIcon`, and their scripts are listed on the page and in `HpPage`.
