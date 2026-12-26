// Runs the clock, and follows the section in view with the station banner and the radar. See Hud.razor.

const clock = document.getElementById("hudClock");
const map = document.getElementById("radarMap");
const banner = document.getElementById("stationBanner");
const bannerFreq = document.getElementById("stationFreq");
const bannerName = document.getElementById("stationName");
const sections = [...document.querySelectorAll("[data-station]")];
const menuLinks = document.querySelectorAll(".pause-list a");
let current = -1;
let frame = 0;
let bannerTimer = 0;

/** Starts at the visitor's local time and runs one minute per second. @returns {void} */
function startClock() {
  const now = new Date();
  let minutes = now.getHours() * 60 + now.getMinutes();
  const render = () => {
    const h = String(Math.floor(minutes / 60)).padStart(2, "0");
    const m = String(minutes % 60).padStart(2, "0");
    clock.textContent = `${h}:${m}`;
  };

  render();
  setInterval(() => {
    minutes = (minutes + 1) % 1440;
    render();
  }, 1000);
}

/** @param {HTMLElement} section @returns {void} */
function showBanner({ dataset }) {
  bannerFreq.textContent = dataset.station;
  bannerName.textContent = dataset.stationName;
  banner.classList.add("show");
  clearTimeout(bannerTimer);
  bannerTimer = setTimeout(() => banner.classList.remove("show"), 2200);
}

function update() {
  frame = 0;
  const middle = innerHeight / 2;
  const tops = sections.map((section) => section.getBoundingClientRect().top);
  const index = Math.max(0, tops.findLastIndex((top) => top <= middle));
  const end = tops[index + 1] ?? document.documentElement.getBoundingClientRect().bottom;
  const fraction = Math.min(1, Math.max(0, (middle - tops[index]) / Math.max(1, end - tops[index])));
  map.style.setProperty("--place", index + fraction);

  if (index === current) {
    return;
  }
  current = index;
  // The hero has its loading tip in the place of the banner.
  if (index > 0) {
    showBanner(sections[index]);
  } else {
    banner.classList.remove("show");
  }
  menuLinks.forEach((link, i) => link.classList.toggle("current", i === index));
}

function schedule() {
  frame ||= requestAnimationFrame(update);
}

startClock();
addEventListener("scroll", schedule, { passive: true });
new ResizeObserver(schedule).observe(document.body);
// The browser scrolls the round map to a focused link and leaves it there.
map.parentElement.addEventListener("focusout", () => (map.parentElement.scrollTop = 0));
update();
