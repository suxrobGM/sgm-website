// The chapter line at the bottom works like the one of a video player. See HpPlayerBar.razor.
import { clamp } from "./math.js";

const bar = document.querySelector("[data-player]");
const button = bar.querySelector(".hp-player-now");
const now = button.querySelector("[data-now]");
const links = document.getElementById("hp-chapters").children;
const chapters = [...bar.querySelectorAll("[data-part]")]
  .map((part, i) => ({ part, link: links[i], name: part.textContent.trim(), section: document.getElementById(part.dataset.part) }))
  .filter(({ section }) => section !== null);

/** A message from another script takes the place of the chapter name, such as the countdown of a strike. */
let alertText = "";

function measure() {
  for (const { part, section } of chapters) {
    part.style.setProperty("--share", section.offsetHeight);
  }
  update();
}

function update() {
  // The chapter that crosses this line counts. The line leaves the top edge at the start of the page and reaches the bottom at its end.
  const rest = document.documentElement.scrollHeight - innerHeight - scrollY;
  const line = Math.max(Math.min(scrollY, innerHeight * 0.4), innerHeight - rest);
  let current = chapters[0];
  for (const chapter of chapters) {
    const { top, height } = chapter.section.getBoundingClientRect();
    const done = clamp((line - top) / height, 0, 1);
    chapter.part.style.setProperty("--done", done.toFixed(4));
    if (done > 0) {
      current = chapter;
    }
  }
  for (const chapter of chapters) {
    chapter.link.ariaCurrent = chapter === current ? "true" : null;
  }
  now.textContent = alertText || current.name;
}

document.addEventListener("hp:alert", (event) => {
  alertText = event.detail;
  button.classList.toggle("is-alert", alertText !== "");
  update();
});

addEventListener("scroll", update, { passive: true });
new ResizeObserver(measure).observe(document.getElementById("content"));
