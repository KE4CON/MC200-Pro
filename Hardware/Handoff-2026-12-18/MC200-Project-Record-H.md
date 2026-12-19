# MC-200 Pro | Project decisions and field vision

KE4CON · Unit 01 · Revision H · 19 December 2026

A portable communications workstation for amateur radio and emergency management. Designed around the operator, built one tested assembly at a time.

Illustrations in the PDF are concepts. Design in development.

## Contents

- PDF p. 3 — The first field station

- PDF p. 4 — Which decisions govern now

- PDF p. 5 — The front and the grip

- PDF p. 6 — Stand, cover and impact protection

- PDF p. 7 — What has to fit inside

- PDF p. 8 — Ports and field connections

- PDF p. 9 — The computer and internal radio

- PDF p. 10 — Battery and power continuity

- PDF p. 11 — Controls, audio and wiring

- PDF p. 12 — One station, several radio paths

- PDF p. 13 — DigiRig Zero evaluation

- PDF p. 14 — An operator’s first shift

- PDF p. 15 — Software by job

- PDF p. 16 — FieldCommand IMS and remote use

- PDF p. 17 — Printer and prototype record

- PDF p. 18 — First prints and pass checks

- PDF p. 19 — How to build the first unit

- PDF p. 20 — What waits and what we keep

- PDF p. 21 — Optional incident network

- PDF p. 22 — The tablet during a shift

- PDF p. 23 — Winlink and VARA on the Pi 5

- PDF p. 24 — Quiet command post audio

- PDF p. 25 — Independent networking and maps

- PDF p. 26 — Field Command setup wizard

## The first field station

At a command post, an operator sets the MC-200 Pro on a folding table, opens the stand and plugs in a familiar radio. The tablet offers a saved setup, checks the equipment and helps send a message. The operator can finish the shift and leave a usable record for the next person.

### Who it serves

**Decision**  James will build the first unit for his own field operations in northern Illinois. A second objective is to show McHenry County emergency management and communications volunteers what a repeatable station could do. An agency purchase, grant or fleet deployment has not been authorized.

### What matters most

**Decision**  The station will spend much of its working life on a desk in a command post, trailer or shaded field location. Reliable operation, readable controls, service access and useful battery life justify a few more ounces. Keep 3.0 to 3.5 lb as a preference. Weigh the assembled unit, including the stand and covers, before deciding what to lighten.

### The first demonstration

**Plan**  Use one Kenwood TM-D710 and an external SignaLink USB with the right cable. Select a saved 1200-baud packet profile, exchange a test Winlink message with an authorized partner and recover the log after restarting. Manual tuning is acceptable. The internal DigiRig and a connection to headquarters can wait.

### How to read this record

**Decision**  Decision means the agreed direction. Trial means a candidate or experiment. Observed means a result James reported or a documented model check. Plan means future work. Open marks a choice that still needs evidence. The pictures show intent. Use measured parts and released drawings for fabrication.

_Related · Work Plan A, page 1_

## Which decisions govern now

The project grew from a MeshCore tablet into a portable communications station. Several earlier plans are still useful as test records. The changes below explain why a printed page may look different from the current concept.

### Computer, display and body

**Decision**  The Pi progressed from 4 to 8 to 16 GB. Use 16 GB even when an older wiring page says 8 GB. The original two-inch enclosure grew through 58 mm to a 60 mm working depth. The enlarged 10-inch display study replaces the smaller Waveshare opening for planning purposes. Actual glass and mounting dimensions remain a release condition.

### Four keys versus two side banks

**Plan**  The early M08 and M09 modules used five keys on each side and considered an encoder. The preferred illustration puts four keys below the display and the name under the top handle. Use that arrangement for the next layout. Decide the key functions and whether a dial fits before drawing production holes.

### Six external USB-A data ports

**Decision**  Provide two USB 3.0 ports directly from the Pi and four USB 2.0 ports from an internally powered hub. The six-port requirement applies to Unit 01. Revision W is a fit sample for just two openings and Ethernet. USB-C power, Gigabit Ethernet and radio jacks are separate. See the connection diagram on page 8.

### What can change during this build

**Decision**  Keep one mechanical task and one software task active. Give the enclosure about two work sessions for every software session until it closes. Set aside new features unless they address safety, prevent expensive rework or unblock a test. Keep the rest on the future list on page 20.

_Related · Handbook, pages 3–7, 74–78 and 150–153_

## The front and the grip

Protect the glass and give a gloved hand room to carry the tablet. The front frame should accept a replacement screen without redesigning the rest of the case.

### A removable display frame

**Decision**  Trial the 10-inch Raspberry Pi Touch Display 2 over DSI. Check its 22-way ribbon, separate power lead, mounting posts, touch edges and cable bend. Use a raised rim and replaceable pads. Keep fastener loads off the glass.

### Readability in the field

