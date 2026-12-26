// The cross-section of the ground: a scout moves along it, only what it sees is lit, and mortars fire at what it finds.
// See ScoutingGround.razor.
import { everyFrame } from "../shared/frames.js";
import { placeOn } from "../shared/input.js";
import { clamp, getAngle } from "../shared/math.js";
import { isStill } from "../shared/still.js";
import { onceInView } from "../shared/view.js";
import { Mortars, explode } from "./scouting-fire.js";
import { Sight } from "./scouting-sight.js";

/** Where the jamming begins and where the drone goes from there. */
const JAM_EDGE = 812;
const DRONE_HOME = 300;
/** The car drives up the first hill by itself until somebody moves it. */
const TOUR_END = 455;
/** Part of the world a phone shows. */
const NARROW = 460;
/** How long the text about a hit stays, in milliseconds. */
const HIT_TEXT = 4000;

const root = document.querySelector("[data-ground]");
const svg = root.querySelector("svg");
const jam = root.querySelector("[data-jam]");
const slider = root.querySelector("[data-place]");
const status = root.querySelector("[data-status]");
const choices = [...root.querySelectorAll("[data-choose]")];
const scouts = Object.fromEntries([...root.querySelectorAll("[data-scout]")].map((scout) => [scout.dataset.scout, scout]));
const wheels = root.querySelector("[data-tilt]");
const enemies = [...root.querySelectorAll("[data-enemy]")].map((element) => ({
  element,
  text: element.dataset.enemy,
  x: Number(element.dataset.x),
  y: Number(element.dataset.y),
  top: Number(element.dataset.top),
  reach: Number(element.dataset.reach) || Infinity,
  isTarget: false,
  isHit: false,
}));
const jammer = enemies.find(({ element }) => element.dataset.kind === "jammer");
const width = Number(slider.max);
const narrow = matchMedia("(max-width: 700px)");

const sight = new Sight(root);
const mortars = new Mortars(root.querySelector("[data-shells]"));

/** @typedef {(typeof enemies)[number]} Enemy */

let kind = "car";
let x = Number(slider.value);
let goal = x;
let isTouring = true;
let isJammed = false;
let isDriving = false;
let lastHit = -Infinity;

function show() {
  const eye = sight.getEye(kind, x);
  moveScout(eye);
  sight.lightUp(eye);
  for (const enemy of enemies) {
    const isSeen = !enemy.isHit && sight.canSee(eye, enemy);
    enemy.element.classList.toggle("is-seen", isSeen);
    if (!isSeen || enemy.isTarget) {
      continue;
    }
    enemy.isTarget = true;
    mortars.fireAt(enemy, () => hit(enemy));
  }
  const target = enemies.find((enemy) => enemy.isTarget && !enemy.isHit);
  say(target?.text ?? getIdleText());
}

/** A phone follows it with the picture. @param {import("./scouting-sight.js").Eye} eye @returns {void} */
function moveScout(eye) {
  const height = kind === "drone" ? eye.y : sight.getGround(x).toFixed(1);
  scouts[kind].setAttribute("transform", `translate(${x.toFixed(1)} ${height})`);
  const slope = getAngle(36, sight.getGround(x + 18) - sight.getGround(x - 18));
  wheels.setAttribute("transform", `rotate(${slope.toFixed(1)})`);
  const left = clamp(x - NARROW * 0.38, 0, width - NARROW);
  svg.setAttribute("viewBox", narrow.matches ? `${left} 0 ${NARROW} 520` : `0 0 ${width} 520`);
}

/** @returns {string} */
function getIdleText() {
  if (enemies.every((enemy) => enemy.isHit)) {
    return status.dataset.done;
  }
  const { idle, jammed } = choices.find((choice) => choice.dataset.choose === kind).dataset;
  if (isJammed) {
    return jammed;
  }
  return performance.now() - lastHit < HIT_TEXT ? status.dataset.hit : idle;
}

/** @param {string} text @returns {void} */
function say(text) {
  // The first drive runs by itself, so nobody asked to hear about it.
  status.ariaLive = isTouring ? "off" : "polite";
  if (status.textContent !== text) {
    status.textContent = text;
  }
}

/** @param {Enemy} enemy @returns {void} */
function hit(enemy) {
  enemy.isHit = true;
  enemy.element.classList.add("is-hit");
  explode(enemy.element.querySelector(".gp-ground-blast"));
  if (enemy === jammer) {
    jam.classList.add("is-off");
    isJammed = false;
  }
  lastHit = performance.now();
  setTimeout(show, HIT_TEXT + 50);
  show();
}

/** @returns {boolean} */
const isInJamming = () => kind === "drone" && !jammer.isHit && x > JAM_EDGE;

/** @param {number} seconds @returns {boolean} */
function tick(seconds) {
  const way = (isTouring ? 90 : isJammed ? 420 : 1600) * seconds;
  x += clamp(goal - x, -way, way);
  if (isInJamming()) {
    isJammed = true;
    goal = DRONE_HOME;
  }
  if (isTouring || isJammed) {
    slider.value = x;
  }
  show();
  isDriving = Math.abs(goal - x) > 0.5;
  return isDriving;
}

/** @param {number} to @returns {void} */
function go(to) {
  goal = clamp(to, 0, width);
  if (isStill()) {
    x = goal;
    if (isInJamming()) {
      isJammed = true;
      x = goal = DRONE_HOME;
    }
    slider.value = x;
    show();
    return;
  }
  if (!isDriving) {
    everyFrame(tick);
  }
  isDriving = true;
}

/** @param {"car" | "drone"} next @returns {void} */
function choose(next) {
  kind = next;
  isJammed = false;
  isTouring = false;
  choices.forEach((choice) => (choice.ariaPressed = choice.dataset.choose === kind));
  for (const [name, scout] of Object.entries(scouts)) {
    scout.classList.toggle("is-current", name === kind);
  }
  if (isInJamming()) {
    x = goal = JAM_EDGE - 60;
  }
  slider.value = x;
  go(goal);
  show();
}

function reset() {
  mortars.stop();
  for (const enemy of enemies) {
    enemy.isHit = enemy.isTarget = false;
    enemy.element.classList.remove("is-hit");
  }
  jam.classList.remove("is-off");
  lastHit = -Infinity;
  x = goal = Number(slider.defaultValue);
  choose("car");
}

slider.addEventListener("input", () => {
  isTouring = false;
  isJammed = false;
  go(Number(slider.value));
});

/** The scout also follows a mouse that is pressed on the picture. @param {PointerEvent} event @returns {void} */
function follow(event) {
  if (event.pointerType !== "mouse" || event.buttons !== 1) {
    return;
  }
  const { x: left, width: shown } = svg.viewBox.baseVal;
  slider.value = left + placeOn(svg, event).x * shown;
  slider.dispatchEvent(new Event("input"));
}
svg.addEventListener("pointerdown", follow);
svg.addEventListener("pointermove", follow);

choices.forEach((choice) => choice.addEventListener("click", () => choose(choice.dataset.choose)));
root.querySelector("[data-reset]").addEventListener("click", reset);
narrow.addEventListener("change", show);

root.toggleAttribute("data-live", true);
scouts.car.classList.add("is-current");
show();

onceInView(svg, () => isTouring && go(TOUR_END), { threshold: 0.6 });
