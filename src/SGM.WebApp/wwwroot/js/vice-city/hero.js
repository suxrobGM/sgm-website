// Rotates the tips over the loading bar and moves the highlight of the start menu. See Hero.razor.

const tip = document.getElementById("loadingTip");
const tips = [
  tip.textContent, // the first one is in Hero.razor
  "Tip: Click the blips on the radar to fast travel.",
  "Tip: The cassette in the corner plays music.",
  // TEMP: MorphoCLIP hidden for now, restore later
  // "Tip: MorphoCLIP trains on a single consumer GPU.",
  "Tip: Meat.gg has 50K+ registered players.",
  "Tip: Want the academic version? The research page has papers and BibTeX.",
];
let shownTip = 0;

const menu = document.getElementById("titleMenu");
const items = [...menu.querySelectorAll(".title-menu-item")];

function showNextTip() {
  tip.classList.add("fade");
  setTimeout(() => {
    shownTip = (shownTip + 1) % tips.length;
    tip.textContent = tips[shownTip];
    tip.classList.remove("fade");
  }, 400);
  setTimeout(showNextTip, 5000);
}

/** @param {Element} item @returns {void} */
function select(item) {
  items.forEach((other) => other.classList.toggle("selected", other === item));
}

setTimeout(showNextTip, 4000); // once the loading bar has filled

select(items[0]);
for (const item of items) {
  item.addEventListener("mouseenter", () => select(item));
  item.addEventListener("focus", () => select(item));
}

menu.addEventListener("keydown", (e) => {
  const step = { ArrowRight: 1, ArrowDown: 1, ArrowLeft: -1, ArrowUp: -1 }[e.key];
  if (!step) {
    return;
  }
  e.preventDefault();
  items[(items.indexOf(document.activeElement) + step + items.length) % items.length].focus();
});
