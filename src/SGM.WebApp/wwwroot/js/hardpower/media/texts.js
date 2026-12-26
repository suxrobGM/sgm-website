// Copies a description as plain text. See MediaTexts.razor.

const status = document.querySelector("#texts [data-status]");

/** @param {HTMLElement} text @returns {string} */
function plain(text) {
  const blocks = [...text.querySelectorAll("h4, p, li")];
  if (blocks.length === 0) {
    return text.textContent.trim();
  }
  return blocks
    .map((block) => {
      if (block.matches("li")) {
        return `- ${block.textContent}\n`;
      }
      return block.matches("h4") ? `\n${block.textContent}\n` : `${block.textContent}\n`;
    })
    .join("")
    .trim();
}

for (const button of document.querySelectorAll("[data-copy]")) {
  const label = button.textContent;
  button.addEventListener("click", async () => {
    await navigator.clipboard.writeText(plain(document.getElementById(button.dataset.copy)));
    button.textContent = button.dataset.copied;
    status.textContent = status.dataset.status;
    setTimeout(() => {
      button.textContent = label;
      status.textContent = "";
    }, 2500);
  });
}