**Trial**  The original goal was 500–700 nits. Waveshare reported 300 nits for its 10.1-inch DSI LCD (C), SKU 23450, with no anti-glare treatment or glove support. Its reported 2.6 W backlight-on figure was not a maximum. Those figures apply only to that alternative. Test the chosen panel indoors and in shade with a sunshade available.

### Why the handle grew an inch

**Observed**  The first grip felt good but left too little knuckle clearance. The 25.4 mm extension resolved that in the second print. Keep the extension, reinforced end rails and captured pivots. The second jig swung through about 180 degrees because it lacked a stop. Verify upright stops and folded retention on the real assembly before carrying a loaded unit.

_Related · Handbook, pages 11–16, 22–31 and 38–43_

## Stand, cover and impact protection

The top-pivot stand lets the lower rail swing outward. It folds into the back for transport. A slight incline with the stand closed is welcome if the tablet rests on stable pads.

### Adjustable with positive engagement

**Decision**  Use paired serrated faces inspired by a fish-finder bracket, with a bolt and locking nut to retain the joint. Compare 36 teeth at 10 degrees per click with 48 at 7.5 degrees. These are hinge increments. Measure the actual viewing angles separately.

### What the early stand did prove

**Trial**  Both sides moved smoothly to their stops when tested individually with the 5/64-inch shank. The 2 mm pins belong to the original pivot trials. They do not establish holding torque for the new design. Test both hinges together, load the stand with ballast and press near screen corners. Check for slip, tipping and tooth wear.

### Protection in use and in storage

**Plan**  Use replaceable black TPU corners, hinge guards and feet with a charcoal shell and orange trim. The separate snap-on shield needs relief over buttons and a load path into the rim. Check its storage position against the stand, vents and future cradle area. No impact, dust or water rating has been demonstrated.

_Related · Handbook, pages 20–25, 32–43 and 148–149_

## What has to fit inside

Start H1 with a 316 × 236 × 60 mm body. With the trial corner guards the footprint is about 328 × 248 mm. The larger 246 mm body height and 65–70 mm depth are alternatives to measure, not dimensions to print.

### Use one coordinate system

**Plan**  Look through the screen with the handle at the top. Measure right and down from the upper-left corner and rearward from the face. Keep display and controls at the front. Put power at upper left, GPS near the upper middle and the computer near upper right. A cross-case wiring lane separates these parts from the battery tray.

### Make the secondary frame removable

**Plan**  Support the audio assembly, speaker pockets, MeshCore board, powered USB hub, spare storage and a mount for the required case fan on a separate frame. Unplug and lift it without pulling on the cell. Keep stand and handle loads on reinforced case rails. The computer tray should come out independently of the glass and battery.

### Draw three sections before releasing the shell

**Open**  First, pass through the lower keys, screen lip, stylus and cover. Second, look through the Pi, cooler, SSD, optional DigiRig, plugs and rear hinge. Third, check the new radio panel against the speaker, wiring, battery tray and corner guard. Include screwdriver access, cable withdrawal and full hinge travel.

### What the CAD review actually established

**Observed**  Revision U corrected overlaps at the rim and lower tracks. Its 43 simplified groups passed 903 pairwise checks. That result predates the new radio layout and does not account for every tolerance or cable. Verify usable H2C tool reach with the brim in Bambu Studio before deciding to split a large part.

_Related · Handbook, pages 5–7, 54–60 and 67–78_

## Ports and field connections

All four native Pi USB ports have assignments. One USB 2.0 port serves internal MeshCore. The other feeds the four-port hub. Both USB 3.0 ports go to the exterior.

| Pi 5 host | Connection | Destination |
|---|---|---|
| USB 3.0 pair | Direct | 2 external USB-A |
| USB 2.0 first | MeshCore | Internal radio |
| USB 2.0 second | Powered hub | 4 external USB-A |

### Left side

**Decision**  Provide 9–18 V DC on Anderson Powerpole, a separate USB-C power and charge inlet, and a headset area. See page 24. The agreed contact-face reference is red positive left and black negative right with hoods up and tongues down. Verify the mating lead and polarity on the bench. Never wire from a rendering.

### Right side and removable radio panel

**Decision**  Allow for six USB-A sockets and Gigabit Ethernet. Confirm spacing with all plugs fitted. The optional Radio A/B plate has AUDIO/PTT and CAT positions for each radio. Verify the extensions before selecting sockets. The cover illustration shows an earlier two-port layout.

### Every port gets a cover

**Decision**  Provide mandatory replaceable black TPU caps with broad integral straps. Use one cap per radio pair. Check simultaneous plug clearance, Ethernet latch access and where open straps rest. Some illustration views omit caps for visibility. No separate DigiRig barrel inlet is planned.

_Related · Handbook, pages 44–47, 71–72 and 150–153_

## The computer and internal radio

