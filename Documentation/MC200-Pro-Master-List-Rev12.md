# KE4CON MC-200 Pro | Master component list
Revision 12 • December 14, 2026

**Selected subtotal $439.85 USD (estimate)** before shipping and tax. No orders recorded.

| # | Component | Decision |
|---|---|---|
| 1 | Raspberry Pi 5 8 GB | Selected board only, PiShop USA $175. Replaces 4 GB. |
| 2 | 10.1-inch touchscreen | Under review. [Waveshare 23450](https://www.pishop.us/product/10-1inch-capacitive-touch-display-for-raspberry-pi-1280-800-ips-dsi-interface-grjw/) at $85.95 excluded from subtotal. |
| 3 | MeshCore radio | Pending |
| 4 | GPS/GNSS receiver | Pending |
| 5 | Internal storage and primary boot | Selected Raspberry Pi 512 GB SSD kit SC1676 including M.2 HAT+ ($164.95) and Raspberry Pi 256 GB A2 V30 microSD SC1646 ($49.95) for OS and apps. |
| 6 | Bluetooth keyboard | Pending |
| 7 | On-screen keyboard | Pending |
| 8 | Cooling | Pending |
| 9 | Rechargeable battery | Pending |
| 10 | Power management and UPS | Pending |
| 11 | USB-C charging inlet | Pending |
| 12 | External power supply | Pending |
| 13 | Radio antenna | Pending |
| 14 | Antenna connector and cable | Pending |
| 15 | Audio alerts | Pending |
| 16 | Power and function buttons | Pending |
| 17 | External USB connections | Pending |
| 18 | Internal wiring and connectors | Pending |
| 19 | Battery retention | Pending |
| 20 | PETG enclosure and M3 heat-set inserts | Secure SSD, adapter and cable entirely inside. No protruding storage or external drive cable. Check clearance for cooler, power controller and PCIe ribbon, airflow and service access before finalizing. |
| 21 | Handle and folding stand | Pending |
| 22 | Weather protection | Pending |
| 23 | Spare bootable microSD | Confirmed. Keep a tested recovery image on a second card, electrically disconnected in a captive, nonconductive holder. Selected second Raspberry Pi SC1646 256 GB ($49.95). |

### Storage review — December 14, 2026

Keep 512 GB as the selected baseline until a change is approved. Leading upgrade for maps and project data — [Raspberry Pi 1 TB NVMe SC1984](https://www.pishop.us/product/raspberry-pi-nvme-ssd-1tb/) at $145 plus [standard M.2 HAT+ SC1166](https://www.pishop.us/product/raspberry-pi-m-2-hat-for-pi-5/) at $12. Combined $157, saving $7.95 against the 512 GB kit. Alternate subtotal $431.90 before shipping and tax. Verify SSD availability and delivered price. Compare third-party 1 TB drives against this official option using the purchasing rule. Keep both boot cards.

### Winlink decision — December 14, 2026

Selected [Pat](https://getpat.io/) running natively on Raspberry Pi OS for the MC-200 Pro. No Wine or Windows-only dependencies in the tablet communications stack. This decision applies to the tablet only.

Proposed acceptance tests — Launch Pat from the touchscreen, compose and save a message offline, then test send and receive over Winlink Telnet with internet access. Evaluate AX.25 packet separately with a Linux-compatible TNC. Radio, modem and interface choices remain open. Verify operation without internet over a reachable radio gateway before relying on field service.

### EmComm field tablet direction • December 14, 2026

MeshCore remains the first working application. Design the MC-200 Pro as a multipurpose offline EmComm tablet. APRS Command, Icom remote control and other personal projects are optional candidates. No new hardware purchases or software ports approved.

Approved touchscreen home screen concept, proposed details — large touch buttons for installed applications, offline maps and system status. Allow quick switching while MeshCore continues receiving. Keep applications independent so one can fail or be updated without interrupting the others.

Before committing to the enclosure, inventory simultaneous USB data, radio audio, GPS, charging and external display needs. Check Linux ARM64 support, touch controls and radio interfaces for each candidate. Test memory, temperature and battery draw under concurrent use. Confirm the Icom model and whether control requires audio or a network connection.

Keep programs on the boot card and separate each application's persistent data on the SSD. Verify that both boot cards can open the same data. Back up that data separately.

### Decision log • December 14

Offline, two-handed field computer for MeshCore, amateur radio, maps and emergency communications. Keep all 23 component rows above as the purchasing record. The notes below track candidates separately. Record future changes by date, item number, reason, supplier, delivered cost and test result.

**Third-party purchasing rule — December 14**  
Compare third-party options throughout the build. Accept a substitute only when evidence shows it meets or exceeds the official equivalent on every relevant requirement. Check Pi 5 compatibility, performance under actual workloads, reliability, endurance, power draw, heat, physical fit, support and warranty. Unknowns remain under review. A lower price cannot offset a downgrade. Among qualifying options favor lowest delivered cost including required adapters. Where no official equivalent exists, compare against field requirements.

Keep selected parts and subtotal unchanged until a substitution qualifies. Micro Center Performance 256 GB A2 V30 is a comparison candidate only. Verify Pi boot performance and endurance before considering it equivalent. Compare complete SSD kits including mounting and interface hardware.

**Buying policy** — Prefer delivery to Woodstock, IL. Check Micro Center Westmont and PiShop USA first. Compare equivalent stock, shipping, tax and delivery date before ordering. Keep pickup separate. 8 GB board estimates, PiShop $175 and Adafruit $200. Westmont delivery unverified.

**1** — December 14 decision, 8 GB selected. Use official Raspberry Pi parts as the minimum benchmark. Keep 16 GB server separate.

**2** — Direct sunlight and touch take priority. Compare Orient AFY1280800A2-10.1INTH-C-HDMI (900 nits) with Lilliput TK1019/T (1500 nits, about 1.31 kg). Try Orient first if available for evaluation. Test glare, touch, current and two-handed balance outdoors before selecting. Retain Waveshare, 52Pi 10.1 and official 7 inch as comparison options only.

**3, 13, 14** — First bench test candidate is Rokland 116016 RAK4631 US915 with RAK19007. Verify kit contents, antenna fit, USB data cable and MeshCore USB companion firmware. On an existing computer, exchange a message with a known peer, reconnect and repeat. Log location and outcome. Wio Tracker L1 Pro is a standalone comparison option.

**4–12** — Compare USB and UART GPS. Test both selected 256 GB boot cards, internal 512 GB NVMe, Bluetooth and touch typing. Check active cooler clearance. Evaluate PiPower 5 only after measuring full load with display. Size a secured replaceable pack from measured consumption. Eight hours is a proposed target.

**Software reminder** — When the USB test passes and the first screen is defined, prompt James to start Codex development of MeshCore Command in C#/.NET. Proposed first test is connect, show status, send, receive and recover after unplugging. No need to wait for final enclosure.

### Enclosure shape and finish

Design for a smooth, modern field tablet. Carry broad corner curves through the bezel and rear shell. Use a narrow, consistent chamfer around the screen and soft radii wherever hands rest. Taper the back toward the edges and blend the handle into the housing. Align the seams, vents and recessed hardware. Keep the display surround and gasket seats flat, preserve room for inserts and tools, and check grip comfort with a printed corner sample. Set final radii and chamfer widths after measuring the hardware. This replaces the blocky outline of the early layout study.

### Enclosure fasteners and tool storage

Use black M3 hex-socket screws with brass heat-set inserts for visible case and hatch fasteners. Keep stainless Phillips screws as an alternative only. Standardize on one hex key size wherever possible. Confirm the head profile, key fit and screw lengths against the actual hardware before printing.

Provide a recessed exterior holder for the L-shaped hex key, accessible with the recovery hatch closed. Use a retaining clip and finger notch. Keep the key flush or below the surface, outside the gasket line, with a solid wall behind it. Measure the actual key before sizing the recess. Verify retention and tool access on a test print.

### Field recovery design

Plan a small recessed M3 service hatch with access to both the native Pi slot and the spare. Protect contacts, allow finger clearance and keep clear of battery, wiring and heat. Verify access with the assembled hardware. Provide a way to isolate battery-backed Pi power before swapping.

Test both cards on this unit. Use the same SSD mount path by filesystem UUID, verify log and map access, and allow a degraded boot if the SSD is missing. Keep a separate backup of operational data. Refresh and retest the spare after significant stable updates. Time a cold recovery from shutdown to working radio and maps. Target under 5 minutes.

Dedicated 8 GB board. The existing 16 GB Pi remains in service elsewhere. Finalize dimensions after bench testing.

### Document format

Provide the editable Markdown master and a matching printable US Letter PDF with each revision.
