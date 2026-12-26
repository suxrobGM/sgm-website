// The shapes of a battle plan as the game draws them: arrows with a swallow tail, lines with teeth and hatched circles.

import { axis } from "../shared/math.js";

const BARB = 32;
const TOOTH = 26;

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {import("../shared/math.js").PlaceAlong} PlaceAlong */

/** @param {string} d @param {string} name @returns {string} */
const path = (d, name) => `<path class="${name}" d="${d}"/>`;

/** @param {Point[]} points @returns {string} */
const join = (points) => `M${points.map(({ x, y }) => `${x.toFixed(1)} ${y.toFixed(1)}`).join("L")}`;

/** @param {"arrow" | "line" | "circle"} shape @param {Point} from @param {Point} to @returns {string} */
export function drawShape(shape, from, to) {
  const { length, at } = axis(from, to);
  if (shape === "arrow") {
    return drawArrow(length, at);
  }
  if (shape === "line") {
    return drawLine(length, at);
  }
  const circle = (name) => `<circle class="${name}" cx="${from.x}" cy="${from.y}" r="${length}"/>`;
  return circle("gp-shape-fill") + circle("gp-shape-line");
}

/** @param {number} length @param {PlaceAlong} at @returns {string} */
function drawArrow(length, at) {
  const barb = Math.min(BARB, length * 0.4);
  const neck = length - Math.min(barb * 2.2, length * 0.6);
  const outline = [
    at(barb * 0.4, 0), at(0, -barb * 0.25), at(neck, -barb * 0.45), at(neck - barb * 0.25, -barb),
    at(length, 0), at(neck - barb * 0.25, barb), at(neck, barb * 0.45), at(0, barb * 0.25),
  ];
  let chevrons = "";
  for (let way = 40, i = 0; way < length - 22; way += 38, i++) {
    const wide = barb * (0.12 + 0.3 * (way / length));
    const chevron = [at(way - 6, -wide), at(way + 8, 0), at(way - 6, wide)];
    chevrons += `<path class="gp-shape-chevron" style="--i:${i}" d="${join(chevron)}"/>`;
  }
  return path(`${join(outline)}Z`, "gp-shape-body") + chevrons;
}

/**
 * The teeth stand on the left side of the line. The caller turns it toward the enemy.
 * @param {number} length
 * @param {PlaceAlong} at
 * @returns {string}
 */
function drawLine(length, at) {
  const count = Math.max(Math.floor(length / (TOOTH * 2.2)), 1);
  let teeth = "";
  for (let i = 0; i < count; i++) {
    const foot = ((i + 0.5) / count) * length;
    teeth += `${join([at(foot - TOOTH * 0.62, 0), at(foot, -TOOTH), at(foot + TOOTH * 0.62, 0)])}Z`;
  }
  return path(join([at(0, 0), at(length, 0)]), "gp-shape-line") + path(teeth, "gp-shape-teeth");
}
