// The mortars on the cross-section: shells in a high arc, and the explosion where they hit. See ScoutingGround.razor.
import { isStill } from "../shared/still.js";

/** @typedef {import("../shared/math.js").Point} Point */

export class Mortars {
  #layer;
  /** Counts up when the shells in the air no longer count. */
  #round = 0;

  /** @param {SVGGElement} layer Where the shells fly */
  constructor(layer) {
    this.#layer = layer;
  }

  /** Of four shells the last one hits. @param {Point} target @param {() => void} hit @returns {void} */
  fireAt(target, hit) {
    const thisRound = this.#round;
    const land = () => {
      if (this.#round === thisRound) {
        hit();
      }
    };
    if (isStill()) {
      setTimeout(land, 2500);
      return;
    }
    for (let i = 0; i < 4; i++) {
      const start = 82 + (i % 2) * 58;
      const end = target.x + [-26, 18, -8, 0][i];
      const top = -240 - (end - start) * 0.12;
      const shell = this.#layer.appendChild(document.createElementNS(this.#layer.namespaceURI, "path"));
      shell.setAttribute("pathLength", "1");
      shell.setAttribute("d", `M${start} 396Q${(start + end) / 2} ${top} ${end} ${target.y - 6}`);
      const flight = shell.animate([{ strokeDashoffset: 0.09 }, { strokeDashoffset: -1 }], {
        duration: 1500,
        delay: 500 + i * 260,
        easing: "cubic-bezier(.3,.6,.7,.4)",
        fill: "both",
      });
      flight.onfinish = () => {
        shell.remove();
        if (i === 3) {
          land();
        }
      };
    }
  }

  stop() {
    this.#round++;
    this.#layer.replaceChildren();
  }
}

/** The fire goes out first, and the smoke hangs on for a moment. @param {SVGGElement} blast @returns {void} */
export function explode(blast) {
  if (isStill()) {
    return;
  }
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
