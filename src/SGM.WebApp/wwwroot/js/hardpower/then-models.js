// One edge for all studio pictures, moved with the slider or straight on the pictures. See ThenModels.razor.

const section = document.querySelector("[data-models]");
const slider = section.querySelector("input");
const all = section.querySelector(".hp-models-all");

const update = () => section.style.setProperty("--at", slider.value);

/** @param {PointerEvent} event */
function follow(event) {
  const model = event.target.closest(".hp-model");
  if (!model) return;
  const { left, width } = model.getBoundingClientRect();
  slider.value = ((event.clientX - left) / width) * 100;
  update();
}

slider.addEventListener("input", update);
all.addEventListener("pointermove", follow);
all.addEventListener("pointerdown", follow);

update();
