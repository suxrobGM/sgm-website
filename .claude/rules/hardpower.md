---
paths:
  - "src/SGM.WebApp/Components/HardPower/**"
  - "src/SGM.WebApp/Components/Pages/HardPower/**"
  - "src/SGM.WebApp/Data/HardPower/**"
  - "src/SGM.WebApp/wwwroot/css/hardpower/**"
  - "src/SGM.WebApp/wwwroot/js/hardpower/**"
---

# Hard Power pages

Each page has a folder of the same name in four places:

| Folder | Holds |
| --- | --- |
| `Components/HardPower/<Page>/` | the sections, in the order of the page in `Components/Pages/HardPower/` |
| `Data/HardPower/<Page>/` | texts and lists; `<Page>Page.cs` has the `GamePage` with head tags and chapters |
| `css/hardpower/<page>/` | one stylesheet per section, and one for a large part with a component or script of its own |
| `js/hardpower/<page>/` | one module per section that needs one, and its parts (`plans-ring.js` for `plans.js`) |

- What several pages use is in `Components/HardPower/Parts/` and `Shell/`, in `Data/HardPower/` itself and
  in the `shared/` folders. All pages may read the entries in `Data/HardPower/Arsenal/`.
- A new page needs a `GamePage` in `GameSite.Pages`, a share picture `images/og/hardpower-<name>.jpg` and
  an entry in `sitemap.xml`.
- Look for a shared class before writing a rule. A section sets the variables that its comment names.
  - `shared/heading.css`: `hp-section`, `hp-wide`, `hp-head`
  - `shared/pictures.css`: `hp-shade`, `hp-fill`, `hp-words`, `hp-entry`
  - `shared/gallery.css`: `hp-picture`
  - `shared/base.css`: `hp-cut`, `hp-plate`, `hp-whole`, `hp-range`
- Everything has to work without scripts first. The class `hp-scripted` hides controls and hints that do
  nothing without them.
- Prefer Razor and CSS. A choice between prepared things needs radio buttons and `:has()`, or
  `HpShowWhen`. Write a script only for what follows the pointer, the scroll position or a clock.
- Texts belong in Razor or `Data/`. A script takes the ones it needs from data attributes, and a player
  from a `<template>`.
- Moving pictures stop with the button in the player bar. `runInView` in `shared/view.js` does that by
  itself, and other scripts ask `isStill()`.
