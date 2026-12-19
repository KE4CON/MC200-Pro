# MC-200 Pro | KE4CON private EmComm field tablet
## KE4CON Engineering Standard (applies to this project)
This project follows the **KE4CON Engineering Standard** - the copy in `standards/` (version in
`standards/VERSION`; source: github.com/KE4CON/Engineering-Standards). It is part of these
instructions; the rules in it apply to every change here. Do not edit files in `standards/` - update the
standard upstream and re-sync with its `scripts/sync_standard.py`.

@standards/ESSENTIALS.md

The full documents are in the same folder - read the relevant one when the task calls for it (they are
deliberately NOT imported, to keep every session's context small): `standards/PRINCIPLES.md` (the why
behind each rule), `standards/QA.md` (gates and the M0-M12 audit methods - read before any audit),
`standards/AUDIT-TRAIL.md` (record formats), `standards/WORKFLOW.md`, `standards/DOCUMENTATION.md`
(read before writing any guide), `standards/DISTRIBUTION.md` (signing and releases),
`standards/STACK-DOTNET.md` (.NET projects only).

Where this project's CLAUDE.md is stricter than the standard, this file wins. Where it is looser, the
standard wins. Project-specific records live below: scope decision, layers, phases, Verified/Unverified
lists, decision records, packages.

Audit trail for this project: `docs/CHANGELOG.md` (changes) and `docs/internal/audit/FINDINGS.md`
(audits, test sessions, and their findings).


## Scope and order
Full adoption; the pinned version is in `standards/VERSION` (1.5.0). Work offline first. Read [hardware procedures](Hardware/Qualification.md) before selecting or testing parts. Keep [the master list](Documentation/MC200-Pro-Master-List-Rev12.md) and PDF as historical evidence. Update the findings ledger and change log in each pull request. No public publication, upstream registration or external device action without specific authorization.

1. Current phase: planning. Define interfaces and test the USB companion with a known peer. Define the first screen. Jim moved day-to-day work from ChatGPT/Codex to Claude on 2026-12-19; Claude and Codex still share this one decision log (AGENTS.md). Work order: [Work Plan A](Hardware/Handoff-2026-12-18/MC200-Work-Plan-A.pdf) tasks H1–H4, S1–S4, I1–I4, tracked in [the progress sheet](Hardware/Handoff-2026-12-18/MC200-Progress-A.csv). The current design record is [Project Record H](Hardware/Handoff-2026-12-18/MC200-Project-Record-H.md); records A–H are cumulative, so H supersedes A–G.
2. Prove individual interfaces, display and storage recovery. Then test concurrent loads and measure power before sizing the battery or freezing the case.
3. Build the engine and replaceable device adapters before the touchscreen. Keep position and radio services independent of the UI. Test with fakes first. No application packages approved. Approved C# and .NET for development and operation on Windows, Linux, macOS and Raspberry Pi OS (64-bit ARM). Use .NET 10 LTS and Avalonia 12 per the standard. Keep one shared engine and UI, with OS adapters behind factories. Check STACK-DOTNET.md first.
4. Fit prototype, retest closed case and conduct a field trial before release. Use QA.md and DISTRIBUTION.md gates. Keep private manuals local. Supply printable PDF alongside editable documents.

## Decisions | 2026-12-14
- D01. *(RAM and SSD superseded by D09.)* Dedicated Pi 5 8 GB, two official 256 GB boot cards and internal 512 GB SSD baseline. Preserve the existing server. Reconsider after measured memory pressure or verified cost and availability of the 1 TB alternative.
- D02. Touch launcher and native Pat without Wine for offline field simplicity. Revisit on documented incompatibility. APRS Command and Icom control are candidates only.
- D03. Evaluate internal RAK4631 USB companion and UART positioning before assigning external ports. Wiring is open until H02 and H05 pass. No switch to GPIO radio without firmware evidence.
- D04. Prefer home delivery. Third-party savings require H01 equivalence. Reopen on supplier, specification or measured change.
- D05. Full tier from planning onward. No executable exists at adoption. Check repository tools on all three systems now. First C# source triggers mandatory solution build and tests. No support claim based on host CI.

- D06. Use C# and .NET across all four platforms per Jim. Build and test natively on each host, including the Pi. Cross-compiling linux-arm64 is preliminary evidence only. Require the Pi to build from source, run tests and demonstrate touch, serial reconnect and offline startup before claiming support. Reopen only on measured incompatibility.

- D07. *(Superseded by D09.)* Jim reconfirmed 512 GB on December 14. [Reprice 1 TB](Hardware/SSD-2026-12-14.md) before ordering and after measuring the offline workload. No third-party substitution approved.

- **D08. Item 9, rechargeable battery — DECIDED 2026-12-14.** Jim selected one Grepow GRPA3C0246 lithium iron phosphate (LiFePO4) pouch cell in a professionally protected assembly, rated 3.2 V, 30 Ah (96 Wh nominal). This replaces the proposed three-cell stack. It saves 12.2 mm of nominal cell thickness and gives up 4.8 Wh, but needs 245 mm of length before packaging. Confirm the supplier's offer and drawing before ordering. Revisit with Jim if supply, finished dimensions, measured load or runtime rule out this choice. Item 10, compatible charging and power management, remains open.

