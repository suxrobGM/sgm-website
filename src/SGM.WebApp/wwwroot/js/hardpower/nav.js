// The navigation leaves while the page scrolls down and comes back on the way up.

const nav = document.querySelector(".hp-nav");
let last = scrollY;

addEventListener(
  "scroll",
  () => {
    if (Math.abs(scrollY - last) < 8) return;
    nav.toggleAttribute("data-away", scrollY > last && scrollY > innerHeight / 3);
    last = scrollY;
  },
  { passive: true },
);

// A link to a section of the same page has to close the menu itself.
const menu = document.getElementById("hp-menu");
menu.addEventListener("click", (event) => {
  if (event.target.closest("a")) menu.hidePopover();
});
