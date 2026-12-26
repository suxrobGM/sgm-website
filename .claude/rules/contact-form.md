---
paths:
  - "src/SGM.WebApp/Components/Shared/ContactForm.razor*"
  - "src/SGM.WebApp/Services/RecaptchaEnterpriseService.cs"
  - "src/SGM.WebApp/wwwroot/js/contact-form.js"
---

# Contact form and reCAPTCHA

- It is a static form with an enhanced POST. Don't give it an interactive render mode.
- `contact-form.js` stops the submit before Blazor sees it, puts a reCAPTCHA token in the hidden field, then
  resubmits. Tokens are single use. If reCAPTCHA can't load, it posts without one, so that the server's error shows.
- `ContactForm` puts `contact-form.js` before Blazor's script on purpose. It keeps Blazor from loading the page
  again on the Back button, which would empty the form, and only the first `popstate` listener can do that.
- After a post the focus goes to the first wrong field or to the status message. Each field names its message
  with `aria-describedby`.
- Blazor merges the answer of a post into the page, which resets every class and text that a script has
  changed. Keep `data-permanent` on the parents of such elements: `#recaptchaWidget`, the XP taskbar, and on
  the Vice City page the HUD with the menu, the cassette and every section but the contact one. What can't be
  permanent, such as a class on `<html>`, has to be set again on Blazor's `enhancedload`.
- The reCAPTCHA script loads only when the form is within a screen of the viewport.
- The form hides the badge, so its notice has to stay; Google requires one or the other.
- The server rejects scores below 0.5. Visitor input goes into an HTML email, so keep encoding it.
