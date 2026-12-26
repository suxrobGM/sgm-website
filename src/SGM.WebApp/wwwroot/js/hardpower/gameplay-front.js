// The front line map. Infantry and captured points take the ground around them, a tank only keeps the enemy from taking the
// ground it stands on, and a truck does nothing. See FrontMap.razor.
import { createGround } from "./gameplay-front-ground.js";
import { isStill } from "./still.js";

const REACH = { infantry: 13, tank: 8, truck: 0, point: 7 };
/** Height of the map, when its width is 100. */
const HEIGHT = 90;
const CAPTURE_REACH = 5;
const CAPTURE_SECONDS = 1.5;
const KEY_STEP = 2.5;
/** Where the first squad goes by itself: over the ford to the fuel depot on the other bank. */
const TOUR = [{ x: 30.5, y: 47 }, { x: 25.5, y: 39.5 }];

const map = document.querySelector("[data-front]");
const sheet = map.querySelector(".gp-front-sheet");
const share = map.querySelector("[data-share]");
const ground = createGround(sheet.querySelector("canvas"));

const units = [...sheet.querySelectorAll("[data-unit]")].map((element) => {
  const place = placeOf(element);
  const kind = element.dataset.unit;
  return { element, kind, blue: element.matches("button"), reach: REACH[kind], ...place, home: place };
});
const points = [...sheet.querySelectorAll(".gp-point")].map((element) => ({
  element,
  kind: "point",
  start: element.dataset.side,
  progress: 0,
  ...placeOf(element),
}));
const infantry = units.filter((unit) => unit.kind === "infantry");
const enemies = infantry.filter((unit) => !unit.blue);

let tour = [...TOUR];
let inView = false;
let frame = 0;
let last = 0;
let speech = 0;

function placeOf(element) {
  const x = Number(element.style.getPropertyValue("--x"));
  const y = (Number(element.style.getPropertyValue("--y")) * HEIGHT) / 100;
  return { x, y };
}

function holders() {
  const held = points.filter((point) => point.side !== "").map((point) => ({ ...point, blue: point.side === "usa", reach: REACH.point }));
  return [...units, ...held];
}

function queue() {
  if (!inView || frame) return;
  last = performance.now();
  frame = requestAnimationFrame(tick);
}

function tick(now) {
  frame = 0;
  const seconds = Math.min(0.05, (now - last) / 1000);
  last = now;
  if (!inView || isStill()) return;
  if (tour.length > 0 && walk(infantry[0], tour[0], 6 * seconds)) tour.shift();
  enemies.forEach((unit) => answer(unit, seconds));
  points.forEach((point) => capture(point, seconds));
  ground.advance(holders(), seconds);
  show();
  frame = requestAnimationFrame(tick);
}

/** Russian infantry walks to lost ground near its post, keeps away from American units and else goes back. */
function answer(unit, seconds) {
  const near = units
    .filter((other) => other.blue && other.reach > 0)
    .map((other) => ({ other, away: Math.hypot(other.x - unit.x, other.y - unit.y) }))
    .sort((a, b) => a.away - b.away)[0];
  if (near.away < 10) {
    walk(unit, { x: 2 * unit.x - near.other.x, y: 2 * unit.y - near.other.y - 0.1 }, 13 * seconds);
  } else if (near.away > 13) {
    walk(unit, ground.nearestLost(unit.home, 22) ?? unit.home, 3 * seconds);
  }
}

/** A point changes hands when infantry of one side alone stands on it for a moment. */
function capture(point, seconds) {
  const near = infantry.filter((unit) => Math.hypot(unit.x - point.x, unit.y - point.y) < CAPTURE_REACH);
  const side = near[0]?.blue ? "usa" : "russia";
  const isTaken = near.length > 0 && point.side !== side && near.every((unit) => unit.blue === near[0].blue);
  point.progress = isTaken ? point.progress + seconds / CAPTURE_SECONDS : 0;
  if (point.progress >= 1) setSide(point, side);
  point.element.classList.toggle("is-taken", isTaken && point.progress < 1);
}

function setSide(point, side) {
  point.side = side;
  point.progress = 0;
  point.element.dataset.side = side;
}

/** @returns {boolean} True when the unit has arrived. */
function walk(unit, goal, way) {
  const dx = goal.x - unit.x;
  const dy = goal.y - unit.y;
  const away = Math.hypot(dx, dy);
  if (away < 0.4) return true;
  const part = Math.min(away, way) / away;
  place(unit, unit.x + dx * part, unit.y + dy * part);
  return false;
}

function place(unit, x, y) {
  unit.x = Math.min(97, Math.max(3, x));
  unit.y = Math.min(HEIGHT - 3, Math.max(3, y));
  unit.element.style.setProperty("--x", unit.x.toFixed(2));
  unit.element.style.setProperty("--y", ((unit.y * 100) / HEIGHT).toFixed(2));
}

/** A visitor moves a unit. Without motion the front jumps to its new place at once. */
function move(unit, x, y) {
  tour = [];
  place(unit, x, y);
  if (isStill()) {
    points.forEach((point) => capture(point, CAPTURE_SECONDS));
    ground.settle(holders());
    show();
  }
  queue();
}

function makeMovable(unit) {
  const { element } = unit;
  element.addEventListener("pointerdown", (event) => {
    element.setPointerCapture(event.pointerId);
    element.classList.add("is-held");
  });
  element.addEventListener("pointermove", (event) => {
    if (!element.hasPointerCapture(event.pointerId)) return;
    const box = sheet.getBoundingClientRect();
    move(unit, ((event.clientX - box.left) / box.width) * 100, ((event.clientY - box.top) / box.height) * HEIGHT);
  });
  element.addEventListener("lostpointercapture", () => element.classList.remove("is-held"));
  element.addEventListener("keydown", (event) => {
    const way = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] }[event.key];
    if (!way) return;
    event.preventDefault();
    move(unit, unit.x + way[0] * KEY_STEP, unit.y + way[1] * KEY_STEP);
    // Who moves a unit with the keys may not see the map.
    clearTimeout(speech);
    speech = setTimeout(() => (map.querySelector("[data-said]").textContent = `United States ${ground.draw()}%`), 900);
  });
}

function show() {
  const blue = ground.draw();
  share.style.setProperty("--usa-share", blue);
  share.querySelector('[data-side="usa"]').textContent = `${blue}%`;
  share.querySelector('[data-side="russia"]').textContent = `${100 - blue}%`;
}

function reset() {
  units.forEach((unit) => place(unit, unit.home.x, unit.home.y));
  points.forEach((point) => setSide(point, point.start));
  ground.reset();
  ground.settle(holders());
  show();
}

units.filter((unit) => unit.blue).forEach(makeMovable);
share.querySelector("[data-reset]").addEventListener("click", reset);
share.hidden = false;
map.toggleAttribute("data-live", true);
reset();

new IntersectionObserver(([entry]) => {
  inView = entry.isIntersecting;
  queue();
}).observe(sheet);
document.addEventListener("hp:motion", queue);
