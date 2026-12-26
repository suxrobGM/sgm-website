// The screen cuts to the topic under the pointer and back to the game after it. See GameplayOpening.razor.

const screen = document.querySelector("[data-screen]");
const picture = new Image();
picture.alt = "";

for (const link of document.querySelectorAll("[data-picture]")) {
  const show = () => {
    picture.src = link.dataset.picture;
    picture.decode().then(() => link.matches(":hover, :focus-visible") && screen.append(picture), () => {});
  };
  link.addEventListener("pointerenter", (event) => event.pointerType === "mouse" && show());
  link.addEventListener("focus", show);
  link.addEventListener("pointerleave", () => picture.remove());
  link.addEventListener("blur", () => picture.remove());
}
