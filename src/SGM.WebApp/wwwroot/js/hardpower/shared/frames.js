import { clamp } from "./math.js";

/**
 * Calls step before every frame until it returns false.
 * @param {(seconds: number, time: number) => boolean | void} step Gets the seconds since the last frame, at most 0.05 so that
 * nothing jumps after a pause, and the seconds since the start.
 * @returns {() => void} Stops it.
 */
export function everyFrame(step) {
  const start = performance.now();
  let last = start;
  let frame = requestAnimationFrame(function next(now) {
    const seconds = clamp((now - last) / 1000, 0, 0.05);
    last = now;
    if (step(seconds, (now - start) / 1000) !== false) {
      frame = requestAnimationFrame(next);
    }
  });
  return () => cancelAnimationFrame(frame);
}
