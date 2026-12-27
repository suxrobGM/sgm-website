---
paths:
  - "src/SGM.WebApp/Components/**"
---

# Pages and components

- **Static SSR.** `@onclick` and other event handlers do nothing outside `PayLinkForm`, the form
  of `/pay/new`. Put behavior in `wwwroot/js/`.
- **One `HeadContent` per page.** Blazor renders one and silently drops the rest. `PageHead`, `GameOver`
  and `PaymentLayout` each have one, so pass extra tags through them.
- **Pages bring what they need.** `App.razor` holds only what every page has. `IconFont` adds Font
  Awesome. `ContactForm` and `/pay/new` load Blazor's script, and no other page does.
- **In-page links** need the page path everywhere but the home page (`xp#about`, `hardpower#trailer`).
  `<base href="/">` sends a bare `#about` to `/#about`. `App` loads `in-page-links.js`, which adds the query string
  of the address, so that such a link doesn't load the page again. What also stands on a missing page takes its path
  from `HttpContext.RequestedPath`.
- **Links do full page loads.** Keep `data-enhance-nav="false"` on `<body>`: in-place navigation left
  the previous page's scripts and music running.
- **Links.** Use `ExternalLink` for other sites and for the resume PDFs. The PDFs get no hash in their address, because
  it would end up in the name of the saved file. The server makes browsers revalidate them.
- **Errors.** Unknown URLs render `/not-found`: `HpNotFound` under `/hardpower` and `GameOver` elsewhere.
  Exceptions render `/Error` with `GameOver`.
