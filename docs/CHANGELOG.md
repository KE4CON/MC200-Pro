# MC-200 Pro change log

## 2026-12-22 — New guide: 500 kHz Mesh Network (PR #68)

- New **Design and Field Guide** for a small text-message network that volunteers can run among themselves, on radios they buy, with no cell service and no internet. A battery-powered repeater on a short mast goes to the scene and comes home again. It is for private chat, never for official traffic. The guide covers the rule and why it asks for a wide signal, the settings and why, reach, equipment, power, a six-step plan, setup, tests, daily use, security, fixes, blank test sheets, and what is not proven.
- The settings: 914.2 MHz, 500 kHz wide, spreading factor 11, coding rate 5, power 15 dBm. The backup is 912.6 MHz and spreading factor 10. **Nothing has been tried on a radio yet.**
- MeshCore and Meshtastic were compared again using reports from Philadelphia, Calgary and Chicago. MeshCore stays first; Meshtastic Long Turbo is the spare plan on the same boards.
- The arithmetic was checked several different ways. That changed three things before release: reach for a rooftop station in open country came down from 13 to 11 miles, the solar battery doubled to 20 amp-hours, and the drive-test odds became more cautious.
- A new test fails if the guide's main numbers stop matching the arithmetic.

## 2026-12-21 — FCC rule for MeshCore kept with the records (PR #67)

- New folder `Documentation/Rules/` holds the government's own PDF of FCC Part 15, Section 247, current to December 18, 2026. It is the rule that says a license-free digital radio on 902–928 MHz that does not hop must be at least 500 kHz wide.
- Decision D37 now lists the three radio settings being considered. None is chosen yet.
- Records only; the program is unchanged.

## 2026-12-21 — Gaps filled from the full ChatGPT export (PR #66)

- All the earlier MC-200 design conversations have now been read. No decision was missing. Decision D37 records four facts that were: the MeshCore radio settings need a rules check before the radio is powered, the DigiRig Zero needs soldering and the right switch settings, the 30-watt power target is already used up by the Pi and the screen, and the stand may tip forward at its steepest angle.
- New finding: the old stand check was for a 58 mm deep case. At today's 65 mm, the same sum says the tablet tips forward at 15°. It needs a test with a weighted mock-up.
- Corrected: the front keys need Omron **B32-13x0** key tops (12 mm square), not B32-2000. The parts sheet is rebuilt.
- Corrected: the early weight, power-board and quote files were not lost. They were found and are kept privately, along with an out-of-date wiring drawing that must not be built from.
- Recorded: the ring around each key is 2 mm wide and 1.2 mm deep, chosen from a printed test tile.
- Records only; the program is unchanged.

## 2026-12-20 — Hands-on test sheet for S2c-3 (PR #65)

- New printable test sheet `docs/internal/testing/S2c3-Radio-Box-Test.pdf` for the first try on the Pi: teach the Radio A and Radio B sockets, run the wizard's plug-in step with the IC-7300, IC-7300MK2, IC-705 and the FT-891 with its DigiRig Mobile, write down what each box says about itself, check the unplugged note and beep, the offer, and the sockets after a restart. A dummy load and low power on every radio, because nobody has checked yet where the beep plays on the Pi.
- Clearer words: for a radio with its own USB cable, the unplugged note now names the radio ("Radio A: the Icom IC-7300's USB cable was unplugged.") instead of "the Radio's own USB was unplugged". The manual says so.

## 2026-12-20 — S2c part 2b: plug the box in, and the offer (PR #64)

