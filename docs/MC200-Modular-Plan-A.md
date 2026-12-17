# MC-200 Pro modular design plan

Unit 001  /  Revision A  /  16 December 2026

Use one enclosure with replaceable assemblies. The ten priorities below are approved for planning. Dimensions, connector choices and test limits remain provisional until checked on the bench. Optional hardware stays out of the build until selected.

### What stays common

M01 owns the shell mounting pattern, panel openings and cable routes. Board-specific holes belong on trays. Port cutouts belong on removable plates. Keep both sides of each joint dimensioned in one shared drawing. Identify the mating module and revision on every part.

### What changes with a new computer

Keep the Pi 5 16 GB as the reference. A successor may require a new M03 tray, M04 cooler and storage carrier, M11 panel and harness, power changes and a new software driver. Make a blank tray first. Transfer its shell pattern to the next adapter only after checking the real board.

### What a lighting retrofit should take

Remove the rear service cover, unplug one key bank, undo its screws and replace the bank with an illuminated assembly and light-transmitting caps. Repeat on the other side. Fit the optional driver and enable its software capability. Verify the retrofit without cutting either shell or changing the display.

### Decision boundary

No Pi 6 release year, dimensions or compatibility assumed. No active dock, extra battery, second radio, light sensor or AI board selected. Future modules must pass the same fit, power and functional checks as the originals.

### Basis

MC200-Packaging-D.pdf and its volume schedule, Unit 001 prototype observations and owner decisions. Project engineering standard version checked in KE4CON/MC200-Pro at standards/VERSION, 1.4.1. This plan is a proposal for implementation, not a fabrication release.

## Assembly register   /   M01 to M07

Mechanical, compute and power assemblies

Use separate revision letters for each module. Record the as-built revision and mating interface version for every unit.

### M01   Main enclosure

316 x 236 x 58 mm working envelope. Locate features from the upper-left front corner, X right, Y down, Z rearward. Use M3 inserts for recurring case access. Check wall thickness, corner clearance and insert depth on a section before releasing the shell.

### M02   Display and bezel

Trial the 10-inch Touch Display 2 in a removable frame. Put panel-specific supports and glass opening on this frame. Retain the frame perimeter and its attachment pattern for replacements. Check DSI bend and connector access before tightening.

### M03   Computer carrier

Mount the Pi 5 on a replaceable tray using the verified M2.5 hardware stack. Separate tray-to-case screws from board screws. The tray must lift out after releasing the panel and harness without removing the battery or display.

### M04   Storage and cooling

Trial the standard M.2 HAT+, Active Cooler and 2230 or 2242 NVMe. Keep the boot microSD accessible. A 2280 drive requires another carrier and space check. Confirm airflow, flex routing and SSD screw access.

### M05   Battery and retention

Reserve 274 x 128 x 17 mm for the tray and selected 96 Wh LiFePO4 concept. Confirm cell, tab and insulation allowances against supplier data. Route bridge loads to the shell. No screw or accessory load may reach the pouch.

### M06   Power management

Retain 9-18 V Powerpole and 60 W target USB-C PD inputs. Use a removable board and keyed harness. Test source transfer, protection, charging and thermal limits. Requalify charger and protection for any cell change.

### M07   Communications and GPS

Use replaceable radio and GPS brackets with detachable coax and signal leads. Preserve antenna clearances. Compare reception with display, NVMe and converters active and idle before committing antenna positions.

## Assembly register   /   M08 to M14

Operator controls, service parts and accessories

Service target for each change is removal using common hand tools without damaging adjacent components. Prove this with the actual harness installed.

### M08   Left operator controls

Five unlit black TPU keys with orange symbols. Trial 15 x 16 mm faces at 26 mm pitch. Keep the cap, guide and switch board removable together. Reserve a keyed lighting connection, optical path and driver space. No LEDs fitted on Unit 001.

### M09   Right operator controls

Use the same five-key mechanical interface and a separate encoder bracket. Keep the encoder out of the board extraction path. A future illuminated bank needs isolated light wells and through-symbol caps. Check for light leakage between adjacent keys.

### M10   Audio

Removable speaker pockets and labeled plug pairs. Allow the jack to disconnect at M11. Verify stereo orientation, microphone clearance and clearance to folded stand and protective cover.

### M11   Connector panels

Right panel target is two USB 3, four powered-hub USB 2 and Gigabit Ethernet. Left panel carries Powerpole, USB-C and audio. Recheck port order and connector orientation on physical samples. Give each plate independent fasteners and strain relief.

