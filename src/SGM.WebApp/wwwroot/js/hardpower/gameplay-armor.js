// The attacker follows the pointer around the tank and marks the side its shot reaches. See ArmorSection.razor.

const figure = document.querySelector("[data-armor]");
const field = figure.querySelector("[data-field]");
const tank = figure.querySelector(".gp-armor-tank");
const shot = figure.querySelector("[data-shot]");
const attacker = shot.querySelector(".gp-armor-attacker");
const input = figure.querySelector("input");

// Parts of the length of the tank with its gun, from the middle of the hull.
const HALF_WIDTH = 0.18;
const HALF_LENGTH = 0.4;
const GUN = 0.6;
const GAP = 0.08;

let patrol = 0;
let visible = false;

/**
 * @param {number} angle Degrees from the front of the tank, clockwise, -180 to 180
 * @param {number} [wanted] Distance from the middle of the hull to the muzzle. As far as the field allows without it.
 */
function aim(angle, wanted = Infinity) {
  const turn = (angle * Math.PI) / 180;
  const ahead = Math.cos(turn);
  const aside = Math.sin(turn);
  const hit = Math.min(HALF_WIDTH / Math.abs(aside), HALF_LENGTH / Math.abs(ahead));

  // The gun points right, so ahead is to the right in the field and aside is down.
  const long = tank.offsetHeight;
  const middle = tank.offsetLeft;
  const room = Math.min(
    (ahead > 0 ? field.clientWidth - middle : middle) / Math.abs(ahead),
    field.clientHeight / 2 / Math.abs(aside),
  );
  const near = (Math.abs(aside) < 0.2 && ahead > 0 ? GUN : hit) + GAP;
  const far = Math.max(Math.min(wanted, (room - attacker.offsetHeight) / long - 0.02), near);

  shot.style.setProperty("--angle", `${angle}deg`);
  shot.style.setProperty("--hit", hit.toFixed(3));
  shot.style.setProperty("--far", far.toFixed(3));
  figure.style.setProperty("--hand", Math.sign(angle) || 1);
  figure.dataset.side = Math.abs(angle) <= 45 ? "front" : Math.abs(angle) >= 135 ? "rear" : "side";
  input.value = Math.round(angle);
  input.setAttribute("aria-valuetext", figure.dataset.side);
}

/** @param {PointerEvent} event */
function follow(event) {
  stopPatrol();
  const { left, top, height } = field.getBoundingClientRect();
  const ahead = event.clientX - left - tank.offsetLeft;
  const aside = event.clientY - top - height / 2;
  // The pointer holds the middle of the attacker, not its muzzle.
  aim((Math.atan2(aside, ahead) * 180) / Math.PI, (Math.hypot(ahead, aside) - attacker.offsetHeight / 2) / tank.offsetHeight);
}

/** The attacker circles slowly until somebody takes it over. */
function updatePatrol() {
  cancelAnimationFrame(patrol);
  if (!visible || document.documentElement.dataset.motion === "off") return;
  let angle = Number(input.value);
  let last = performance.now();
  const drive = (now) => {
    angle += (now - last) * 0.014;
    last = now;
    if (angle > 180) angle -= 360;
    aim(angle, 0.66);
    patrol = requestAnimationFrame(drive);
  };
  patrol = requestAnimationFrame(drive);
}

function stopPatrol() {
  cancelAnimationFrame(patrol);
  observer.disconnect();
  document.removeEventListener("hp:motion", updatePatrol);
}

field.addEventListener("pointermove", follow);
field.addEventListener("pointerdown", follow);
input.addEventListener("input", () => {
  stopPatrol();
  aim(Number(input.value), 0.66);
});

const observer = new IntersectionObserver(([entry]) => {
  visible = entry.isIntersecting;
  updatePatrol();
});

input.hidden = false;
aim(-52, 0.66);
observer.observe(field);
document.addEventListener("hp:motion", updatePatrol);
