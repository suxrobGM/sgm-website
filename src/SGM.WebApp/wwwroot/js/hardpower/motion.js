// One button stops every moving picture. The choice lives in <html data-motion> and is kept for the next page.

const KEY = "hp-motion";
const root = document.documentElement;
const buttons = document.querySelectorAll("[data-motion-toggle]");
const reduced = matchMedia("(prefers-reduced-motion: reduce)").matches;

/** @param {boolean} on */
function setMotion(on) {
  root.dataset.motion = on ? "on" : "off";
  for (const button of buttons) {
    button.setAttribute("aria-pressed", String(!on));
  }
  document.dispatchEvent(new Event("hp:motion"));
}

for (const button of buttons) {
  button.addEventListener("click", () => {
    const on = root.dataset.motion === "off";
    localStorage.setItem(KEY, on ? "on" : "off");
    setMotion(on);
  });
}

setMotion((localStorage.getItem(KEY) ?? (reduced ? "off" : "on")) === "on");