M03 and M04 form one removable assembly. Disconnect the harnesses, release the tray and service the SSD on the bench. Check total height, standoffs, PCIe ribbon bends and removal clearance in H1.

### Compute and storage

**Decision**  Use Raspberry Pi 5 with 16 GB of RAM for multiple communications applications. Plan a 256 GB system microSD, a second 256 GB card in an accessible internal holder and a 1 TB NVMe SSD for offline aerial imagery, maps and logs (page 25). Keep a tested system image separate from the working media. The earlier $349.99 Pi quote was a budget reference. Recheck stock, price and any card discount before buying.

### Pimoroni NVMe Base beneath the Pi 5

**Decision**  Use the single-drive Pimoroni NVMe Base under the Pi, connected by PCIe. This replaces the top-mounted M.2 HAT+ proposal and leaves the GPIO header available for DigiRig Zero testing. Prefer M.2 2280. Select the exact SSD after checking power, dimensions and availability. Remove the Pi, cooler, base, SSD and any fitted radio board together.

### Internal MeshCore and position

**Plan**  The first radio candidate is a US915 RAK4631 on RAK19007 using an internal USB data lead and dedicated LoRa antenna path. Verify firmware, antenna connectors and reception. Keep GPS integrated with a replaceable receiver and antenna. The specific receiver is still open. Check serial and timing signals against the full header allocation. Start with a known peer near Woodstock. Record location, antenna, time, direction and successful replies. Repeat the route before making a coverage claim.

### Automatic fan control and printed baffles

**Decision**  Keep the Active Cooler on its Pi fan header. Use a separate, automatic variable-speed case fan and printed baffles over the Pi and underside SSD. Plan a Linux service that starts at boot and runs independently of Command Center. Monitor CPU and available SSD temperatures. Slow down only after sustained cooling. Verify a hardware fallback to full speed if control stops. Test noise, airflow and power before choosing fan size, location and thresholds.

_Related · Handbook, pages 54–57, 69–72 and 79–84_

## Battery and power continuity

An operator should be able to move from a desk supply to battery operation without losing a message. The design calls for a custom protected power board. Its schematic, ratings and source transfer still need engineering review.

### Why lithium iron phosphate leads

**Decision**  The selected reference is one Grepow GRPA3C0246, rated 3.2 V and 30 Ah, or 96 Wh nominal. Three 10.5 Ah cells would total 31.5 Ah in parallel. Two 30 Ah cells would double nominal capacity and add substantial weight. Internal electrode layers do not establish a protected multi-cell pack. Neither parallel option is the build plan.

### Replacement supply is part of the design

**Open**  Grepow availability, distribution and a repeatable replacement process remain unresolved. Check alternative suppliers including Bioenno. LiPo and semi-solid NMC were considered for size and mass. Changing chemistry requires a new charger and protection review. A cell price, finished weight and operating time have not been confirmed.

### A removable cassette

**Trial**  Reserve 274 × 128 × 17 mm for the tray in the current model. Measure the finished protected pack, tabs, insulation, lead exit and required clearances. Leave a way to unplug and remove it. Keep screws and accessory loads away from the pouch. Use an inert substitute for all mechanical trials.

### Two ways to supply the unit

**Plan**  Give the tablet priority over charging. USB-C Power Delivery has a provisional 60 W input goal. Provide regulated Pi power, reverse polarity, surge and overcurrent protection, temperature monitoring and reverse-current blocking. Test each input and transfers separately. Show source, charge, faults, runtime estimate and low-battery warnings in text as well as color.

_Related · Handbook, pages 65–66, 73 and 85–88_

## Controls, audio and wiring

Clean assembly means that the next person can identify a lead, release a connector and remove a module without damaging its neighbors.

### Why loose key symbols were dropped

**Observed**  The gray PETG keys and orange PETG symbols looked promising but the loose inserts kept popping out. Avoid superglue. Import the gray and orange Keys B files as one aligned multipart object and print face down. Prove flush symbols in PETG before qualifying flexible keys.

### Final keys and stylus

**Plan**  Use black 95A TPU bodies with high-contrast orange legends if the two grades bond. Black PolyFlex TPU95-HF and regular orange TPU95 need separate trials. White high-flow is a fallback. Reserve a lighting connector and space for light wells without fitting backlights now. Keep a full-length stylus in a protected sleeve. The bottom channel is preferred if it clears the keys and feet.

### Audio and accessible feedback

**Plan**  Reserve two speaker pockets, a microphone isolated from vibration and a headset interface (page 24). A haptic alert is optional. Keep local audio independent of the radio codec and prevent system sounds from reaching a transmitter. Physical keys and a Bluetooth keyboard supplement the on-screen keyboard. Test the actual stylus and touch performance.

### Wiring and maintenance

