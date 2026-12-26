// Who holds the ground on the front line map: a grid from -1 (Russia) to 1 (United States), and the line between the two.
// Places are in units of one percent of the width, on both axes.

import { clamp, interpolate } from "../shared/math.js";

const COLUMNS = 80;
const ROWS = 72;
const CELL = 100 / COLUMNS;
const PACE = 2.6;

/** Height of the river at every tenth of the width. The sides start on its banks. */
const RIVER = [55, 54.5, 49, 49.5, 47, 43.5, 42.5, 40.5, 38, 36, 37];

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {{ kind: "infantry" | "tank" | "truck" | "point", blue: boolean, reach: number, x: number, y: number }} Holder */

export class Ground {
  #canvas;
  #owner = new Float32Array(COLUMNS * ROWS);
  #value = new Float32Array(COLUMNS * ROWS);
  #smooth = new Float32Array(COLUMNS * ROWS);
  #start = this.#owner.map((_, i) => (centerY(i) > interpolate(RIVER, centerX(i) / 10) ? 1 : -1));
  #context;
  #tint = new OffscreenCanvas(COLUMNS, ROWS);
  #tintContext = this.#tint.getContext("2d");
  #pixels = this.#tintContext.createImageData(COLUMNS, ROWS);

  /** @param {HTMLCanvasElement} canvas */
  constructor(canvas) {
    this.#canvas = canvas;
    this.#context = canvas.getContext("2d");
  }

  reset() {
    this.#owner.set(this.#start);
    this.#value.set(this.#start);
  }

  /**
   * @param {Holder[]} holders The nearest one decides about a cell. Infantry and points take it, a tank only blocks it.
   * @returns {void}
   */
  #claim(holders) {
    for (let i = 0; i < this.#owner.length; i++) {
      let nearest = null;
      let best = Infinity;
      for (const holder of holders) {
        const away = Math.hypot(holder.x - centerX(i), holder.y - centerY(i));
        if (away < holder.reach && away < best) {
          best = away;
          nearest = holder;
        }
      }
      if (nearest && nearest.kind !== "tank") {
        this.#owner[i] = nearest.blue ? 1 : -1;
      }
    }
  }

  /** @param {Holder[]} holders @returns {void} */
  settle(holders) {
    this.#claim(holders);
    this.#value.set(this.#owner);
  }

  /** @param {Holder[]} holders @param {number} seconds @returns {void} */
  advance(holders, seconds) {
    this.#claim(holders);
    const step = PACE * seconds;
    for (let i = 0; i < this.#value.length; i++) {
      this.#value[i] += clamp(this.#owner[i] - this.#value[i], -step, step);
    }
  }

  /**
   * The closest ground that Russia held at the start and has lost.
   * @param {Point} from
   * @param {number} limit How far away it may be
   * @returns {Point | null}
   */
  nearestLost(from, limit) {
    let best = limit;
    let found = null;
    for (let i = 0; i < this.#owner.length; i++) {
      if (this.#start[i] > 0 || this.#owner[i] < 0) {
        continue;
      }
      const away = Math.hypot(from.x - centerX(i), from.y - centerY(i));
      if (away < best) {
        best = away;
        found = { x: centerX(i), y: centerY(i) };
      }
    }
    return found;
  }

  /** Draws both colors and the line. @returns {number} The American share in percent. */
  draw() {
    this.#blur();
    let blue = 0;
    for (let i = 0; i < this.#smooth.length; i++) {
      const own = this.#smooth[i] > 0;
      if (own) {
        blue++;
      }
      const [r, g, b] = own ? [84, 140, 205] : [206, 78, 54];
      this.#pixels.data.set([r, g, b, 120 - 74 * Math.min(1, Math.abs(this.#smooth[i]))], i * 4);
    }
    this.#tintContext.putImageData(this.#pixels, 0, 0);
    this.#context.clearRect(0, 0, this.#canvas.width, this.#canvas.height);
    this.#context.drawImage(this.#tint, 0, 0, this.#canvas.width, this.#canvas.height);

    const line = this.#trace(this.#canvas.width / COLUMNS);
    this.#context.lineCap = "round";
    this.#context.lineWidth = 9;
    this.#context.strokeStyle = "rgb(10 12 14 / 0.7)";
    this.#context.stroke(line);
    this.#context.lineWidth = 3.5;
    this.#context.strokeStyle = "#fff6e6";
    this.#context.stroke(line);
    return Math.round((blue / this.#smooth.length) * 100);
  }

  #blur() {
    this.#smooth.set(this.#value);
    for (let pass = 0; pass < 3; pass++) {
      const source = this.#smooth.slice();
      for (let i = 0; i < this.#smooth.length; i++) {
        const column = i % COLUMNS;
        const row = Math.floor(i / COLUMNS);
        let sum = 0;
        for (let dy = -1; dy <= 1; dy++) {
          for (let dx = -1; dx <= 1; dx++) {
            sum += source[at(column + dx, row + dy)];
          }
        }
        this.#smooth[i] = sum / 9;
      }
    }
  }

  /** The line where the value is zero, one piece per cell. @param {number} scale @returns {Path2D} */
  #trace(scale) {
    const path = new Path2D();
    for (let row = 0; row < ROWS - 1; row++) {
      for (let column = 0; column < COLUMNS - 1; column++) {
        const corners = [[0, 0], [1, 0], [1, 1], [0, 1]].map(([dx, dy]) => ({
          x: column + dx,
          y: row + dy,
          value: this.#smooth[(row + dy) * COLUMNS + column + dx],
        }));
        const cuts = [];
        corners.forEach((a, i) => {
          const b = corners[(i + 1) % 4];
          if (a.value > 0 === b.value > 0) {
            return;
          }
          const part = a.value / (a.value - b.value);
          cuts.push([(a.x + (b.x - a.x) * part + 0.5) * scale, (a.y + (b.y - a.y) * part + 0.5) * scale]);
        });
        for (let i = 0; i + 1 < cuts.length; i += 2) {
          path.moveTo(...cuts[i]);
          path.lineTo(...cuts[i + 1]);
        }
      }
    }
    return path;
  }
}

/** @param {number} i @returns {number} */
function centerX(i) {
  return ((i % COLUMNS) + 0.5) * CELL;
}

/** @param {number} i @returns {number} */
function centerY(i) {
  return (Math.floor(i / COLUMNS) + 0.5) * CELL;
}

/** @param {number} column @param {number} row @returns {number} */
function at(column, row) {
  return clamp(row, 0, ROWS - 1) * COLUMNS + clamp(column, 0, COLUMNS - 1);
}
