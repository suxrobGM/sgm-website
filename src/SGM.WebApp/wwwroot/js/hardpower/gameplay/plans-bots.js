// The units on the battle plan map. Two allied bots answer the newest mark that concerns them, and go home without one.
import { axis, clamp, distance } from "../shared/math.js";
import { isStill } from "../shared/still.js";

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {{ id: string, from: Point, to: Point }} Mark */
/**
 * @typedef {Point & { element: SVGGElement, side: string, kind: string, home: Point, path: Point[], hits: number,
 * isLost: boolean, wait: number }} Unit
 */
/** @typedef {{ units: Unit[], answers: string[], mark?: Mark | null }} Group */

const SPEED = { tank: 120, squad: 85, antiair: 120 };
const FIRE_RANGE = 110;
const SHOTS_TO_WIN = 5;
const RETURN_SECONDS = 9;

/** The middle of the river at every hundredth unit from the left. */
const RIVER = [570, 540, 520, 465, 425, 420, 420, 432, 440, 405, 360, 310, 275, 255, 250, 245, 230];
/** The bridges and the ford: a place on the north bank, the middle and a place on the south bank. */
const CROSSINGS = [
  [{ x: 92, y: 465 }, { x: 105, y: 535 }, { x: 122, y: 615 }],
  [{ x: 632, y: 345 }, { x: 632, y: 420 }, { x: 628, y: 490 }],
  [{ x: 1086, y: 232 }, { x: 1118, y: 318 }, { x: 1160, y: 420 }],
];

/** @param {Point} place @returns {boolean} */
const isNorth = ({ x, y }) => y < RIVER[Math.round(clamp(x, 0, 1600) / 100)];

/** @param {{ units: Point[] }} group @param {Point} place @param {number} range @returns {boolean} */
const isNear = ({ units }, place, range) => units.some((unit) => distance(unit, place) < range);

export class Bots {
  #svg;
  #shots;
  #enemies;
  #groups;
  #closed = [];

