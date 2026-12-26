// Fires a shell at a tank. During its flight the tank can back up or the launcher can shoot it down. See ArtillerySection.razor.
import { everyFrame } from "../shared/frames.js";
import { clamp, getAngle } from "../shared/math.js";
import { isStill } from "../shared/still.js";
import { onceInView } from "../shared/view.js";

const figure = document.querySelector("[data-shell]");
/** @param {string} name @returns {HTMLElement | SVGElement} */
const find = (name) => figure.querySelector(`[data-${name}]`);
const scene = find("scene");
const path = find("path");
const text = find("text");
const flash = figure.querySelector(".gp-shell-flash");
const fireButton = find("fire-shell");
const backButton = find("back");
const interceptButton = find("intercept");

/** @typedef {import("../shared/math.js").Point} Point */

const FLIGHT = 3.6;
/** The tank is safe from this distance on, in units of the drawing. */
const CLEAR = 170;
const LAUNCHER = { x: 1254, y: 334 };
/** An interceptor started later than this part of the flight comes too late. */
const LATEST = 0.7;
const FRAMES = 24;

const length = path.getTotalLength();
/** How much of the flight is over, 0 to 1. */
let flown = 0;
let speed = 0;
let moved = 0;
let isBacking = false;
/** @type {{ from: number, meet: number } | null} */
let interceptor = null;

/** @param {number} part @returns {Point & { angle: number }} */
function pointAt(part) {
  const here = path.getPointAtLength(length * part);
  const next = path.getPointAtLength(length * Math.min(part + 0.005, 1));
  return { x: here.x, y: here.y, angle: getAngle(next.x - here.x, next.y - here.y) };
}

/**
 * Plays a sheet of 6 by 4 pictures at a place.
 * @param {SVGSVGElement} element
 * @param {number} cell Size of one picture
 * @param {number} x
 * @param {number} y
 * @returns {void}
 */
function explode(element, cell, x, y) {
  element.setAttribute("x", x - element.getAttribute("width") / 2);
  element.setAttribute("y", y);
  element.classList.add("is-on");
  everyFrame((_, time) => {
    // With motion off one picture of the smoke stands for the whole explosion.
    const frame = isStill() ? 9 : Math.floor(time * 14);
    if (frame >= FRAMES || figure.dataset.state === "flying") {
      element.classList.remove("is-on");
      return false;
    }
    element.setAttribute("viewBox", `${(frame % 6) * cell} ${Math.floor(frame / 6) * cell} ${cell} ${cell}`);
    return !isStill();
  });
}

/** @param {number} part How much of the flight is over @returns {void} */
function draw(part) {
  const { x, y, angle } = pointAt(part);
  find("round").setAttribute("transform", `translate(${x} ${y}) rotate(${angle})`);
  find("trail").style.strokeDashoffset = 1 - part;
  find("tank").setAttribute("transform", `translate(${-moved} 0)`);
  find("gun").setAttribute("transform", `translate(${-9 * Math.max(0, 1 - part * 14)} 0)`);
  flash.classList.toggle("is-on", part > 0 && part < 0.05);
  scene.scrollLeft = (x / 1440) * scene.scrollWidth - scene.clientWidth / 2;
  if (interceptor) {
    drawInterceptor(part);
  }
}

/** @param {number} part @returns {void} */
function drawInterceptor(part) {
  const target = pointAt(interceptor.meet);
  const t = Math.min((part - interceptor.from) / (interceptor.meet - interceptor.from), 1);
  // It leaves along the tube, up and to the left, and then turns to the shell.
  const bend = { x: LAUNCHER.x - 130, y: LAUNCHER.y - 170 };
  const at = (k, axis) => (1 - k) ** 2 * LAUNCHER[axis] + 2 * (1 - k) * k * bend[axis] + k ** 2 * target[axis];
  const ahead = Math.min(t + 0.02, 1.02);
  const angle = getAngle(at(ahead, "x") - at(t, "x"), at(ahead, "y") - at(t, "y"));
  find("missile").setAttribute("transform", `translate(${at(t, "x")} ${at(t, "y")}) rotate(${angle})`);
}

/** @param {number} seconds @param {number} time @returns {boolean} */
function step(seconds, time) {
  if (isBacking) {
    speed = Math.min(speed + 190 * seconds, 150);
    moved += speed * seconds;
  }
  const goal = interceptor?.meet ?? 1;
  flown = Math.min(time / FLIGHT, goal);
  // With motion off the shell jumps a quarter at a time.
  draw(isStill() ? Math.floor(flown * 4) / 4 : flown);
  interceptButton.disabled = interceptor !== null || flown > LATEST;
  if (flown < goal) {
    return true;
  }
  end(interceptor ? "stopped" : moved > CLEAR ? "missed" : "hit");
  return false;
}

/** @param {"hit" | "missed" | "stopped"} state @returns {void} */
function end(state) {
  figure.dataset.state = state;
  text.textContent = text.dataset[state];
  find("round").classList.remove("is-on");
  find("missile").classList.remove("is-on");
  if (state === "stopped") {
    const { x, y } = pointAt(interceptor.meet);
    explode(find("burst"), 200, x, y - 125);
  } else {
    explode(find("blast"), 256, 905, 62);
  }
  // A button that gets disabled loses the focus to the body.
  const hadFocus = [backButton, interceptButton, document.body].includes(document.activeElement);
  backButton.disabled = interceptButton.disabled = true;
  fireButton.disabled = false;
  fireButton.textContent = fireButton.dataset.again;
  if (hadFocus) {
    fireButton.focus({ preventScroll: true });
  }
}

function fire() {
  flown = speed = moved = 0;
  isBacking = false;
  interceptor = null;
  figure.dataset.state = "flying";
  text.textContent = text.dataset.text;
  for (const last of figure.querySelectorAll(".is-on")) {
    last.classList.remove("is-on");
  }
  find("round").classList.add("is-on");
  fireButton.disabled = true;
  backButton.disabled = interceptButton.disabled = false;
  backButton.focus({ preventScroll: true });
  everyFrame(step);
}

fireButton.addEventListener("click", fire);
backButton.addEventListener("click", () => {
  isBacking = true;
  backButton.disabled = true;
  if (!interceptButton.disabled) {
    interceptButton.focus({ preventScroll: true });
  }
});
interceptButton.addEventListener("click", () => {
  interceptor = { from: flown, meet: clamp(flown + 0.2, 0.5, 0.86) };
  find("missile").classList.add("is-on");
  interceptButton.disabled = true;
});

// The pictures of the fire and the smoke are large, so they wait until the scene is near.
onceInView(
  figure,
  () => figure.querySelectorAll("[data-href]").forEach((picture) => picture.setAttribute("href", picture.dataset.href)),
  { rootMargin: "100% 0px" },
);
