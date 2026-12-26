// The player from YouTube replaces the picture on click, so nothing loads from there before it. See HpTrailer.razor.

for (const trailer of document.querySelectorAll("[data-trailer]")) {
  trailer.querySelector("a").addEventListener("click", (event) => {
    if (event.ctrlKey || event.metaKey || event.shiftKey) return;
    event.preventDefault();

    const player = document.createElement("iframe");
    player.src = `https://www.youtube-nocookie.com/embed/${trailer.dataset.trailer}?autoplay=1&rel=0`;
    player.title = "Hard Power, announcement trailer";
    player.allow = "autoplay; encrypted-media; fullscreen; picture-in-picture";
    player.allowFullscreen = true;
    trailer.replaceChildren(player);
    trailer.classList.remove("is-opening");
    player.focus();
  });
}
