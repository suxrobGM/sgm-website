// Goes through the weathers until somebody picks one. See ModesSection.razor.
import { runInView } from "../shared/view.js";

const view = document.querySelector("[data-weather]");
const inputs = [...view.querySelectorAll("input")];

/**
 * The picture is ready before it takes the place of the last one.
 * @param {HTMLInputElement} input
 * @returns {Promise<void>}
 */
async function load(input) {
  const { srcset, sizes } = input.parentElement.querySelector("img");
  await Object.assign(new Image(), { sizes, srcset }).decode().catch(() => {});
}

const stop = runInView(
  view,
  () => {
    let timer = setInterval(async () => {
      const input = inputs[(inputs.findIndex(({ checked }) => checked) + 1) % inputs.length];
      await load(input);
      if (timer) {
        input.checked = true;
      }
    }, 3000);
    return () => {
      clearInterval(timer);
      timer = 0;
    };
  },
  { threshold: 0.4 },
);
view.addEventListener("pointerdown", stop);
view.addEventListener("focusin", stop);