  /** @param {SVGSVGElement} svg */
  constructor(svg) {
    this.#svg = svg;
    this.#shots = svg.querySelector("[data-shots]");
    const units = [...svg.querySelectorAll("[data-side]")].map((element) => {
      const [x, y] = element.getAttribute("transform").match(/-?\d+/g).map(Number);
      const { side, kind } = element.dataset;
      return { element, side, kind, x, y, home: { x, y }, path: [], hits: 0, isLost: false, wait: 0 };
    });
    this.#enemies = units.filter((unit) => unit.side === "enemy");
    this.#groups = [
      { units: units.filter((unit) => unit.side === "green" && unit.kind === "tank"), answers: ["attackaxis"] },
      { units: units.filter((unit) => unit.side === "violet"), answers: ["defendline", "objective"] },
      { units: units.filter((unit) => unit.side === "green" && unit.kind === "antiair"), answers: ["needaa"] },
    ];
  }

  /**
   * Which side of a line the enemy is on, so that its teeth can point there.
   * @param {Point} from
   * @param {Point} to
   * @returns {boolean}
   */
  isEnemyOnLeft(from, to) {
    const side = this.#enemies.map(
      (enemy) => (to.x - from.x) * (enemy.y - from.y) - (to.y - from.y) * (enemy.x - from.x),
    );
    return side.reduce((sum, value) => sum + value, 0) < 0;
  }

  /** @param {Mark[]} marks Oldest first. @returns {void} */
  follow(marks) {
    const zones = marks.filter((mark) => mark.id === "dangerzone");
    const isInZone = (place) => zones.some((zone) => distance(zone.from, place) < distance(zone.from, zone.to));
    const nowClosed = CROSSINGS.filter(([, middle]) => isInZone(middle));
    const hasChanged = nowClosed.length !== this.#closed.length;
    this.#closed = nowClosed.length < CROSSINGS.length ? nowClosed : [];
    for (const group of this.#groups) {
      const mark = marks.findLast(({ id }) => group.answers.includes(id)) ?? null;
      if (mark === group.mark && !hasChanged) {
        continue;
      }
      group.mark = mark;
      this.#send(group);
    }
    // Without motion nobody shoots: an enemy next to a unit that answers a mark is beaten at once.
    if (isStill()) {
      for (const enemy of this.#enemies) {
        this.#setLost(enemy, this.#groups.some((group) => group.mark && isNear(group, enemy, FIRE_RANGE)));
      }
    }
  }

  /** @param {Group} group @returns {void} */
  #send(group) {
    group.units.forEach((unit, i) => {
      const place = group.mark ? this.#placeAt(group.mark, i, group.units.length) : unit.home;
      const stops = group.mark?.id === "attackaxis" ? [group.mark.from, place] : [place];
      unit.path = this.#route(group.units[0], unit, stops);
      if (isStill()) {
        this.#move(unit, place);
        unit.path = [];
      }
    });
  }

  /** @param {Mark} mark @param {number} i @param {number} count @returns {Point} The place of one unit of the group. */
  #placeAt({ id, from, to }, i, count) {
    const { length, at } = axis(from, to);
    if (id === "attackaxis") {
      return at(length - 62, (i - (count - 1) / 2) * 58);
    }
    if (id === "defendline") {
      return at(((i + 0.5) / count) * length, 34);
    }
    if (count === 1) {
      return { x: from.x, y: from.y + 46 };
    }
    const angle = Math.PI / 6 + (i / count) * 2 * Math.PI;
    return { x: from.x + Math.cos(angle) * 50, y: from.y + Math.sin(angle) * 50 };
  }

  /**
   * The way over the nearest crossing that no danger zone closes.
   * @param {Unit} leader
   * @param {Unit} unit
   * @param {Point[]} stops
   * @returns {Point[]}
   */
  #route(leader, unit, stops) {
    const path = [];
    let from = { x: leader.x, y: leader.y };
    for (const stop of stops) {
      if (isNorth(from) !== isNorth(stop)) {
        const open = CROSSINGS.filter((crossing) => !this.#closed.includes(crossing));
        const way = (crossing) => distance(from, crossing[1]) + distance(crossing[1], stop);
        const nearest = open.reduce((a, b) => (way(b) < way(a) ? b : a));
        path.push(...(isNorth(from) ? nearest : [...nearest].reverse()));
      }
      path.push(stop);
      from = stop;
    }
    return path;
  }

  /** @param {number} seconds @returns {void} */
  tick(seconds) {
    for (const { units: members, mark } of this.#groups) {
      for (const unit of members) {
        this.#walk(unit, SPEED[unit.kind] * seconds);
        unit.wait -= seconds;
        const enemy = mark && this.#enemies.find((other) => !other.isLost && distance(unit, other) < FIRE_RANGE);
        if (enemy && unit.wait <= 0) {
          this.#fire(unit, enemy);
        }
      }
    }
    for (const enemy of this.#enemies) {
      if (!enemy.isLost) {
        continue;
      }
      enemy.wait -= seconds;
      const isGuarded = this.#groups.some((group) => isNear(group, enemy, FIRE_RANGE * 1.4));
      if (enemy.wait <= 0 && !isGuarded) {
        this.#setLost(enemy, false);
      }
    }
  }

  /** @param {Unit} unit @param {number} way @returns {void} */
  #walk(unit, way) {
    const goal = unit.path[0];
    if (!goal) {
      return;
    }
    const { length, at } = axis(unit, goal);
    if (length <= way) {
      this.#move(unit, goal);
      unit.path.shift();
    } else {
      this.#move(unit, at(way));
    }
  }

  /** @param {Unit} unit @param {Point} goal @returns {void} */
  #move(unit, { x, y }) {
    unit.x = x;
    unit.y = y;
    unit.element.setAttribute("transform", `translate(${x.toFixed(1)} ${y.toFixed(1)})`);
  }

  /** @param {Unit} unit @param {Unit} enemy @returns {void} */
  #fire(unit, enemy) {
    unit.wait = 0.5 + Math.random() * 0.4;
    const add = (name) => this.#shots.appendChild(document.createElementNS(this.#svg.namespaceURI, name));
    const line = add("path");
    line.setAttribute("d", `M${unit.x} ${unit.y}L${enemy.x} ${enemy.y}`);
    line.setAttribute("pathLength", "1");
    line.animate([{ strokeDashoffset: 0.3 }, { strokeDashoffset: -1 }], 260).onfinish = () => line.remove();
    enemy.hits++;
    const isLast = enemy.hits >= SHOTS_TO_WIN;
    const flash = add("circle");
    flash.setAttribute("cx", enemy.x);
    flash.setAttribute("cy", enemy.y);
    flash.animate(
      [
        { r: "4px", opacity: 1, fill: "#fff6e6" },
        { r: isLast ? "30px" : "10px", opacity: 0.85, fill: "#ff8a3d", offset: 0.3 },
        { r: isLast ? "46px" : "14px", opacity: 0, fill: "#5a2a1a" },
      ],
      { duration: isLast ? 700 : 340, easing: "ease-out" },
    ).onfinish = () => flash.remove();
    if (isLast) {
      this.#setLost(enemy, true);
    }
  }

  /** @param {Unit} enemy @param {boolean} isLost @returns {void} */
  #setLost(enemy, isLost) {
    enemy.isLost = isLost;
    enemy.hits = 0;
    enemy.wait = RETURN_SECONDS;
    enemy.element.classList.toggle("is-lost", isLost);
  }
}
