// Fades in what scrolls into view, pays for missions and raises the wanted level. See MissionsSection.razor and WantedSection.razor.

const moneyText = document.getElementById("hudMoney");
let money = 0;
let shownMoney = 0;
let moneyFrame = 0;

/** Counts the money in the HUD up. @param {number} amount @returns {void} */
function addMoney(amount) {
  const from = shownMoney;
  const to = (money += amount);
  const start = performance.now();
  cancelAnimationFrame(moneyFrame);
  moneyText.classList.remove("bump");
  void moneyText.offsetWidth; // reflow so the bump animation restarts
  moneyText.classList.add("bump");
  const step = (now) => {
    const t = Math.min(1, (now - start) / 1200);
    shownMoney = from + (to - from) * (1 - Math.pow(1 - t, 3));
    moneyText.textContent = `$${String(Math.round(shownMoney)).padStart(8, "0")}`;
    if (t < 1) {
      moneyFrame = requestAnimationFrame(step);
    }
  };
  moneyFrame = requestAnimationFrame(step);
}

/** @param {HTMLElement} mission @returns {void} */
function passMission(mission) {
  mission.classList.add("passed");
  const reward = Number(mission.dataset.reward);
  if (reward > 0) {
    addMoney(reward);
  }
}

/** Lights the five stars of the HUD and those of the hire banner one by one. @returns {void} */
function raiseWantedLevel() {
  document.querySelectorAll("#hudStars i, #wantedStars i").forEach((star, i) => {
    setTimeout(() => star.classList.add("on"), (i % 5) * 180);
  });
}

const observer = new IntersectionObserver(
  (entries) => {
    for (const { isIntersecting, target } of entries) {
      if (!isIntersecting) {
        continue;
      }
      observer.unobserve(target);
      target.classList.add("is-revealed");
      if (target.matches(".mission")) {
        setTimeout(() => passMission(target), 450);
      }
      if (target.matches(".wanted-banner")) {
        setTimeout(raiseWantedLevel, 300);
      }
    }
  },
  { threshold: 0.15, rootMargin: "0px 0px -8% 0px" },
);

/** The class hides every .reveal, which stays visible without scripts. @returns {void} */
function hide() {
  document.documentElement.classList.add("vc-js");
  document.querySelectorAll(".reveal:not(.is-revealed)").forEach((element) => observer.observe(element));
}

hide();
// Blazor takes the class away when it merges the page after a form post.
Blazor.addEventListener("enhancedload", hide);