## Decisions | 2026-12-18 to 2026-12-19 | Project Records A–H
Summary of the governing Decision entries in [Project Record H](Hardware/Handoff-2026-12-18/MC200-Project-Record-H.md) (merged PRs #34–#40). Record H holds the full wording, the Open items and the reasons; where this summary and Record H differ, Record H wins until this file is corrected. Planning decisions only: no part bought, fitted or tested.
- D09. Compute and storage (Record H, Compute and storage; NVMe Base; Record F). Raspberry Pi 5 **16 GB**. 256 GB system microSD plus a second 256 GB card in an accessible internal holder. **1 TB NVMe** (M.2 2280 preferred) on a single-drive Pimoroni NVMe Base under the Pi over PCIe, replacing the M.2 HAT+ and leaving GPIO free for DigiRig Zero tests. Exact SSD open. Keep a tested system image separate from working media. Recheck stock and price before buying. Supersedes D01 (RAM, SSD) and D07.
- D10. Body and display. 60 mm working depth; Work Plan A starts from 316 × 236 × 60 mm. Trial the 10-inch Raspberry Pi Touch Display 2 over DSI with a raised rim and replaceable pads; actual glass and mounting dimensions are a release condition. Keep 3.0–3.5 lb as a preference; weigh before lightening.
- D11. Ports. Six USB-A data ports for Unit 01: two USB 3 from the Pi, four USB 2 from an internally powered hub (verify combined current and backfeed). Gigabit Ethernet, separate USB-C power/charge inlet, 9–18 V DC on Anderson Powerpole (red positive left, black negative right, hoods up; verify on the bench). Optional Radio A/B plate. Mandatory replaceable black TPU caps on every port.
- D12. Cooling. Active Cooler on the Pi fan header, plus a separate automatic variable-speed case fan and printed baffles, run by a Linux service started at boot and independent of Command Center. Hardware fallback to full speed if control stops. Fan size, location and thresholds wait for noise, airflow and power tests.
- D13. Software. MC-200 Command Center in C#/.NET with Avalonia on 64-bit Raspberry Pi OS (as D06): familiar desktop plus a large-tile field mode; radio setup wizard that separates detected, configured and tested. Hamlib/rigctld is the multi-brand radio-control base; keep KE4CON Icom Rig Control for Icom features; one controller per radio. First radio path: Pat + Dire Wolf + 1200-baud AX.25 with the Kenwood TM-D710 and an external SignaLink USB. FieldCommand IMS stays on native Linux without Wine; Winlink Express and VARA run on the Windows laptop. VARA registrations and other credentials are entered locally and never go into GitHub, exported profiles or shared images.
- D14. Networking and maps. Wi-Fi or Gigabit Ethernet; show link and internet status separately. IMS is optional: no warnings in standalone mode. Offline McHenry County aerial imagery, roads and topographic maps on the 1 TB SSD, each package with explicit offline rights, source, attribution and capture date.
- D15. Pace. One mechanical task and one software task active; about two enclosure sessions per software session until the case closes. New features only for safety, to prevent expensive rework or to unblock a test. Fastening: M3 self-tapping into molded bosses for low-service parts, M3 heat-set inserts for repeated joints; test M2.5 hardware for the Pi (inserts and depth in coupons first).

## Verified
2026-12-14 | GitHub repository inspection | main a29d46f | private | revision 12 pair and five older Markdown files. Device and firmware not applicable.

## Unverified on hardware
D08 • [Grepow cell catalog](https://www.grepow.com/lifepo4-battery/high-capacity-lifepo4-battery.html). Availability of one protected assembly, delivered cost, final dimensions, fit, charging, current limits and runtime remain unverified. Grepow distribution and a repeatable replacement process are open; check alternatives including Bioenno (Record H). A chemistry change needs a new charger and protection review.

D09–D15 • Exact SSD, hub, case fan, GPS receiver and DigiRig Zero fit; Touch Display 2 readability; six-port plug clearance; Powerpole polarity; offline map sizes — all unmeasured.

All H01–H10 evidence remains outstanding. No verified radio connection, GPS, ARM64 application, concurrent operation, sunlight performance, port count, battery life, recovery timing, thermal margin or field rating. Keep raw captures outside Git. Record date, device, firmware, machine, OS and evidence before moving any entry above.


## Decisions | 2026-12-17 | Printed work instructions

Provide a printable PDF for every new MC-200 Pro design or revision. For each print plate, include a self-contained Bambu Studio settings sheet inside that PDF with filenames and quantities, H2C nozzle and side, feed path, material and profile, plate, first and regular layer heights, wall loops, top and bottom layers, infill, supports, brim, scale, orientation, preview checks and any speed, temperature or cooling overrides. Distinguish trial settings from verified prints. Mark CAD-only work as no print. See Hardware/Print-Guides/MC200-H2C-Settings.pdf.
