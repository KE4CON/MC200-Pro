# MC-200 Pro | Internal packaging review C
16 December 2026   /   KE4CON   /   Layout study only

## 01   Compute module
Use Pi 5 16 GB and the official Active Cooler. Trial the standard M.2 HAT+ with one 512 GB 2242 NVMe SSD. A 2230 is equally acceptable. Retain 2280 as an alternate only with a different carrier. Keep 256 GB microSD boot and a spare. The standard HAT uses a 16 mm stacking header. Its spacers share the Pi hole pattern. Verify screw direction, thread engagement and head clearance before installing the M2.5 inserts.

Depth is measured from the display face towards the rear.

| Surface | Depth in mm |
|--|--:|
| Display reservation ends | 12.0 |
| Tray starts | 13.0 |
| Tray base ends | 15.5 |
| Pi underside | 22.0 |
| Pi upper PCB face, assuming 1.6 mm board | 23.6 |
| Original stack budget ends | 46.0 |
| Rear skin begins away from ribs | 49.2 |

The original 22.4 mm allowance above the PCB leaves 6.4 mm after a nominal 16 mm spacing. Measure the actual assembled height including SSD, screws, header and ribbon. A straightedge across the highest point must clear the cover. The header size alone does not establish assembled height. Verify that the cooler inlet and outlet are open. Do not print the enclosure yet.

## 02   USB and Ethernet
The current PCB outline ends at x=300 mm. The inner wall is at 302.4 mm outside the panel openings. The 2.4 mm margin starts at the PCB edge, before connector projections. It cannot serve as an ordinary internal USB plug bay. The right-side panel is still a placeholder. 

Maintain a six-port target. Two native USB 3 ports stay external. One USB 2 host feeds MeshCore and the second feeds a self-powered four-port hub. Keep RJ45 accessible. First mock up recessed Pi placement and panel extensions. Required inward shift = connector projection + inserted plug and cable envelope + assembly allowance minus 2.4 mm. Check the GPS reservation before moving the Pi. Existing tray starts at x=201; GPS ends at x=187, leaving only 14 mm of lateral separation where they overlap in depth and height. No hub or shift approved yet.

## 03   Power
Keep the protected 9–18 V Powerpole and USB-C PD input concepts. Reserve 25 W for Pi input at 5 V / 5 A and 10 W for four 500 mA USB 2 loads before hub overhead. A 60 W negotiated input would leave at most 25 W for all losses, hub electronics, screen, audio, remaining loads and charging. Check the low-input and battery cases separately. Require hub upstream backfeed protection. Prioritize operation over charging. Do not treat this estimate as a completed supply design.

## 04   Thermal checks
Keep the optional 36 x 36 x 14 mm fan space. Compare rear uncovered and rear cover installed using the same ambient temperature, brightness, CPU workload, SSD activity and radio connections. Record temperatures, throttling, voltage warnings and fan speed. Do not approve rear storage until ventilation is demonstrated.

## 05   Harness changes against Wiring A
| Circuit | Proposed change |
|--|--|
| W05 / W09 | Check 5 A USB-C lead bend and cooler cable with HAT installed |
| W10 / W11 / W21 | Confirm access to GPIO for supervisor, GPS and I2S with HAT installed |
| W13 | Check internal MeshCore plug clearance |
| W17 | Reassign from external USB 2 to hub upstream |
| W18 / W19 / W20 | Keep two USB 3 and Ethernet accessible; recheck panel alignment |
| New branches | Hub supply and four external outputs; assign wire IDs after hub selection |

Keep strain relief and disconnects accessible with the carrier installed. Leave the PCIe flex and antenna coax separate from tied power bundles. No cable lengths released.

## 06   Cover and stand
Carry forward the one-inch handle extension. Allow about 25 mm rear overhang near the top when folded. The external locking fixture is an angle test, not production hardware. Keep the entire stand sweep and release accessible, including at 15 degrees. A continuous rear panel would obstruct deployment. Trial perimeter retention with a standoff or sliding storage position before cutting vents through the front screen shield.

## Release order
1. Complete the extended handle hand check and Friday insert tests.
2. Dry-fit the Pi, official spacers, SSD, cooler and external plugs without power. Measure top height, right plug depth and cable bends.
3. Resolve port placement before freezing the carrier and panel. Check simultaneous stand pins Sunday.
4. Only then release a short section of the right enclosure for a connector test print.

Sources: Case20B, trayA.py, Wiring A, power input study and handle B model.
Official adapter reference: https://www.raspberrypi.com/products/m2-hat-plus/
