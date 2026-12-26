// The clock in the taskbar and the startup sound. See XpTaskbar.razor.

const clock = document.getElementById("xpClock");

function showTime() {
  clock.textContent = new Date().toLocaleTimeString("en-US", { hour: "numeric", minute: "2-digit" });
}

showTime();
setInterval(showTime, 30000);

// Browsers block autoplay, so the sound waits for the first click or key.
const firstInput = new AbortController();
for (const type of ["click", "keydown"]) {
  document.addEventListener(
    type,
    () => {
      firstInput.abort();
      const sound = new Audio("sounds/winxp-startup.mp3");
      sound.volume = 0.5;
      sound.play().catch(() => {});
    },
    { signal: firstInput.signal },
  );
}
