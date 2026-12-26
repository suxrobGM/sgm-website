// Copies a description as plain text. See MediaTexts.razor.

const status = document.querySelector("[data-copied]");

/** @param {HTMLElement} text */
function plain(text) {
  const blocks = [...text.querySelectorAll("h4, p, li")];
  if (blocks.length === 0) return text.textContent.trim();
  return blocks
    .map((block) => {
      if (block.matches("li")) return `- ${block.textContent}\n`;
      return block.matches("h4") ? `\n${block.textContent}\n` : `${block.textContent}\n`;
    })
    .join("")
    .trim();
}

for (const button of document.querySelectorAll("[data-copy]")) {
  button.addEventListener("click", async () => {
    await navigator.clipboard.writeText(plain(document.getElementById(button.dataset.copy)));
    button.textContent = "Copied";
    status.textContent = "The text is in the clipboard.";
    setTimeout(() => {
      button.textContent = "Copy";
      status.textContent = "";
    }, 2500);
  });
}
