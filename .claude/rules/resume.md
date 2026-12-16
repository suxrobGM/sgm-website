---
paths:
  - "resume/**"
---

# Resumes

- The `.tex` files hold content only. Fonts, spacing and entry macros are in `resume.sty`, shared by
  all three.
- Always build with `build.ps1`. It copies the PDFs into `wwwroot/`; without that the site serves old
  ones.
- If pdflatex reports "Font XCharter-... not found", run `initexmf --mkmaps` once.

```powershell
./resume/build.ps1               # all three
./resume/build.ps1 phd           # partial name match
./resume/build.ps1 aiml -NoSync  # compile without copying to wwwroot
```
