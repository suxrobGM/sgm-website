// Keeps a link such as `xp#about` on the page when the address has a query string (`?fbclid=...`, a filter).

/** Without the same query string the browser would load the page again. @param {Event} event @returns {void} */
function addQuery({ target }) {
  const link = target.closest?.("a[href*='#']");
  if (!link || link.search || link.origin + link.pathname !== location.origin + location.pathname) {
    return;
  }
  const href = link.getAttribute("href");
  link.search = location.search;
  // The query string can be another one at the next click.
  setTimeout(() => link.setAttribute("href", href));
}

addEventListener("click", addQuery, { capture: true });