**Decision**  Use labeled, detachable harnesses with strain relief, separate power and signal paths and small heat-shrink groups where helpful. Keep RF coax and flat ribbon bends free. Leave access to connector latches. Capture connector identities and wire functions in the wiring record and use KiCad for electrical design. Reconcile the early I²S audio idea with DigiRig before board layout. The four hub outlets share one upstream link. Verify combined current and check for backfeed.

_Related · Handbook, pages 48–53, 71–84 and 119–122_

## One station, several radio paths

Separate radio control from audio and transmitter keying. A radio can be useful for packet even when the tablet cannot tune it. The operator can set the channel manually and let the modem handle the data.

### Use the equipment already on hand

**Decision**  Begin with the preferred Kenwood TM-D710. The TM-D700A is another option. Identify the third Kenwood before selecting a cable. Compare a built-in packet controller with external audio and Dire Wolf. Treat the Yaesu FT-8800 as a manual-tuning candidate until its capabilities are verified.

### First VHF or UHF packet path

**Plan**  Connect an external SignaLink USB to USB-A, then use a radio-specific cable. James owns several units. Record TX, RX and delay knob positions. Check receive audio and audio-triggered keying separately. Start with 1200-baud AX.25. Trial 9600 only where radio, modem, data port and peer support it. DigiRig Mobile is another external option.

### Icom and HF operation

**Decision**  The IC-705 is the compact field option. The original IC-7300 can travel when size permits. Keep the IC-7300MK2 at home on Ethernet. Use direct USB where supported. Treat the third-party 60 W amplifier as a separate RF and power test. The tablet is not the radio power supply.

### Specialized modems and other operators

**Plan**  Keep the two SCS PTC-IIpro and two DR-7800 units external. Confirm each serial or USB interface and client before claiming PACTOR support. Build a labeled cable kit. Test other operators’ equipment one model at a time, including Yaesu FT-991 and Kenwood TS-590S examples. Record exact cable, settings and successful modes.

_Related · Handbook, pages 79–84 and 153_

## DigiRig Zero evaluation

James ordered the Zero directly from DigiRig. It is a promising way to carry two radio interfaces inside the tablet. Order status and software inspection do not prove that it runs reliably on this Pi 5.

### What the board adds

**Trial**  The 65 × 30 mm board fits the Pi header. A stereo codec provides separate radioA and radioB audio devices. Radio A uses ttySC0 and radio B uses ttySC1. Applications opening the entire physical sound card can block sharing. Separate channels alone do not prove simultaneous Winlink sessions.

### What could collide

**Open**  The supplied map assigns GPIO 2 and 3 to codec control, 8–11 to SPI, 18–21 to digital audio, 22 and 23 to transmit control and 24 to the interrupt. The selected NVMe Base avoids stacking a second HAT on the ID pins. Reconcile display power, GPS, buttons and local audio. Check jack exits, switch access and cooling before assuming a usable stack.

### What we learned from the files

**Observed**  The supplied guide reports Pi Zero 2 W and Pi 4 testing and identifies Pi 5 as untested. The inspected archive was 3c6ab6b dated 16 December 2026. Its installer fetches driver sources and builds kernel modules. No installation or Pi 5 hardware pass is recorded. Keep a recoverable system card and repeat checks after kernel changes.

### Acceptance and fallback

**Plan**  Use one Pi supply and leave the Zero barrel input disconnected. Run the initial self-test with radios unplugged. Opening a serial port can key a radio when RTS keying is enabled. Verify startup, release, failure recovery and isolation under controlled conditions. Record heat and added watts. If any critical check fails, retain the blank panel and external interface.

_Related · Handbook, page 153 and supplied DigiRig documentation_

## An operator’s first shift

A Windows user with no Linux experience should be able to complete an assignment using the touchscreen and built-in instructions. This is an acceptance test for the project.

### Make familiar actions easy to find

**Decision**  Build MC-200 Command Center in C# and .NET with Avalonia as the proposed interface framework on 64-bit Raspberry Pi OS. Develop on Mac and Windows and test on the Pi early. Offer a familiar desktop with taskbar, Start menu, shortcuts, file browser, status area and ordinary window controls. Field mode uses large tiles and fewer distractions.

### Start and end a deployment

**Plan**  Offer standalone, connected and resume choices. Select incident, operational period, operator, assignment and radio profile. Display readiness for power, location, network and radios with plain-language recovery steps. Record local activity. At shift end, review unsent messages, save the log, export a handover and back up settings.

### Guide the radio setup

**Decision**  Choose manufacturer, model, interface, mode, frequency control and speed. Then set audio and push-to-talk, verify reception, perform a controlled transmit test when authorized and save the profile. Support manual configuration and profile import and export. Distinguish detected equipment from a tested communications path.

### Extend the same pattern across the system

