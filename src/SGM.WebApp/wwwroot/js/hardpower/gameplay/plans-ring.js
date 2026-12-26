// The ring of marks that opens around the place where a battle plan starts. See PlansMap.razor.
import { placeIn } from "../shared/input.js";
import { clamp } from "../shared/math.js";

/** How far the ring reaches, and the part in its middle that picks nothing. Both before scaling. */
export const RING_EDGE = 126;
const DEAD_ZONE = 26;

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {import("./plans.js").MarkType} MarkType */
/**
 * @typedef {object} Ring
 * @property {(point: Point) => void} open
 * @property {() => void} close
 * @property {(point: Point) => MarkType | null} pick
 * @property {(type: MarkType | null) => void} highlight
 * @property {() => number} getScale
 */

/** @param {SVGSVGElement} svg @param {MarkType[]} types Clockwise from the top @returns {Ring} */
export function createRing(svg, types) {
  const ring = svg.querySelector("[data-ring]");
  const name = ring.querySelector("[data-name]");
  /** The middle of the ring, which keeps off the edges of the map. */
  let center = { x: 0, y: 0 };

  return { open, close, pick, highlight, getScale };

  /** Units of the map per pixel. The ring and the marks keep their size on the screen. @returns {number} */
  function getScale() {
    return Math.max(1 / svg.getScreenCTM().a, 1);
  }

  /** @param {Point} point @returns {void} */
  function open(point) {
    const scale = getScale();
    const box = svg.getBoundingClientRect();
    const first = placeIn(svg, { clientX: box.left, clientY: box.top });
    const last = placeIn(svg, { clientX: box.right, clientY: box.bottom });
    const margin = RING_EDGE * scale;
    center = {
      x: clamp(point.x, first.x + margin, last.x - margin),
      y: clamp(point.y, first.y + margin, last.y - margin),
    };
    ring.setAttribute("transform", `translate(${center.x} ${center.y}) scale(${scale})`);
    ring.classList.add("is-open");
  }

  function close() {
    ring.classList.remove("is-open");
  }

  /** The mark that lies in the direction of the pointer. @param {Point} point @returns {MarkType | null} */
  function pick(point) {
    const x = point.x - center.x;
    const y = point.y - center.y;
    if (Math.hypot(x, y) < DEAD_ZONE * getScale()) return null;
    const turn = Math.atan2(x, -y) / (Math.PI / 3);
    return types[(Math.round(turn) + 6) % 6];
  }

  /** @param {MarkType | null} type @returns {void} */
  function highlight(type) {
    types.forEach((other) => other.entry.classList.toggle("is-pointed", other === type));
    name.textContent = type?.name ?? "";
    ring.classList.toggle("is-named", type !== null);
  }
}
