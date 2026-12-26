// Silent loops load just before they scroll in and stop outside the view. See HpLoop.razor.
import { runInView } from "./view.js";

for (const video of document.querySelectorAll("video[data-loop]")) {
  video.addEventListener("playing", () => video.classList.add("is-playing"), { once: true });
  runInView(
    video,
    () => {
      video.src ||= video.dataset.loop;
      video.play().catch(() => {});
      return () => video.pause();
    },
    { rootMargin: "75% 0px" },
  );
}
