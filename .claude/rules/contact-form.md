---
paths:
  - "src/SGM.WebApp/Components/Shared/ContactForm.razor*"
  - "src/SGM.WebApp/Components/App.razor"
  - "src/SGM.WebApp/Services/RecaptchaEnterpriseService.cs"
  - "src/SGM.WebApp/wwwroot/js/site.js"
---

# Contact form and reCAPTCHA

- It is a static form with an enhanced POST. Don't give it an interactive render mode.
- `site.js` catches the submit in the capture phase, puts a reCAPTCHA token in the hidden field, then
  resubmits. Tokens are single use.
- Keep `data-permanent` on `#recaptchaWidget`. Without it, Blazor removes the widget after a post and
  the second submit hangs.
- The reCAPTCHA script loads only when the form is within a screen of the viewport.
- `App.razor` hides the badge, so the notice in the form has to stay; Google requires one or the other.
- The server rejects scores below 0.5. Visitor input goes into an HTML email, so keep encoding it.
