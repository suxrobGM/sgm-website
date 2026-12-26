// The machine gun that holds a squad down. See InfantrySection.razor.
import { everyFrame } from "../shared/frames.js";
import { clamp } from "../shared/math.js";
import { watchView } from "../shared/view.js";

// Suppression: 0 is calm, one third suppresses and two thirds pin.
const fire = document.querySelector("[data-fire]");
const men = [...fire.querySelectorAll(".gp-fire-man")];
const levels = [...fire.querySelectorAll(".gp-fire-levels li")];
const trigger = fire.querySelector("[data-trigger]");
const cover = fire.querySelector("[data-cover]");
const status = fire.querySelector("[data-felt]");
const openLabel = trigger.textContent;
const stackLabel = cover.textContent;
let suppression = 0;
let isRunning = false;

function showSquad() {
  const calm = fire.hasAttribute("data-covered") ? "crouch" : "stand";
  men.forEach((man, i) => {
    // The soldiers don't move all at once.
    const felt = suppression - i * 0.02;
    man.dataset.pose = felt > 2 / 3 ? "prone" : felt > 0 ? "crouch" : calm;
  });
  levels.forEach((level, i) => level.toggleAttribute("data-reached", suppression > i / 3));
  const reached = levels.findLast((_, i) => suppression > i / 3)?.querySelector("h4").textContent ?? "";
  if (status.textContent !== reached) {
    status.textContent = reached;
  }
  fire.style.setProperty("--level", suppression.toFixed(3));
}

/** @param {number} seconds @returns {boolean} */
function step(seconds) {
  const isFiring = fire.hasAttribute("data-firing");
  const isCovered = fire.hasAttribute("data-covered");
  // Behind sandbags the same gun suppresses the squad and doesn't pin it.
  const isRising = isFiring && !(isCovered && suppression > 0.6);
  const change = isRising ? (isCovered ? 0.12 : 0.3) : -0.22;
  suppression = clamp(suppression + change * seconds, 0, 1);
  showSquad();
  isRunning = isFiring || suppression > 0;
  return isRunning;
}

/** @param {boolean} on @returns {void} */
function setFire(on) {
  fire.toggleAttribute("data-firing", on);
  trigger.textContent = on ? trigger.dataset.stop : openLabel;
  if (!isRunning) {
    everyFrame(step);
  }
  isRunning = true;
}

trigger.addEventListener("click", () => setFire(!fire.hasAttribute("data-firing")));
cover.addEventListener("click", () => {
  const isCovered = fire.toggleAttribute("data-covered");
  cover.ariaPressed = isCovered;
  cover.textContent = isCovered ? cover.dataset.remove : stackLabel;
  showSquad();
});
watchView(fire, (isInView) => !isInView && fire.hasAttribute("data-firing") && setFire(false));

showSquad();
