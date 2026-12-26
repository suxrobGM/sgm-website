/** @typedef {{ x: number, y: number }} Point */
/** @typedef {(way: number, side?: number) => Point} PlaceAlong Some way along a line, and to the right of it. */

/** @param {number} value @param {number} min @param {number} max @returns {number} */
export const clamp = (value, min, max) => Math.min(Math.max(value, min), max);

/** The value between two entries of a list. @param {number[]} values @param {number} place @returns {number} */
export function interpolate(values, place) {
  const at = clamp(place, 0, values.length - 1);
  const i = Math.min(Math.floor(at), values.length - 2);
  return values[i] + (values[i + 1] - values[i]) * (at - i);
}

/** @param {Point} a @param {Point} b @returns {number} */
export const distance = (a, b) => Math.hypot(b.x - a.x, b.y - a.y);

/**
 * The direction of a way in degrees, 0 to the right and 90 down.
 * @param {number} x
 * @param {number} y
 * @returns {number}
 */
export const getAngle = (x, y) => (Math.atan2(y, x) * 180) / Math.PI;

/**
 * The way from one point to another.
 * @param {Point} from
 * @param {Point} to
 * @returns {{ length: number, at: PlaceAlong }}
 */
export function axis(from, to) {
  const length = distance(from, to);
  const x = (to.x - from.x) / length;
  const y = (to.y - from.y) / length;
  return { length, at: (way, side = 0) => ({ x: from.x + x * way - y * side, y: from.y + y * way + x * side }) };
}
