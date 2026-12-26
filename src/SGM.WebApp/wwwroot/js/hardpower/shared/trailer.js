// A click puts the player from the template in place of the picture, so nothing loads before it. See HpTrailer.razor.
import { isForNewTab } from "./input.js";

for (const template of document.querySelectorAll("template[data-trailer]")) {
  const link = template.previousElementSibling;
  link.addEventListener("click", (event) => {
    if (isForNewTab(event)) {
      return;
    }
    event.preventDefault();

    // A video that was born in the template itself refuses to load.
    const player = document.importNode(template.content.firstElementChild, true);
    // Only one film plays at a time.
    player.addEventListener("play", () => {
      for (const other of document.querySelectorAll("video[controls]")) {
        if (other !== player) {
          other.pause();
        }
      }
    });
    link.replaceWith(player);
    player.focus();
  });
}
