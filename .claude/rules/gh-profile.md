---
paths:
  - "gh-profile/**"
  - ".github/workflows/sync-profile.yml"
---

# GitHub profile

- `sync-profile.yml` copies this folder to `suxrobGM/suxrobGM` on every push to `master` that changes
  it. It never deletes files there, so remove old ones in that repo by hand.
- The profile repo redraws the `timeline` and `languages` charts daily. To draw them locally:

```powershell
$env:GITHUB_TOKEN = gh auth token
python gh-profile/scripts/activity_chart.py --user suxrobGM --out gh-profile/assets
```

README layout, so it reads well on phones:

- Use one-column blockquote cards, and `<small>` instead of `<sub>` for captions that may wrap.
- Thumbnails float with `align="right"`. End each card's last line with `<br clear="right"/>` so the
  image doesn't spill into the next card.
- The intro terminal has a separate phone image, `terminal-intro-mobile.svg`. Update both.
