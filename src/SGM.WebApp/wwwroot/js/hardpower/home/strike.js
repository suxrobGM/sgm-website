// The nuclear strike: countdown, launch and blast, or a stop before the launch. See HomeStrike.razor.
import { isStill } from "../shared/still.js";

const SECONDS = 10;
/** Second of the clip before the launch. The clip waits there for the countdown. */
const HOLD = 0.1;

const section = document.querySelector("[data-strike]");
const video = section.querySelector("video");
const clock = section.querySelector("[data-clock]");
const status = section.querySelector("[data-status]");
const startButton = section.querySelector("[data-start]");
const stopButton = section.querySelector("[data-stop]");

let left = 0;
let timer = 0;
/** True while moving pictures are off: the strike is told with still pictures. */
let still = false;

/** @param {"ready" | "countdown" | "blast" | "stopped" | "hit"} state @returns {void} */
function setState(state) {
  section.dataset.state = state;
  status.textContent = section.querySelector(`[data-for="${state}"]`)?.textContent ?? "";
}

/** @param {number} seconds @returns {void} */
function setClock(seconds) {
  left = seconds;
  clock.textContent = left > 0 ? left : "";
  document.dispatchEvent(new CustomEvent("hp:alert", { detail: left > 0 ? `${section.dataset.alert} ${left}` : "" }));
}

function start() {
  if (section.dataset.state === "blast") {
    return;
  }
  still = isStill();
  section.classList.toggle("is-still", still);
  setState("countdown");
  setClock(SECONDS);
  timer = setInterval(tick, 1000);
  stopButton.focus({ preventScroll: true });

  if (!still) {
    if (!video.src || video.error) {
      video.src = video.dataset.clip;
    }
    video.currentTime = 0;
    video.play().catch(() => {});
  }
}

function tick() {
  setClock(left - 1);
  if (left > 0) {
    return;
  }
  clearInterval(timer);
  if (!still) {
    video.play().catch(() => {});
  }
  leaveCountdown(still ? "hit" : "blast");
}

function stop() {
  clearInterval(timer);
  setClock(0);
  video.pause();
  leaveCountdown("stopped");
}

/** @param {"blast" | "stopped" | "hit"} state @returns {void} */
function leaveCountdown(state) {
  const hadFocus = document.activeElement === stopButton;
  setState(state);
  startButton.textContent = startButton.dataset.again;
  if (hadFocus) {
    startButton.focus({ preventScroll: true });
  }
}

video.addEventListener("playing", () => video.classList.add("is-playing"));
video.addEventListener("timeupdate", () => {
  if (left > 0 && video.currentTime >= HOLD) {
    video.pause();
  }
});
video.addEventListener("ended", () => setState("hit"));

/** Goes on with the still pictures. The countdown does not stop. @returns {void} */
function dropClip() {
  still = true;
  section.classList.add("is-still");
  video.pause();
  video.classList.remove("is-playing");
  if (section.dataset.state === "blast") {
    setState("hit");
  }
}

video.addEventListener("error", dropClip);
document.addEventListener("hp:motion", () => {
  if (isStill() && video.src) {
    dropClip();
  }
});

startButton.addEventListener("click", start);
stopButton.addEventListener("click", stop);
