// Flies the drone over the enemy base and names the building below it. See HomeScouting.razor.
import { placeOn } from "../shared/input.js";
import { runInView } from "../shared/view.js";

const section = document.querySelector("[data-scouting]");
const view = section.querySelector("[data-view]");
const tag = section.querySelector("[data-tag]");
const sightings = [...section.querySelectorAll("button")].map((button) => ({
  button,
  item: button.closest("li"),
  name: button.textContent,
  x: Number(button.dataset.x) / 100,
  y: Number(button.dataset.y) / 100,
}));

/** How close the drone has to be, as a part of the width. */
const REACH = 0.1;

/**
 * @param {import("../shared/math.js").Point} place 0 to 1 from the left and from the top
 * @param {boolean} slow
 * @returns {void}
 */
function flyTo({ x, y }, slow) {
  view.classList.toggle("is-slow", slow);
  view.style.setProperty("--x", x);
  view.style.setProperty("--y", y);

  const distance = (s) => Math.hypot(s.x - x, (s.y - y) * (9 / 16));
  const nearest = sightings.reduce((a, b) => (distance(b) < distance(a) ? b : a));
  const seen = distance(nearest) < REACH ? nearest : null;
  tag.textContent = seen?.name ?? "";
  for (const sighting of sightings) {
    sighting.item.classList.toggle("is-seen", sighting === seen);
  }
}

/** @param {PointerEvent} event @returns {void} */
function follow(event) {
  takeOver();
  flyTo(placeOn(view, event), false);
}

view.addEventListener("pointermove", follow);
view.addEventListener("pointerdown", follow);

for (const sighting of sightings) {
  const visit = () => {
    takeOver();
    flyTo(sighting, true);
  };
  sighting.button.addEventListener("click", visit);
  sighting.button.addEventListener("focus", visit);
}

section.toggleAttribute("data-flying", true);
flyTo(sightings[0], false);

/** The drone flies its own round until somebody takes it over. */
let next = 0;
const takeOver = runInView(view, () => {
  const patrol = setInterval(() => {
    next = (next + 1) % sightings.length;
    flyTo(sightings[next], true);
  }, 3200);
  return () => clearInterval(patrol);
});
