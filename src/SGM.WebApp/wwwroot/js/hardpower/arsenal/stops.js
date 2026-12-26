// Shows what stops the picked unit: the words, the marked units and a line from each of them. See ArsenalStops.razor.

/** @typedef {import("../shared/math.js").Point} Point */

const SVG = "http://www.w3.org/2000/svg";
/** How far a line runs diagonally before it turns, like the cut corners. */
const CUT = 18;

const board = document.querySelector("[data-board]");
const tiles = new Map([...board.querySelectorAll("input")].map((input) => [input.value, input.closest("label")]));
const cases = [...board.querySelectorAll("[data-case]")];
const wide = matchMedia("(min-width: 1000px)");

function update() {
  const picked = board.querySelector("input:checked").value;
  for (const item of cases) {
    item.hidden = item.dataset.case !== picked;
  }
  const getTop = (reason) => tiles.get(reason.dataset.from).getBoundingClientRect().top;
  // In the order of the units, so that the lines cross as little as possible.
  const reasons = [...cases.find((item) => !item.hidden).querySelectorAll("[data-from]")].sort((a, b) => getTop(a) - getTop(b));
  reasons.forEach((reason, index) => (reason.style.order = index));
  const enemies = reasons.map((reason) => reason.dataset.from);
  tiles.forEach((tile, id) => tile.classList.toggle("is-enemy", enemies.includes(id)));
  board.querySelector(".ar-lines")?.remove();
  if (wide.matches) {
    board.append(drawLines(tiles.get(picked), reasons));
  }
}

/**
 * Every line leaves its unit, runs under the words and ends at the picked unit.
 * @param {HTMLElement} target
 * @param {HTMLElement[]} reasons
 * @returns {SVGSVGElement}
 */
function drawLines(target, reasons) {
  const svg = document.createElementNS(SVG, "svg");
  const origin = board.getBoundingClientRect();
  const to = target.getBoundingClientRect();
  const isLeft = to.left < origin.left + origin.width / 2;
  svg.setAttribute("class", `ar-lines hp-fill ${isLeft ? "is-russia" : "is-usa"}`);
  svg.setAttribute("aria-hidden", "true");

  reasons.forEach((reason, index) => {
    const from = tiles.get(reason.dataset.from).getBoundingClientRect();
    const words = reason.getBoundingClientRect();
    const way = isLeft ? -1 : 1;
    const start = { x: (isLeft ? from.left : from.right) - origin.left, y: from.top + from.height / 2 - origin.top };
    const end = {
      x: (isLeft ? to.right : to.left) - origin.left - way * 13,
      y: to.top + to.height / 2 - origin.top + (index - (reasons.length - 1) / 2) * 26,
    };
    const lane = words.bottom - origin.top;
    // Side by side, so that two lines never run on top of each other.
    const aside = way * (6 + index * 9);
    const near = (isLeft ? words.right : words.left) - origin.left - aside;
    const far = (isLeft ? words.left : words.right) - origin.left + aside;
    addPath(svg, "", `${bend(start, near, lane, way)}H${far - way * CUT}${bendBack(far, lane, end, way)}`);
    addPath(svg, "is-head", `M${end.x + way * 13} ${end.y}l${-way * 15} -9v18z`);
  });
  return svg;
}

/**
 * From a unit along its own height, then up or down to the lane that ends at x.
 * @param {Point} from
 * @param {number} x
 * @param {number} lane
 * @param {1 | -1} way
 * @returns {string}
 */
function bend(from, x, lane, way) {
  const down = lane > from.y ? 1 : -1;
  const cut = Math.min(CUT, Math.abs(lane - from.y) / 2, Math.abs(x - from.x) / 2);
  return `M${from.x} ${from.y}H${x - way * cut}l${way * cut} ${down * cut}V${lane - down * cut}l${way * cut} ${down * cut}`;
}

/**
 * From x on the lane up or down to the picked unit.
 * @param {number} x
 * @param {number} lane
 * @param {Point} to
 * @param {1 | -1} way
 * @returns {string}
 */
function bendBack(x, lane, to, way) {
  const down = to.y > lane ? 1 : -1;
  const cut = Math.min(CUT, Math.abs(to.y - lane) / 2, Math.abs(to.x - x) / 2);
  return `l${way * cut} ${down * cut}V${to.y - down * cut}l${way * cut} ${down * cut}H${to.x}`;
}

/** @param {SVGSVGElement} svg @param {string} name @param {string} shape @returns {void} */
function addPath(svg, name, shape) {
  const path = document.createElementNS(SVG, "path");
  path.setAttribute("class", name);
  path.setAttribute("pathLength", "1");
  path.setAttribute("d", shape);
  svg.append(path);
}

board.addEventListener("change", update);
new ResizeObserver(update).observe(board);
