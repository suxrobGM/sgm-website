// The large picture follows the entry in the middle of the screen, or the one under the pointer. See StatusWorks.razor.
import { watchView } from "../shared/view.js";

const section = document.querySelector("[data-works]");
const entries = [...section.querySelectorAll("article")];
const pictures = [...section.querySelectorAll(".hp-works-screen img")];

/** @param {number} chosen @returns {void} */
function show(chosen) {
  for (const list of [entries, pictures]) {
    list.forEach((item, i) => item.classList.toggle("is-shown", i === chosen));
  }
}

entries.forEach((entry, i) => {
  watchView(entry, (isInMiddle) => isInMiddle && show(i), { rootMargin: "-46% 0px -46% 0px" });
  // Not "pointerenter", which also comes when the page scrolls under a resting pointer.
  entry.addEventListener("pointermove", () => !entry.matches(".is-shown") && show(i));
});
show(0);