**Plan**  Provide guided first use, Winlink, APRS, MeshCore, network, GPS, audio, offline maps, remote radio, diagnostics, backup, restore, updates and rollback. Offer operator, advanced and administrator views, offline help, adjustable text and day and night modes. Use navy and charcoal, white text and orange accents. Never rely on color alone.

_Related · Work Plan A, S1–S4_

## Software by job

Install a small, dependable set first. Keep specialized tools available without launching every program at startup. An application on this list still needs a Pi build and an operator test before release.

### Radio control

**Decision**  Use Hamlib and its rigctld service as the standard multi-brand foundation. Preserve KE4CON Icom Rig Control for specialized Icom features. Keep wfview optional. Give one controller authority over each radio and avoid competing serial connections. Radio Command is a proposed common front end. Automatic detection and loading saved profiles are later improvements.

### MeshCore Command and APRS Command

**Plan**  Develop a MeshCore client for local messages, contacts and channels. Verify the companion first with existing setup tools. Test APRS Command for stations, tracks, messages, objects, weather and diagnostics on cached maps. Dire Wolf provides packet modulation and decoding. YAAC remains an alternate display. Keep manually assigned resources separate from received APRS positions.

### Radio email

**Plan**  Use Pat on Linux for composing, queuing and exchanging Winlink messages. Test a packet gateway first, then peer-to-peer, HF and PACTOR as supported. Packet bulletin boards and digipeating are separate evaluations. Keep Winlink Express and VARA on the Windows laptop. Separately test VARA and optionally Express under Wine on the MC-200 Pro only (pages 21–23). XARA needs a separate compatibility and licensing review.

### Other tools discussed

**Trial**  Evaluate gpsd and chrony for shared GPS position and offline time. Keep WSJT-X, fldigi and the experimental DigiRig speech translator as optional investigations. None is required for the first deployment. Preserve James’s preference for open-source development and check the license of each component before redistribution. GPLv3 is the preferred starting point for new applications. FieldCommand IMS carries AGPL-3.0-or-later. The tablet distribution license remains open.

_Related · Work Plan A, pages 3–4 and EMA capabilities, pages 5–7_

## FieldCommand IMS and remote use

The tablet operates independently by default. Connect to Field Command IMS only when the assignment calls for it. The IMS server provides incident services and is never required for internet access.

### Keep incident records in one place

**Decision**  Keep the IMS server on native Linux without Wine. The Windows laptop joins its local network (page 21). Open the existing IMS browser dashboard for agency setup, incident planning, check-in, assignments, resources and forms. Retain existing amateur and Starcom net logs, activity logs, communications exports and maps there. The separate EmComm host can provide local services when available. Its dual-SSD server design is not the tablet’s storage plan.

### Start with read-only access

**Plan**  Test /svc/5055/api/ics/incidents and its /{id}/periods route on a training system. Confirm authentication and allowed records. Show the active assignment and open the approved ICS-204, 205 and 205A records. A future channel picker could present the ICS-205 plan for explicit operator review before applying supported settings.

### What happens when Wi-Fi drops

**Open**  Show the last refresh time and an offline warning. Continue a local log. On reconnect, reopen the correct incident without creating a duplicate. Updates to ICS-214, check-in, equipment faults, message status or authorized locations require explicit permissions and conflict handling. Existing check-in sync is not evidence of general offline synchronization.

### Keep the home station separate

**Plan**  The Comcast home network uses an ASUS RT-BE88U. A wireless AiMesh node such as the RT-BE58U was discussed to reach the MK2 Ethernet jack without crossing the room with a cable. Confirm the local path before remote audio or transmit tests. Verify a suitable private connection independently of Norton 360. Keep proposed 44Net Connect services isolated.

_Related · FieldCommand-IMS main, README, html/index.html and python/ics_platform_server.py_

## Printer and prototype record

The H2C is the prototype tool. Preserve editable STEP geometry for Layerling and STL or 3MF for Bambu Studio. Keep press-fit experiments and production parts clearly separated.

### Nozzles and feed paths

**Decision**  The corrected nozzle inventory is 0.2 mm right only, 0.4 mm either side, 0.6 mm right only and 0.8 mm left only. Two AMS 2 Pro units serve the right side. Use the AMS HT arrangement on the left with manual bypass for flexible filament. Check actual tool reach and plate limits on each job.

### Material and hardware record

**Observed**  Gray PLA Basic is the fit material. Gray and orange PETG were used for the key experiment. Three 1 kg rolls of dark gray Polymaker ASA were ordered, along with black high-flow and orange standard 95A TPU. Favor ordinary ASA around antennas. Evaluate carbon-filled material only if reinforcement is needed. Record sliced weight before promising a spool count.

### What fit and what remains open

**Observed**  The 5/32-inch and 5/64-inch smooth shanks fit the middle holes best. The nearest holes were tight and the farthest loose. The larger shank fit the handle. The smaller passed the stand and jig on both sides. Recheck with the ordered 4 × 30 and 2 × 30 mm stainless pins. These are fit observations, not a structural load test.

