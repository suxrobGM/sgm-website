// Plays an old trailer in place of its picture, without sound at first. See ThenTrailerList.razor.

for (const link of document.querySelectorAll("a[data-film]")) {
  link.addEventListener("click", (event) => {
    if (event.ctrlKey || event.metaKey || event.shiftKey) return;
    event.preventDefault();

    const video = document.createElement("video");
    Object.assign(video, { src: link.href, controls: true, muted: true, playsInline: true, autoplay: true });
    video.setAttribute("aria-label", link.dataset.film);
    video.addEventListener("play", () => {
      for (const other of document.querySelectorAll(".hp-film video")) {
        if (other !== video) other.pause();
      }
    });
    link.replaceWith(video);
    video.focus();
  });
}
