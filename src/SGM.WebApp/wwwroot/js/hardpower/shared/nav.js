// The navigation leaves while the page scrolls down and comes back on the way up.
import { isForNewTab } from "./input.js";

const nav = document.querySelector(".hp-nav");
/** A finger that has left the bar still counts as hovering. */
const canHover = matchMedia("(hover: hover)").matches;
let last = scrollY;
/** A jump to a section puts its title at the top, so the navigation stays away on the way up too. */
let isJumping = false;

/** @returns {boolean} */
const isInUse = () => nav.querySelector(":focus-visible") !== null || (canHover && nav.matches(":hover"));

addEventListener(
  "scroll",
  () => {
    if (Math.abs(scrollY - last) < 8) {
      return;
    }
    nav.toggleAttribute("data-away", (isJumping || scrollY > last) && scrollY > innerHeight / 3 && !isInUse());
    last = scrollY;
  },
  { passive: true },
);
nav.addEventListener("focusin", () => nav.removeAttribute("data-away"));

addEventListener("click", (event) => {
  const link = event.target.closest("a[href*='#']");
  if (link?.pathname === location.pathname && !isForNewTab(event)) {
    isJumping = true;
  }
});
for (const end of ["scrollend", "wheel", "touchstart"]) {
  addEventListener(end, () => (isJumping = false), { passive: true });
}

// The menu and the list of chapters close after a link to the same page, and when the Tab key leaves them.
for (const menu of document.querySelectorAll("#hp-menu, #hp-chapters")) {
  menu.addEventListener("click", (event) => {
    if (event.target.closest("a")) {
      menu.hidePopover();
    }
  });
  menu.addEventListener("focusout", ({ relatedTarget }) => {
    if (relatedTarget && !menu.contains(relatedTarget)) {
      menu.hidePopover();
    }
  });
}
