// Lays the picked entry on the bench. Every entry has its own address, and the arrow keys go through the list. See ArsenalArmory.razor.

const armory = document.querySelector("[data-armory]");
const bench = armory.querySelector("[data-bench]");
const dialog = armory.querySelector("[data-bench-dialog]");
const inner = armory.querySelector("[data-bench-inner]");
const place = armory.querySelector("[data-place]");
const surface = armory.querySelector("[data-bench-sheet]");
const items = [...armory.querySelectorAll("[data-entry]")];
const phone = matchMedia("(max-width: 899px)");

/** @type {HTMLElement | null} The entry whose sheet lies on the bench. */
let current = null;

const shown = () => items.filter((item) => !item.hidden);
const linkOf = (item) => item.querySelector(":scope > a");
const itemOf = (hash) => items.find((item) => item.id === decodeURIComponent(hash.slice(1)));

/** @param {HTMLElement} item */
function lay(item) {
  if (current) {
    current.append(surface.firstElementChild);
    linkOf(current).removeAttribute("aria-current");
  }
  current = item;
  surface.replaceChildren(item.querySelector(".ar-sheet"));
  surface.scrollTop = 0;
  linkOf(item).setAttribute("aria-current", "true");
  updatePlace();
}

function updatePlace() {
  if (!current) return;
  const list = shown();
  const index = list.indexOf(current);
  const name = linkOf(current).querySelector("strong").textContent;
  place.textContent = index < 0 ? name : `${index + 1} of ${list.length}`;
}

/** @param {HTMLElement} item */
function pick(item) {
  lay(item);
  history.replaceState(null, "", `${location.pathname}${location.search}#${item.id}`);
  if (phone.matches && !dialog.open) dialog.showModal();
}

/** @param {number} step */
function turn(step) {
  const list = shown();
  if (list.length === 0) return;
  const index = list.indexOf(current);
  const next = index < 0 ? list[0] : list[(index + step + list.length) % list.length];
  const hadFocus = armory.querySelector(".ar-racks").contains(document.activeElement);
  pick(next);
  next.scrollIntoView({ block: "nearest" });
  if (hadFocus) linkOf(next).focus({ preventScroll: true });
}

function moveBench() {
  if (dialog.open) dialog.close();
  (phone.matches ? dialog : bench).append(inner);
  if (!current && !phone.matches) lay(shown()[0] ?? items[0]);
}

// Links to an entry open it in place, wherever they stand on the page.
document.addEventListener("click", (event) => {
  const link = event.target.closest("a[href*='#']");
  if (!link || event.ctrlKey || event.metaKey || event.shiftKey || link.pathname !== location.pathname) return;
  const item = itemOf(link.hash);
  if (!item) return;
  event.preventDefault();
  pick(item);
  if (!armory.contains(link)) armory.scrollIntoView();
  if (!item.contains(link) && !phone.matches) item.scrollIntoView({ block: "nearest" });
});

inner.addEventListener("click", (event) => {
  const button = event.target.closest("button");
  if (button?.dataset.turn) turn(Number(button.dataset.turn));
  if (button?.hasAttribute("data-close")) dialog.close();
});

document.addEventListener("keydown", (event) => {
  if (!["ArrowLeft", "ArrowRight"].includes(event.key) || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) return;
  if (event.target.closest("input, dialog:not([data-bench-dialog])")) return;
  const { top, bottom } = armory.getBoundingClientRect();
  if (top > innerHeight / 2 || bottom < innerHeight / 2) return;
  event.preventDefault();
  turn(event.key === "ArrowRight" ? 1 : -1);
});

// A new filter puts the first thing it finds on the bench, unless the current one is still there.
armory.addEventListener("hp:filter", () => {
  const list = shown();
  if (list.length === 0 || list.includes(current) || phone.matches) return updatePlace();
  lay(list[0]);
  history.replaceState(null, "", `${location.pathname}${location.search}`);
});

dialog.addEventListener("close", () => linkOf(current).focus({ preventScroll: true }));
phone.addEventListener("change", moveBench);

const linked = itemOf(location.hash);
if (linked) lay(linked);
moveBench();
if (linked && phone.matches) dialog.showModal();
