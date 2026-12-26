// Opens the pictures of a gallery large and steps through them. See HpGallery.razor and HpViewer.razor.

for (const gallery of document.querySelectorAll("[data-gallery]")) {
  const viewer = gallery.querySelector("dialog");
  const reel = viewer.querySelector("ul");
  const part = (name) => viewer.querySelector(`[data-${name}]`);

  /** @type {HTMLAnchorElement[]} */
  let links = [];
  let current = -1;

  /** @param {number} index */
  function show(index) {
    if (index === current) return;
    current = index;
    const { href, dataset } = links[current];
    part("version").textContent = dataset.version ?? "";
    part("text").textContent = dataset.caption;
    part("count").textContent = `${current + 1} / ${links.length}`;
    part("download").href = href;
    for (const near of [current, current + 1, current - 1]) {
      const picture = reel.children[near]?.firstChild;
      if (picture) picture.src ||= links[near].href;
    }
  }

  /** @param {number} index */
  function goTo(index) {
    const next = (index + links.length) % links.length;
    show(next);
    reel.scrollTo({ left: next * reel.clientWidth, behavior: "instant" });
  }

  /** @param {HTMLAnchorElement} link */
  function open(link) {
    links = [...gallery.querySelectorAll("a[data-caption]")].filter((other) => other.checkVisibility());
    reel.replaceChildren(
      ...links.map(({ dataset }) => {
        const picture = new Image(1920, 1080);
        picture.alt = dataset.caption;
        const item = document.createElement("li");
        item.append(picture);
        return item;
      }),
    );
    current = -1;
    viewer.showModal();
    goTo(links.indexOf(link));
  }

  gallery.addEventListener("click", (event) => {
    const link = event.target.closest("a[data-caption]");
    if (!link || event.ctrlKey || event.metaKey || event.shiftKey) return;
    event.preventDefault();
    open(link);
  });

  viewer.addEventListener("click", (event) => {
    const button = event.target.closest("button");
    if (button?.dataset.show) goTo(current + Number(button.dataset.show));
    if (button?.hasAttribute("data-close") || reel.contains(event.target)) viewer.close();
  });

  viewer.addEventListener("keydown", (event) => {
    const step = { ArrowRight: 1, ArrowLeft: -1 }[event.key];
    if (!step) return;
    event.preventDefault();
    goTo(current + step);
  });

  // A swipe scrolls the reel, and the caption follows.
  reel.addEventListener("scroll", () => show(Math.round(reel.scrollLeft / reel.clientWidth)), { passive: true });
  addEventListener("resize", () => viewer.open && goTo(current));
  viewer.addEventListener("close", () => links[current].focus());

  const strip = gallery.querySelector(".hp-gallery-strip");
  const steps = gallery.querySelector(".hp-gallery-steps");
  if (!steps) continue;
  steps.hidden = false;
  steps.addEventListener("click", (event) => {
    const button = event.target.closest("button");
    if (button) strip.scrollBy({ left: Number(button.dataset.step) * strip.clientWidth * 0.7, behavior: "smooth" });
  });
}
