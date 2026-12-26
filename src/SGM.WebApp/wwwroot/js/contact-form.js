// Puts a reCAPTCHA token into the contact form before Blazor posts it. See ContactForm.razor.

const form = document.querySelector("form[data-recaptcha-key]");

/** @type {Promise<number> | null} Id of the invisible widget. */
let widget = null;

/** @returns {Promise<number>} The id of the widget. */
async function renderWidget() {
  await new Promise((resolve, reject) => {
    const script = document.createElement("script");
    script.src = "https://www.google.com/recaptcha/enterprise.js?render=explicit";
    script.onload = () => grecaptcha.enterprise.ready(resolve);
    script.onerror = () => reject(new Error("The reCAPTCHA script did not load"));
    document.head.append(script);
  });
  return grecaptcha.enterprise.render("recaptchaWidget", { sitekey: form.dataset.recaptchaKey, size: "invisible" });
}

/** Renders the widget once; tries again after a failure. @returns {Promise<number>} */
const getWidget = () =>
  (widget ??= renderWidget().catch((error) => {
    widget = null;
    throw error;
  }));

/** Blazor re-renders the form after the post, which resets the busy state. @param {boolean} busy @returns {void} */
function setBusy(busy) {
  const button = form.querySelector('button[type="submit"]');
  button.disabled = busy;
  button.querySelector(".btn-loading").hidden = !busy;
  button.querySelector(".btn-label").hidden = busy;
  button.querySelector(".btn-busy-label").hidden = !busy;
}

/** The button loses the focus while it is busy, so the answer gets it. @returns {void} */
const focusAnswer = () => form.querySelector(".invalid, .status-message")?.focus();

// Loads reCAPTCHA once the form is within a screen of the viewport.
const observer = new IntersectionObserver(
  ([entry]) => {
    if (!entry.isIntersecting) {
      return;
    }
    observer.disconnect();
    getWidget().catch(console.error);
  },
  { rootMargin: "100% 0px" },
);
observer.observe(form);

// Blazor would load the page again for a step back to the address without an #anchor, which empties the form.
addEventListener(
  "popstate",
  (event) => {
    if (!location.hash) {
      event.stopImmediatePropagation();
    }
  },
  { capture: true },
);

// Blazor listens on the document, so stopping the event here holds the post back until the token is there.
form.addEventListener("submit", async (e) => {
  // Second pass: the token is in place, let Blazor send the form.
  if (form.dataset.tokenReady) {
    delete form.dataset.tokenReady;
    Blazor.addEventListener("enhancedload", focusAnswer);
    return;
  }

  e.preventDefault();
  e.stopPropagation();
  setBusy(true);

  try {
    const id = await getWidget();
    form.querySelector("[data-recaptcha-token]").value = await grecaptcha.enterprise.execute(id, { action: "contact" });
    form.dataset.tokenReady = "true";
    form.requestSubmit();
  } catch (error) {
    console.error("reCAPTCHA failed", error);
    setBusy(false);
    // Without a token the server sends the form back with an error that the visitor can see.
    form.dataset.tokenReady = "true";
    form.requestSubmit();
  }
});
