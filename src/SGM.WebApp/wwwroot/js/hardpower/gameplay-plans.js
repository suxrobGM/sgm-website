// Drawing a battle plan with the gesture of the game: press, move toward a mark, and go on to draw a shape.
// A finger taps instead. See PlansMap.razor.
import { createBots } from "./gameplay-plans-bots.js";
import { drawShape } from "./gameplay-plans-shapes.js";
import { isStill } from "./still.js";

const RING_EDGE = 126;
const DEAD_ZONE = 26;
const MIN_LENGTH = 24;
const MAX_LENGTH = { arrow: 660, line: 530, circle: 260 };
const MARKS_PER_PLAYER = 5;
const LIFETIME = 60000;

const root = document.querySelector("[data-planner]");
const svg = root.querySelector("svg");
const layer = root.querySelector("[data-marks]");
const ring = root.querySelector("[data-ring]");
const ringName = root.querySelector("[data-name]");
const answer = root.querySelector("[data-answer-line]");
const entries = [...ring.querySelectorAll("[data-entry]")];
const types = [...root.querySelectorAll("button[data-mark]")].map((button) => ({
  button,
  id: button.dataset.mark,
  name: button.querySelector("strong").textContent,
  shape: button.dataset.shape,
  answer: button.dataset.answer,
  from: toPoint(button.dataset.from),
  to: toPoint(button.dataset.to),
}));

const bots = createBots(svg);

/** Marks on the map, oldest first. */
let marks = [];
/** "idle", "ring" while the marks are open, "draw" while a shape follows the pointer. */
let stage = "idle";
let isHeld = false;
/** Where the mark starts, and the middle of the ring, which keeps off the edges of the map. */
let start = { x: 0, y: 0 };
let center = start;
let picked = null;
/** Units of the map per pixel. The ring keeps its size on the screen. */
let unit = 1;
let draft = null;
/** Counts up whenever somebody takes over from the running example. */
let run = 0;
let isPlaying = false;
let hasStarted = false;
let isTouch = false;
let pressed = null;

function toPoint(text) {
  const [x, y] = text.split(" ").map(Number);
  return { x, y };
}

function place({ clientX, clientY }) {
  const { x, y } = new DOMPoint(clientX, clientY).matrixTransform(svg.getScreenCTM().inverse());
  return { x, y };
}

const wayFrom = (point) => Math.hypot(point.x - start.x, point.y - start.y);

function openRing(point) {
  start = point;
  picked = null;
  stage = "ring";
  unit = Math.max(1 / svg.getScreenCTM().a, 1);
  const box = svg.getBoundingClientRect();
  const first = place({ clientX: box.left, clientY: box.top });
  const last = place({ clientX: box.right, clientY: box.bottom });
  const margin = RING_EDGE * unit;
  const x = Math.min(Math.max(point.x, first.x + margin), last.x - margin);
  const y = Math.min(Math.max(point.y, first.y + margin), last.y - margin);
  ring.setAttribute("transform", `translate(${x} ${y}) scale(${unit})`);
  ring.classList.add("is-open");
  center = { x, y };
  pointAt(null);
}

function pointAt(type) {
  picked = type;
  entries.forEach((entry) => entry.classList.toggle("is-pointed", entry.dataset.entry === type?.id));
  ringName.textContent = type?.name ?? "";
  ring.classList.toggle("is-named", type !== null);
}

/** The mark that lies in the direction of the pointer. */
function pick(point) {
  const x = point.x - center.x;
  const y = point.y - center.y;
  if (Math.hypot(x, y) < DEAD_ZONE * unit) return null;
  const turn = Math.atan2(x, -y) / (Math.PI / 3);
  return types[(Math.round(turn) + 6) % 6];
}

function close() {
  stage = "idle";
  isHeld = false;
  picked = null;
  draft?.remove();
  draft = null;
  ring.classList.remove("is-open");
}

function startDrawing() {
  stage = "draw";
  ring.classList.remove("is-open");
  draft = createElement("is-draft");
}

function createElement(name) {
  const element = layer.appendChild(document.createElementNS(svg.namespaceURI, "g"));
  element.setAttribute("class", `gp-plan-mark ${name}`);
  return element;
}

/** Cuts the shape to the longest one the game allows, and turns a line so that its teeth point at the enemy. */
function ends(type, from, to) {
  const length = Math.hypot(to.x - from.x, to.y - from.y);
  const part = Math.min(1, MAX_LENGTH[type.shape] / length);
  const end = { x: from.x + (to.x - from.x) * part, y: from.y + (to.y - from.y) * part };
  return type.shape === "line" && !bots.isEnemyOnLeft(from, end) ? [end, from] : [from, end];
}

function draw(point) {
  if (Math.hypot(point.x - start.x, point.y - start.y) < MIN_LENGTH) return;
  draft.innerHTML = drawShape(picked.shape, ...ends(picked, start, point));
}

