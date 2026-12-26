// The slider moves the edge between the old and the new picture. See HpCompare.razor.

for (const compare of document.querySelectorAll("[data-compare]")) {
  const slider = compare.querySelector("input");
  const move = () => compare.style.setProperty("--at", slider.value);
  slider.addEventListener("input", () => {
    // Ends the example in then-and-now/spots.css, which moves the edge too.
    compare.style.animation = "none";
    move();
  });
  move();
}
