# MC-200 Pro hardware qualification
In a nutshell, test the smallest assembly first. Record the limit and its source before measuring. Stop if a limit is missing, a result fails or the setup becomes unsafe. A blank result means unverified.

## H01 | Qualify parts before ordering
Record part number, revision, two independent sources, price delivered to Woodstock and warranty. Compare Micro Center Westmont, PiShop and another supplier. A substitute must match or beat every applicable official specification, including power, durability, size and support. Keep unknowns open.

## H02 | Check connections before power
Draw the complete port map including voltage, direction, pin numbering, current limits and shared resources. Confirm against the device drawing and a second check. Inspect polarity and continuity with power removed. Reject incompatible levels, shorts or unverified power paths.

## H03 | Measure power and runtime
Use a protected pack and rated supply. Record input voltage, peak current and watt-hours at idle, boot and full brightness with all intended radios active. Verify controlled shutdown and restart on a test image. Compare measured runtime with the proposed eight-hour target. Stop on abnormal heat or power warnings.

## H04 | Check heat in the closed case
Log ambient, processor, drive and pack temperatures and throttling during a representative concurrent workload. Repeat until temperatures stabilize within instrument resolution. Require margin to all published limits, no throttling and no power warnings. Stop before any limit.

## H05 | Check radio and GPS interference
Compare the same known signal and GPS fix outdoors with display, converters, SSD and each radio off and on in turn. Record packet counts, signal strength, fix time and antenna positions. Set acceptable loss before testing. Use receive-only tests first. Any real transmission requires separate explicit authorization.

## H06 | Check fit before a full print
Measure real boards, inserts, plugs, cable bends and service clearances twice. Print a corner and hatch coupon. Verify the tool, spare card, connector retention, antenna clearance and battery removal without strain. Freeze mounting points only after dry fitting.

## H07 | Prove recovery
Back up first. Isolate all power before swapping cards. Boot each card, confirm the same data volume by identifier and check maps and logs. Use a test copy to check startup without the SSD. Time recovery to working maps and radio. Target under five minutes. Verify independent restore.

## H08 | Run the combined prototype
Map every port and record firmware. Prove each interface alone, then exercise concurrent MeshCore, APRS and positioning with simulated traffic. Disconnect one data link at a time. Require visible faults, recovery, intact logs and no unintended sends. Test every supported undo operation on test equipment.

## H09 | Validate field use
Check daylight readability, touch typing, grip, antenna placement and offline operation on battery at recorded ambient conditions. Repeat the agreed workload for the intended shift. No weather rating without qualified evidence. Do not expose unqualified electronics to water.

## H10 | Control revisions
Log the build identifier, changes and affected interfaces. Repeat affected checks plus power, data integrity and recovery. Link failures to a finding and regression test. Release only after documented review of all applicable results. Reopen frozen choices only with new evidence.

## Session record
Use one copy per test. Log every attempt, including failures. Keep raw replies and device backups private and reference them by evidence ID. Enter a redacted summary in the findings ledger.

Date and operator / build and test ID
Device, firmware, OS and computer
Instrument, configuration and conditions
Acceptance limit and two sources
Measured result, units and evidence ID
Pass, fail or unverified / follow-up and retest
