// Flies the drone over the enemy base and names the building below it. See HomeScouting.razor.

const section = document.querySelector("[data-scouting]");
const view = section.querySelector("[data-view]");
const tag = section.querySelector(".hp-scouting-sight").appendChild(document.createElement("span"));
const sightings = [...section.querySelectorAll("button")].map((button) => ({
  button,
  item: button.closest("li"),
  name: button.textContent,
  x: Number(button.dataset.x) / 100,
  y: Number(button.dataset.y) / 100,
}));

/** How close the drone has to be, as a part of the width. */
const REACH = 0.1;

let visible = false;
let patrol = 0;
let next = 0;

/**
 * @param {number} x 0 to 1 from the left
 * @param {number} y 0 to 1 from the top
 * @param {boolean} slow
 */
function flyTo(x, y, slow) {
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

/** The drone flies its own round until somebody takes it over. */
function updatePatrol() {
  clearInterval(patrol);
  if (!visible || document.documentElement.dataset.motion === "off") return;
  patrol = setInterval(() => {
    next = (next + 1) % sightings.length;
    flyTo(sightings[next].x, sightings[next].y, true);
  }, 3200);
}

function takeOver() {
  clearInterval(patrol);
  observer.disconnect();
  document.removeEventListener("hp:motion", updatePatrol);
}

/** @param {PointerEvent} event */
function follow(event) {
  takeOver();
  const { left, top, width, height } = view.getBoundingClientRect();
  flyTo((event.clientX - left) / width, (event.clientY - top) / height, false);
}

view.addEventListener("pointermove", follow);
view.addEventListener("pointerdown", follow);

for (const { button, x, y } of sightings) {
  const visit = () => {
    takeOver();
    flyTo(x, y, true);
  };
  button.addEventListener("click", visit);
  button.addEventListener("focus", visit);
}

const observer = new IntersectionObserver(([entry]) => {
  visible = entry.isIntersecting;
  updatePatrol();
});

section.toggleAttribute("data-flying", true);
flyTo(sightings[0].x, sightings[0].y, false);
observer.observe(view);
document.addEventListener("hp:motion", updatePatrol);
