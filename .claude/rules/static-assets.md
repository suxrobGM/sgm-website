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
  and browsers cache hashed URLs for a year. `ThemeStyles` and `PageScripts` do this for a list of files.
- Don't use `@import` in CSS; the imported file gets no hash. Modules imported in JS get none either, so
  the server makes browsers revalidate them.
- Never import a module that a page also loads with a script tag. The two URLs differ, so it would run
  twice. In `js/hardpower/shared/` these are only for imports: `view`, `frames`, `math`, `input`, `still`.
  So are the parts of a section, such as `gameplay/plans-ring` and `gameplay/scouting-sight`.
- Inject the service as `AssetVersion`. The name `Assets` would hide `ComponentBase.Assets`.
- Each component has its own stylesheet in `css/<theme>/`, including its media queries. Add new files
  to the page's `Styles` list, which is also the cascade order.
- Every page lists its own scripts with `PageScripts`. `ContactForm` brings its own along.
- Name a lookup `getLink` or `findItem`, not `linkOf` or `itemOf`.
- Give every JSDoc of a function the types of its parameters and of its return value, `void` included. Keep
  it on one line if it fits. For the items of a list, `(typeof units)[number]` saves writing the type out.
- Pages under `/hardpower` load neither Blazor's script nor Font Awesome. Their icons are in `HpIcon`.