### Fastenings for repeated service

**Decision**  Use molded bosses with M3 self-tapping screws for low-service parts. Fit M3 heat-set inserts at repeated cover joints and removable panels. Test M2.5 hardware for the Pi. M2.5 × 6 mm button-head screws were ordered. Confirm matching inserts separately, measure the actual knurl and test depth in coupons. Keep glue away from keys and service parts.

_Related · Handbook, pages 28–33, 48–53, 61–62 and 112–116_

## First prints and pass checks

Use these settings for the named samples only. Skip an unchanged trial if its result was recorded. Keep the full enclosure and final ASA settings on hold until the measured layout is approved.

### Common rigid sample setup

**Plan**  H2C right 0.4 mm nozzle, AMS 2 Pro, millimeters, 100% scale, no supports or raft. Match the installed plate and filament preset for heat, cooling and speed. Use gray Bambu PLA Basic and 0.20 mm first and subsequent layers unless specified below. Counts are walls, top and bottom layers.

### Plate M followed by plate T

**Plan**  M-Base and M-Lid use 4/5/5, 30% gyroid, no initial brim, groove and ridge up. Confirm 72 mm length. Cool and check for flat seating and aligned holes. T-Side, T-Rim, T-Dummy and T-Post use 4/5/5, 20% gyroid and 4 mm outer brim with 0.15 mm gap. Keep supplied orientations. Check five smooth releases.

### Serrated discs and two-color keys

**Trial**  C-Pairs uses 4/4/4, 100% rectilinear, 0.20 mm first layer then 0.10 mm, teeth up and no initial brim. For Keys B use gray and orange PETG, 3/4/4 and 20% gyroid at 0.20 mm. Use a single multipart object, no initial brim. Inspect the first layers before printing.

### Right wall and straps

**Trial**  W-Right and W-DepthGauge use 4/5/5, 30% gyroid, 3 mm outer brim and 0.15 mm gap, flat backs down. For Right1 only, use dry black TPU95-HF, manual feed left 0.4 mm, 215 C nozzle, 35 C bed if compatible, 0.20 mm layers, 3/4/4, 100% rectilinear. Start at 15 mm/s then 30 mm/s walls, 3 mm³/s flow limit, no brim, cavities up. Verify fit before Right2 and Right3.

_Related · Handbook, pages 5, 32–33, 48–49 and 150–152_

## How to build the first unit

Use the tracker for results and this record for the reasons behind the work. Do not mark an entire system complete because one sample passed.

### H1 through H4   /   Mechanical lead

**Plan**  H1 reconciles a single layout. H2 proves the seam, carrier, bezel, inserts, corner and hinges. H3 measures actual boards and connectors, including all six USB plugs, hub power and cable bends. H4 assembles an unpowered prototype with inert ballast. Pass when it closes without force, can be serviced and stays steady during ordinary screen presses.

### S1 through S4   /   Software in parallel

**Plan**  S1 opens, saves and resumes a clearly marked local practice incident. S2 adds the radio wizard, stores a profile and recovers from a missing device. S3 starts with one verified two-way packet exchange. Then compare Pat and Winlink Express with VARA on a separate Pi test card (page 23). S4 selects an existing training incident in IMS and survives disconnection. Start S1 immediately with simulated hardware.

### I1 through I4   /   Bring the work together

**Plan**  I1 checks the selected storage assembly and settles radio, battery and power choices. I2 tests the assembled system on external power first, then the reviewed battery system. I3 asks an ordinary Windows user to set up, recover from a cable fault, exchange a message and hand over the log without coaching. I4 expands the application set and prepares a reproducible release.

### The next review

**Open**  Bring one marked section through the lower controls and stylus, a list of measured parts versus estimated envelopes, seam and carrier results, and a screenshot of the saved practice incident. Keep the review focused on these items. If a component is missing, use a labeled placeholder and record the decision it blocks.

_Related · Work Plan A and MC200-Progress-A.csv_

## What waits and what we keep

One working unit comes first. The aim is to let another builder reproduce it from the records rather than reconstruct decisions from scattered conversations.

### Keep the modules replaceable

**Decision**  M01–M04 cover shell, display, computer and storage/cooling. M05–M07 cover battery, power and communications. M08–M10 cover controls and audio. M11–M14 cover connectors, expansion, handle/stand and protection. Update interfaces when relocating keys. Preserve access to the spare card, frame and harness.

### Design access now, install only when needed

**Plan**  Keep space for key lighting, radio blanks, service connectors, a future carrier and cradle alignment. Defer extra radio profiles, concurrent transmit paths, automatic IMS write-back, translator and fleet rollout. A future processor must pass its own fit and power review.

### Records that travel with the unit

