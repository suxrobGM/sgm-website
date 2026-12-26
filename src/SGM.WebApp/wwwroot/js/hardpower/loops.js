// Silent loops load just before they scroll in and stop outside the view. See HpLoop.razor.

const loops = document.querySelectorAll("video[data-loop]");

/** @type {Set<HTMLVideoElement>} */
const near = new Set();

/** @param {HTMLVideoElement} video */
function update(video) {
  if (document.documentElement.dataset.motion === "off" || !near.has(video)) {
    video.pause();
    return;
  }
  if (!video.src) {
    video.src = video.dataset.loop;
    video.addEventListener("playing", () => video.classList.add("is-playing"), { once: true });
  }
  video.play().catch(() => {});
}

const observer = new IntersectionObserver(
  (entries) => {
    for (const { target, isIntersecting } of entries) {
      isIntersecting ? near.add(target) : near.delete(target);
      update(target);
    }
  },
  { rootMargin: "25% 0px" },
);

for (const video of loops) {
  observer.observe(video);
}

document.addEventListener("hp:motion", () => loops.forEach(update));
