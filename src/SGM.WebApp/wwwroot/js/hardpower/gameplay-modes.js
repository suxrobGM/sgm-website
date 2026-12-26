// Goes through the weathers until somebody picks one. See ModesSection.razor.

const view = document.querySelector("[data-weather]");
const inputs = [...view.querySelectorAll("input")];
let visible = false;
let timer = 0;

async function next() {
  const current = inputs.findIndex((input) => input.checked);
  const input = inputs[(current + 1) % inputs.length];
  // The picture is ready before it takes the place of the last one.
  const picture = new Image();
  const { srcset, sizes } = input.parentElement.querySelector("img");
  Object.assign(picture, { sizes, srcset });
  await picture.decode().catch(() => {});
  if (timer) input.checked = true;
}

function update() {
  clearInterval(timer);
  timer = 0;
  if (visible && document.documentElement.dataset.motion !== "off") timer = setInterval(next, 3000);
}

function stop() {
  clearInterval(timer);
  timer = 0;
  observer.disconnect();
  document.removeEventListener("hp:motion", update);
}

const observer = new IntersectionObserver(
  ([entry]) => {
    visible = entry.isIntersecting;
    update();
  },
  { threshold: 0.4 },
);

view.addEventListener("pointerdown", stop);
view.addEventListener("focusin", stop);
observer.observe(view);
document.addEventListener("hp:motion", update);
