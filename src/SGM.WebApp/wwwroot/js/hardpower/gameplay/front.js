// The front line map. Infantry and captured points take the ground around them, a tank only keeps the enemy from taking the
// ground it stands on, and a truck does nothing. See FrontMap.razor.
import { everyFrame } from "../shared/frames.js";
import { Ground } from "./front-ground.js";
import { getArrowStep, placeOn } from "../shared/input.js";
import { axis, clamp, distance } from "../shared/math.js";
import { isStill } from "../shared/still.js";
import { runInView } from "../shared/view.js";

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
const ground = new Ground(sheet.querySelector("canvas"));

const units = [...sheet.querySelectorAll("[data-unit]")].map((element) => {
  const place = getPlace(element);
  const kind = element.dataset.unit;
  return { element, kind, blue: element.matches("button"), reach: REACH[kind], ...place, home: place };
});
const points = [...sheet.querySelectorAll(".gp-point")].map((element) => ({
  element,
  kind: "point",
  reach: REACH.point,
  start: element.dataset.side,
  side: "",
  blue: false,
  progress: 0,
  ...getPlace(element),
}));
const infantry = units.filter((unit) => unit.kind === "infantry");
const enemies = infantry.filter((unit) => !unit.blue);

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {import("./front-ground.js").Holder} Holder */
/** @typedef {(typeof units)[number]} Unit */
/** @typedef {(typeof points)[number]} CapturePoint */

let tour = [...TOUR];
let speech = 0;

/** @param {HTMLElement} element @returns {Point} */
function getPlace(element) {
  const x = Number(element.style.getPropertyValue("--x"));
  const y = (Number(element.style.getPropertyValue("--y")) * HEIGHT) / 100;
  return { x, y };
}

/** The units, and the points that somebody has captured. @returns {Holder[]} */
function getHolders() {
  return [...units, ...points.filter((point) => point.side !== "")];
}

/** @param {number} seconds @returns {void} */
function tick(seconds) {
  if (tour.length > 0 && walk(infantry[0], tour[0], 6 * seconds)) {
    tour.shift();
  }
  enemies.forEach((unit) => answer(unit, seconds));
  points.forEach((point) => capture(point, seconds));
  ground.advance(getHolders(), seconds);
  show();
}

/**
 * Russian infantry walks to lost ground near its post, keeps away from American units and else goes back.
 * @param {Unit} unit
 * @param {number} seconds
 * @returns {void}
 */
function answer(unit, seconds) {
  const near = units
    .filter((other) => other.blue && other.reach > 0)
    .map((other) => ({ other, away: distance(other, unit) }))
    .sort((a, b) => a.away - b.away)[0];
  if (near.away < 10) {
    walk(unit, { x: 2 * unit.x - near.other.x, y: 2 * unit.y - near.other.y - 0.1 }, 13 * seconds);
  } else if (near.away > 13) {
    walk(unit, ground.nearestLost(unit.home, 22) ?? unit.home, 3 * seconds);
  }
}

/**
 * A point changes hands when infantry of one side alone stands on it for a moment.
 * @param {CapturePoint} point
 * @param {number} seconds
 * @returns {void}
 */
function capture(point, seconds) {
  const near = infantry.filter((unit) => distance(unit, point) < CAPTURE_REACH);
  const side = near[0]?.blue ? "usa" : "russia";
  const isTaken = near.length > 0 && point.side !== side && near.every((unit) => unit.blue === near[0].blue);
  point.progress = isTaken ? point.progress + seconds / CAPTURE_SECONDS : 0;
  if (point.progress >= 1) {
    setSide(point, side);
  }
  point.element.classList.toggle("is-taken", isTaken && point.progress < 1);
}

/** @param {CapturePoint} point @param {string} side @returns {void} */
function setSide(point, side) {
  point.side = side;
  point.blue = side === "usa";
  point.progress = 0;
  point.element.dataset.side = side;
}

/** @param {Unit} unit @param {Point} goal @param {number} way @returns {boolean} True when the unit has arrived. */
function walk(unit, goal, way) {
  const { length, at } = axis(unit, goal);
  if (length < 0.4) {
    return true;
  }
  place(unit, at(Math.min(length, way)));
  return false;
}

/** @param {Unit} unit @param {Point} goal @returns {void} */
function place(unit, { x, y }) {
  unit.x = clamp(x, 3, 97);
  unit.y = clamp(y, 3, HEIGHT - 3);
  unit.element.style.setProperty("--x", unit.x.toFixed(2));
  unit.element.style.setProperty("--y", ((unit.y * 100) / HEIGHT).toFixed(2));
}

/**
 * A visitor moves a unit. Without motion the front jumps to its new place at once.
 * @param {Unit} unit
 * @param {Point} goal
 * @returns {void}
 */
function move(unit, goal) {
  tour = [];
  place(unit, goal);
  if (!isStill()) {
    return;
  }
  points.forEach((point) => capture(point, CAPTURE_SECONDS));
  ground.settle(getHolders());
  show();
}

/** @param {Unit} unit @returns {void} */
function makeMovable(unit) {
  const { element } = unit;
  element.addEventListener("pointerdown", (event) => {
    element.setPointerCapture(event.pointerId);
    element.classList.add("is-held");
  });
  element.addEventListener("pointermove", (event) => {
    if (!element.hasPointerCapture(event.pointerId)) {
      return;
    }
    const { x, y } = placeOn(sheet, event);
    move(unit, { x: x * 100, y: y * HEIGHT });
  });
  element.addEventListener("lostpointercapture", () => element.classList.remove("is-held"));
  element.addEventListener("keydown", (event) => {
    const [right, down] = getArrowStep(event);
    if (!right && !down) {
      return;
    }
    event.preventDefault();
    move(unit, { x: unit.x + right * KEY_STEP, y: unit.y + down * KEY_STEP });
    // Who moves a unit with the keys may not see the map.
    clearTimeout(speech);
    speech = setTimeout(() => (map.querySelector("[data-said]").textContent = share.firstElementChild.textContent), 900);
  });
}

function show() {
  const blue = ground.draw();
  share.style.setProperty("--usa-share", blue);
  share.querySelector('[data-side="usa"]').textContent = `${blue}%`;
  share.querySelector('[data-side="russia"]').textContent = `${100 - blue}%`;
}

function reset() {
  units.forEach((unit) => place(unit, unit.home));
  points.forEach((point) => setSide(point, point.start));
  ground.reset();
  ground.settle(getHolders());
  show();
}

units.filter((unit) => unit.blue).forEach(makeMovable);
share.querySelector("[data-reset]").addEventListener("click", reset);
reset();

runInView(sheet, () => everyFrame(tick));
