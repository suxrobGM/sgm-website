// The cross-section of the ground: a scout moves along it, only what it sees is lit, and mortars fire at what it finds.
// See ScoutingGround.razor.
import { isStill } from "./still.js";

/** How far a car sees on flat ground, and how much farther per unit of height. */
const CAR_SIGHT = 330;
const HEIGHT_BONUS = 1.6;
const DRONE_SIGHT = 470;
const DRONE_HEIGHT = 96;
const WOODS_SIGHT = 60;
/** Where the jamming begins and where the drone goes from there. */
const JAM_EDGE = 812;
const DRONE_HOME = 300;
/** The car drives up the first hill by itself until somebody moves it. */
const TOUR_END = 455;
const FLAT = 430;
/** Part of the world a phone shows. */
const NARROW = 460;
/** How long the text about a hit stays, in milliseconds. */
const HIT_TEXT = 4000;

const root = document.querySelector("[data-ground]");
const svg = root.querySelector("svg");
const sight = root.querySelector("[data-sight]");
const beam = root.querySelector("[data-beam]");
const jam = root.querySelector("[data-jam]");
const shells = root.querySelector("[data-shells]");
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
  isHit: false,
  isTarget: false,
}));
const jammer = enemies[2];
const profile = root.dataset.profile.split(" ").map((point) => Number(point.split(",")[1]));
const blocks = [...root.querySelectorAll(".gp-land:not(.is-lit) [data-block]")].map((block) => block.dataset.block.split(" ").map(Number));
const width = Number(slider.max);
const narrow = matchMedia("(max-width: 700px)");

let kind = "car";
let x = Number(slider.value);
let goal = x;
let isTouring = true;
let isJammed = false;
let frame = 0;
let last = 0;
let round = 0;
let lastHit = -HIT_TEXT;

/** Height of the bare ground. */
function groundAt(at) {
  const place = Math.min(Math.max(at / 20, 0), profile.length - 1.001);
  const i = Math.floor(place);
  return profile[i] + (profile[i + 1] - profile[i]) * (place - i);
}

/** Height of the ground with the trees and the house on it. Between the trees a scout still sees a few steps. */
function coverAt(at) {
  const block = blocks.find(([from, to]) => at >= from && at <= to);
  if (!block || (Math.abs(at - x) < WOODS_SIGHT && x >= block[0] && x <= block[1])) return groundAt(at);
  return groundAt(at) - block[2];
}

function eye() {
  if (kind === "drone") return { x, y: DRONE_HEIGHT, range: DRONE_SIGHT };
  const ground = groundAt(x);
  return { x, y: ground - 38, range: CAR_SIGHT + (FLAT - ground) * HEIGHT_BONUS };
}

/** The outline of everything the scout sees, ray by ray. */
function lightUp(from) {
  const [first, last] = kind === "drone" ? [8, 172] : [-26, 206];
  const isOpen = (way, dx, dy) => way < from.range && from.y + dy * way < coverAt(from.x + dx * way);
  const rays = [];
  for (let angle = first; angle <= last; angle += 0.5) {
    const dx = Math.cos((angle * Math.PI) / 180);
    const dy = Math.sin((angle * Math.PI) / 180);
    let way = 24;
    while (isOpen(way, dx, dy)) way += 5;
    for (let back = 2.5; back > 0.3; back /= 2) way += isOpen(way - back, dx, dy) ? 0 : -back;
    // The light goes a little below the surface, so that the cut through the ground shows.
    const depth = way < from.range ? 46 : 0;
    rays.push(`${(from.x + dx * way).toFixed(1)} ${(from.y + dy * way + depth).toFixed(1)}`);
  }
  sight.setAttribute("d", `M${from.x} ${from.y}L${rays.join("L")}Z`);
  beam.setAttribute("cx", from.x);
  beam.setAttribute("cy", from.y);
  beam.setAttribute("r", from.range);
}

