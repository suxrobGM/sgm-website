// Pins the screen and cuts from scene to scene while the page scrolls. See HomeMatch.razor.

const track = document.querySelector("[data-scenes]");
const scenes = [...track.querySelectorAll(".hp-scene")];
const index = track.querySelector("[data-index]");
const buttons = [...index.querySelectorAll("button")];
let current = -1;

function update() {
  const { top, height } = track.getBoundingClientRect();
  const progress = -top / (height - innerHeight);
  const next = Math.min(Math.max(Math.floor(progress * scenes.length), 0), scenes.length - 1);
  if (next === current) return;
  current = next;
  scenes.forEach((scene, i) => {
    scene.classList.toggle("is-current", i === current);
    scene.classList.toggle("is-near", Math.abs(i - current) < 2);
  });
  scenes[current].querySelector("video").currentTime = 0;
  buttons.forEach((button, i) => (i === current ? button.setAttribute("aria-current", "true") : button.removeAttribute("aria-current")));
}

/** @param {number} i */
function goTo(i) {
  const { top, height } = track.getBoundingClientRect();
  scrollTo({ top: scrollY + top + ((i + 0.3) / scenes.length) * (height - innerHeight), behavior: "instant" });
}

track.toggleAttribute("data-pinned", true);
index.hidden = false;
buttons.forEach((button, i) => button.addEventListener("click", () => goTo(i)));

// The Tab key reaches links of scenes that are not on the screen yet.
scenes.forEach((scene, i) => scene.addEventListener("focusin", () => i !== current && goTo(i)));

addEventListener("scroll", update, { passive: true });
addEventListener("resize", update);
update();
