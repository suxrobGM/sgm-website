// Filters the racks by army, class and text, counts what is left and keeps the choice in the address. See ArsenalFilter.razor.

const armory = document.querySelector("[data-armory]");
const form = armory.querySelector("[data-filter]");
const racks = armory.querySelector(".ar-racks");
const found = form.querySelector("[data-left]");
const nothing = armory.querySelector("[data-nothing]");
const { side, find } = form.elements;
const type = form.elements.class;

const entries = [...armory.querySelectorAll("[data-entry]")].map((item) => ({
  item,
  side: item.closest("[data-side]").dataset.side,
  type: item.closest("[data-class]").dataset.class,
  words: `${item.querySelector("a").textContent} ${item.dataset.words}`.toLowerCase(),
}));

/** @typedef {(typeof entries)[number]} Entry */

/** Field works belong to both armies. @param {Entry} entry @param {string} wantedType @returns {boolean} */
function isWanted(entry, wantedType) {
  const words = find.value.toLowerCase().split(/\s+/);
  return (
    (!side.value || entry.side === side.value || entry.side === "both") &&
    (!wantedType || entry.type === wantedType) &&
    words.every((word) => entry.words.includes(word))
  );
}

function apply() {
  let left = 0;
  for (const entry of entries) {
    const wanted = isWanted(entry, type.value);
    entry.item.hidden = !wanted;
    left += wanted;
  }
  for (const group of racks.querySelectorAll(".ar-wall, .ar-rack")) {
    group.hidden = !group.querySelector("[data-entry]:not([hidden])");
  }
  for (const count of form.querySelectorAll("[data-count]")) {
    const number = entries.filter((entry) => isWanted(entry, count.dataset.count)).length;
    count.textContent = number;
    count.closest("label").classList.toggle("is-empty", number === 0);
  }
  side.value ? (racks.dataset.side = side.value) : delete racks.dataset.side;
  nothing.hidden = left > 0;
  found.textContent = left;
}

function readAddress() {
  const query = new URLSearchParams(location.search);
  form.reset();
  if (query.has("side")) {
    side.value = query.get("side");
  }
  if (query.has("class")) {
    type.value = query.get("class");
  }
  find.value = query.get("find") ?? "";
}

function writeAddress() {
  const query = new URLSearchParams();
  for (const [name, value] of [["side", side.value], ["class", type.value], ["find", find.value.trim()]]) {
    if (value) {
      query.set(name, value);
    }
  }
  history.replaceState(null, "", `${location.pathname}${query.size > 0 ? `?${query}` : ""}${location.hash}`);
}

/** On small screens the classes scroll sideways. @returns {void} */
function showClass() {
  const label = form.querySelector("[name=class]:checked").closest("label");
  const strip = label.parentElement;
  strip.scrollLeft = label.offsetLeft - (strip.clientWidth - label.offsetWidth) / 2;
}

function change() {
  const isBelowTop = racks.getBoundingClientRect().top < 0;
  apply();
  showClass();
  writeAddress();
  armory.dispatchEvent(new Event("hp:filter"));
  // A shorter list must not leave the visitor below its end.
  if (isBelowTop) {
    racks.scrollIntoView({ behavior: "instant" });
  }
}

form.addEventListener("input", change);
form.addEventListener("submit", (event) => event.preventDefault());
nothing.querySelector("[data-reset]").addEventListener("click", () => {
  form.reset();
  change();
  find.focus();
});

readAddress();
apply();
showClass();