**Decision**  Use the private KE4CON/MC200-Pro repository, follow the KE4CON Engineering Standard baseline 1.4.0 and check for updates. Merge completed work after review and checks. Keep editable files, printable exports, settings, wiring revisions and a tested recovery image. Retain useful failed trials with the reason for the change. Keep a separate iCloud backup for Mac and Windows access.

### Where to look next

**Plan**  Use the 153-page Testing Handbook W + RF for individual tests and Work Plan A for their order. The EMA capabilities package is for discussion. This record synthesizes the available design conversations, reported print results, manufacturer correspondence, supplied DigiRig files and repository review through 19 December 2026. It is a dated decision record, not a live stock list or fabrication release.

_Related · KE4CON/MC200-Pro, Engineering Standards and handbook W + RF_

## Optional incident network

This example applies only to an IMS deployment. Each device joins the network directly. The network router provides internet access when available. The Windows laptop handles Winlink.

```mermaid
flowchart TD
 A["FieldCommand IMS server · Native Linux · No Wine"] --- N["Incident Wi-Fi or Ethernet"]
 N --- W["Windows laptop · Winlink Express + VARA"]
 N --- M["MC-200 Pro · Pat + optional Wine trials"]
 N --- O["Other workstations · IMS browser"]
 W --- R["Station radios"]
 M --- F["Field radios"]
```

### Where the software lives

**Decision**  FieldCommand IMS stays on native Linux. Keep Wine off that server. Winlink Express (formerly RMS Express) and VARA run directly on the Windows laptop. Use the existing IMS form import for supported ICS-213, ICS-214 and ICS-309 data. Network access alone does not import messages.

### If the laptop is unavailable

**Plan**  The tablet can still run local tasks. Treat it as a backup Winlink station only after the chosen radio, interface and modem pass an end-to-end test. Its local records and mailbox are separate. Confirm pending traffic before moving an assignment between stations.

_Related · FieldCommand IMS dashboard and project decisions, 18 December 2026_

## The tablet during a shift

The operator can select a training incident from FieldCommand IMS or start a standalone shift. The tablet keeps its own activity log even when the incident network drops.

```mermaid
flowchart TD
 A["IMS via local network"] --> C["MC-200 Command Center · Deployment Wizard"]
 B["Standalone or resume"] --> C
 C --> R["Radio Command · Hamlib"]
 C --> W["Winlink · Pat or qualified Express"]
 C --> M["APRS and MeshCore"]
 C --> L["Local shift record · Review and export"]
```

### Start with the task

**Plan**  Open a saved profile, verify the radio and choose the client. Pat is the native choice. Offer Express only on a qualified installation. The launcher should handle any required Wine startup, verify readiness and explain failures without exposing Linux commands.

### Finish with a handover

**Plan**  If the network fails, show the last refresh time and keep working locally. At checkout, identify unsent messages and export the shift log. Reopen the incident when service returns. Automatic write-back and conflict handling remain future work.

_Related · Deployment Wizard, Radio Setup Wizard and Work Plan A, S1–S4_

## Winlink and VARA on the Pi 5

Many EMA operators lack an SCS PACTOR modem. Test a sound-card route they can use with existing radios. The decision to evaluate Wine applies only to the MC-200 Pro.

### Keep the first packet test independent

**Decision**  First prove Pat, Dire Wolf and 1200-baud AX.25 with the D710 and external SignaLink. Keep this path available if Wine fails. Retain SCS PACTOR for equipped stations. XARA remains a research candidate.

### Test the modem before the second client

**Trial**  On a spare Pi 5 system card, evaluate VARA HF and VARA FM using Wine and the required Box86/Box64 compatibility tools. Start with native Pat. Then try Winlink Express under Wine with the same radio path. Compare message handling, touch usability and ICS forms. Give only one client control of each modem at a time.

### Two registrations, kept private

**Decision**  James reports a personal KE4CON VARA registration and a separate EMA registration. Confirm permitted installations and distribution terms before cloning units. Enter credentials locally. Exclude keys from GitHub, exported profiles and shared images. Verify registered operation after an update and rollback.

### What earns a place on the field image

**Open**  Record software versions, CPU load and input watts. Cold-start without internet. Exchange a test message on each intended mode, reopen a received form and verify the IMS import. Check transmitter release on failure under controlled conditions. Restart and account for queued messages. Only consider Express as the EMA default if the team can repeat this workflow without assistance.

_Related · Revision B decision record, 18 December 2026 • No Pi 5 Wine test recorded_

## Quiet command post audio

EMA operators report competing radio speakers and background conversations during exercises and activations. The aim is to let one operator listen and speak without adding noise to the room.

### Reserve the left panel before cutting

**Plan**  Allow for separate 3.5 mm stereo PHONES and mono MIC sockets plus a dedicated push-to-talk (PTT) switch input. Confirm the foot switch plug before choosing its jack. Check real plug spacing, strain relief and tethered TPU covers beside both power inputs. Keep a CTIA adapter and USB headsets as options. No new print is released.