- The Radio Setup Wizard has a new step after the interface box: **Plug the box into the Radio A socket now** (or Radio B). The tablet looks every two seconds and says in words what it sees: found (with the name the box gives itself), in the other socket, or not seen yet. **Skip this check** goes on without the box. The step is left out for the DigiRig Zero inside the unit. The wizard is now ten steps.
- What the box says about itself is saved with the setup. During a shift, when a box like a saved setup's box is plugged into the Radio A or Radio B socket, an orange note offers it: "Put "VHF packet" in Radio B?" with **Yes** or **Not now** (decision D35). The tablet never switches setups on its own. Look-alike boxes offer each matching setup, one button each.
- Fixed: a Radio A card said "a sound card is plugged into the Radio B socket" when that was Radio B's own box. A box in the other radio's socket now counts as that radio's when that place has a setup.
- Nothing is offered for boxes already plugged in at start-up, or while the wizard is open. It only looks; nothing is sent to a radio.
- Manual chapter "Radio Setups": the new step, a section "When You Plug a Box In", troubleshooting; two new pictures and nine retaken.
- 2 new engine tests and 5 new app tests (engine 127 → 129, app 51 → 56).

## 2026-12-20 — Yaesu FT-891 on the radio list (PR #63)

- The Radio Setup Wizard now lists the **Yaesu FT-891** at the top, after the three Icoms (decision D36), for the radio in Jim's truck. Like the Icoms, it cannot be removed.
- Its box is the **DigiRig Mobile** that is already on the list, with DigiRig's cable made for the FT-891; write "DigiRig FT-891 cable" in the setup's Cable note. The manual's "Notes for the Next Operator" section shows this as an example.
- Hamlib, the radio-control program the tablet uses, knows the FT-891 as model 1036, rated "well tested", in both the older and newer Hamlib, so no newer Hamlib is needed for it.
- If an FT-891 had already been added by hand, it now shows once; setups that use it keep working.
- Two pictures retaken. 1 new test (engine tests 126 → 127).

## 2026-12-20 — S2c part 2a: is the box plugged in? (PR #62)

- On the tablet, the **Radio A** and **Radio B** cards now say every two seconds whether the saved setup's box is in the USB socket marked for it: "a sound card is in the Radio A socket (…)", "nothing in the Radio B socket; a sound card is plugged into the Radio A socket", or "not found", with short orange lines saying what to check. It only looks; nothing is sent to a radio.
- If a box that was found is unplugged during a shift, an orange note shows at the top of every screen ("Radio A: the SignaLink USB was unplugged. Plug it back into the socket marked Radio A.") and the tablet beeps once (decision D35). The note goes away when the box is back, or with OK.
- New page **Set up sockets** (Radios page): teaches the tablet once which socket is Radio A and which is Radio B, by plugging one radio's cable in after saying the socket is empty. One socket can never be both; **Forget it** clears one.
- Each card's **STOP TRANSMIT** button now sits right under the card's title, with "Now" (what the radio is doing) next, so the extra lines can never push it off the 10-inch screen.
- On the Mac and Windows the cards say "not checked" because it is not the tablet.
- Manual chapter "Radio Setups": two new sections, troubleshooting and two new pictures; three Radios-page pictures retaken.
- 8 new tests (app tests 43 → 51).

## 2026-12-20 — S2c part 1: the box finder (PR #61)

- The program can now list the USB sound cards and serial ports plugged into the tablet, and which socket each is in, by reading Linux's own device list. It only reads: it never opens a sound card or a port, so nothing can reach a radio.
- For each radio place it works out what the card's Detected line will say: a sound card is in the marked socket (with the box's own name for itself), nothing is there but a sound card is in another socket (move it), or not found (with plain things to check, such as "Is the radio switched on?"). A box inside the tablet (DigiRig Zero) is left to its own test.
- The tablet learns once which ports are the sockets marked Radio A and Radio B, by watching what appears when one box is plugged in. One socket can never be both. These are saved with the radio setups; older saves still open.
- Look-alike boxes are not named from codes found on the web: the card shows what the box says about itself until Jim's own boxes are read on the tablet.
- Nothing shows on the screens yet; that is the next part. On the Mac and Windows it says it is not the tablet.
- 18 new tests (engine tests 108 → 126).

## 2026-12-20 — Plan for finding the radio boxes answered (PR #60)

