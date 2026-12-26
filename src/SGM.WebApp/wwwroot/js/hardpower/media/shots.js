// Filters the screenshots. The ones that stay move to their new places. See MediaShots.razor.
import { isStill } from "../shared/still.js";

const section = document.querySelector("[data-shots]");
const list = section.querySelector(".hp-shots-all");
const shots = [...list.children];
const buttons = [...section.querySelectorAll("[data-kind]")];

/** @param {string} kind Empty for all. @returns {void} */
function show(kind) {
  const before = new Map(shots.filter((shot) => !shot.hidden).map((shot) => [shot, shot.getBoundingClientRect()]));

  for (const shot of shots) {
    shot.hidden = kind !== "" && !shot.dataset.kinds.split(" ").includes(kind);
  }
  for (const button of buttons) {
    button.ariaPressed = button.dataset.kind === kind;
  }
  list.scrollIntoView({ block: "start", behavior: "instant" });

  if (isStill()) {
    return;
  }
  for (const shot of shots) {
    if (!shot.hidden) {
      move(shot, before.get(shot));
    }
  }
}

/** @param {HTMLElement} shot @param {DOMRect | undefined} from Where it was, if it was there. @returns {void} */
function move(shot, from) {
  const to = shot.getBoundingClientRect();
  if (to.top > innerHeight || to.bottom < 0) {
    return;
  }
  const start = from
    ? { transform: `translate(${from.left - to.left}px, ${from.top - to.top}px) scale(${from.width / to.width})` }
    : { opacity: 0 };
  shot.animate([start, {}], { duration: 380, easing: "cubic-bezier(0.2, 0, 0, 1)" });
}

buttons.forEach((button) => button.addEventListener("click", () => show(button.dataset.kind)));