function canSee(from, enemy) {
  const dx = enemy.x - from.x;
  const dy = enemy.y - enemy.top * 0.8 - from.y;
  const away = Math.hypot(dx, dy);
  if (away > from.range || Math.abs(dx) > enemy.reach) return false;
  const isBehindOwnTrees = enemy.reach < Infinity;
  for (let way = 24; way < away - 30; way += 5) {
    const part = way / away;
    const at = from.x + dx * part;
    if (from.y + dy * part > (isBehindOwnTrees ? groundAt(at) : coverAt(at))) return false;
  }
  return true;
}

function show() {
  const from = eye();
  scouts[kind].setAttribute("transform", `translate(${x.toFixed(1)} ${kind === "drone" ? DRONE_HEIGHT : groundAt(x).toFixed(1)})`);
  wheels.setAttribute("transform", `rotate(${slopeAt(x)})`);
  lightUp(from);
  for (const enemy of enemies) {
    const isSeen = !enemy.isHit && canSee(from, enemy);
    enemy.element.classList.toggle("is-seen", isSeen);
    if (isSeen && !enemy.isTarget) fireAt(enemy);
  }
  const seen = enemies.find((enemy) => enemy.isTarget && !enemy.isHit);
  say(seen?.text ?? idleText());
  if (narrow.matches) svg.setAttribute("viewBox", `${Math.min(Math.max(x - NARROW * 0.38, 0), width - NARROW)} 0 ${NARROW} 520`);
  else svg.setAttribute("viewBox", `0 0 ${width} 520`);
}

/** Slope of the ground under the wheels, in degrees. */
function slopeAt(at) {
  return ((Math.atan2(groundAt(at + 18) - groundAt(at - 18), 36) * 180) / Math.PI).toFixed(1);
}

function idleText() {
  if (enemies.every((enemy) => enemy.isHit)) return status.dataset.done;
  const { idle, jammed } = choices.find((choice) => choice.dataset.choose === kind).dataset;
  if (isJammed) return jammed;
  return performance.now() - lastHit < HIT_TEXT ? status.dataset.hit : idle;
}

function say(text) {
  // The first drive runs by itself, so nobody asked to hear about it.
  status.ariaLive = isTouring ? "off" : "polite";
  if (status.textContent !== text) status.textContent = text;
}

/** Four shells fly in a high arc, and the last one hits. */
function fireAt(enemy) {
  enemy.isTarget = true;
  const thisRound = round;
  const land = () => {
    if (round === thisRound) hit(enemy);
  };
  if (isStill()) {
    setTimeout(land, 2500);
    return;
  }
  for (let i = 0; i < 4; i++) {
    const start = 82 + (i % 2) * 58;
    const end = enemy.x + [-26, 18, -8, 0][i];
    const path = shells.appendChild(document.createElementNS(svg.namespaceURI, "path"));
    path.setAttribute("pathLength", "1");
    path.setAttribute("d", `M${start} 396Q${(start + end) / 2} ${-240 - (end - start) * 0.12} ${end} ${enemy.y - 6}`);
    const flight = path.animate([{ strokeDashoffset: 0.09 }, { strokeDashoffset: -1 }], {
      duration: 1500,
      delay: 500 + i * 260,
      easing: "cubic-bezier(.3,.6,.7,.4)",
      fill: "both",
    });
    flight.onfinish = () => {
      path.remove();
      if (i === 3) land();
    };
  }
}

/** The fire goes out first, and the smoke hangs on for a moment. */
function explode(blast) {
  const timing = { duration: 1400 };
  const [smoke, ...flames] = blast.children;
  blast.animate([{ opacity: 1 }, { opacity: 0.9, offset: 0.4 }, { opacity: 0 }], timing);
  smoke.animate([{ transform: "scale(.2)", easing: "ease-out" }, { transform: "scale(1.3)" }], timing);
  for (const flame of flames) {
    flame.animate(
      [
        { transform: "scale(.2)", opacity: 1, easing: "ease-out" },
        { transform: "scale(1.2)", opacity: 1, offset: 0.15 },
        { transform: "scale(1)", opacity: 1, offset: 0.25 },
        { transform: "scale(.6)", opacity: 0, offset: 0.5 },
        { transform: "scale(.6)", opacity: 0 },
      ],
      timing,
    );
  }
}

