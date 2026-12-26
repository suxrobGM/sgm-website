// The chapter line at the bottom works like the one of a video player. See HpPlayerBar.razor.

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
    const done = Math.min(Math.max((line - top) / height, 0), 1);
    chapter.part.style.setProperty("--done", done.toFixed(4));
    if (done > 0) current = chapter;
  }
  for (const { link } of chapters) {
    link === current.link ? link.setAttribute("aria-current", "true") : link.removeAttribute("aria-current");
  }
  now.textContent = alertText || current.name;
}

document.addEventListener("hp:alert", (event) => {
  alertText = event.detail;
  button.classList.toggle("is-alert", alertText !== "");
  update();
});

bar.hidden = false;
addEventListener("scroll", update, { passive: true });
new ResizeObserver(measure).observe(document.getElementById("content"));
