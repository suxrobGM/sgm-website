// The clip of a house that falls apart in two steps. The slider counts its frames. See InfantrySection.razor.
import { everyFrame } from "../shared/frames.js";
import { isStill } from "../shared/still.js";
import { onceInView } from "../shared/view.js";

/** Frames a second. */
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
  if (video.readyState > 0) {
    video.currentTime = (frame + 0.5) / RATE;
  }
}

/** Knocks out the first side once, to show what the slider does. @returns {void} */
function playOnce() {
  if (isStill()) {
    return;
  }
  everyFrame((_, time) => {
    if (isTouched) {
      return false;
    }
    slider.value = Math.min(time * RATE * 0.6, HALF);
    showHouse();
    return Number(slider.value) < HALF;
  });
}

slider.addEventListener("input", () => {
  isTouched = true;
  showHouse();
});
video.addEventListener("loadeddata", () => {
  video.classList.add("is-ready");
  showHouse();
});

onceInView(house, () => Object.assign(video, { preload: "auto", src: video.dataset.clip }), { rootMargin: "50% 0px" });
onceInView(video, playOnce, { threshold: 0.8 });

house.toggleAttribute("data-live", true);
showHouse();