function put(type, from, to) {
  const isPoint = type.shape === "point";
  if (!isPoint && Math.hypot(to.x - from.x, to.y - from.y) < MIN_LENGTH) {
    close();
    return;
  }
  close();
  const [first, last] = isPoint ? [from, from] : ends(type, from, to);
  const element = createElement(`is-${type.shape}`);
  if (isPoint) {
    element.setAttribute("transform", `translate(${from.x} ${from.y}) scale(${unit})`);
    element.innerHTML = '<ellipse rx="11" ry="6"/><path d="M0 0V-24"/>';
    const badge = element.appendChild(entries.find((entry) => entry.dataset.entry === type.id).querySelector("[data-badge]").cloneNode(true));
    badge.setAttribute("transform", "translate(0 -44)");
  } else {
    element.innerHTML = drawShape(type.shape, first, last);
  }
  const mark = { id: type.id, from: first, to: last, element };
  setTimeout(() => remove(mark), LIFETIME);
  marks.push(mark);
  if (marks.length > MARKS_PER_PLAYER) remove(marks[0]);
  answer.textContent = type.answer;
  types.forEach(({ button }) => button.classList.toggle("is-placed", button === type.button));
  bots.follow(marks);
}

function remove(mark) {
  if (!marks.includes(mark)) return;
  mark.element.remove();
  marks = marks.filter((other) => other !== mark);
  bots.follow(marks);
}

/** A press in the middle of a gesture that goes on without a held button. */
function confirm(point) {
  if (stage === "draw") {
    put(picked, start, point);
    return;
  }
  const type = pick(point);
  if (!type) close();
  else if (type.shape === "point") put(type, start);
  else {
    pointAt(type);
    startDrawing();
    answer.textContent = `${type.name}: the next ${isTouch ? "tap" : "click"} sets the end.`;
  }
}

svg.addEventListener("pointerdown", (event) => {
  if (event.button !== 0) return;
  stopExample();
  isTouch = event.pointerType === "touch";
  pressed = { x: event.clientX, y: event.clientY };
  if (isTouch) return;
  event.preventDefault();
  const point = place(event);
  if (stage !== "idle") {
    confirm(point);
    return;
  }
  svg.setPointerCapture(event.pointerId);
  isHeld = true;
  openRing(point);
});

svg.addEventListener("pointermove", (event) => {
  if (stage === "idle" || event.pointerType === "touch") return;
  const point = place(event);
  if (stage === "ring") {
    pointAt(pick(point));
    if (isHeld && picked && picked.shape !== "point" && wayFrom(point) > RING_EDGE * unit) startDrawing();
  }
  if (stage === "draw") draw(point);
});

svg.addEventListener("pointerup", (event) => {
  const point = place(event);
  if (isTouch) {
    const isTap = pressed && Math.hypot(event.clientX - pressed.x, event.clientY - pressed.y) < 12;
    if (!isTap) return;
    if (stage === "idle") openRing(point);
    else confirm(point);
    return;
  }
  if (!isHeld) return;
  isHeld = false;
  if (stage === "draw") put(picked, start, point);
  else if (stage === "ring" && picked) confirm(point);
});

svg.addEventListener("pointercancel", () => (pressed = null));
svg.addEventListener("contextmenu", (event) => {
  if (stage === "idle") return;
  event.preventDefault();
  close();
});
addEventListener("keydown", (event) => event.key === "Escape" && stage !== "idle" && close());

function stopExample() {
  hasStarted = true;
  run++;
  if (isPlaying) close();
  isPlaying = false;
}

/** Shows the whole gesture by itself: the ring, the choice and the shape. */
async function play(type) {
  stopExample();
  if (isStill()) {
    put(type, type.from, type.to);
    return;
  }
  isPlaying = true;
  const mine = run;
  /** @returns {Promise<boolean>} False when somebody took over in the meantime. */
  const pause = async (time) => {
    await new Promise((resolve) => setTimeout(resolve, time));
    return mine === run;
  };
  openRing(type.from);
  if (!(await pause(450))) return;
  pointAt(type);
  if (!(await pause(450))) return;
  if (type.shape !== "point") {
    startDrawing();
    for (let part = 0.05; part <= 1; part += 0.05) {
      draw({ x: type.from.x + (type.to.x - type.from.x) * part, y: type.from.y + (type.to.y - type.from.y) * part });
      if (!(await pause(25))) return;
    }
  }
  isPlaying = false;
  put(type, type.from, type.to);
}

types.forEach((type) => type.button.addEventListener("click", () => play(type)));

let inView = false;
let last = 0;
function tick(now) {
  if (!inView) return;
  const seconds = Math.min(0.05, (now - last) / 1000);
  last = now;
  if (!isStill()) bots.tick(seconds);
  requestAnimationFrame(tick);
}

new IntersectionObserver(
  ([entry]) => {
    const wasInView = inView;
    inView = entry.isIntersecting;
    if (!inView || wasInView) return;
    last = performance.now();
    requestAnimationFrame(tick);
  },
).observe(svg);

// The first example runs without a click, so that the map shows what it is for. It is not read out.
answer.ariaLive = "off";
root.addEventListener("click", () => (answer.ariaLive = "polite"), { once: true, capture: true });
new IntersectionObserver(
  ([entry], observer) => {
    if (!entry.isIntersecting) return;
    observer.disconnect();
    if (!hasStarted) play(types[0]);
  },
  { threshold: 0.7 },
).observe(svg);

root.toggleAttribute("data-live", true);
