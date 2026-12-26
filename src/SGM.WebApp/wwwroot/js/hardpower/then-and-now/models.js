// The pointer moves the edge on the studio pictures too. The slider itself belongs to shared/compare.js. See ThenModels.razor.
import { placeOn } from "../shared/input.js";

const slider = document.querySelector("#models input");
const all = document.querySelector(".hp-models-all");

/** @param {PointerEvent} event @returns {void} */
function follow(event) {
  const model = event.target.closest(".hp-model");
  if (!model) {
    return;
  }
  slider.value = placeOn(model, event).x * 100;
  slider.dispatchEvent(new Event("input"));
}

all.addEventListener("pointermove", follow);
all.addEventListener("pointerdown", follow);
