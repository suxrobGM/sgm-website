// Drawing a battle plan with the gesture of the game: press, move toward a mark, and go on to draw a shape.
// A finger taps instead. See PlansMap.razor.
import { everyFrame } from "../shared/frames.js";
import { placeIn } from "../shared/input.js";
import { axis, distance } from "../shared/math.js";
import { isStill } from "../shared/still.js";
import { onceInView, runInView } from "../shared/view.js";
import { Bots } from "./plans-bots.js";
import { Marks } from "./plans-marks.js";
import { Ring, RING_EDGE } from "./plans-ring.js";

/** A finger that moves this far, in pixels, does not tap. */
const TAP = 12;

const root = document.querySelector("[data-planner]");
const svg = root.querySelector("svg");
const answer = root.querySelector("[data-answer-line]");
const types = [...root.querySelectorAll("button[data-mark]")].map((button) => ({
  button,
  entry: root.querySelector(`[data-entry="${button.dataset.mark}"]`),
  id: button.dataset.mark,
  name: button.querySelector("strong").textContent,
  shape: button.dataset.shape,
  answer: button.dataset.answer,
  from: toPoint(button.dataset.from),
  to: toPoint(button.dataset.to),
}));

const bots = new Bots(svg);
const marks = new Marks(root.querySelector("[data-marks]"), bots);
const ring = new Ring(svg, types);

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {(typeof types)[number]} MarkType */

/** "idle", "ring" while the marks are open, "draw" while a shape follows the pointer. */
let stage = "idle";
let isHeld = false;
/** Where the mark starts. */
let start = { x: 0, y: 0 };
/** @type {MarkType | null} */
let picked = null;
/** Counts up whenever somebody takes over from the running example. */
let run = 0;
let isPlaying = false;
let isTouch = false;
/** @type {PointerEvent | null} */
let pressed = null;

/** @param {string} text @returns {Point} */
function toPoint(text) {
  const [x, y] = text.split(" ").map(Number);
  return { x, y };
}

/** @param {Point} point @returns {void} */
function openRing(point) {
  start = point;
  stage = "ring";
  ring.open(point);
  pointAt(null);
}

/** @param {MarkType | null} type @returns {void} */
function pointAt(type) {
  picked = type;
  ring.highlight(type);
}

function close() {
  stage = "idle";
  isHeld = false;
  picked = null;
  ring.close();
  marks.removeDraft();
}

function startDrawing() {
  stage = "draw";
  ring.close();
}

/** @param {MarkType} type @param {Point} from @param {Point} [to] @returns {void} */
function put(type, from, to) {
  close();
  if (!marks.put(type, from, to, ring.scale)) {
    return;
  }
  answer.textContent = type.answer;
  types.forEach(({ button }) => button.classList.toggle("is-placed", button === type.button));
}

/** A press in the middle of a gesture that goes on without a held button. @param {Point} point @returns {void} */
function confirm(point) {
  if (stage === "draw") {
    put(picked, start, point);
    return;
  }
  const type = ring.pick(point);
  if (!type) {
    close();
  } else if (type.shape === "point") {
    put(type, start);
  } else {
    pointAt(type);
    startDrawing();
    answer.textContent = `${type.name}: ${isTouch ? answer.dataset.tap : answer.dataset.click}`;
  }
}

svg.addEventListener("pointerdown", (event) => {
  if (event.button !== 0) {
    return;
  }
  stopExample();
  isTouch = event.pointerType === "touch";
  pressed = event;
  if (isTouch) {
    return;
  }
  event.preventDefault();
  const point = placeIn(svg, event);
  if (stage !== "idle") {
    confirm(point);
    return;
  }
  svg.setPointerCapture(event.pointerId);
  isHeld = true;
  openRing(point);
});

svg.addEventListener("pointermove", (event) => {
  if (stage === "idle" || isPlaying || event.pointerType === "touch") {
    return;
  }
  const point = placeIn(svg, event);
  if (stage === "ring") {
    pointAt(ring.pick(point));
    const isPastRing = distance(start, point) > RING_EDGE * ring.scale;
    if (isHeld && isPastRing && picked && picked.shape !== "point") {
      startDrawing();
    }
  }
  if (stage === "draw") {
    marks.draw(picked, start, point);
  }
});

svg.addEventListener("pointerup", (event) => {
  const point = placeIn(svg, event);
  if (isTouch) {
    if (distance(pressed, event) >= TAP) {
      return;
    }
    if (stage === "idle") {
      openRing(point);
    } else {
      confirm(point);
    }
    return;
  }
  if (!isHeld) {
    return;
  }
  isHeld = false;
  if (stage === "draw") {
    put(picked, start, point);
  } else if (stage === "ring" && picked) {
    confirm(point);
  }
});

svg.addEventListener("contextmenu", (event) => {
  if (stage === "idle") {
    return;
  }
  event.preventDefault();
  cancel();
});
addEventListener("keydown", (event) => event.key === "Escape" && stage !== "idle" && cancel());

function cancel() {
  stopExample();
  close();
}

function stopExample() {
  run++;
  if (isPlaying) {
    close();
  }
  isPlaying = false;
}

/**
 * Shows the whole gesture by itself: the ring, the choice and the shape.
 * @param {MarkType} type
 * @returns {Promise<void>}
 */
async function play(type) {
  stopExample();
  if (isStill()) {
    put(type, type.from, type.to);
    return;
  }
  isPlaying = true;
  const mine = run;
  /** @param {number} time @returns {Promise<boolean>} False when somebody took over in the meantime. */
  const pause = async (time) => {
    await new Promise((resolve) => setTimeout(resolve, time));
    return mine === run;
  };
  openRing(type.from);
  if (!(await pause(450))) {
    return;
  }
  pointAt(type);
  if (!(await pause(450))) {
    return;
  }
  if (type.shape !== "point") {
    startDrawing();
    const { length, at } = axis(type.from, type.to);
    for (let part = 0.05; part <= 1; part += 0.05) {
      marks.draw(type, type.from, at(length * part));
      if (!(await pause(25))) {
        return;
      }
    }
  }
  isPlaying = false;
  put(type, type.from, type.to);
}

types.forEach((type) => type.button.addEventListener("click", () => play(type)));

runInView(svg, () => everyFrame((seconds) => bots.tick(seconds)));

// The first example runs without a click, so that the map shows what it is for. It is not read out.
answer.ariaLive = "off";
root.addEventListener("click", () => (answer.ariaLive = "polite"), { once: true, capture: true });
onceInView(svg, () => run === 0 && play(types[0]), { threshold: 0.7 });
