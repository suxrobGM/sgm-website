"use strict";

/** @type {HTMLAudioElement | null} */
let vcAudio = null;

/**
 * Called from the onclick in CassettePlayer.razor.
 * @returns {void}
 */
function toggleVcMusic() {
  const btn = document.getElementById("cassetteBtnIcon");
  const player = document.getElementById("cassettePlayer");
  if (!btn) return;

  if (!vcAudio) {
    vcAudio = new Audio("sounds/vc-theme-music.m4a");
    vcAudio.volume = 0.4;
    vcAudio.loop = true;
  }

  if (vcAudio.paused) {
    vcAudio
      .play()
      .then(() => {
        btn.className = "fas fa-pause";
        player?.classList.add("playing");
      })
      .catch(() => {});
  } else {
    vcAudio.pause();
    btn.className = "fas fa-play";
    player?.classList.remove("playing");
  }
}

/** @type {Promise<void> | null} */
let recaptchaScript = null;

/** @type {{ container: HTMLElement, id: number } | null} */
let recaptchaWidget = null;

/**
 * Adds the script once; retries after a failed load.
 * @returns {Promise<void>}
 */
function loadRecaptcha() {
  recaptchaScript ??= new Promise((resolve, reject) => {
    const script = document.createElement("script");
    script.src = "https://www.google.com/recaptcha/enterprise.js?render=explicit";
    script.onload = () => grecaptcha.enterprise.ready(resolve);
    script.onerror = () => {
      recaptchaScript = null;
      reject(new Error("The reCAPTCHA script did not load"));
    };
    document.head.append(script);
  });
  return recaptchaScript;
}

/**
 * Renders the invisible widget once per container and returns its id.
 * @param {string} siteKey
 * @returns {Promise<number>}
 */
async function getRecaptchaWidget(siteKey) {
  await loadRecaptcha();
  const container = document.getElementById("recaptchaWidget");
  if (recaptchaWidget?.container !== container) {
    recaptchaWidget = { container, id: grecaptcha.enterprise.render(container, { sitekey: siteKey, size: "invisible" }) };
  }
  return recaptchaWidget.id;
}

/**
 * @param {string} siteKey
 * @returns {Promise<string>}
 */
async function getRecaptchaToken(siteKey) {
  return grecaptcha.enterprise.execute(await getRecaptchaWidget(siteKey), { action: "contact" });
}

/**
 * Loads reCAPTCHA once the form is within a screen of the viewport.
 * @returns {void}
 */
function initContactForm() {
  const form = document.querySelector("form[data-recaptcha-key]");
  if (!form) return;

  const observer = new IntersectionObserver(
    ([entry]) => {
      if (!entry.isIntersecting) return;
      observer.disconnect();
      getRecaptchaWidget(form.dataset.recaptchaKey).catch(console.error);
    },
    { rootMargin: "100% 0px" },
  );
  observer.observe(form);
}

/** Adds a reCAPTCHA token, then resubmits. Runs in the capture phase, before Blazor sees the submit. */
document.addEventListener(
  "submit",
  async (e) => {
    const form = e.target;
    if (!(form instanceof HTMLFormElement) || !form.dataset.recaptchaKey) return;

    // Second pass: the token is in place, let Blazor send the form.
    if (form.dataset.tokenReady) {
      delete form.dataset.tokenReady;
      return;
    }

    e.preventDefault();
    e.stopImmediatePropagation();
    setFormBusy(form, true);

    try {
      form.querySelector("[data-recaptcha-token]").value = await getRecaptchaToken(form.dataset.recaptchaKey);
      form.dataset.tokenReady = "true";
      form.requestSubmit();
    } catch (error) {
      console.error("reCAPTCHA failed", error);
      setFormBusy(form, false);
    }
  },
  true,
);

/**
 * Blazor re-renders the form after the post, which resets the busy state.
 * @param {HTMLFormElement} form
 * @param {boolean} busy
 * @returns {void}
 */
function setFormBusy(form, busy) {
  const button = form.querySelector('button[type="submit"]');
  button.disabled = busy;
  button.querySelector(".btn-loading").hidden = !busy;
  button.querySelector(".btn-label").hidden = busy;
  button.querySelector(".btn-busy-label").hidden = !busy;
}

/**
 * Browsers block autoplay, so the startup sound waits for the first click or keypress.
 * @returns {void}
 */
function playXpStartupSound() {
  let played = false;

  const play = () => {
    if (played) return;
    played = true;
    const audio = new Audio("sounds/winxp-startup.mp3");
    audio.volume = 0.5;
    audio.play().catch(() => {});
  };

  document.addEventListener("click", play, { once: true });
  document.addEventListener("keydown", play, { once: true });
}

/**
 * Shows the local time, refreshed every 30 seconds.
 * @param {HTMLElement} clockEl
 * @returns {void}
 */
function startXpClock(clockEl) {
  const update = () => {
    const now = new Date();
    const minutes = now.getMinutes().toString().padStart(2, "0");
    const rawHours = now.getHours();
    const ampm = rawHours >= 12 ? "PM" : "AM";
    const hours = rawHours % 12 || 12;
    clockEl.textContent = `${hours}:${minutes} ${ampm}`;
  };

  update();
  setInterval(update, 30000);
}

/**
 * A no-op off the XP page or once started.
 * @returns {void}
 */
function initXpPage() {
  const clockEl = document.getElementById("xpClock");
  if (!clockEl || clockEl.dataset.started) return;
  clockEl.dataset.started = "true";
  startXpClock(clockEl);
  playXpStartupSound();
}

/**
 * Runs on full loads and after enhanced form posts.
 * @returns {void}
 */
function initPage() {
  initContactForm();
  initXpPage();
}

document.addEventListener("DOMContentLoaded", initPage);
Blazor.addEventListener("enhancedload", initPage);
