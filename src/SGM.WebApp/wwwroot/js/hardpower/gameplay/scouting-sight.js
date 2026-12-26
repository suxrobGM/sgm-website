// What a scout sees on the cross-section: how high the ground is, where its rays end and which enemies they reach.
// See ScoutingGround.razor.
import { interpolate } from "../shared/math.js";

/** How far a car sees on flat ground, and how much farther per unit of height. */
const CAR_SIGHT = 330;
const HEIGHT_BONUS = 1.6;
const FLAT = 430;
const DRONE_SIGHT = 470;
const DRONE_HEIGHT = 96;
const WOODS_SIGHT = 60;
/** Distance between two points of the profile. */
const STEP = 20;

/** @typedef {import("../shared/math.js").Point} Point */
/** @typedef {Point & { range: number, first: number, last: number }} Eye It looks from the first to the last angle. */
/** @typedef {Point & { top: number, reach: number }} Target */
/**
 * @typedef {object} Sight
 * @property {(x: number) => number} getGround
 * @property {(kind: string, x: number) => Eye} getEye
 * @property {(eye: Eye) => void} lightUp
 * @property {(eye: Eye, target: Target) => boolean} canSee
 */

/** @param {HTMLElement} root @returns {Sight} */
export function createSight(root) {
  const area = root.querySelector("[data-sight]");
  const beam = root.querySelector("[data-beam]");
  const profile = root.dataset.profile.split(" ").map((point) => Number(point.split(",")[1]));
  const blocks = [...root.querySelectorAll(".gp-land:not(.is-lit) [data-block]")].map((block) => {
    const [from, to, height] = block.dataset.block.split(" ").map(Number);
    return { from, to, height };
  });

  return { getGround, getEye, lightUp, canSee };

  /** Height of the bare ground. @param {number} x @returns {number} */
  function getGround(x) {
    return interpolate(profile, x / STEP);
  }

  /**
   * Height of the ground with the trees and the house on it. Between the trees a scout still sees a few steps.
   * @param {number} x
   * @param {Eye} eye
   * @returns {number}
   */
  function getCover(x, eye) {
    const block = blocks.find(({ from, to }) => x >= from && x <= to);
    const isOpen = !block || (Math.abs(x - eye.x) < WOODS_SIGHT && eye.x >= block.from && eye.x <= block.to);
    return isOpen ? getGround(x) : getGround(x) - block.height;
  }

  /** @param {string} kind @param {number} x @returns {Eye} */
  function getEye(kind, x) {
    if (kind === "drone") return { x, y: DRONE_HEIGHT, range: DRONE_SIGHT, first: 8, last: 172 };
    const ground = getGround(x);
    return { x, y: ground - 38, range: CAR_SIGHT + (FLAT - ground) * HEIGHT_BONUS, first: -26, last: 206 };
  }

  /** Lights everything the scout sees, ray by ray. @param {Eye} eye @returns {void} */
  function lightUp(eye) {
    const ends = [];
    for (let angle = eye.first; angle <= eye.last; angle += 0.5) {
      const { x, y } = castRay(eye, angle);
      ends.push(`${x.toFixed(1)} ${y.toFixed(1)}`);
    }
    area.setAttribute("d", `M${eye.x} ${eye.y}L${ends.join("L")}Z`);
    beam.setAttribute("cx", eye.x);
    beam.setAttribute("cy", eye.y);
    beam.setAttribute("r", eye.range);
  }

  /** Where a ray hits something or fades out. @param {Eye} eye @param {number} angle @returns {Point} */
  function castRay(eye, angle) {
    const dx = Math.cos((angle * Math.PI) / 180);
    const dy = Math.sin((angle * Math.PI) / 180);
    const isOpen = (way) => way < eye.range && eye.y + dy * way < getCover(eye.x + dx * way, eye);
    let way = 24;
    while (isOpen(way)) way += 5;
    for (let back = 2.5; back > 0.3; back /= 2) {
      if (!isOpen(way - back)) way -= back;
    }
    // The light goes a little below the surface, so that the cut through the ground shows.
    const depth = way < eye.range ? 46 : 0;
    return { x: eye.x + dx * way, y: eye.y + dy * way + depth };
  }

  /** @param {Eye} eye @param {Target} target @returns {boolean} */
  function canSee(eye, target) {
    const dx = target.x - eye.x;
    const dy = target.y - target.top * 0.8 - eye.y;
    const away = Math.hypot(dx, dy);
    if (away > eye.range || Math.abs(dx) > target.reach) return false;
    // Trees and houses do not hide what already has a reach, such as the infantry in the woods.
    const hasReach = target.reach < Infinity;
    for (let way = 24; way < away - 30; way += 5) {
      const part = way / away;
      const x = eye.x + dx * part;
      if (eye.y + dy * part > (hasReach ? getGround(x) : getCover(x, eye))) return false;
    }
    return true;
  }
}
