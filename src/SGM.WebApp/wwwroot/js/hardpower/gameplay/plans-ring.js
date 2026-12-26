// The ring of marks that opens around the place where a battle plan starts. See PlansMap.razor.
import { placeIn } from "../shared/input.js";
import { clamp } from "../shared/math.js";

/** How far the ring reaches, and the part in its middle that picks nothing. Both before scaling. */
export const RING_EDGE = 126;
const DEAD_ZONE = 26;

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {import("./plans.js").MarkType} MarkType */

export class Ring {
  #svg;
  #types;
  #ring;
  #name;
  /** The middle of the ring, which keeps off the edges of the map. */
  #center = { x: 0, y: 0 };

  /** @param {SVGSVGElement} svg @param {MarkType[]} types Clockwise from the top */
  constructor(svg, types) {
    this.#svg = svg;
    this.#types = types;
    this.#ring = svg.querySelector("[data-ring]");
    this.#name = this.#ring.querySelector("[data-name]");
  }

  /** Units of the map per pixel. The ring and the marks keep their size on the screen. @returns {number} */
  get scale() {
    return Math.max(1 / this.#svg.getScreenCTM().a, 1);
  }

  /** @param {Point} point @returns {void} */
  open(point) {
    const scale = this.scale;
    const box = this.#svg.getBoundingClientRect();
    const first = placeIn(this.#svg, { clientX: box.left, clientY: box.top });
    const last = placeIn(this.#svg, { clientX: box.right, clientY: box.bottom });
    const margin = RING_EDGE * scale;
    this.#center = {
      x: clamp(point.x, first.x + margin, last.x - margin),
      y: clamp(point.y, first.y + margin, last.y - margin),
    };
    this.#ring.setAttribute("transform", `translate(${this.#center.x} ${this.#center.y}) scale(${scale})`);
    this.#ring.classList.add("is-open");
  }

  close() {
    this.#ring.classList.remove("is-open");
  }

  /** The mark that lies in the direction of the pointer. @param {Point} point @returns {MarkType | null} */
  pick(point) {
    const x = point.x - this.#center.x;
    const y = point.y - this.#center.y;
    if (Math.hypot(x, y) < DEAD_ZONE * this.scale) {
      return null;
    }
    const turn = Math.atan2(x, -y) / (Math.PI / 3);
    return this.#types[(Math.round(turn) + 6) % 6];
  }

  /** @param {MarkType | null} type @returns {void} */
  highlight(type) {
    this.#types.forEach((other) => other.entry.classList.toggle("is-pointed", other === type));
    this.#name.textContent = type?.name ?? "";
    this.#ring.classList.toggle("is-named", type !== null);
  }
}
