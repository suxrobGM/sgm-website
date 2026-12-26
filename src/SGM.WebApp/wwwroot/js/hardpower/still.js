/** True while all moving pictures are off, by the button in the player bar or by a setting of the system. See motion.js. */
export const isStill = () => document.documentElement.dataset.motion === "off";
