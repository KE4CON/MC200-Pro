# MC-200 Pro | Files kept only in the Mac backup

KE4CON · Unit 01 · Added 19 December 2026

## In a nutshell

These 23 files came from the MacBook Pro handoff backup made on 17 December 2026 (`MC200-Mac-Backup.zip`
in iCloud Drive). Before this folder was added, they existed only in that backup and as ChatGPT library
links in `../Handoff-2026-12-17/Recovery-index.csv`. Those links stop working without the original
ChatGPT account, so the files are kept here in Git.

Nothing here is a new or verified design. They are historical prototype files: older revisions, trial
parts and layout studies. Use the current trials in `../Handoff-2026-12-17` and the testing handbook
for new prints.

## What is here

- `MC200-Mac-Start.pdf` — the one-page MacBook handoff sheet (next print, Keys B, and bench notes).
- `Project/` — 22 STEP, STL, PDF, Markdown and ZIP files from the backup's `Project` folder.
- `SHA256SUMS.txt` — the checksum lines for these 23 files, copied unchanged from the backup's own
  `SHA256SUMS.txt`. To check them on a Mac, open Terminal in this folder and run
  `shasum -a 256 -c SHA256SUMS.txt`. Every line should end in `OK`.

## Two files share a name with a file in the handoff folder

- `Project/MC200-M11-A.zip` holds the same nine CAD files as `../Handoff-2026-12-17/MC200-M11-A.zip`.
  Only the PDF sheet inside differs; the backup's sheet is the later one (23:41 versus 22:24 on
  16 December) and matches `Project/MC200-M11-A.pdf`.
- `Project/MC200-Packaging-D.pdf` (8.9 KB) and `../Handoff-2026-12-17/MC200-Packaging-D.pdf` (33.8 KB)
  are the same document: all four pages are byte-identical once decoded. The larger copy also carries
  ChatGPT's "Content Credentials" attachment (a signed C2PA provenance label, about 24 KB), which
  accounts for the size. Both are kept. Packaging-D is a superseded layout study (see Packaging-E and
  CLAUDE.md). Corrected 2026-12-19; the earlier note here called them different documents by size alone.

## Not covered

The files were copied and checked byte for byte against the backup's checksums. They were not opened
in a CAD program or a slicer, and no part was printed or measured.
