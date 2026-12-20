# H1 Layout B — the case closed on paper

Review drawing, 19 December 2026. Not for printing. Decisions D25–D29 in CLAUDE.md come from Jim's review of it.

| File | What it is |
|--|--|
| `MC200-H1-Layout-B.pdf` | Four pages: front view, side cut with stand and handle swings, every clearance checked with the printer bed, and Jim's decisions with what is still to measure. |
| `MC200-H1-Part-Sizes.pdf` | Official sizes of the chosen parts, how each was checked, and how they compare with Packaging E. |
| `geom.py` | Every part as a box (official size, Packaging E space, or estimate), the overlap and gap checks, the writing tilt and the H2C bed fit. `python geom.py` prints the results. |
| `draw.py` | Builds `MC200-H1-Layout-B.pdf` from `geom.py` (needs reportlab). |
| `sizes.py` | Builds `MC200-H1-Part-Sizes.pdf`. |
| `E.csv` | Packaging E's part spaces, unchanged (byte-identical to the copy in `Handoff-2026-12-17/MC200-Packaging-E.zip`). |
| `E65.csv`, `cad65.py` | Packaging E's stand-swing model with the back moved 5 mm rearward. Run with FreeCAD's `freecadcmd cad65.py`; prints PASS. |

The two PDFs are review snapshots built on a Mac (reportlab 5.1.3). They are not in `docs/manifest.json` and are not rebuilt by the drift check.

## Coordinates

Packaging E's convention: looking through the screen with the handle up, measure right (X) and down (Y) from the upper-left corner and rearward (Z) from the glass. Millimeters.

## Where each size comes from

- Touch Display 2, 10-inch: Raspberry Pi product brief RP-010276 drawing and STEP model RP-010666 (agree exactly).
- Raspberry Pi 5: Raspberry Pi mechanical drawing (one drawing, also printed in the product brief). Part heights are not published.
- Pimoroni NVMe Base: Pimoroni drawing and STEP model.
- Adafruit #746 GPS: Adafruit board file and fab print.
- RAK4631 and RAK19007: RAKwireless datasheets only.
- Grepow GRPA3C0246: two Grepow product pages.
- DigiRig Zero: 65 × 30 mm from the supplier guide quoted in Project Record D (one source; not on DigiRig's public site). Height is an estimate.
- Bambu Lab H2C bed: Bambu Studio profile "Bambu Lab H2C 0.4 nozzle" (`extruder_printable_area`: left 0–325 × 320, right 25–330 × 320) and Bambu Lab's H2C announcement (305 single, 300 dual). The bambulab.com spec page refused automated reads.
- Handle and stand: Handle L and Packaging E CAD (measured with FreeCAD), carried forward unchanged.

Key size, key depth, dial size, the Pi stack height and the DigiRig height are estimates until the parts are chosen or measured (H3).

## Printed-parts checklist (Work Plan A, Session 1), Jim's answers 19 December 2026

Recorded in the chats: 4 mm and 2 mm pivot gauges pass (fit); extended handle pass; kickstand lock Rev B pass (fit); original handle superseded (knuckle clearance); Keys B PETG fail (inlays popped out). Not done: brass insert install, serrated discs Rev C. No other MC-200 part printed. Nothing on paper conflicts with a passed print.
