// The chapter line at the bottom works like the one of a video player. See HpPlayerBar.razor.

const bar = document.querySelector("[data-player]");
const now = bar.querySelector(".hp-player-now");
const chapters = [...bar.querySelectorAll("[data-part]")]
  .map((part) => ({ part, name: part.textContent.trim(), section: document.getElementById(part.dataset.part) }))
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
  // The line that counts moves from the top edge of the screen at the start to the bottom edge at the end.
  const line = (innerHeight * scrollY) / (document.documentElement.scrollHeight - innerHeight);
  let name = chapters[0].name;
  for (const chapter of chapters) {
    const { top, height } = chapter.section.getBoundingClientRect();
    const done = Math.min(Math.max((line - top) / height, 0), 1);
    chapter.part.style.setProperty("--done", done.toFixed(4));
    if (done > 0) name = chapter.name;
  }
  now.textContent = alertText || name;
}

document.addEventListener("hp:alert", (event) => {
  alertText = event.detail;
  now.classList.toggle("is-alert", alertText !== "");
  update();
});

bar.hidden = false;
addEventListener("scroll", update, { passive: true });
new ResizeObserver(measure).observe(document.getElementById("content"));
