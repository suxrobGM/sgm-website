// Opens the pictures of a strip large and steps through them. See HpGallery.razor.

for (const gallery of document.querySelectorAll("[data-gallery]")) {
  const strip = gallery.querySelector("ul");
  const links = [...strip.querySelectorAll("a")];
  const steps = gallery.querySelector(".hp-gallery-steps");
  const viewer = gallery.querySelector("dialog");
  const picture = viewer.querySelector("img");
  const caption = viewer.querySelector("p");
  let current = 0;

  /** @param {number} index */
  function show(index) {
    current = (index + links.length) % links.length;
    picture.src = links[current].href;
    picture.alt = links[current].dataset.caption;
    caption.textContent = links[current].dataset.caption;
  }

  links.forEach((link, index) =>
    link.addEventListener("click", (event) => {
      if (event.ctrlKey || event.metaKey || event.shiftKey) return;
      event.preventDefault();
      show(index);
      viewer.showModal();
    }),
  );

  viewer.addEventListener("click", (event) => {
    const button = event.target.closest("button");
    if (button?.dataset.show) show(current + Number(button.dataset.show));
    if (button?.hasAttribute("data-close") || event.target === picture) viewer.close();
  });

  viewer.addEventListener("keydown", (event) => {
    if (event.key === "ArrowRight") show(current + 1);
    if (event.key === "ArrowLeft") show(current - 1);
  });

  steps.hidden = false;
  steps.addEventListener("click", (event) => {
    const button = event.target.closest("button");
    if (button) strip.scrollBy({ left: Number(button.dataset.step) * strip.clientWidth * 0.7, behavior: "smooth" });
  });
}
