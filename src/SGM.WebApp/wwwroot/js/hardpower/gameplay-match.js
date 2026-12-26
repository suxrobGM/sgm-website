// The playhead runs over the timeline of a match, and the desk shows the stage under it. See MatchSection.razor.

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

/** @param {number} at Quarters of a stage since the start. */
function show(at) {
  const current = Math.floor(at / perStage);
  strip.style.setProperty("--at", at);
  slider.value = at;
  slider.setAttribute("aria-valuetext", stages[current].querySelector("h3").textContent);
  stages.forEach((stage, i) => {
    stage.classList.toggle("is-current", i === current);
    stage.classList.toggle("is-near", Math.abs(i - current) === 1);
  });
  buttons.forEach((button, i) => (i === current ? button.setAttribute("aria-current", "true") : button.removeAttribute("aria-current")));
  for (const span of spans) {
    span.classList.toggle("is-on", at >= Number(span.dataset.start) && at < Number(span.dataset.end));
    span.classList.toggle("is-past", at >= Number(span.dataset.end));
  }
}

buttons.forEach((button, i) =>
  button.addEventListener("click", () => {
    const at = i * perStage + perStage / 2;
    if (narrow.matches) timeline.scrollTo({ left: ((at + 0.5) / quarters) * strip.offsetWidth, behavior: "smooth" });
    else show(at);
  }),
);

slider.addEventListener("input", () => show(Number(slider.value)));
timeline.addEventListener("scroll", () => {
  if (narrow.matches) show(Math.min(Math.max(Math.floor((timeline.scrollLeft / strip.offsetWidth) * quarters), 0), quarters - 1));
});

section.toggleAttribute("data-live", true);
slider.hidden = false;
show(narrow.matches ? 0 : perStage / 2);
