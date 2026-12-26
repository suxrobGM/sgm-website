// Shows one place at a time, named by the row of buttons. See ThenSpots.razor.

const section = document.querySelector("[data-spots]");
const spots = [...section.querySelectorAll(".hp-spot")];
const buttons = [...section.querySelectorAll(".hp-spots-index button")];

/** @param {number} chosen */
function show(chosen) {
  spots.forEach((spot, i) => spot.classList.toggle("is-shown", i === chosen));
  buttons.forEach((button, i) => button.setAttribute("aria-pressed", String(i === chosen)));
}

/** The edge comes in from the right once, so the picture shows that it can be moved. */
function sweep() {
  if (document.documentElement.dataset.motion === "off") return;
  const slider = section.querySelector(".hp-spot.is-shown input");
  const start = performance.now();
  requestAnimationFrame(function step(now) {
    const done = Math.min((now - start) / 1100, 1);
    slider.value = 92 - 42 * (1 - (1 - done) ** 3);
    slider.dispatchEvent(new Event("input"));
    if (done < 1 && !slider.matches(":active, :focus")) requestAnimationFrame(step);
  });
}

buttons.forEach((button, i) => button.addEventListener("click", () => show(i)));
show(0);

const observer = new IntersectionObserver(
  ([entry]) => {
    if (!entry.isIntersecting) return;
    observer.disconnect();
    sweep();
  },
  { threshold: 0.6 },
);
observer.observe(spots[0].querySelector(".hp-compare"));