### Identify the Heil equipment

**Open**  James has a Heil Pro 7, foot switch and handheld PTT. EMA may have both switches. Confirm EMA models, boom elements, plug sizes and switch contacts before wiring. Provide adjustable microphone gain. Leave bias off by default and enable it only for a verified compatible microphone. Test dynamic and powered elements separately. A radio control cable alone does not establish a voice audio path.

### Listen to two radios, speak on one

**Trial**  Use a dedicated headset interface. Send one receiver to both ears or split A left and B right with independent volume. Offer a mix option. Mute tablet speakers and verify each radio speaker separately. Select one transmit radio explicitly. Keep notifications, other receivers and digital modem signals out of microphone audio.

### Prove safe operation at the bench

**Plan**  Start with transmit inhibited. Check intelligibility in a noisy room, delay and channel separation. Then verify controlled keying and release with a suitable test load. Check headset removal, application failure and restart. Require deliberate rearming after a fault. Repeat the operator exercise with an EMA headset and log the result.

_Related · Heil Pro Set Elite connector reference • heilhamradio.com/product/pro-set-elite/_

## Independent networking and maps

Start without an incident, agency login or IMS server. Operators can use the tablet for everyday internet access, radio work and offline mapping.

### Provide two ways to get online

**Decision**  Connect directly to a router or hotspot using dual-band Wi-Fi, or use the Gigabit Ethernet jack on a wired network. Show link and internet status separately. Check IMS only when selected. An absent IMS server should trigger no warnings in standalone mode.

### Carry the maps on the 1 TB SSD

**Decision**  Start with McHenry County aerial imagery, roads and topographic maps. Keep road names available over imagery so crews can describe a driveway or staging area. Use Google Maps online when available. Obtain imagery with explicit offline rights and keep source, attribution and capture date with each package.

### Measure coverage before expanding

**Plan**  Test a representative area in APRS Command and the tablet map viewer. Verify both can read the proposed local format. Measure disk usage at the detail needed to distinguish access roads. Allow room for a replacement package during updates. Add neighboring counties after checking remaining space.

### 1   Go online without IMS

**Test**  With IMS off and Ethernet unplugged, join Wi-Fi and open a fresh public web page. Disable Wi-Fi, connect Ethernet and repeat with another site. Verify neither connection prompts for incident setup.

### 2   Disconnect the internet at the command post

**Test**  Keep the incident network running. Verify local IMS access over Wi-Fi and then Ethernet with Wi-Fi off. Open the same location in each layer. Confirm that the operator can distinguish loss of internet from loss of the incident server.

### 3   Start the tablet with both links disconnected

**Test**  Unplug Ethernet, disable Wi-Fi and restart. Open a preloaded area never viewed during setup. Zoom to a field entrance, switch layers and save a test location. Restart and reopen it. Verify that missing coverage is clearly marked. Record failures before approving deployment.

_Related · Compute module, page 9   /   Incident network, page 21_

## Field Command setup wizard

Choose Standalone or Connect to Field Command. Standalone skips IMS checks entirely. The optional profile below is a proposed wizard based on the server configuration, pending a live test.

### 1   Choose a site and connection

**Plan**  Select a saved site or create one. Suggest EMCOMM-NET for Wi-Fi or use the connected Ethernet cable. Obtain the tablet address automatically by DHCP. Display the actual address and subnet. Never assign the server address to the tablet or assume all sites use the same range.

### 2   Confirm one server address

**Plan**  Suggest https://192.168.50.1 on port 443. Allow a site hostname, address and port override. The documented HTTP entry on port 80 redirects to HTTPS in the supplied nginx configuration. Verify the site certificate before sending data. Stop on a mismatch and show how to contact the site administrator.

### 3   Fill in service paths automatically

**Plan**  Use the same HTTPS address for each path. Main API and FCC lookup use /svc/5050/, health uses /svc/5051/, incident management uses /svc/5055/ and the reference library uses /svc/5056/. The numbers identify services behind nginx. The tablet connects through the HTTPS port.

### 4   Offer additional services when available

**Plan**  Maps use /tiles/ (server port 8083), Winlink uses /winlink/ (8090), Kiwix uses /kiwix/ (8081) and the APRS gateway uses /aprs-gw/ (8080). Keep these backend ports on the server. Permit advanced path overrides per site.

### 5   Test and save the site

**Test**  On request, verify server identity and check authorized services with read-only requests. Distinguish a login requirement from a missing service. Save settings by site after confirmation. Repeat on a second network with a different address and no internet. Return to Standalone and verify ordinary browsing on an internet-connected network.

_Related · KE4CON/FieldCommand-IMS   /   Installation Guide and udev/nginx-fieldcommand.conf_