- Recorded Jim's answers to the S2c plan (decision D35). The next part makes each radio card's "Detected" line real: on the tablet, the Command Center will say in words whether the interface box of the saved setup is plugged in, and what to check if it is not. It only looks; it never transmits or sends a command to a radio.
- Two of the six USB sockets on the case will be marked **Radio A** and **Radio B**, because look-alike boxes (for example two SignaLinks) can only be told apart by the socket they are in. The Radio Setup Wizard will ask you to plug the box into its socket and check it.
- If a box is unplugged during a shift: the card changes, an orange note shows on every screen, and the tablet beeps once. When a box is plugged in, the tablet offers the matching setup (Yes / Not now) and never switches on its own.
- Test radios on hand: Icom IC-7300, IC-7300MK2 and IC-705. The VHF/UHF radio for Radio B is not chosen yet.
- The S2c plan page is kept in docs/plans/S2c. No program change.

## 2026-12-20 — S2b part 3: change or delete a setup; rename or remove added radios and boxes (PR #59)

- On the **Switch setup** page each saved setup now also has **Change** and **Delete**, set apart on the right.
- **Change** opens the Radio Setup Wizard with every saved answer filled in; the bottom bar says "Change setup" and the last button says **Save changes**. The setup keeps its place unless you choose another; Cancel changes nothing. A radio or box that was removed from the lists is still offered for a setup that uses it, so changing one answer never loses another.
- **Delete** always asks first, says when Radio A or Radio B will be left empty, and says it cannot be undone. The radio and box it used stay in the lists.
- A new page, **Radios and boxes you added** (button at the bottom of Switch setup), lists the radios found in Hamlib's list or typed in, and the boxes added under Other, with which setups use each (decision D34). **Rename** changes the name in the list and in every setup that uses it; a blank radio name goes back to its make and model; a box must have a name. **Remove** asks first when a setup uses it, naming the setups; those setups keep it and keep working. The three Icoms and the four listed boxes are not shown and cannot be removed.
- Each change reads the saved setups again first and is saved at once; nothing is changed while the saved setups cannot be read.
- Manual chapter "Radio Setups": two new sections and three new pictures. Purchases: Jim is ordering the ProtoArc XK01 Bluetooth keyboard.
- Nothing in this version connects to a radio or transmits.
- 6 new tests (app tests 37 → 43).

## 2026-12-20 — S2b part 2: the Radio Setup Wizard and Switch setup (PR #58)

