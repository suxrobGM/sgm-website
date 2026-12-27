---
paths:
  - "src/SGM.WebApp/wwwroot/css/**"
  - "src/SGM.WebApp/wwwroot/js/**"
  - "src/SGM.WebApp/Components/Pages/**"
  - "src/SGM.WebApp/Setup.cs"
---

# Stylesheets, scripts and caching

- `MapStaticAssets` serves `wwwroot`, compressed when the site is built. Link every stylesheet and script through
  `@Assets["css/..."]`. It puts a content hash in the file name, and browsers cache such an address for a year.
  `ThemeStyles` and `PageScripts` do this for a list of files. An address without a hash still works: browsers keep
  pictures, sound and video for an hour, and revalidate everything else.
- Don't use `@import` in CSS; the imported file gets no hash.
- Imports in `js/hardpower/` get theirs from the import map in `HpPage`. In another folder they would get none, and a
  module that a page also loads with a script tag would run twice.
- In `js/hardpower/shared/` these are only for imports: `view`, `frames`, `math`, `input`, `still`. So are the parts of
  a section, such as `gameplay/plans-ring` and `gameplay/scouting-sight`.
- Each component has its own stylesheet in `css/<theme>/`, including its media queries. Add new files
  to the page's `Styles` list, which is also the cascade order.
- Every page lists its own scripts with `PageScripts`. `ContactForm` brings its own along.
- Name a lookup `getLink` or `findItem`, not `linkOf` or `itemOf`.
- Give every JSDoc of a function the types of its parameters and of its return value, `void` included. Keep
  it on one line if it fits. For the items of a list, `(typeof units)[number]` saves writing the type out.
- Pages under `/hardpower` load neither Blazor's script nor Font Awesome. Their icons are in `HpIcon`.
