// Pins the screen and cuts from scene to scene while the page scrolls. See HomeMatch.razor.
import { clamp } from "../shared/math.js";

const track = document.querySelector("[data-scenes]");
const scenes = [...track.querySelectorAll(".hp-scene")];
const index = track.querySelector("[data-index]");
const buttons = [...index.querySelectorAll("button")];
let current = -1;

function update() {
  const { top, height } = track.getBoundingClientRect();
  const next = clamp(Math.floor((-top / (height - innerHeight)) * scenes.length), 0, scenes.length - 1);
  if (next === current) {
    return;
  }
  current = next;
  scenes.forEach((scene, i) => scene.classList.toggle("is-current", i === current));
  buttons.forEach((button, i) => (button.ariaCurrent = i === current ? "true" : null));
  scenes[current].querySelector("video").currentTime = 0;
}

/** @param {number} i @returns {void} */
function goTo(i) {
  const { top, height } = track.getBoundingClientRect();
  scrollTo({ top: scrollY + top + ((i + 0.3) / scenes.length) * (height - innerHeight), behavior: "instant" });
}

track.toggleAttribute("data-pinned", true);
buttons.forEach((button, i) => button.addEventListener("click", () => goTo(i)));

// The Tab key reaches links of scenes that are not on the screen yet.
scenes.forEach((scene, i) => scene.addEventListener("focusin", () => i !== current && goTo(i)));

addEventListener("scroll", update, { passive: true });
addEventListener("resize", update);
update();
