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
  localStorage.setItem(KEY, motion);
  setMotion(motion);
});

setMotion(localStorage.getItem(KEY) ?? (reduced ? "off" : "on"));
