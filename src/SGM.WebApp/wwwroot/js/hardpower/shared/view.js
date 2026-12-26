import { isStill } from "./still.js";

/**
 * Tells whether the element is in view, at first and after every change.
 * @param {Element} element
 * @param {(isInView: boolean) => void} tell
 * @param {IntersectionObserverInit} [options]
 * @returns {() => void} Stops it.
 */
export function watchView(element, tell, options) {
  const observer = new IntersectionObserver((entries) => tell(entries.at(-1).isIntersecting), options);
  observer.observe(element);
  return () => observer.disconnect();
}

/**
 * Runs once, as soon as the element is in view.
 * @param {Element} element
 * @param {() => void} run
 * @param {IntersectionObserverInit} [options]
 * @returns {void}
 */
export function onceInView(element, run, options) {
  const stop = watchView(
    element,
    (isInView) => {
      if (!isInView) {
        return;
      }
      stop();
      run();
    },
    options,
  );
}

/**
 * Keeps something running while the element is in view and moving pictures are on.
 * @param {Element} element
 * @param {() => () => void} start Returns how to stop it.
 * @param {IntersectionObserverInit} [options]
 * @returns {() => void} Ends it for good, for a demo that somebody takes over.
 */
export function runInView(element, start, options) {
  /** @type {(() => void) | null} */
  let stop = null;
  let isInView = false;
  const update = () => {
    stop?.();
    stop = isInView && !isStill() ? start() : null;
  };
  const unwatch = watchView(
    element,
    (now) => {
      isInView = now;
      update();
    },
    options,
  );
  document.addEventListener("hp:motion", update);
  return () => {
    unwatch();
    document.removeEventListener("hp:motion", update);
    isInView = false;
    update();
  };
}
