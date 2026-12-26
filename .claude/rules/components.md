---
paths:
  - "src/SGM.WebApp/Components/**"
---

# Pages and components

- **Static SSR.** `@onclick` and other event handlers do nothing outside `/pay/new`. Put behavior in
  `wwwroot/js/`.
- **One `HeadContent` per page.** Blazor renders one and silently drops the rest. `PageHead` and
  `GameOver` each have one, so pass extra tags as `PageHead` child content.
- **In-page links** need the page path everywhere but the home page (`xp#about`, `hardpower#trailer`).
  `<base href="/">` sends a bare `#about` to `/#about`.
- **Links do full page loads.** Keep `data-enhance-nav="false"` on `<body>`: in-place navigation left
  the previous page's scripts and music running.
- **Link components.** Use `ExternalLink` for other sites and `ResumeLink` for the PDFs.
- **Errors.** Unknown URLs render `/not-found` and exceptions render `/Error`, both with `GameOver`.
