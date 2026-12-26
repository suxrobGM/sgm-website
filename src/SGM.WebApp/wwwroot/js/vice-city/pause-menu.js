// Opens the pause menu with Esc or the Menu button. See PauseMenu.razor.

const menu = document.getElementById("pauseMenu");
const button = document.getElementById("pauseBtn");

function open() {
  menu.showModal();
  button.setAttribute("aria-expanded", "true");
  menu.querySelector(".pause-list a.current").focus(); // hud.js marks the section in view
}

button.addEventListener("click", open);
menu.addEventListener("close", () => button.setAttribute("aria-expanded", "false"));
menu.addEventListener("click", (e) => {
  if (e.target.closest("a, [data-close-menu]")) {
    menu.close();
  }
});
addEventListener("hashchange", () => menu.close());

document.addEventListener("keydown", (e) => {
  if (e.key !== "Escape" || menu.open || e.target.closest("input, textarea, select")) {
    return;
  }
  e.preventDefault(); // the same key press would close the dialog again
  open();
});
