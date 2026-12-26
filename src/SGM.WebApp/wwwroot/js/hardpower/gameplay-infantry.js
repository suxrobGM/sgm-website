// The machine gun that holds a squad down, and the clip of a house that a slider moves. See InfantrySection.razor.
import { isStill } from "./still.js";

// Suppression: 0 is calm, one third suppresses and two thirds pin.
const fire = document.querySelector("[data-fire]");
const men = [...fire.querySelectorAll(".gp-fire-man")];
const levels = [...fire.querySelectorAll(".gp-fire-levels li")];
const trigger = fire.querySelector("[data-trigger]");
const cover = fire.querySelector("[data-cover]");
const status = fire.querySelector("[data-felt]");
let suppression = 0;
let last = 0;
let running = false;

function showSquad() {
  const calm = fire.hasAttribute("data-covered") ? "crouch" : "stand";
  men.forEach((man, i) => {
    // The soldiers don't move all at once.
    const felt = suppression - i * 0.02;
    man.dataset.pose = felt > 2 / 3 ? "prone" : felt > 0 ? "crouch" : calm;
  });
  levels.forEach((level, i) => level.toggleAttribute("data-reached", suppression > i / 3));
  const reached = levels.findLast((_, i) => suppression > i / 3)?.querySelector("h4").textContent ?? "";
  if (status.textContent !== reached) status.textContent = reached;
  fire.style.setProperty("--level", suppression.toFixed(3));
}

/** @param {number} now */
function step(now) {
  const seconds = Math.min((now - last) / 1000, 0.05);
  last = now;
  const rise = fire.hasAttribute("data-covered") ? 0.12 : 0.3;
  // Behind sandbags the same gun suppresses the squad and doesn't pin it.
  const isHeld = fire.hasAttribute("data-covered") && suppression > 0.6;
  const change = fire.hasAttribute("data-firing") && !isHeld ? rise : -0.22;
  suppression = Math.min(Math.max(suppression + change * seconds, 0), 1);
  showSquad();
  running = fire.hasAttribute("data-firing") || suppression > 0;
  if (running) requestAnimationFrame(step);
}

/** @param {boolean} on */
function setFire(on) {
  fire.toggleAttribute("data-firing", on);
  trigger.textContent = on ? "Cease fire" : "Open fire";
  if (running) return;
  running = true;
  last = performance.now();
  requestAnimationFrame(step);
}

trigger.addEventListener("click", () => setFire(!fire.hasAttribute("data-firing")));
cover.addEventListener("click", () => {
  cover.setAttribute("aria-pressed", String(fire.toggleAttribute("data-covered")));
  cover.textContent = fire.hasAttribute("data-covered") ? "Take the sandbags away" : "Stack sandbags";
  showSquad();
});
new IntersectionObserver(([entry]) => {
  if (!entry.isIntersecting && fire.hasAttribute("data-firing")) setFire(false);
}).observe(fire);

fire.querySelector("[data-controls]").hidden = false;
showSquad();

// The house: 20 frames a second. The slider counts frames.
const RATE = 20;
/** Frame at which one side of the house is gone. */
const HALF = 24;

const house = document.querySelector("[data-house]");
const slider = house.querySelector("input");
const video = house.querySelector("video");
let isTouched = false;

function showHouse() {
  const frame = Number(slider.value);
  house.dataset.state = frame < HALF / 2 ? 0 : frame < 38 ? 1 : 2;
  if (video.readyState > 0) video.currentTime = (frame + 0.5) / RATE;
}

/** Knocks out the first side once, to show what the slider does. */
function playOnce() {
  const start = performance.now();
  const next = (now) => {
    if (isTouched) return;
    slider.value = Math.min(((now - start) / 1000) * RATE * 0.6, HALF);
    showHouse();
    if (Number(slider.value) < HALF) requestAnimationFrame(next);
  };
  requestAnimationFrame(next);
}

slider.addEventListener("input", () => {
  isTouched = true;
  showHouse();
});
video.addEventListener("loadeddata", () => {
  video.classList.add("is-ready");
  showHouse();
});

new IntersectionObserver(
  ([entry], observer) => {
    if (!entry.isIntersecting) return;
    observer.disconnect();
    video.preload = "auto";
    video.src = video.dataset.clip;
  },
  { rootMargin: "50% 0px" },
).observe(house);

new IntersectionObserver(
  ([entry], observer) => {
    if (!entry.isIntersecting) return;
    observer.disconnect();
    if (!isStill() && !isTouched) playOnce();
  },
  { threshold: 0.8 },
).observe(video);

house.toggleAttribute("data-live", true);
slider.hidden = false;
showHouse();
