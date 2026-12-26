// The cassette in the corner plays the music. Its class also turns the reels. See CassettePlayer.razor.

const player = document.getElementById("cassettePlayer");
const icon = document.getElementById("cassetteBtnIcon");
/** @type {HTMLAudioElement | null} */
let music = null;

/** The browser also pauses by itself, for the Back button or a media key. @returns {void} */
function show() {
  player.classList.toggle("playing", !music.paused);
  icon.className = `fas fa-${music.paused ? "play" : "pause"}`;
}

player.addEventListener("click", async () => {
  if (!music) {
    music = new Audio("sounds/vc-theme-music.m4a");
    music.volume = 0.4;
    music.loop = true;
    for (const type of ["play", "pause"]) {
      music.addEventListener(type, show);
    }
  }

  if (music.paused) {
    await music.play().catch(() => music.pause());
  } else {
    music.pause();
  }
});
