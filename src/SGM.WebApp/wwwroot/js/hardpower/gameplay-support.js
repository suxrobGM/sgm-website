// Shows the five picked powers in a bar, as the game does. See SupportSection.razor.

const section = document.getElementById("support");
const bar = section.querySelector("[data-bar]");
const slots = [...bar.querySelectorAll("img")];

function show() {
  const nation = section.querySelector('[name="support-nation"]:checked').value;
  const picked = section.querySelectorAll(`[data-tree="${nation}"] label:has(:checked) img`);
  picked.forEach((icon, rank) => (slots[rank].src = icon.src));
}

section.addEventListener("change", show);
bar.hidden = false;
show();
