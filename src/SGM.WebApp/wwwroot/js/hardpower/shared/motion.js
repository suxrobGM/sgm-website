// One button stops every moving picture. The choice lives in <html data-motion> and is kept for the next page.
import { isStill } from "./still.js";

const KEY = "hp-motion";
const button = document.querySelector("[data-motion-toggle]");
const reduced = matchMedia("(prefers-reduced-motion: reduce)").matches;

/** @param {"on" | "off"} motion @returns {void} */
function setMotion(motion) {
  document.documentElement.dataset.motion = motion;
  button.ariaPressed = isStill();
  document.dispatchEvent(new Event("hp:motion"));
}

button.addEventListener("click", () => {
  const motion = isStill() ? "on" : "off";
  setMotion(motion);
  try {
    localStorage.setItem(KEY, motion);
  } catch {
    // Browsers that block site data throw here, so the choice holds for this page only.
  }
});

/** @returns {void} */
function readMotion() {
  let saved = null;
  try {
    saved = localStorage.getItem(KEY);
  } catch {
    // Blocked, see above.
  }
  setMotion(saved ?? (reduced ? "off" : "on"));
}

readMotion();
// The Back button can bring a page back as it was left, without running its scripts again.
addEventListener("pageshow", (event) => {
  if (event.persisted) {
    readMotion();
  }
});