function hit(enemy) {
  enemy.isHit = true;
  lastHit = performance.now();
  setTimeout(show, HIT_TEXT + 50);
  enemy.element.classList.add("is-hit");
  if (enemy === jammer) {
    jam.classList.add("is-off");
    isJammed = false;
  }
  if (!isStill()) {
    explode(enemy.element.querySelector(".gp-ground-blast"));
  }
  show();
}

function tick(now) {
  const seconds = Math.min(0.05, (now - last) / 1000);
  last = now;
  const speed = isTouring ? 90 : isJammed ? 420 : 1600;
  const step = Math.max(-speed * seconds, Math.min(speed * seconds, goal - x));
  x += step;
  if (kind === "drone" && !jammer.isHit && x > JAM_EDGE) {
    isJammed = true;
    goal = DRONE_HOME;
  }
  if (isTouring || isJammed) slider.value = x;
  show();
  frame = Math.abs(goal - x) > 0.5 ? requestAnimationFrame(tick) : 0;
}

/** @param {number} to */
function go(to) {
  goal = Math.min(Math.max(to, 0), width);
  if (isStill()) {
    x = goal;
    if (kind === "drone" && !jammer.isHit && x > JAM_EDGE) {
      isJammed = true;
      x = goal = DRONE_HOME;
    }
    slider.value = x;
    show();
    return;
  }
  if (frame) return;
  last = performance.now();
  frame = requestAnimationFrame(tick);
}

function choose(next) {
  kind = next;
  isJammed = false;
  isTouring = false;
  choices.forEach((choice) => choice.setAttribute("aria-pressed", String(choice.dataset.choose === kind)));
  for (const [name, scout] of Object.entries(scouts)) scout.classList.toggle("is-current", name === kind);
  if (kind === "drone" && !jammer.isHit && x > JAM_EDGE) x = goal = JAM_EDGE - 60;
  slider.value = x;
  go(goal);
  show();
}

function reset() {
  round++;
  lastHit = -HIT_TEXT;
  shells.replaceChildren();
  for (const enemy of enemies) {
    enemy.isHit = enemy.isTarget = false;
    enemy.element.classList.remove("is-hit");
  }
  jam.classList.remove("is-off");
  x = goal = 230;
  choose("car");
}

slider.addEventListener("input", () => {
  isTouring = false;
  isJammed = false;
  go(Number(slider.value));
});

// The scout also follows a mouse that is pressed on the picture, or a finger that moves sideways.
function follow(event) {
  const box = svg.getBoundingClientRect();
  const { x: left, width: shown } = svg.viewBox.baseVal;
  slider.value = left + ((event.clientX - box.left) / box.width) * shown;
  slider.dispatchEvent(new Event("input"));
}
svg.addEventListener("pointerdown", (event) => event.pointerType === "mouse" && follow(event));
svg.addEventListener("pointermove", (event) => event.pointerType === "mouse" && event.buttons === 1 && follow(event));

choices.forEach((choice) => choice.addEventListener("click", () => choose(choice.dataset.choose)));
root.querySelector("[data-reset]").addEventListener("click", reset);
narrow.addEventListener("change", show);

root.querySelector("[data-controls]").hidden = false;
root.toggleAttribute("data-live", true);
scouts.car.classList.add("is-current");
show();

new IntersectionObserver(
  ([entry], observer) => {
    if (!entry.isIntersecting) return;
    observer.disconnect();
    if (isTouring) go(TOUR_END);
  },
  { threshold: 0.6 },
).observe(svg);
