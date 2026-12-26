// The nuclear strike: launch, countdown and blast, or a stop on the way. See HomeStrike.razor.

const SECONDS = 10;
/** Second of the clip that shows the ring on the ground. The clip waits there for the countdown. */
const RING = 2.6;

const section = document.querySelector("[data-strike]");
const video = section.querySelector("video");
const clock = section.querySelector("[data-clock]");
const status = section.querySelector("[data-status]");
const launchButton = section.querySelector("[data-launch]");
const stopButton = section.querySelector("[data-stop]");

let left = 0;
let timer = 0;
/** True while moving pictures are off: the strike is told with two still pictures. */
let still = false;

/** @param {"ready" | "flight" | "blast" | "stopped" | "hit"} state */
function setState(state) {
  section.dataset.state = state;
  status.textContent = section.querySelector(`[data-for="${state}"]`)?.textContent ?? "";
}

/** @param {number} seconds */
function setClock(seconds) {
  left = seconds;
  clock.textContent = left > 0 ? left : "";
  document.dispatchEvent(new CustomEvent("hp:alert", { detail: left > 0 ? `Nuclear strike in ${left}` : "" }));
}

function launch() {
  if (section.dataset.state === "blast") return;
  still = document.documentElement.dataset.motion === "off";
  section.classList.toggle("is-still", still);
  setState("flight");
  setClock(SECONDS);
  timer = setInterval(tick, 1000);
  stopButton.focus({ preventScroll: true });

  if (!still) {
    video.src ||= video.dataset.clip;
    video.currentTime = 0;
    video.play().catch(() => {});
  }
}

function tick() {
  setClock(left - 1);
  if (left === 1 && !still) video.play().catch(() => {});
  if (left > 0) return;
  clearInterval(timer);
  leaveFlight(still ? "hit" : "blast");
}

function stop() {
  clearInterval(timer);
  setClock(0);
  video.pause();
  video.classList.remove("is-playing");
  leaveFlight("stopped");
}

/** @param {"blast" | "stopped" | "hit"} state */
function leaveFlight(state) {
  const hadFocus = document.activeElement === stopButton;
  setState(state);
  launchButton.textContent = "Launch again";
  if (hadFocus) launchButton.focus({ preventScroll: true });
}

video.addEventListener("playing", () => video.classList.add("is-playing"));
video.addEventListener("timeupdate", () => {
  if (left > 1 && video.currentTime >= RING) video.pause();
});
video.addEventListener("ended", () => setState("hit"));

// The button for all moving pictures also ends the clip. The countdown goes on.
document.addEventListener("hp:motion", () => {
  if (document.documentElement.dataset.motion !== "off" || !video.src) return;
  still = true;
  section.classList.add("is-still");
  video.pause();
  video.classList.remove("is-playing");
  if (section.dataset.state === "blast") setState("hit");
});

launchButton.addEventListener("click", launch);
stopButton.addEventListener("click", stop);
section.querySelector("[data-controls]").hidden = false;
