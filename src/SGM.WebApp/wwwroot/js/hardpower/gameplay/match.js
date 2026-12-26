// The playhead runs over the timeline of a match, and the desk shows the stage under it. See MatchSection.razor.
import { clamp } from "../shared/math.js";

const section = document.querySelector("[data-match]");
const timeline = section.querySelector("[data-timeline]");
const strip = timeline.querySelector(".gp-timeline-strip");
const slider = timeline.querySelector("input");
const stages = [...section.querySelectorAll(".gp-stages > li")];
const buttons = [...timeline.querySelectorAll("button")];
const spans = [...timeline.querySelectorAll("li")];
const quarters = Number(slider.max) + 1;
const perStage = quarters / stages.length;

/** On a phone the strip scrolls under the playhead instead. */
const narrow = matchMedia("(max-width: 900px)");

/** @param {number} at Quarters of a stage since the start. @returns {void} */
function show(at) {
  const current = Math.floor(at / perStage);
  strip.style.setProperty("--quarter", at);
  slider.value = at;
  slider.ariaValueText = stages[current].querySelector("h3").textContent;
  stages.forEach((stage, i) => stage.classList.toggle("is-current", i === current));
  buttons.forEach((button, i) => (button.ariaCurrent = i === current ? "true" : null));
  for (const span of spans) {
    span.classList.toggle("is-on", at >= Number(span.dataset.start) && at < Number(span.dataset.end));
    span.classList.toggle("is-past", at >= Number(span.dataset.end));
  }
}

buttons.forEach((button, i) =>
  button.addEventListener("click", () => {
    const at = i * perStage + perStage / 2;
    if (narrow.matches) {
      timeline.scrollTo({ left: ((at + 0.5) / quarters) * strip.offsetWidth, behavior: "smooth" });
    } else {
      show(at);
    }
  }),
);

slider.addEventListener("input", () => show(Number(slider.value)));
timeline.addEventListener("scroll", () => {
  if (narrow.matches) {
    show(clamp(Math.floor((timeline.scrollLeft / strip.offsetWidth) * quarters), 0, quarters - 1));
  }
});

// A turned tablet brings in the strip that scrolls, which starts at the moment on the desk.
narrow.addEventListener("change", () => {
  if (narrow.matches) {
    timeline.scrollLeft = ((Number(slider.value) + 0.5) / quarters) * strip.offsetWidth;
  }
});

section.toggleAttribute("data-live", true);
show(narrow.matches ? 0 : perStage / 2);