- **Radio Setup Wizard** on the Radios page (decision D34). It asks nine questions, one per screen, with Back, Cancel and Help in the same places as the deployment set-up: the place (Radio A or Radio B, with the free one chosen for you), the radio, the interface box, the program (Pat with Dire Wolf), the speed (1200 or 9600 baud), who sets the frequency, notes, a name, then a review. Save setup keeps it on the unit at once and shows it on its Radio A or Radio B card.
- A radio that is not listed can be found in the Hamlib radio list on the unit (type part of its name, for example 710; each radio shows Hamlib's own rating in plain words) or typed in by hand. A typed radio is set by hand, so "the tablet sets the radio" is gray for it. An interface box not listed can be named, with how it keys the transmitter. Radios and boxes added this way are remembered, marked "(added by you)".
- Notes for the next operator: SignaLink TX, RX and Delay knobs as clock positions (asked only for a SignaLink), the cable, the radio's data port, and anything else.
- Choosing a place that already has a setup says so before saving; the other setup is kept and can be put back.
- **Switch setup** chooses which saved setup is in Radio A and Radio B. Putting a setup in a place that has another one asks first (Replace or Keep it); a place can also be emptied. Each change is saved at once.
- If the saved radio setups cannot be read, both buttons stay gray, so nothing new is saved over them.
- A new manual chapter, "Radio Setups", with eight pictures. The Radios page buttons now scroll instead of overlapping when a message shows.
- Nothing in this version connects to a radio or transmits. Changing, renaming or deleting a setup, and renaming or removing a remembered radio or box, come in the next part.
- 9 new tests (app tests 28 → 37).

## 2026-12-20 — S2b part 1: the Home screen and the Radios page (PR #57)

- The Command Center now opens on a **Home** screen of six large tiles, always in the same order: Deployment, Radios, Winlink, APRS, MeshCore and Help (decision D34). Winlink, APRS and MeshCore are gray and say "Coming in a later step." When a deployment is open, the Deployment tile has a thick orange border and says OPEN with its name, callsign and assignment.
- **Deployment** leads to the same Start screen as before. After a restart: Home, Deployment, Resume.
- A **Home** button at the left end of the bottom bar, on every screen. It is gray while the set-up questions are being answered, so answers are not lost by a stray tap; Cancel is the way out there. Going Home in the middle of a shift loses nothing: the deployment is read again from the save each time.
- **Radios** shows Radio A (HF), Radio B (VHF/UHF) and MeshCore in fixed places (decision D18). Each card says in words what is detected, which saved setup is configured there, whether it has been tested, and what it is doing. Each card has a dark red **STOP TRANSMIT** button, and **STOP ALL** is at the top. Nothing is connected yet, so they only say that nothing is transmitting. The Radio Setup Wizard and Switch setup buttons are gray until the next update.
- A **Help** tile with the same three choices as the Help button.
- The user manual's Getting Started chapter now covers the Home screen and the Radios page, with four new pictures; all pictures were retaken because the bottom bar changed. Jim's printed pull-the-plug test was updated to match.
- 9 new tests (app tests 19 → 28), including one that checks going Home mid-shift and back keeps every log entry.

## 2026-12-20 — S2a: the radio setup engine (PR #56)

- The part of the Command Center that keeps radio setups, with no screens yet (decision D34). A setup holds the radio, the interface box, the program (Pat with Dire Wolf), the speed, who sets the frequency, and notes: SignaLink knob positions, cable, radio data port and a free note. Setups are put in Radio A or Radio B; a taken slot is only replaced when the operator agrees, and one setup is never in both.
- The radio list starts with the Icom IC-705, IC-7300 and IC-7300MK2. Any other radio can be found in Hamlib's own list on the unit (search ignores spaces, dashes and capitals, so "991" finds the Yaesu FT-991) or typed by hand; either way it is remembered for next time. Boxes added under Other are remembered too. The fixed radios and boxes cannot be removed; removing one that a setup uses asks first.
- A typed radio cannot be set to be tuned by the tablet, because Hamlib does not know it. 9600 baud warns but still saves.
- Saved at once to a readable file beside the deployments, with a backup copy, the same way as deployments, so a power cut loses at most the change being made. Saving or loading never touches a radio and never transmits.
- 59 new tests (engine tests 49 → 108). On the Linux test machine one of them reads the real Hamlib radio list. It caught a mistake before it reached anyone: the first version looked for Hamlib's rating in the wrong column and would have shown every radio's rating as unknown. Fixed, and the real lines are now part of the tests.

## 2026-12-20 — Radio setup plan answered, and parts ordered (PR #55)

- Recorded Jim's answers to the S2 radio setup plan (decision D34). The Command Center will open on a screen of large tiles: Deployment, Radios, Winlink, APRS, MeshCore and Help, so the radios and other programs can be reached without starting a deployment. The Radio Setup Wizard will list the Icom IC-705, IC-7300 and IC-7300MK2, then let the operator search Hamlib's list of radios for any other, or type one in; any radio or interface box added is remembered for next time. Each saved setup keeps notes: SignaLink knob positions, cable, radio data port and a free note.
- The IC-7300MK2 needs Hamlib 4.7 or newer; the version that comes with the Pi's system is older. Settled when the radio connection is built.
- Recorded the parts ordered on 2026-12-20 (decisions D09 and D16): the Raspberry Pi 5 16 GB and its cooler, power supply and clock battery, the 10-inch Touch Display 2, the NVMe Base with a Samsung 990 EVO Plus 1 TB drive, two 256 GB microSD cards, the RAK4631 MeshCore kit, the Adafruit GPS and two Noctua fans. Still to buy: the front dial and keys, and the power board's supply (about 60 W; the 45 W adapter is dropped).
- The S2 plan page is kept in docs/plans/S2. No program change.

## 2026-12-20 — S1c, part 2: the user manual, on paper and on the web (PR #54)

- The first chapter of the MC-200 Command Center User Manual, "Getting Started": start a practice deployment, keep the shift log, what happens after a power cut, end the deployment, and a troubleshooting table. Eleven pictures of the real screens.
- The manual is published as one web page that works on a computer, phone or tablet, at https://ke4con.github.io/MC200-Pro/, rebuilt each time a change is merged (decision D33). The Help menu's User Manual (online) and What's new now open real pages when there is an internet connection.
- A Word copy of the manual in docs/published; the printable PDF follows once it is built on Windows with Word.
- Checks that fail if the manual is changed without being rebuilt, and that the pictures can still be retaken from the program.

## 2026-12-19 — S1c, part 1: Help menu, About and the pull-the-plug test (PR #53)

- A **Help ▾** button at the right end of the taskbar, on every screen, with User Manual (online), What's new and About MC-200 Command Center. The two manual entries open the web manual in the browser; with no internet (the usual case in the field) a message says so and everything else keeps working. The web manual itself is not published yet.
- About shows the program name and version (0.1.0), the copyright, the AGPL license notice, and the folder where deployments are saved, for anyone recovering a unit.
- A test fails the build if the Help button, any of its three entries, their order or the manual address changes by accident; it was checked by breaking the menu on purpose.
- Double-click files to build and start the program for testing (scripts/Start-Command-Center.command on a Mac, .cmd on Windows), and a printed two-page pull-the-plug test (docs/internal/testing): start a practice deployment with no internet, force the program closed, start again, and check the deployment comes back.

## 2026-12-19 — S1b: the first Command Center screens (PR #52)

- The Command Center now has screens. Start offers Start practice, Resume and End deployment; only one deployment can be open at a time. Set-up asks one question per screen (callsign, name, assignment, location, incident name, then a review), each with Back, Cancel and a Help button that explains the question. Next always works: if something is missing it says what. The shift screen shows who and where, four simulated device tiles (Radio A, Radio B, MeshCore, GPS), the activity log with newest first in 24-hour time, and a large Add entry button that saves at once. End deployment shows a summary, then saves and closes. The taskbar along the bottom always shows PRACTICE, the screen name and the time.
- Colours from Project Record H: charcoal and navy, white text, orange for the main button on each screen. A chosen assignment has an orange border and a tick, so it does not depend on colour alone. Buttons are at least 72 pixels tall.
- 14 new tests drive the screens the way an operator would, including the S1 pass test through the screens. A developer-only switch draws every screen into pictures from practice data.
- First shipped add-ons, listed before use: Avalonia 12.1.0 (screens), the same version as IcomRigControl.

## 2026-12-19 — S1a: the practice deployment engine (PR #51)

- First program code: the part of the Command Center that holds a practice deployment, with no screens yet. It keeps the operator's callsign, assignment (from the practice list, or Custom typed by the operator), location, shift times and activity log, always marked PRACTICE. Every change is saved at once, after a backup copy of the previous save, so a power cut loses at most the entry being typed; if the last save is damaged, the backup is used and the damaged file is kept. End deployment saves and closes. 49 automatic tests, run on Windows, macOS and Linux for every change, including the S1 pass test: enter a callsign, pick an assignment, save, restart, and the same record comes back.
- Recorded Jim's S1 choices (D32): the assignment list plus Custom, 24-hour times, no extra fields, save and close now with a handover sheet later. The S1 plan page is kept in docs/plans/S1.
- Progress sheet: H1 marked complete (PR #47); S1 in progress.

## 2026-12-19 — Winlink Express and VARA on the tablet (PR #50)

- Recorded Jim's plan (D31): when the tablet works without FieldCommand IMS, it runs Winlink Express and VARA under Wine, which the team already knows, with Pat always available too. With IMS, the Windows laptop runs them as before. The FieldCommand IMS server is its own separate Linux machine. The Wine setup still has to be proven on the Pi 5.

## 2026-12-19 — Front control parts chosen (PR #49)

- Jim chose the front controls: a Bourns PEC16 rotary dial (in stock, about $2; the Grayhill 62V was out of stock everywhere and about $75) and eight Omron sealed key switches with Omron key tops, all bought parts sold one at a time. Key symbols are printed into the case face. The case front prints face-down on the textured plate. The team does not operate outdoors below −13 °F (−25 °C). Lit keys are dropped: the team works where there is light.

## 2026-12-19 — Quiet case fans chosen (PR #48)

- Jim chose the Noctua NF-A4x20 5V PWM as the case fan (two, with room for a third): the quietest fan compared that still moves enough air. Comparison of six fans in Hardware/Fans-2026-12-19. Nothing bought yet.

## 2026-12-19 — H1: the case closed on paper (PR #47)

- First single dimensioned layout of the whole case (Hardware/H1-Layout-B): front view, side cut with the stand and handle swings, every clearance measured, and the printer bed checked for each large piece. Part sizes come from the makers' drawings, each checked two ways where published.
- Record Jim's decisions D25–D29: the case grows to about 65 mm deep so the DigiRig Zero plugs straight onto the Pi; the buttons sit in one row below the screen with the stylus moved to the left side; the screen cover gets a pocket over the dial; the unit tilts toward the operator when lying flat; up to two quiet case fans besides the Pi's own cooler, with room for a third; dark gray ASA case with black TPU, printed first as a full test case in light gray PETG or PLA.

## 2026-12-19 — Packaging-D copies are the same document (PR #46)

- Correct the record: the two Packaging-D PDFs are identical drawings; the larger one only adds ChatGPT's Content Credentials label. Closes the open question from PR #43. No design change.

## 2026-12-19 — Review decisions, open-source licences and once-per-change checks (PR #45)

- Record decisions D16–D24 from Jim's review of his ChatGPT history: front controls (layout B with Menu, Home, Back and Radio keys and a rotary dial), the radio status page and Radio A/B slot rules, size and weight as goals rather than limits, GPS receiver and features, NAIP aerial maps shared by all programs, battery finalists and a custom power board, purchase status, and the TPU feed correction (right hotend).
- Add open-source licences: AGPL-3.0 for software, CERN-OHL-S-2.0 for hardware designs, CC BY-SA 4.0 for documentation. The repository is to become public after this merges.
- Checks now run once per change instead of twice, and a newer commit cancels an older run on the same pull request, to save GitHub Actions minutes.

## 2026-12-19 — CLAUDE.md brought in line with Project Record H (PR #44)

- Add decisions D09–D15 summarizing Record H: Pi 5 16 GB, 1 TB NVMe on the Pimoroni NVMe Base, six USB-A ports, cooling, software, networking and maps, and pace. Mark D01 and D07 superseded. Point to Work Plan A and the progress sheet. Record the move from ChatGPT/Codex to Claude. No design change.

## 2026-12-19 — Mac backup files (PR #43)

- Keep 23 prototype files that existed only in the iCloud Mac backup and ChatGPT links in Hardware/Mac-Backup-2026-12-17, with their checksums. No design change.

## 2026-12-19 — Engineering foundation

- Align Codex and Claude with the Full tier. Record review gaps and the proposed recovery exercise in the findings ledger. No runtime changes.

## 2026-12-19 — Emergency operations

- Sync KE4CON 1.5.0 and share P17 between Claude and Codex. Operator trials remain open.

## 2026-12-19

- Project Records G and H define standalone internet and optional IMS site wizard.

- Project Record F confirms 1 TB NVMe for offline imagery and defines network loss tests.

- Project Record E confirms six external USB-A data ports.

- Project Record D confirms Pimoroni NVMe Base and automatic enclosure cooling.

## 2026-12-18

- Project Record C adds quiet command post audio trials.

- Project Record B adds deployment and operator flowcharts and Winlink trials.

- Record Unit 01 decisions and open questions in Project Record A (PDF and Markdown).

- Add Unit 01 work plan A and 12-task progress sheet.

- Add six-view EMA concept preview with software and capabilities.

- Add Digirig Zero evaluation to testing handbook page 153.

## 2026-12-17

- Right sidewall W checks USB and Ethernet fit. Handbook pages 150 to 152.

- Corner V tests rear lid clearance with a full height bumper. Handbook pages 148 and 149.

- Consolidated testing through U in a 147-page indexed H2C handbook.

- Review U integrates mechanical studies through T and packages CAD checks with sample print settings.

- Carrier T adds a four-part display joint sample and H2C settings.

- Bezel S adds a front rim corner trial, dummy screen and removable pads with H2C settings.

- Mounts R adds frame bushing fit samples, internal clearance notes and H2C settings.

- Pads Q adds replaceable hinge clips and lower foot samples with H2C settings.

- Gate P adds a left keeper and swing gate bench trial with H2C settings.

- Rest O checks tabletop clearance and adds 45 degree handle stops with H2C settings.

- Rail N adds a handle mount sample and H2C settings.

- Seam M checks external insert tabs and adds a two-part joint trial with H2C settings.

- Added 30 H2C settings sheets and 21 printable guide editions. Preserved prior originals.

- Handle L adds travel stops, keeper trials and a paired jig for the extended grip.

- Bumper K adds twin-rail corner attachment samples and bench guide.

- Field J studies chassis, hinge and corner protection and adds shield fit samples.

- M11 I adds two port gauges and six strap cover prototypes.

- Harness H reserves service access and power and signal routes.

- Frame G adds removable equipment carrier prototype, STEP review and bench checklist.

- Battery F checks tray clearance and the service path with an inert proxy.

- Packaging E studies the top hinge and Pi service access.

- Cooling B adds a removable baffle and Pi / NVMe comparison tests.
- Added Cooling A, a preliminary vent layout and trial upper hinge clearance review.

- Added M13 C hand test discs for 36 and 48 tooth hinges.

- Added M13 rear clearance study B with two lock envelopes and four STEP views for review.

- Added the [M13 fit review](../Hardware/Handoff-2026-12-17/MC200-M13-Geometry-A.pdf), Revision D reservations and bench prototype packages. Source snapshots require supporting files. No production authorization.

- Added the MacBook handoff and prototype recovery index. See Hardware/Handoff-2026-12-17.

## 2026-12-14

### Selected the Grepow battery design for item 9 (PR #5)

Jim chose one Grepow GRPA3C0246 lithium iron phosphate pouch cell to reduce thickness while retaining about 95% of the proposed stack's energy. See [decision D08](../CLAUDE.md#decisions--2026-12-14). Supplier confirmation and testing remain open. No order or cost change.

- **Engineering Standard 1.4.1 (PR #4).** Updated the shared rules from 1.4.0. Before proposing a change, check prior decisions, corrections and commitments. Explain what changed and keep the approved choice until the owner agrees to a replacement.

- PR #2 records the [SSD price review](../Hardware/SSD-2026-12-14.pdf) and retains 512 GB pending capacity testing.
- [PR #1](https://github.com/KE4CON/MC200-Pro/pull/1) introduces the full KE4CON 1.4.0 standard, common Claude and Codex instructions, hardware qualification, evidence records and continuous integration checks. C# and .NET are selected for Windows, Linux, macOS and Raspberry Pi OS. It does not certify hardware.
- Before adoption, 2e74713 initialized the project. a29d46f added revisions 7 through 11 and the revision 12 master list in Markdown and PDF. These remain historical snapshots.
