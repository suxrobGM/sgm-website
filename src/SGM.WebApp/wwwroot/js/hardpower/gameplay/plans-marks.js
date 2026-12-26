// The marks of a battle plan on the map, and the draft of one that somebody draws. See PlansMap.razor.
import { axis, distance } from "../shared/math.js";
import { drawShape } from "./plans-shapes.js";

const MIN_LENGTH = 24;
const MAX_LENGTH = { arrow: 660, line: 530, circle: 260 };
const MARKS_PER_PLAYER = 5;
const LIFETIME = 60000;

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {import("./plans.js").MarkType} MarkType */
/** @typedef {import("./plans-bots.js").Mark & { element: SVGGElement }} PlacedMark */
/**
 * @typedef {object} Marks
 * @property {(type: MarkType, from: Point, to: Point) => void} draw
 * @property {() => void} removeDraft
 * @property {(type: MarkType, from: Point, to: Point | undefined, scale: number) => boolean} put
 */

/** @param {SVGGElement} layer @param {import("./plans-bots.js").Bots} bots They answer the marks. @returns {Marks} */
export function createMarks(layer, bots) {
  /** @type {PlacedMark[]} Oldest first. */
  let marks = [];
  /** @type {SVGGElement | null} */
  let draft = null;

  return { draw, removeDraft, put };

  /** Shows the shape as a draft. @param {MarkType} type @param {Point} from @param {Point} to @returns {void} */
  function draw(type, from, to) {
    if (distance(from, to) < MIN_LENGTH) return;
    draft ??= createElement("is-draft");
    draft.innerHTML = drawShape(type.shape, ...fitEnds(type, from, to));
  }

  function removeDraft() {
    draft?.remove();
    draft = null;
  }

  /**
   * @param {MarkType} type
   * @param {Point} from
   * @param {Point | undefined} to Only a shape has an end.
   * @param {number} scale Size of a mark without a shape
   * @returns {boolean} False when the shape is too short.
   */
  function put(type, from, to, scale) {
    const isPoint = type.shape === "point";
    if (!isPoint && distance(from, to) < MIN_LENGTH) return false;
    const [first, last] = isPoint ? [from, from] : fitEnds(type, from, to);
    const element = createElement(`is-${type.shape}`);
    if (isPoint) {
      element.setAttribute("transform", `translate(${from.x} ${from.y}) scale(${scale})`);
      element.innerHTML = '<ellipse rx="11" ry="6"/><path d="M0 0V-24"/>';
      const badge = element.appendChild(type.entry.querySelector("[data-badge]").cloneNode(true));
      badge.setAttribute("transform", "translate(0 -44)");
    } else {
      element.innerHTML = drawShape(type.shape, first, last);
    }
    const mark = { id: type.id, from: first, to: last, element };
    marks.push(mark);
    setTimeout(() => remove(mark), LIFETIME);
    if (marks.length > MARKS_PER_PLAYER) remove(marks[0]);
    else bots.follow(marks);
    return true;
  }

  /** @param {PlacedMark} mark @returns {void} */
  function remove(mark) {
    if (!marks.includes(mark)) return;
    mark.element.remove();
    marks = marks.filter((other) => other !== mark);
    bots.follow(marks);
  }

  /** @param {string} name @returns {SVGGElement} */
  function createElement(name) {
    const element = layer.appendChild(document.createElementNS(layer.namespaceURI, "g"));
    element.setAttribute("class", `gp-plan-mark ${name}`);
    return element;
  }

  /**
   * Cuts the shape to the longest one the game allows, and turns a line so that its teeth point at the enemy.
   * @param {MarkType} type
   * @param {Point} from
   * @param {Point} to
   * @returns {[Point, Point]}
   */
  function fitEnds({ shape }, from, to) {
    const { length, at } = axis(from, to);
    const end = at(Math.min(length, MAX_LENGTH[shape]));
    return shape === "line" && !bots.isEnemyOnLeft(from, end) ? [end, from] : [from, end];
  }
}
