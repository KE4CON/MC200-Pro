# MC-200 Pro findings ledger

## 2026-12-22 | 500 kHz mesh guide, arithmetic and evidence audit (PR #68)

Desk audit only. No radio was powered. Scripts: `docs/internal/audit/mesh-math-2026-12-22/`. Regression tests: `checks/test_mesh_guide.py`.

- ☑ Air time agrees by the chip formula, block counting, a published value (61.696 ms) and RadioLib's own sum. The block-counting check left out LoRa's low-rate mode, so it was wrong at slow narrow settings the design does not use; fixed. Test: `test_air_time_two_ways_and_published_example`.
- ☑ Reach was too hopeful for a rooftop station in open country: Okumura-Hata said 13–21 miles, Longley-Rice 11–14. The guide now prints the lower. Egli says 3.3 miles, so the guide warns of a two-to-three-times error either way. Test: `test_reach_table`.
- ◐ Reach from a portable mast (20–30 ft): Longley-Rice and Egli give 0.6–1.0 mile in town and 0.8–2.6 miles in the open. Okumura-Hata is not meant for antennas that low. The figures match the arithmetic (`test_portable_repeater_table`); only a practice scene can prove them.
- ☑ Radio energy near people: about 2 percent of the public limit in 47 CFR 1.1310 at 20 cm, sending nonstop, at 15 dBm and 3 dBi. By arithmetic, not measured (`test_exposure_figure`).
- ☑ The solar battery was too small. In 25 years of daily NASA weather, with no charging on days that stay at or below 32 °F (0 °C), 10 Ah went dead on 21 days; 20 Ah never did. Longest such stretch: 29 days, ending 2014-02-17. Script only; no unit test, because the weather data is not kept here.
- ☑ Drive-test odds used an approximate formula; now exact, with the chance that a good path fails. Test: `test_drive_test_odds`.
- ◐ Signal width by simulation: 500 kHz with a 10 kHz filter, 552–564 kHz with a 100 kHz filter. Little to spare; only a laboratory can settle it.
- ☐ Philadelphia reports that some RAK4631 boards did poorly at 500 kHz (Meshtastic, August 2026). Compare boards at Gate 2.
- ☐ Spreading factor 11 or 10: Philadelphia changed from 11 to 10 in October 2026. Gate 4, Test D.
- ☐ 914.0 against 914.2 MHz: Gate 3.

## Adoption audit — KE4CON Engineering Standard v1.5.0 (2026-12-19)

Reviewed 77e15d68a9 against Engineering-Standards 6dca62e482 (Full). Confirmed the Claude import, version workflow, Git attributes, ignore file and change log. The applicable standard documents matched upstream. This review covers repository setup. Product behavior remains unverified.

- ☐ Principles and audit trail. Record an independent source, relevant decision and observed result for the scenario below.
- ☐ Documentation. Verify the guide rebuild and drift check or document the equivalent process. No docs/build_all.py was found. Check recovery steps against the current guide.
- ☐ QA and workflow. No .github/workflows/ci.yml found. Locate equivalent checks and document supported targets before claiming coverage.
- ☐ Distribution. Verify release evidence for applicable targets, including signing where required. Record any inapplicable gates with reasons.
- ☐ .NET. Check framework and package pins, cancellation and UI dispatch against STACK-DOTNET.md for applicable code.
- ☐ P17. Resume a saved field profile without GPS or network. Check stale position handling, local message retention and explicit transmit confirmation. Record first use, repeat use and recovery by supported platform, including elapsed time, errors, prompts and help needed.

## Audit hooks

- Current stack: Python 3.12 repository checks. Build with `python -W error -m compileall -q checks`. Test with `python -W error -m unittest discover -s checks -v`.
- Planned .NET 10 / Avalonia 12. Build, test and coverage via dotnet build -warnaserror, dotnet test and dotnet test --collect:"XPlat Code Coverage" against the single solution. No launch target exists.
- M3 inputs: companion frames, GPS sentences, imported maps and saved settings. M2/M9 oracles: published device specifications plus independent known-good traces, master list and measured hardware.
- M5: reconnects, concurrent serial clients, shutdown under load. M6/P8: credentials, private location data, radio transmissions, filesystem changes and device writes. Use fakes until authorized for real equipment.
- Known limitations live in CLAUDE.md. Hardware session procedure in Hardware/Qualification.md.

## 2026-12-14 | Item 9 battery decision D08 (PR #5)

