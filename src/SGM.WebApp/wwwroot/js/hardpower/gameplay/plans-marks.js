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

export class Marks {
  #layer;
  #bots;
  /** @type {PlacedMark[]} Oldest first. */
  #marks = [];
  /** @type {SVGGElement | null} */
  #draft = null;

  /** @param {SVGGElement} layer @param {import("./plans-bots.js").Bots} bots They answer the marks. */
  constructor(layer, bots) {
    this.#layer = layer;
    this.#bots = bots;
  }

  /** Shows the shape as a draft. @param {MarkType} type @param {Point} from @param {Point} to @returns {void} */
  draw(type, from, to) {
    if (distance(from, to) < MIN_LENGTH) {
      return;
    }
    this.#draft ??= this.#createElement("is-draft");
    this.#draft.innerHTML = drawShape(type.shape, ...this.#fitEnds(type, from, to));
  }

  removeDraft() {
    this.#draft?.remove();
    this.#draft = null;
  }

  /**
   * @param {MarkType} type
   * @param {Point} from
   * @param {Point | undefined} to Only a shape has an end.
   * @param {number} scale Size of a mark without a shape
   * @returns {boolean} False when the shape is too short.
   */
  put(type, from, to, scale) {
    const isPoint = type.shape === "point";
    if (!isPoint && distance(from, to) < MIN_LENGTH) {
      return false;
    }
    const [first, last] = isPoint ? [from, from] : this.#fitEnds(type, from, to);
    const element = this.#createElement(`is-${type.shape}`);
    if (isPoint) {
      element.setAttribute("transform", `translate(${from.x} ${from.y}) scale(${scale})`);
      element.innerHTML = '<ellipse rx="11" ry="6"/><path d="M0 0V-24"/>';
      const badge = element.appendChild(type.entry.querySelector("[data-badge]").cloneNode(true));
      badge.setAttribute("transform", "translate(0 -44)");
    } else {
      element.innerHTML = drawShape(type.shape, first, last);
    }
    const mark = { id: type.id, from: first, to: last, element };
    this.#marks.push(mark);
    setTimeout(() => this.#remove(mark), LIFETIME);
    if (this.#marks.length > MARKS_PER_PLAYER) {
      this.#remove(this.#marks[0]);
    } else {
      this.#bots.follow(this.#marks);
    }
    return true;
  }

  /** @param {PlacedMark} mark @returns {void} */
  #remove(mark) {
    if (!this.#marks.includes(mark)) {
      return;
    }
    mark.element.remove();
    this.#marks = this.#marks.filter((other) => other !== mark);
    this.#bots.follow(this.#marks);
  }

  /** @param {string} name @returns {SVGGElement} */
  #createElement(name) {
    const element = this.#layer.appendChild(document.createElementNS(this.#layer.namespaceURI, "g"));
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
  #fitEnds({ shape }, from, to) {
    const { length, at } = axis(from, to);
    const end = at(Math.min(length, MAX_LENGTH[shape]));
    return shape === "line" && !this.#bots.isEnemyOnLeft(from, end) ? [end, from] : [from, end];
  }
}
