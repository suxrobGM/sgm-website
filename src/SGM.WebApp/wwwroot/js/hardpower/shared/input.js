/** @typedef {import("./math.js").Point} Point */

/** True for a click that opens a new tab or window. @param {MouseEvent | KeyboardEvent} event @returns {boolean} */
export const isForNewTab = (event) => event.ctrlKey || event.metaKey || event.shiftKey;

const ARROWS = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] };

/**
 * @param {KeyboardEvent} event
 * @returns {[number, number]} One step right and down. Zero for other keys and for shortcuts such as Alt and an arrow.
 */
export const getArrowStep = (event) => (isForNewTab(event) || event.altKey ? null : ARROWS[event.key]) ?? [0, 0];

/**
 * Where the pointer is on an element, 0 to 1 from the left and from the top.
 * @param {Element} element
 * @param {PointerEvent} event
 * @returns {Point}
 */
export function placeOn(element, event) {
  const { left, top, width, height } = element.getBoundingClientRect();
  return { x: (event.clientX - left) / width, y: (event.clientY - top) / height };
}

/**
 * Where a point of the window lies in a drawing, in the units of the drawing.
 * @param {SVGSVGElement} svg
 * @param {{ clientX: number, clientY: number }} point
 * @returns {Point}
 */
export function placeIn(svg, { clientX, clientY }) {
  const { x, y } = new DOMPoint(clientX, clientY).matrixTransform(svg.getScreenCTM().inverse());
  return { x, y };
}