- ◐ [Grepow's 1C cell table](https://www.grepow.com/lifepo4-battery/1c-discharge-rate-lfp-battery-cells.html) lists GRPA3C0246 as a single 3.2 V, 30 Ah cell (96 Wh). Nominal dimensions are 245 × 119 × 9.7 mm, before protection and clearances. [Stacking](https://www.grepow.com/blog/battery-manufacturing-stacking-technology-battery-monday.html) describes electrode layers inside a cell. No evidence of three complete pouches inside this model.
- ◐ The proposed three GRP76B0136 cells totaled 100.8 Wh and 21.9 mm nominal thickness. The single cell retains 95.2% of that energy. The [earlier catalog](https://www.mitsunami.co.jp/pdf/pickup/batterypack/GERPOW_catalog_20220621.pdf#page=2) gives a different thickness and weight. Obtain the current drawing for the exact revision before setting case dimensions.
- ☐ H01. Confirm whether Grepow supplies one protected assembly. Obtain the pack drawing, specifications, minimum order, delivered price and lead time. No quote or purchase recorded.
- ☐ H02–H04, H06. Confirm compatible charging and power conversion, measure peak load, heat and runtime, and check fit and service clearance. No hardware tested.

## Adoption audit - KE4CON Engineering Standard v1.4.0

2026-12-14 | baseline a29d46f | Full tier | M9 repository inventory and P11 history check. README and seven documentation files. No application, test suite, build or prior CI. No hardware attached or tested.

| Area | Status and next evidence |
|---|---|
| Adoption / Essentials | Added local copy and both agent entry points. Check with test_standard. |
| Principles | Partial. Historical component prices and compatibility are planning data. Recheck two sources before purchasing. |
| Audit trail | Partial. First recorded decisions and change history below the new entry points. Preserve earlier snapshots. |
| Workflow | Open. Owner to check merge-only and automatic branch deletion settings. Private adoption only. No public registry entry without permission. |
| QA | Partial. Three runner checks defined. Record results from the exact PR head. No application test evidence. |
| Documentation | Partial. Rev12 is an archival pair with file integrity checks only. Original generator not in baseline. Future revisions require reproducible generation, diagram review and drift check. Installation, user and programming guides still open. |
| Stack | Open until first application PR. Require actual platform builds, coverage, Help tests and Pi run. |
| Distribution | Open until release preparation. Validate release artifacts on target systems. No credentials here. |
| Hardware | Open H01–H10. Complete the evidence log including failure retests before any verified field claim. |

## Candidates for the standard

Evaluate the hardware qualification worksheet after real use. No upstream change proposed yet.

## 2026-12-14 | PR #1 local check

Windows, Python 3.14.3. Compilation with warnings treated as errors and test_standard, test_hardware and test_manifest passed. Three worksheet pages rendered. No C# application exists. Verify native builds and tests on Windows, Linux, macOS and Raspberry Pi OS ARM64 when available. Cross-build alone cannot qualify a Pi.

### PDF reproduction, 66156f3
Three OS checks passed but Windows byte comparison failed. Remove compression variability and align the generator runtime. Regression gate: regenerate and compare the entire PDF byte for byte in the drift job. The ARM cross-build targets individual projects so it does not pass a runtime ID to a solution.

## 2026-12-14 | H01 storage review, PR #2

Open. PiShop standalone capacity labeling conflicts. Confirm stock and delivery. The twelve vendor links in Hardware/SSD-2026-12-14.md are pricing evidence only. Independent equivalence, thermal, endurance and power checks pending. The Windows drift job and test_manifest check the dated pair.

PDF drift regression: local trailing blank lines emitted an extra font command. Normalize outer whitespace before layout. Regenerate the full PDF in CI and compare exact bytes.

## 2026-12-14 — Engineering Standard 1.4.1 (PR #4)

Compared the 1.4.0 copy at `e6bfb2e` with the shared standard. Checked the 12 generated files against `sync_standard.py` output from Engineering-Standards commit `5cca288`. Updated the version assertion in `test_standard`. All three repository tests passed before and after the version change. No hardware was tested.

## 2026-12-17 | MC-200 Pro transfer

The extended handle passed knuckle clearance and preliminary pivot checks. Stops remain open. The stand holes accepted the test shank individually. Simultaneous locking and load tests remain open. Loose PETG marks came out of Keys A. Test the co-printed Keys B replacements. No production qualification implied.


## 2026-12-17 | M13 folded stand review

Measured the original 04-Stand STL profile. For each lockB.py opening, rotate the profile around (2.6, 2.6), translate to 68 mm up and 3.1 mm aft, and minimize atan2(height, aft distance) over the vertices. Rounded tilts from vertical are 15, 25, 35 and 45 degrees. The 82.6 mm fold exceeds the 56 mm allocation. Trial external mounting. Actual hinge, bumpers, load balance and retention remain open. Checked nine ZIP files for corruption. Snapshots here are incomplete development history and not a self-contained build.


## 2026-12-17 | M13 rear projection remains open

The original lock projects 33.1 mm. Reducing the radius to 16 mm cuts projection to 22.1 mm and raises pin load 50% at equal torque. Retain the existing fixture pending bench validation. See MC200-M13-Rear-B.pdf.

## 2026-12-17 | M13 C pocket depth

Allowing 2 mm radial housing and clearance around 24 mm discs requires 16 mm inward for 12 mm projection. Check before integration. Coupons only.

## 2026-12-17 | Upper hinge depth and cooling

Top pivots with captive M4 Nyloc nuts are the design direction. Trial recess overlaps Pi and I/O envelopes. Check external mounts and verify airflow with stand folded and deployed before release.

## 2026-12-17 | Packaging E

Trial 60 mm body leaves 2 mm at hub. Check hinge housing, upright stability and plugs before release.

## 2026-12-17 | Battery F

Cell proxy fits. Protected pack, growth and support requirements remain open. Upper modules block removal. Keep trials inert.

## 2026-12-17 | Frame G

Check loaded deflection over dummy, adapter heights, relocated hub wiring and battery disconnect. Confirm replacement supply before release.

## 2026-12-17 | Harness H

Trial spaces clear selected geometry. Verify plug withdrawal and cable bends before ordering. Battery selection open.

## 2026-12-17 | M11 I

Test TPU retention, plug access and 29.4 mm right bay depth before panel release.

## 2026-12-17 | Field J

Full hinge strip fouled at 68 degrees. Split strips clear trial arm. Verify bumper capture, handle load path, display isolation and inert impact performance. No rating.

## 2026-12-17 | Bumper K

Check slide force and lateral peel on short samples, then repeat at full length. No impact rating.

## 2026-12-17 | Handle L

Right mount obstructs prior outlet. Check revised outlet, deck reinforcement, screw fit and pin seating before load trials.

## 2026-12-17 | Print guide settings

Earlier guides distributed print settings across notes. Added standalone plate instructions. Physical results remain unverified.

## 2026-12-17 | Seam M

Lower return relieved around stand. Verify insert pilot, lid deflection, gasket fit and handle anchors separately.

## 2026-12-17 | Rail N

Check folded grip projection of 37.2 mm, corner tie-ins, inserts and load capacity before adoption.

## 2026-12-17 | Rest O

Check storage reach, pad retention, compression and rocking on empty shell. Stop does not latch.

## 2026-12-17 | Gate P

Check screw fit, glove clearance and drift. Gate has no detent. No transport or lifting approval.

## 2026-12-17 | Pads Q

Validate clip retention, foot detent, compression and stability before shell integration.

## 2026-12-17 | Mounts R

Trial upper edge enlarged to 3.2 mm margin. Verify tolerances and compare rigid and compliant mounts with dummy loads.

## 2026-12-17 | Bezel S

Lower rim relieved around J cover contacts. Confirm 0.8 mm cover clearance, display carrier and ribbon access before production.

## 2026-12-17 | Carrier T

Shared posts moved behind the carrier. Confirm attachment pattern, screws and access to both cables before fitting a display.

## 2026-12-17 | Review U

Joined fixed corner lands, trimmed track roots and removed rail fragments in review model. Physical fit, display access, battery selection and production skins remain open.

## 2026-12-17 | Test handbook

Rendered all 147 pages and checked internal index links. Historical trials have a separate section.

## 2026-12-17 | Corner V

Nominal gap increased from zero to 0.4 mm in the sample. Confirm boot seating and five straight lid releases.

## 2026-12-17 | Side W

Measure sockets, cable bends and latch travel. Closed radio caps have a nominal 0.4 mm gap.

## 2026-12-18 | Digirig Zero

Candidate only. Verify header pin use, software, power paths and independent keying before integration.

## 2026-12-18 | EMA preview

Illustrations for feedback only. No change to fabrication dimensions or hardware status.

## 2026-12-18 | Work plan A

Check lower key and stylus clearance before releasing the enclosure. Bench results remain open.

## 2026-12-18 | Project record A

Two external USB openings are the minimum trial. Reconcile the earlier six-port proposal and side key banks before production. No release of geometry.

## 2026-12-18 | Project record B

Keep Wine off FieldCommand IMS. Tablet Wine trials are pending.

## 2026-12-18 | Project record C

Confirm actual Heil element and plugs before releasing the panel.

## 2026-12-19 | Project record D

Confirm module height and fan fallback before release.

## 2026-12-19 | Project record E

Six external USB-A sockets required. W remains a partial fit sample. Verify hub power and plug clearance.

## 2026-12-19 | Project record F

SSD model and measured map sizes remain open.

## 2026-12-19 | Project records G and H

Verify IMS routes and certificates on deployed server before integration.

## 2026-12-19 | P17 operator review pending

Check a first use, repeat use and disconnected recovery on each supported platform. No operator results claimed by this documentation update.

## 2026-12-19 | Mac backup files preserved in Git, PR #43 (Claude, MacBook Pro, macOS, Python 3.13.1)

M9 inventory of the iCloud `MC200-Mac-Backup` folder (17 December handoff) against `main` 0d9e740. All 91 backup files passed the backup's own `SHA256SUMS.txt`. Each file's SHA-256 was compared with every tracked file and every member of the tracked ZIP files, including nested ZIPs.

- ☑ 23 files existed only in the backup and as ChatGPT library links. Copied unchanged to `Hardware/Mac-Backup-2026-12-17/` with their 23 checksum lines; `shasum -a 256 -c` reports 23 OK. Test: the checksum file in that folder.
- ◐ `MC200-M11-A.zip`: the backup and handoff copies hold identical CAD; only the PDF sheet inside differs (backup copy later). Both kept.
- ☑ `MC200-Packaging-D.pdf`: *(corrected 2026-12-19, see below)* the two copies are the same document; the size difference is ChatGPT's Content Credentials attachment.
- Not covered: files not opened in CAD or Bambu Studio; nothing printed or measured. The local Git working copy moved from `~/Documents` (synced to iCloud) to `~/Developer`; no repository content changed by the move.

## 2026-12-19 | CLAUDE.md against Project Record H, PR #44 (Claude, MacBook Pro)

P12 review of CLAUDE.md against the 38 Decision and Open entries in Project Record H (cumulative; A–G checked as earlier revisions of the same document).

- ☑ D01 (8 GB, 512 GB) and D07 (512 GB reconfirmed) conflicted with Record H (16 GB, 1 TB, Record F). Marked superseded by D09; history kept. Test: test_project.test_standard still passes; review by Jim in the PR.
- ☑ "Full adoption 1.4.1" was stale against standards/VERSION 1.5.0. Corrected.
- ☐ Record H, "Records that travel with the unit", still says standard baseline 1.4.0. Correct in the next record revision; the record is a generated PDF pair and was not hand-edited.
- ☐ Decisions made in ChatGPT conversations but never written into a record are not visible here. Jim to name any, or export the chats for review.
- Not covered: D09–D15 summarize Record H; no part, price or dimension was re-checked against a second source in this pass.

## 2026-12-19 | ChatGPT history review, licences and CI, PR #45 (Claude, MacBook Pro, macOS, Python 3.13)

M9/P12 review of Jim's ChatGPT history (Word copy, about 23,000 lines, kept outside Git) against Records A–H and CLAUDE.md. Six readers split the text; key lines were re-read directly. Jim answered every item on 2026-12-19.

- ☑ Decisions missing from the records were found and confirmed by Jim; written as D16–D24. Closes the PR #44 item "Decisions made in ChatGPT conversations ... are not visible here". Test: review by Jim in this PR.
- ☑ Record H's TPU feed ("AMS HT on the left with manual bypass") was wrong: the Bambu wiki shows the dedicated TPU inlet feeds the right hotend. Superseded by D23. Record H itself was not hand-edited (generated PDF pair).
- ☑ Record H's "baseline 1.4.0" and "private repository" lines superseded by D24. Closes the PR #44 item on 1.4.0.
- ☑ "Tablet quality" ran on every push and every pull request, so each pull-request commit ran all four jobs twice (macOS minutes count ten times, Windows twice). Now runs on pull requests into main and on main, with older pull-request runs cancelled. Test: test_project.test_quality_runs_once_per_change (fails on the old trigger; checked).
- ☑ Licence texts are the official ones: each matched its publisher's copy and the SPDX copy (normalized word similarity 0.993–0.9995). Test: test_project.test_licenses (pinned SHA-256).
- ☑ Pre-publication scan (M7 privacy): all tracked text and every PDF's text, plus Git history and commit authors, searched for addresses, phone numbers, emails, passwords and order numbers. Only public parks used as radio test sites appear; commit emails are GitHub no-reply addresses; pictures in the records are ChatGPT renders of the MC-200. No change needed.
- ☐ ChatGPT's weight calculator, Power Board A and Grepow quote request were never saved anywhere; remake when those steps come up (D22).
- ☐ Latest Illinois NAIP flight year and resolution not yet verified (D21).
- Not covered: CAD and STEP files were not opened; ZIP contents were listed, not read; the history review covers only the Word copy, not the pending full ChatGPT export; Actions minutes remaining were not read (needs Jim's billing access).

## 2026-12-19 | Packaging-D copies compared, PR #46 (Claude, MacBook Pro, macOS, Python 3.13)

Correction (P12) to the PR #43 entry, which called the two `MC200-Packaging-D.pdf` copies "different documents" by file size alone, without opening them.

- ☑ Both copies have the same four pages: every decoded page drawing has the same SHA-256, and the extracted text matches, same creation date (16 December 2026). The handoff copy (33.8 KB) adds one embedded file, "Content Credentials": a C2PA provenance label signed by OpenAI, naming ChatGPT as the creator (2026-12-17 00:36 UTC). No personal data in it. Test: test_project.test_packaging_d_copies_match.
- ☑ No decision needed from Jim: Packaging-D is a superseded layout study (Packaging-E, Record H, D16–D24). Both copies kept.
- Not covered: the drawings were compared as decoded page streams, not rendered and viewed; other ChatGPT-made PDFs may carry the same credential attachment (not surveyed).

## 2026-12-19 | H1 layout B, PR #47 (Claude, MacBook Pro, macOS, Python 3.13, FreeCAD, reportlab 5.1.3)

Work Plan A H1: one dimensioned layout from Packaging E, Handle L, Records A–H and D16–D24, with official part sizes. Jim's printed-parts checklist answers are in the layout README.

- ☑ Packaging E put the keys in two side banks; D17 puts eight controls and the dial in one row below the screen. Redrawn; the stylus moved to the freed left margin. Test: Hardware/H1-Layout-B/geom.py (overlap and gap check, no unplanned overlaps).
- ☑ NVMe Base is 87.6 mm long (Pimoroni drawing and STEP), not 85 as Packaging E assumed. Pi stack shifted 2.6 mm left so it stays clear of the right port bay. Test: geom.py.
- ☑ DigiRig Zero on the Pi header did not fit at 60 mm deep (1.5 mm into the rear lid, also the right stand hinge pocket and fan inlet). Jim chose a deeper case (D25). At 65 it clears by 1.0 / 2.0 / 3.5 mm on estimated heights. Packaging E's stand sweep re-run in FreeCAD at 60 and with the back moved to 65: PASS both. Test: geom.py, cad65.py.
- ☑ Bambu H2C bed taken from two sources that agree (Bambu Studio profile extruder_printable_area; Bambu announcement): left 325 × 320, right 305 × 320, both 300 × 320. Full shell and lid (316 × 236 + brim) fit the left nozzle only. Test: geom.py fits().
- ☑ Which AMS feeds which nozzle for the two-nozzle ASA plan (D29) vs D23: no conflict. Jim has two AMS HT units (one dedicated to TPU on the right hotend, one feeding the left nozzle) and two AMS 2 Pro. Recorded in D29. Test: Jim's statement, 2026-12-19.
- ☐ DigiRig Zero is not on DigiRig's public site; size from one source. Measure on arrival (H3), with the Pi 5 + Active Cooler + NVMe Base stack height; then fix the final depth (65–70).
- ☐ Grepow GRPA988188 and GRP95C0200 (D22 backups) not found on Grepow's site.
- ☐ Whether Bambu Studio splits one part between both nozzles is unverified (Bambu wiki unreadable to automated fetch; forum reports conflict). Check by slicing.
- Candidate for the standard: model every part as a box tagged official / reserved / estimate and run a pairwise gap check before drawing; it found the NVMe length and DigiRig conflicts in minutes.
- Not covered: wall thickness, bosses, ribs, cable bends, plug reach, fastener access, tolerance stack-up and the Side W panel position. All four PDF pages were rendered and checked by eye; text completeness checked by extraction.

## 2026-12-19 | Quiet case fans, PR #48 (Claude, MacBook Pro, macOS, Python 3.13)

D28 asks for quiet case fans. Six 5 V 4-wire PWM fans compared from makers' pages and datasheets, each figure confirmed in a second place.

- ☑ Noctua NF-A4x20 5V PWM chosen by Jim: 5.53 CFM, 14.9 dB(A), 0.5 W, MTTF over 150,000 h (noctua.at and QuietPC-USA agree). Two give about 11 CFM rated against roughly 4–6 CFM needed for 20–30 W at a 10 °C rise (rule of thumb, 1.8 CFM per 10 W), allowing about half for grilles. Test: Jim's review of MC200-Quiet-Fans.pdf.
- ☐ The fan is 20 mm thick; Packaging E reserved 14 mm. Place it in the next layout (the 65 mm case allows it).
- ☐ Case-fan PWM source (Pi GPIO or power board) open; the Pi fan header is used by the Active Cooler.
- ☐ Real airflow and noise in the closed case: closed-case thermal test.
- Not covered: prices and stock; Sunon, Delta, Sanyo Denki, Nidec and Orion (distributor sites refused automated reads); Noctua's measuring method for noise is not published.

## 2026-12-19 | Front control parts, PR #49 (Claude, MacBook Pro, macOS, Python 3.13)

D17 needs a dial and eight keys. Candidates from makers' datasheets; stock and price read on Arrow and Newark (DigiKey and Mouser refused automated reading, including through the browser panel).

- ☑ The Grayhill 62V pin style is 20.8 mm deep behind the panel (Grayhill drawing, read rendered) against 17 mm to the battery tray: does not fit. The cable style is 13.3 mm: fits with under 1 mm, so the tray corner gets a notch. Test: Grayhill 62A/V/D drawing, cross-checked with Hardware/H1-Layout-B/geom.py spaces.
- ☑ Bought keypads with custom symbols (Storm 720 GFX, EAO Series 82) are not stocked by Arrow; Jim chose Omron B3W-4055S + B32-2000 (Arrow, sold singly). Test: arrow.com search, 2026-12-19.
- ☑ The Omron's −13 °F (−25 °C) rating is acceptable: Jim's operating rule keeps volunteers out of that cold (D30). Test: Jim's statement.
- ☑ Grayhill 62V is about $72–79 each and not on the shelf: none at Arrow, Newark (cable styles ship from Grayhill, 2 minimum) or DigiKey (Jim's search); Mouser 14 weeks. Jim chose the Bourns PEC16-4220F-S0024 instead: Mouser 9,975 in stock at $2.12, Newark $2.88. Test: arrow.com, newark.com, mouser.com read 2026-12-19; DigiKey checked by Jim.
- ☑ PEC16 fits: 8.0 mm body plus 3.5 mm pins behind the mounting surface (about 11.5 mm) against 17 mm to the tray including the 3 mm panel: about 2.5 mm left before wire joints, so the tray notch stays. Contact rating 1 mA at 5 V covers 3.3 V pull-ups; −30 to 70 °C. Test: Bourns PEC16 datasheet REV 03/13/23, text extraction and rendered drawing agree.
- ☐ PEC16 is IP40 and Bourns says hand soldering is not recommended: plan a panel seal and buy spares; check on the first build.
- ☐ (Part corrected to B32-13x0 on 2026-12-21, PR #66.) B32-2000 fit on B3W-4055S, key guides in the printed case, feel through gloves: check on the first test print.
- Not covered: DigiKey and Mouser stock; Storm and EAO direct quotes (Jim's email to Storm optional now); Omron cold rating and 3,000,000-press figure come from the Arrow listing and Omron datasheet only.

## 2026-12-19 | Winlink clients and IMS server, PR #50 (Claude, MacBook Pro, macOS)

Review of Project Record H against Jim's account of a ChatGPT decision missing from the record (the full ChatGPT export has not arrived).

- ☑ Record H already scopes the no-Wine rule to the IMS server and plans VARA and Express under Wine on the tablet only, as an optional trial (Record H, Winlink and VARA on the Pi 5; network drawing "Pat + optional Wine trials"). Jim states this was meant as the intended setup when not running IMS: recorded as D31. Test: Record H text, Jim's statement.
- ☑ IMS server on its own separate Linux machine: confirmed by Jim, matches Record H. Test: Jim's statement.
- ☐ Express and VARA under Wine/Box64 on a Pi 5: no test recorded anywhere; S3 trial on a spare system card.
- Not covered: the ChatGPT chats themselves; re-check D31 when the export arrives.

## 2026-12-19 | S1a practice deployment engine, PR #51 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

First C# source (D05): solution MC200.slnx, engine src/MC200.Engine, tests tests/MC200.Engine.Tests (xunit, test-only packages listed in CLAUDE.md).

- ☑ S1 pass test, engine half: callsign and practice assignment (listed or Custom) saved, a new store over the same folder resumes the identical record. Test: PassTest.Callsign_and_assignment_survive_a_restart, PassTest.Custom_assignment_survives_a_restart.
- ☑ Missing callsign blocks saving and writes nothing; an unusual callsign warns and still saves (P4). Test: RulesTests.Missing_callsign_blocks, RulesTests.Unusual_callsign_warns_but_never_blocks, StoreTests.Missing_callsign_writes_nothing, StoreTests.Warning_still_saves.
- ☑ Each save keeps the previous one as the backup copy; a damaged last save falls back to the backup and is kept, never deleted; both damaged leaves both untouched. Test: StoreTests.Each_save_keeps_the_previous_one_as_backup, StoreTests.Damaged_last_save_falls_back_to_backup_and_is_kept, StoreTests.Both_copies_damaged_reports_and_touches_nothing, StoreTests.Saving_over_a_damaged_file_keeps_it_and_keeps_the_good_backup.
- ☑ Found while testing: an incident typed as "practice-practice Ice storm" kept the extra words after the PRACTICE marker; fixed. Test: RulesTests.Practice_marker_is_always_shown_once.
- ☑ Build has zero warnings with the recommended analyzers; linux-arm64 cross-build passes (preliminary only, D06). Test: CI quality workflow.
- ☐ Real power cut during a save on the Pi 5 and its card or SSD: the pull-the-plug test in S1c, then on the Pi.
- Not covered: screens (S1b), Help (S1c); running on the Pi 5 itself (D06); the callsign shape check is a loose warning based on the ITU call sign structure, not a full list of national formats.

## 2026-12-19 | S1b Command Center screens, PR #52 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301, Avalonia 12.1.0)

- ☑ S1 pass test through the screens: callsign, practice assignment, Start shift, a log entry, a new window over the same folder offers Resume and shows the identical record. Test: ScreenFlowTests.Pass_test_through_the_screens_callsign_assignment_save_restart_resume.
- ☑ Back, Cancel and Help on every set-up step; Cancel saves nothing; Next with a missing callsign or assignment stays and says what is needed; an unusual callsign warns and goes on. Test: ScreenFlowTests (Back_keeps_answers…, Cancel_saves_nothing, Next_without_a_callsign…, Unusual_callsign_warns…, Assignment_must_be_chosen…, Custom_needs_typed_text…, Help_shows_and_hides…).
- ☑ A failed save keeps the typed log entry and says so. Test: ScreenFlowTests.Failed_save_keeps_the_typed_entry_and_says_so.
- ☑ Found while looking at the pictures: the orange buttons showed their lighter hover colour where the pointer last rested; on a touchscreen that would stick after a tap. The orange button no longer changes on hover (pressed still darkens). Checked in the retaken pictures.
- ☑ All 15 screens drawn by the developer switch (`--screenshot <folder>`) and checked by eye: text fits at 1280 × 720, PRACTICE always visible, choice marked by a tick as well as colour.
- ☐ On the Pi 5 Touch Display 2: finger and glove use, on-screen keyboard over the text boxes, readability outdoors. Not yet tried.
- Not covered: Help menu with User Manual, What's new and About, and the hands-on pull-the-plug test (S1c); screens on Windows and Linux were built and tested by CI but not looked at.

## 2026-12-19 | S1c part 1: Help menu and pull-the-plug test, PR #53 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301, Avalonia 12.1.0)

- ☑ Help ▾ in the taskbar with User Manual (online), What's new, About, in order and wired to their commands; addresses are the published ones; the reader template's Change Log anchor is cl-1. Test: HelpMenuTests.Taskbar_has_help_with_the_three_entries_in_order_and_wired, HelpMenuTests.Addresses_are_the_published_web_manual. Checked the checker: renaming "What's new" made the test fail; restored, it passes.
- ☑ Each entry opens its address through a fake opener; no browser or internet gives a message and the screen is unchanged. Test: HelpMenuTests.Each_entry_opens_its_address, HelpMenuTests.No_browser_or_no_internet_says_so_and_nothing_else_stops.
- ☑ About shows name, version without the build suffix, copyright, AGPL notice, source address and the data folder, and Back returns to the same screen. Test: HelpMenuTests.About_shows_name_version_copyright_licence_and_returns_where_it_was.
- ☑ The Help button sits at the right end of the taskbar rather than at the top right of the window: the taskbar is this program's only bar, and the top right of the set-up screens is the per-question Help button. Recorded here as a reading of DOCUMENTATION.md, "Help menu".
- ☑ The Mac start file builds and starts the program; it is listed as "MC200" in Force Quit (started through `dotnet MC200.dll` it is listed as "dotnet", so the start file runs the program's own launcher). Checked 2026-12-19.
- ☑ Reader template copied unchanged from KE4CON/Engineering-Standards templates/build_reader.py (standard 1.5.3, aa3f29c); not run or published yet.
- ☐ The Help ▾ menu opening on screen: not seen (the program is not a Mac app bundle, so the screen tools could not reach it); covered by step D1–D3 of Jim's test.
- ☐ Jim's pull-the-plug test (docs/internal/testing/S1-Pull-The-Plug-Test.pdf). Then on the Pi 5 with a real power cut.
- Not covered: Windows start file not run (no Windows computer here); the web manual (next PR).

## 2026-12-20 | S1c part 2: user manual, web reader, picture list, PR #54 (Claude, MacBook Pro, macOS, Python 3.13, python-docx 1.2.0)

- ☑ Manual drift guard (`python docs/build_all.py --check`): passes on the committed manual; checked the checker by changing the chapter title without rebuilding (exit 1, "DOCS DRIFT DETECTED"), then restoring (passes). Runs in CI job "docs".
- ☑ Acronym highlights: the 3 `==…==` definitions became 3 yellow Word highlights, no literal `==` left in the Word file; the web reader shows them highlighted. Checked 2026-12-20 by reading the Word XML and the page.
- ☑ Web reader built locally and opened in a browser: chapter, 11 pictures inlined, and the Change Log at `#cl-1` (the Help menu's What's new address).
- ☑ Chapter wording checked against the screens' code: button names, step questions, messages, box colors (missing answers and failed saves are dark red boxes; warnings and the offline message are orange-edged).
- ☑ `style.py` is IcomRigControl's copy of the model (APRS-Command docs/manual-build/style.py): compared 2026-12-20, identical apart from IcomRigControl's added image block. `make_pdf.py`, `word_pdf.ps1`, `build_all.py`, `build_reader.py`, `pages.yml` copied unchanged from the standard's templates (1.5.3).
- ☑ `capture.py` refuses on macOS as the standard requires; on Linux CI it retakes every AUTO picture (CI job "docs").
- ☐ The pictures in this PR were made by the program's picture mode on macOS (its own throw-away data folder, fixed clock, reads no settings), not by `capture.py`. The next retake should come from Linux.
- ☐ Word and PDF on Windows with Word (Segoe UI); the page on a phone or tablet; the live address after the first Pages deploy.
- Left out on purpose: the About screen picture, because it shows the picture mode's temporary folder path, which would confuse a reader.
- Candidates for the standard: (1) the model `style.py` has no `==…==` highlight, so each project's build.py has to add it; this one wraps `parse_inline`/`add_runs` in `docs/user-manual/build.py` rather than editing the shared file. (2) A .NET program on macOS takes its folders from HOME and TMPDIR, so capture.py could probably run on macOS too; not tested, so the Linux-only rule stays.

## 2026-12-20 | S2 plan answers (D34) and parts ordered, PR #55 (Claude, MacBook Pro, macOS)

- ☑ Hamlib knows the three fixed radios, checked in Hamlib's own source two ways (`rigs/icom/ic7300.c` model names and statuses, and `include/hamlib/riglist.h` model numbers): IC-7300 stable, IC-7300MK2 beta; the IC-705 sits in the same file. The Kenwood TM-D710 is "TM-D710(G)", stable (`rigs/kenwood/tmd710.c`), so it stays reachable through the search.
- ☑ The IC-7300MK2 first appears in Hamlib 4.7.0: present in the 4.7.0 tag's `riglist.h` (Icom model 94) and `ic7300.c`, absent from 4.6.2 and 4.6.5; Hamlib NEWS for 4.7.0 agrees. Debian's packages (sources.debian.org, 2026-12-20): trixie 4.6.2, trixie-backports 4.7.2; the Raspberry Pi archive has no Hamlib of its own. Which Pi OS release the unit runs is not yet checked.
- ☑ SSD: the Pimoroni NVMe Base page (read 2026-12-20) lists the Crucial P3 Plus as tested; crucial.com shows it end of life, and Micron's December 2025 exit from Crucial consumer products is reported by several outlets. The Samsung 990 EVO Plus 1 TB is on SunFounder's Pi 5 user-report list (512 GB and 1 TB), not on Pimoroni's; Micro Center Westmont showed it in stock with manufacturer part MZ-V9S1T0B/AM.
- ☐ Hamlib's list read on a real unit; tuning any radio (S3).
- ☐ Ordered parts arrive and are checked against the part numbers; booting from the 990 EVO Plus on the NVMe Base.
- Correction recorded: on 2026-12-20 Claude first reported the Crucial P3 Plus "in stock" from data hidden in crucial.com's page code, not the visible page, which showed it end of life. Purchase checks now read the visible page.
- Candidate for the standard: when checking price and stock on a seller's page, read what the page shows a buyer (badge, buy button, stock line), not structured data in the page source, which can be stale.

## 2026-12-20 | S2a radio setup engine, PR #56 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Radio library rules (D18, D34): remembered radios and boxes, fixed entries not removable, ask before removing an entry in use, rename everywhere, slot replace only when agreed, never one setup in both slots. Tests: `RadioLibraryTests` (15).
- ☑ Setup checks: missing or long names, Other box needs a name and keying, typed radio cannot be tuned by Hamlib, 9600 warns but saves, SignaLink knobs kept only for a SignaLink. Tests: `RadioSetupRulesTests` (9).
- ☑ Store: survives restart (the S2 pass test), backup copy, damaged save falls back and is kept, both damaged reports the folder and deletes nothing, newer file not trusted. Tests: `RadioStoreTests` (7).
- ☑ Hamlib list format, two ways. (1) Hamlib's source, tests/rigctl_parse.c, the same in 4.5.4, 4.6.2 and 4.7.2; model numbers from include/hamlib/riglist.h; names and ratings from rigs/icom/ic7300.c, rigs/kenwood/tmd710.c, rigs/yaesu/ft991.c. (2) The real `rigctl -l` of Ubuntu's libhamlib-utils 4.6.5, which CI installs on the Linux host; `The_real_rigctl_list_is_read_where_Hamlib_is_installed` must read it (IC-7300 stable, IC-705, TM-D710(G), more than 100 radios). Without Hamlib, the plain "not installed" message is checked instead. Ubuntu's 4.6.5 list has no IC-7300MK2, as expected (it arrived in 4.7.0).
- ☑ Correction, found by check (2) on PR #56's first CI run: the columns are number, maker, model, version, **rating, macro**, as the header says. Claude first read only `print_model_list`'s printf (macro then rating) and missed that `hash_add_model` stores the two in each other's fields, so the first reader looked at the end of the line and read every real rating as unknown; its own test was built on the same misreading and passed. Fixed to find the rating as a whole word after the model column; regression test `Real_rigctl_lines_are_read_with_their_ratings` uses four lines copied verbatim from the CI log (P10). Lesson: a format read from source code is confirmed only by real output.
- ☐ Hamlib's list on the Pi itself; S2b screens; S2c device detection.

## 2026-12-20 | S2b part 1: Home tiles, Radio status page, Home button, PR #57 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Home screen (D34): six tiles in Jim's order, the three not built gray with "Coming in a later step.", the Deployment tile marked OPEN with name, callsign and assignment after a restart. Tests: `HomeAndRadiosTests.The_program_opens_on_Home_with_six_tiles_in_order`, `HomeAndRadiosTests.An_open_deployment_shows_on_its_tile_after_a_restart`.
- ☑ Going Home mid-shift and back through Deployment → Resume keeps every entry: the shell reads the deployment from the store each time instead of holding a copy that could be older than the save (P4). Test: `HomeAndRadiosTests.Home_mid_shift_then_Resume_keeps_every_entry`.
- ☑ Home is gray only during deployment set-up, so the set-up answers are not dropped by a stray tap (Cancel already asks nothing and keeps nothing; Home stays a plain move). Test: `HomeAndRadiosTests.Home_is_unavailable_only_while_setting_up_a_deployment`.
- ☑ Radio status page (D18): Radio A (HF), Radio B (VHF/UHF), MeshCore (Built in) in fixed places; Detected, Configured, Tested and Now each in words; a saved setup in Radio A shows its name, radio and box; a damaged radio save is reported with its folder. Tests: `HomeAndRadiosTests.Radios_with_nothing_saved_shows_three_cards_not_connected`, `HomeAndRadiosTests.A_saved_setup_in_Radio_A_shows_on_its_card_in_words`, `HomeAndRadiosTests.A_damaged_radio_save_is_reported_on_the_Radios_page`.
- ☑ STOP TRANSMIT on each card and STOP ALL are always enabled and answer at once; with nothing connected they say nothing is transmitting. No code path in S2b can key a radio. Test: `HomeAndRadiosTests.Stop_transmit_always_answers_and_says_nothing_is_transmitting`.
- ☑ The Help tile uses the very same three commands as the Help button. Test: `HomeAndRadiosTests.The_Help_tile_offers_the_same_three_entries_as_the_Help_button`. The Help button test (`HelpMenuTests`) still passes unchanged in what it checks.
- ☑ Existing screen tests now open the Deployment tile first; all 28 app and 108 engine tests pass locally, build with warnings as errors.
- ☑ Pictures: all 15 AUTO pictures retaken by the program's picture mode (the bottom bar changed); 4 new. Looked at the Home and Radios pictures; the STOP TRANSMIT buttons first sat at different heights on the three cards and were pinned to the card bottom.
- ☐ The new screens on the Pi touchscreen with a gloved finger; Jim's pull-the-plug test (sheet updated for the Home screen).
- ☐ Pictures made on macOS, not by `capture.py` on Linux (as in PR #54).
- Not covered: Radio Setup Wizard and Switch setup (S2b part 2); real device detection (S2c).

## 2026-12-20 | S2b part 2: Radio Setup Wizard and Switch setup, PR #58 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Wizard order from the approved S2 plan (place, radio, interface, program, speed, frequency control, name, review) with D34's notes step added before the name: nine steps. Free place offered first; the three Icoms, then radios added by the operator, then search and type-in. A saved setup survives a restart (the S2 pass test, through the screens). Test: `RadioWizardTests.The_wizard_asks_nine_questions_in_order_and_saves_the_setup_in_its_place`.
- ☑ Next always works and says what is missing (no radio, search with nothing tapped, typed radio without a model, no box). Test: `RadioWizardTests.Next_says_what_is_missing_and_stays_on_the_question`.
- ☑ Hamlib search, read only when the search is chosen; the found radio and an Other box (name and keying) are saved and offered next time "(added by you)". Test: `RadioWizardTests.A_radio_found_in_Hamlibs_list_is_saved_and_remembered_for_next_time`.
- ☑ No Hamlib on the unit: the plain "not installed" message shows and typing a radio still works. Test: `RadioWizardTests.Without_Hamlib_the_search_says_so_and_typing_a_radio_still_works`.
- ☑ A typed radio cannot be set by the tablet: the choice is gray, cannot be chosen, and comes back for a listed radio. Test: `RadioWizardTests.A_typed_radio_cannot_be_set_by_the_tablet`. Checked the test by breaking the rule on purpose: it failed, then passed again when restored.
- ☑ SignaLink knobs only for a SignaLink (a stray knob note is dropped on save); 9600 warns but saves (P4). Test: `RadioWizardTests.SignaLink_knobs_are_asked_only_for_a_SignaLink_and_9600_warns_but_saves`.
- ☑ A used place is named before saving; the old setup stays saved, out of the place. Reading of D18/S2 plan "asks before replacing one": the place step and the review both name the setup that moves out, and Save is the agreement; Switch setup asks with Replace / Keep it. Test: `RadioWizardTests.A_taken_place_is_named_before_saving_and_the_old_setup_stays_saved`.
- ☑ Cancel and Back on the first question save nothing; Home is gray in the wizard. Test: `RadioWizardTests.Cancel_and_Back_from_the_first_question_save_nothing`.
- ☑ Switch setup: asks before replacing, Keep it changes nothing, Replace moves the setup and it is never in both places, an empty place takes a setup without asking, Empty keeps the setup saved; each change saved at once. Test: `RadioWizardTests.Switch_setup_asks_before_replacing_and_saves_each_change_at_once`.
- ☑ Unreadable radio save: wizard and Switch setup gray with the reason, and the wizard refuses to open, so nothing new hides the damaged files (P4). Test: `HomeAndRadiosTests.A_damaged_radio_save_is_reported_on_the_Radios_page`.
- ☑ Save reads the library again before changing it, so a change made since the screen opened is not overwritten by an older copy (P4), as on the Home screen in PR #57.
- ☑ Pictures looked at for the 10-inch screen: the search results and the notes first fell below the bottom edge and were rearranged in two columns; the Radios page buttons overlapped when a message showed and now scroll.
- ☐ The wizard on the Pi touchscreen with a gloved finger and the on-screen keyboard; the search against the unit's own `rigctl -l`.
- ☐ Pictures made on macOS, not by `capture.py` on Linux.
- Not covered: changing, renaming and deleting setups; renaming and removing remembered radios and boxes (S2b part 3); device detection (S2c).

## 2026-12-20 | S2b part 3: change or delete a setup; rename or remove added radios and boxes, PR #59 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Change opens the wizard with every saved answer (place, Hamlib radio, Other box with keying, tuning, notes, name), keeps the same setup id, saves only what changed, and returns to Switch setup; no "place taken" warning for the setup's own place. Test: `RadioWizardTests.Change_opens_the_wizard_with_every_answer_filled_in_and_saves_the_same_setup`.
- ☑ Cancel while changing goes back to Switch setup and saves nothing. Test: `RadioWizardTests.Cancel_while_changing_goes_back_to_Switch_setup_and_changes_nothing`.
- ☑ A setup whose radio was removed from the list still shows and keeps that radio when changed (P4). Test: `RadioWizardTests.A_setup_whose_radio_was_removed_from_the_list_keeps_it_when_changed`.
- ☑ Delete always asks, names the place that will be empty, Keep it changes nothing; the radio and box stay in the lists. Test: `RadioWizardTests.Delete_asks_first_and_then_removes_the_setup_and_empties_its_place`. Checked the test by making Delete skip its question: this test and `An_added_radio_no_setup_uses_is_removed_without_asking` failed; restored.
- ☑ Added radios and boxes (D34): rename shows everywhere, blank radio name restores make and model, blank box name refused with the engine's message; removing one in use asks and names the setups, which keep their copy. Test: `RadioWizardTests.Added_radios_and_boxes_can_be_renamed_everywhere_and_removed_asking_first_when_used`.
- ☑ Removing an added radio no setup uses does not ask. Test: `RadioWizardTests.An_added_radio_no_setup_uses_is_removed_without_asking`.
- ☑ Each change reloads the store first and refuses while it is unreadable (P4); a failed save shows on the screen instead of stopping the program (P6).
- ☑ Found while building: a quick rebuild reported no warnings while a full rebuild found two analyzer errors (CA1068 cancellation token not last; CA1822 test helper could be static). Fixed; the warnings check now uses `--no-incremental`.
- ☑ Pictures looked at for the 10-inch screen: Switch setup with Change and Delete, the delete question, the change review, the remove question. A retaken deployment picture showed a hover highlight from the mouse over the window and was not used.
- ☐ These screens on the Pi touchscreen with a gloved finger, and typing names with the on-screen keyboard or the ProtoArc XK01.
- ☐ Pictures made on macOS, not by `capture.py` on Linux.
- Not covered: there is no hands-on test sheet for S2 yet (the only sheet is S1's pull-the-plug test, which this does not change); device detection (S2c).

## 2026-12-20 | S2c plan answers (D35), PR #60 (Claude, MacBook Pro, macOS)

- ◐ Look-alike sound cards (community, web search 2026-12-20): a Linux kernel log posted on the kernel mailing list shows an IC-7300's sound card as "USB Audio CODEC", made by "Burr-Brown from TI" (idVendor 08bb, idProduct 29b3); another ham's notes give 08bb:2901 for the same radio, and its serial port as a Silicon Labs CP210x (10c4:ea60). So the IDs differ between reports and are not to be hard-coded. No source found confirms the SignaLink USB's chip (said to be a TI PCM2904). Both are to be read from Jim's own gear on the Pi (S2c-3) before anything relies on them.
- ☐ Socket order of the Pi 5 and its hub stays the same across restarts and re-plugging (needed for the Radio A and Radio B sockets).
- Not covered: nothing built yet; no gear connected.

## 2026-12-20 | S2c-1: the box finder, PR #61 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Linux layout checked two ways before writing code: Documentation/ABI/testing/sysfs-bus-usb lists idVendor, idProduct, manufacturer, product and devpath; drivers/usb/core/sysfs.c prints idVendor and idProduct as "%04x" and the strings as text; drivers/usb/core/usb.c names each USB device "%d-%s" (bus, then the port path joined by dots); sound/core/init.c names cards "card%d" with an "id" file; drivers/usb/serial/usb-serial.c puts ttyUSB ports under the USB interface. Not confirmed: where /sys/class/tty links point (tty core not read) and that USB audio cards hang under the USB interface (usb-audio driver not read), so the reader climbs from each card or port to the folder holding idVendor and idProduct instead of relying on either.
- ☑ Only USB sound cards and serial ports are listed, with their port; the Pi's own HDMI sound and serial lines are left out; devices with no words are described by their codes. Tests: `BoxFinderTests.Only_USB_sound_cards_and_serial_ports_are_listed_with_the_port_they_are_in`, `A_device_with_no_words_is_described_by_its_codes`, `Only_bus_dash_port_names_are_USB_devices`.
- ☑ Detected outcomes: found (also behind a hub inside the box), in the other radio's socket, missing with plain checks, no setup, built in, socket not taught, not the tablet. Tests: `Found_when_a_sound_card_is_in_the_marked_socket_even_behind_a_hub_in_the_box`, `In_the_other_radios_socket_says_so_and_what_to_do`, `Missing_lists_plain_checks_and_a_radio_own_usb_asks_if_the_radio_is_on`, `No_setup_built_in_box_untaught_socket_and_not_the_tablet_each_say_so`. Checked by making the socket match exact only (no hub): two tests failed; restored.
- ☑ Teaching a socket from the box that appears; a second bus for the same socket is added; nothing new or two boxes refused and nothing lost. Tests: `A_socket_is_taught_from_the_box_that_appears_and_its_hub_is_the_socket`, `Teaching_refuses_when_nothing_new_or_more_than_one_box_appears`.
- ☑ One socket never both Radio A and Radio B; sockets saved and read back; a save from before S2c still reads (P4). Test: `A_socket_can_never_be_both_Radio_A_and_Radio_B_and_the_ports_survive_saving`.
- ☑ The real reader answers on every computer and never throws (P6): on the Linux CI host it reads the real /sys. Tests: `The_real_reader_reads_this_computer_without_failing`, `A_missing_sys_folder_gives_an_empty_list`.
- ☐ Run on the Pi with Jim's IC-7300, IC-7300MK2 and IC-705 plugged in; record verbatim what each reports (S2c-3).
- Not covered: the screens (S2c-2); the beep; the offer to switch setups.

## 2026-12-20 | S2c-2a: Detected on the cards, unplugged note and beep, Set up sockets, PR #62 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ The card says found, then not found with what to check when the box goes. Test: `SocketCheckTests.The_card_says_found_and_then_what_to_check_when_the_box_is_gone`.
- ☑ Unplugging a found box shows the note on every screen and beeps exactly once; plugging back clears it; OK dismisses it (D35). Test: `SocketCheckTests.Unplugging_during_a_shift_shows_the_note_and_beeps_once_and_plugging_back_clears_it`. Checked the test by making it beep on every check: the test failed.
- ☑ No note or beep for a box never found, or after the setup was switched. Test: `SocketCheckTests.No_note_or_beep_when_the_box_was_never_found_or_the_setup_was_switched`.
- ☑ An untaught socket says so; a reader that throws is recorded on the card and never stops the program (P6). Test: `SocketCheckTests.An_untaught_socket_says_so_and_a_failing_reader_never_stops_the_program`.
- ☑ Set up sockets: learns the socket from the box plugged in, refuses the Radio A socket for Radio B, Forget it clears, saved through a reloaded store (P4). Tests: `SocketCheckTests.Set_up_sockets_learns_a_socket_from_the_box_plugged_in_and_saves_it`, `Set_up_sockets_on_a_computer_that_is_not_the_tablet_says_so_and_changes_nothing`.
- ☑ The beep file is a valid short WAV. Test: `SocketCheckTests.The_beep_is_a_valid_short_wave_file`.
- ☑ Found in the 10-inch pictures: four what-to-check lines pushed the cards' STOP TRANSMIT below the bottom edge (D18). Fixed by shortening the checks to one line each and putting STOP TRANSMIT right under each card's title. Test: `SocketCheckTests.Each_card_puts_STOP_TRANSMIT_above_the_lines_that_can_grow`; checked by moving the button back to the bottom: the test failed.
- ☑ Pictures looked at for the 10-inch screen: Radios page with a box found, the unplugged note, the saved message, Set up sockets and its plug-in step.
- ☐ The beep on the unit's speaker (pw-play, then aplay); the two-second check on the Pi; the Detected words with Jim's IC-7300, IC-7300MK2 and IC-705 (S2c-3).
- ☐ Pictures made on macOS, not by `capture.py` on Linux.
- Not covered: the wizard's plug-in step and the offer to switch setups (S2c-2b); no hands-on test sheet for S2 yet.

## 2026-12-20 | Yaesu FT-891 on the fixed radio list (D36), PR #63 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Hamlib model number checked two ways before writing it: riglist.h and rigs/yaesu/ft891.c at tag 4.7.2 (GitHub), and Debian's hamlib 4.6.2-1 source (sources.debian.org): 1036, "FT-891", Yaesu, stable. Tests: `HamlibTests.The_fixed_Icoms_match_Hamlibs_model_numbers` (now covers all four), and the real `rigctl -l` test on the Linux CI host asserts it.
- ☑ The fixed list reads IC-705, IC-7300, IC-7300MK2, FT-891 in the engine and the wizard. Tests: `RadioLibraryTests.Lists_start_with_the_fixed_radios_and_boxes_in_order`, `RadioWizardTests` radio list.
- ☑ An FT-891 saved as an added radio before this change is listed once, cannot be removed as an added radio, and its setup keeps its name (P4). Test: `RadioLibraryTests.An_FT891_added_before_it_was_built_in_is_listed_once_and_its_setup_keeps_it`; checked by removing the filter: the test failed.
- ☑ Pictures: retaking all showed every picture changed only in the clock area, so only the two whose content changed were kept (radio list, added-radios page).
- ☐ The FT-891 with the DigiRig Mobile on the tablet: what they report to Linux, and Hamlib tuning (S2c-3 and S3).
- Not covered: no new box; the DigiRig Mobile was already listed.

## 2026-12-20 | S2c-2b: the wizard's plug-in step and the offer, PR #64 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ What the box in the socket says (codes, words, with or without a serial port) is learned and saved with the setup; older saves read with none (P4). Test: `BoxFinderTests.What_the_box_says_is_learned_from_the_socket_and_saved_with_the_setup`.
- ☑ Offer rule: setups whose box said the same, not already in that place; none when the place already has such a box; a serial port makes a different kind. Test: `BoxFinderTests.A_plugged_in_box_offers_the_setups_whose_box_said_the_same`.
- ☑ Wizard plug-in step: waits, says the wrong socket, finds the box, saves it. Test: `PlugInAndOfferTests.The_wizard_waits_for_the_box_in_its_socket_and_saves_what_it_says`. Checked by letting Next pass without the box: the test failed.
- ☑ Skip this check, untaught socket, not the tablet, and the DigiRig Zero (no step, "of 9"). Tests: `PlugInAndOfferTests.The_check_can_be_skipped_and_the_review_says_so`, `An_untaught_socket_or_a_box_inside_the_unit_does_not_hold_up_the_wizard`, `RadioWizardTests` (off the tablet).
- ☑ The offer: not at start-up, Not now changes nothing, unplugging takes it away, Yes saves at once and the old setup stays saved, nothing offered when already in place. Test: `PlugInAndOfferTests.A_new_box_offers_its_setup_and_only_Yes_puts_it_in_the_place`. Checked by offering at start-up: the test failed.
- ☑ Look-alike boxes offer one button per setup; never while the wizard is open. Test: `PlugInAndOfferTests.Look_alike_boxes_offer_a_choice_and_the_wizard_is_never_interrupted`. Checked by offering during the wizard: the test failed.
- ☑ Found in the retaken unplugged picture: Radio A's card reported Radio B's own box as "a sound card is plugged into the Radio B socket" (S2c-1, PR #61). Fixed: a sound card in the other radio's socket counts as that radio's box when that place has a setup. Test: `BoxFinderTests.In_the_other_radios_socket_says_so_and_what_to_do` (second half).
- ☑ Pictures looked at for the 10-inch screen: plug-in step found, the offer, the unplugged card after the fix, the review with "Box checked".
- ☐ On the Pi with Jim's IC-7300, IC-7300MK2, IC-705 and FT-891 with DigiRig Mobile: what each box says, and whether two of Jim's SignaLinks look the same (S2c-3).
- Not covered: no hands-on test sheet for S2 yet.

## 2026-12-20 | S2c-3 test sheet, PR #65 (Claude, MacBook Pro, macOS, .NET SDK 10.0.301)

- ☑ Test sheet written with the screen words copied from the program as of PR #64; the PDF read page by page (4 pages, no step split across a page).
- ☑ Found while writing it: the unplugged note read "the Radio's own USB was unplugged" for a radio with its own cable. Now names the radio. Test: `SocketCheckTests.Unplugging_during_a_shift_shows_the_note_and_beeps_once_and_plugging_back_clears_it`.
- ☐ Unknown, put on the sheet to find out: where the beep plays on the Pi (it might reach a radio's sound card and key it, hence dummy loads), and whether an Icom's sound card is seen while the radio is switched off.
- Not covered: the sheet itself has not been walked through; it needs the Pi and the program installed on it.

## 2026-12-21 | Full ChatGPT export compared with the records, PR #66 (Claude, MacBook Pro, macOS)

- ☑ Every MC-200 conversation in the export read and compared with D01–D36 and Record H. No missing owner decision found. Raw chats and recovered files kept outside Git.
- ☑ D22 said the early weight, power-board and quote files were never saved; they were in the export. D22 corrected.
- ☑ D30 named the wrong key top (B32-2000). Corrected to B32-13x0 in CLAUDE.md, the Controls README and the rebuilt PDF. Source: Omron datasheet A077.
- ☑ KiCad 10.0.5 opens Wiring A with 0 rule violations; that checks connections only. Compared by eye with D09, D11, D17, D28 and D37: out of date.
- ☐ MeshCore: 47 CFR 15.247(a)(2) and 97.113(a)(4) read at law.cornell.edu, 2026-12-21. The rule basis for the 62.5 kHz community setting is unresolved. Settle before powering the RAK4631.
- ☐ Stand: margin = (236/2)·sin(angle) − (depth/2)·cos(angle). 58 mm at 15° gives +2.5 mm, matching M13 Geometry A; 65 mm gives −0.9 mm; 70 mm gives −3.3 mm. At 25° and 65 mm, +20.4 mm. Weighted mock-up in H4.
- ☐ Power budget above 30 W, DigiRig Zero soldering and DIP settings, GPS pins beside it, and the replacement for I2S tablet audio: H3, I1 and the power-board review.
- Not covered: FCC equipment authorization for the RAK4631 kit; B32-13x0 stock and price; the other conversations in the export, which are not about this project.

## 2026-12-21 | FCC rule for MeshCore, PR #67 (Claude, MacBook Pro, macOS)

- ☑ Jim's eCFR PDF of 47 CFR 15.247 (current to 2026-12-18) compared with the eCFR data service and law.cornell.edu: same wording. Unchanged since 85 FR 18149, April 1, 2020.
- ☑ FCC grant 2AF6B-RAK4630 read at fccid.io: Digital Transmission System 903.0–914.2 MHz, 0.038 W; Spread Spectrum Transmitter 902.3–914.9 MHz, 0.036 W.
- ☑ Repeaters: the Illinois Repeater Association list (dated 2026-11-30) and arcsonline.org for Wisconsin. Nearest listed frequencies: 908.000 MHz (Clinton, WI) and 918.025 MHz (Sheboygan, WI). RepeaterBook refused the check.
- ☑ Chicagoland Mesh's guides (its GitHub): MeshCore 910.525 MHz at 62.5 kHz; Meshtastic Long Fast 906.875 MHz recommended, Long Turbo 908.75 MHz supported.
- ☐ Which setting to use: Jim's choice, after asking local users.
- Not covered: RAK's FCC test report (site refused the reader), so the bandwidth it was tested at is not confirmed; whether the kit's antenna is an approved one; anything on the air.