### M12   Expansion and accessories

Manage accessory hard points, removable blanks, cable path and electrical reservations. Keep expansion unpowered until qualified. Reserve a cradle alignment surface and a bottom-edge keep-out for future docking.

### M13   Handle and stand

Keep the accepted one-inch handle extension. Add paired reinforced 90-degree stops and folded retention. Trial the stand at 15, 25, 35 and 45 degrees. Check both pins, fold path, cover interference and stability under touch.

### M14   Protection and trim

Replaceable TPU corners, front cover, stylus sleeve and agency badge. Keep glued trim away from fasteners. Check stored cover against cooling vents, stand sweep, accessory mounts and future cradle contact areas.

## Ten priorities   /   acceptance checks

Acceptance criteria for Unit 001

Each item names the lead assembly and the evidence required before release.

### 01   Computer carrier   /   M03

Remove and reinstall a loaded tray twice. Use a second blank adapter with identical shell holes to prove the case is independent of the Pi hole pattern.

### 02   Display frame   /   M02

Fit a dummy plate and then the real display. Check active area, cable access, edge support and key clearance. Replace the frame without modifying the shell.

### 03   Backlight-ready controls   /   M08 + M09

Try one full five-key strip with a dummy LED board, optical partitions and plug. Test all keys in gloves. Confirm the original unlit board works with the lighting circuit absent.

### 04   Battery and power   /   M05 + M06

Demonstrate separate removal with an inert battery dummy first. Verify polarity, charger match, load limits and source transitions before commissioning.

### 05   Port panels   /   M11

Fit all plugs simultaneously with cables dressed. Verify insert access, retention, unplugging and removal. Check Ethernet latch and adjacent USB plug widths.

### 06   Accessory mounts   /   M01 + M12

Prototype two reinforced attachment points with blind screw stops and a removable blank. Set pitch after checking interior clearance. Qualify loads before approving straps or vehicle mounts.

### 07   Expansion wiring   /   M06 + M12

Draw up the pin and current ledger on sheet 5. Require a conflict-free allocation and measured spare current before connecting accessories.

### 08   Dock provisions   /   M12 + M14

Trial a passive cradle with bumpers installed. Check insertion, cable exit, vents, stand and screen angle. Leave powered contacts and data electronics deferred.

### 09   Communications tray   /   M07

Swap a dummy radio plate without disturbing the GPS or main tray. Check coax bends, connector access and reception after reassembly.

### 10   Software extensions   /   System

Run a sample module with hardware present, missing and disabled. Require startup without optional hardware and recovery after a failed extension.

## Interface checks and release order

First build task   /   Fit the right-side connector section

Keep this as a measurement sheet. Record the actual values alongside the proposed allowances. All dimensions below are in mm.

### A   Stack height and wiring

Pi top face Z 27.1. Tallest point above PCB ______ (target at most 23.4). Rear skin starts Z 56.4 before ribs. Record rib intrusion ______. Verify the 1.0 display-to-tray gap and 1.0 GPS-to-tray gap under assembly tolerances. Keep the 12 mm cable lane clear.

### B   Right panel

Pi edge X 285 to inner wall X 314.4 gives 29.4. Measure plug projection plus bend ______. Aim for at most 27.4 including overhang, leaving 2.0 installation margin. Hub trial space 77 x 44 x 17. Check each real socket faces the panel. If tight, revise plugs or adapter before moving GPS.

### C   Electrical reservations

Request two I2C sockets, one SPI, two UARTs, four GPIO, two PWM functions, one internal USB expansion path, telemetry and protected 3.3 V and 5 V rails. None assigned yet. Record pins, shared buses, address, voltage, continuous and peak current, protection and owner. Check HAT, audio, GPS and button conflicts.

### D   USB and battery limits

The two Pi USB 2 hosts are allocated to MeshCore and the four-port hub. A spare path needs a different hub or reassignment. Keep lighting unpopulated. Measure battery-side watts at idle, radio use and peak USB load. Recheck runtime after each upgrade. A dock needs a separate data path beyond the planned charging input.

### E   Software and build records

Use a versioned .NET interface with module ID, capabilities, startup, health and shutdown. Keep unit-specific settings separate. Each release pairs BOM, drawings, harness pinout, software version, test result and rollback instructions. Require review for any change affecting a mating part.

### F   Release sequence

Finish key, insert and pin tests. Measure the stack and plugs. Print the M03/M11 corner coupon and one full key bank. Trial the cradle with a dummy body. Complete thermal, RF, battery and service tests before repeating Unit 001.

