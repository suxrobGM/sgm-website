// The large picture follows the entry in the middle of the screen, or the one under the pointer. See StatusWorks.razor.

const section = document.querySelector("[data-works]");
const entries = [...section.querySelectorAll("article")];
const pictures = [...section.querySelectorAll(".hp-works-screen img")];

/** @param {Element} entry */
function show(entry) {
  const chosen = entries.indexOf(entry);
  entries.forEach((other, i) => other.classList.toggle("is-shown", i === chosen));
  pictures.forEach((picture, i) => {
    picture.classList.toggle("is-shown", i === chosen);
    picture.classList.toggle("is-near", Math.abs(i - chosen) === 1);
  });
}

const observer = new IntersectionObserver(
  (changes) => changes.filter((change) => change.isIntersecting).forEach((change) => show(change.target)),
  { rootMargin: "-46% 0px -46% 0px" },
);

for (const entry of entries) {
  observer.observe(entry);
  // Not "pointerenter", which also comes when the page scrolls under a resting pointer.
  entry.addEventListener("pointermove", () => !entry.matches(".is-shown") && show(entry));
}
show(entries[0]);
