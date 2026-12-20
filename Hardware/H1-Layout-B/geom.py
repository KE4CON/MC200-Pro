"""MC-200 Pro H1 layout geometry and clearance checks.
Coordinates (Packaging E convention): origin = front, top, left corner as seen through the screen.
X right, Y down, Z rearward from the glass face. Millimeters.
Each box: (x, y, z, width, height, depth, source) where source is
  'official' (manufacturer drawing, two sources), 'E' (Packaging E reservation, carried forward),
  'est' (estimate - no part chosen or height not published), 'H1' (new in this layout).
"""
import csv, itertools, math, os

HERE = os.path.dirname(os.path.abspath(__file__))
E = {r[0]: tuple(map(float, r[1:])) for r in list(csv.reader(open(os.path.join(HERE, 'E.csv'))))[1:]}

DEPTH = 65.0                           # Layout B: was 60. Final depth set by measuring the real Pi stack and DigiRig (H3).
GROW = DEPTH - 60.0                     # everything at the rear (lid, stand pockets, inlet) moves back by GROW
BODY = (316.0, 236.0, DEPTH)
B = {}
for k, v in E.items():
    if k in ('Keys L', 'Keys R', 'Dial', 'Stylus'):
        continue                      # replaced by the D17 front strip and the moved stylus
    if v[2] >= 55:                     # rear skin features of Packaging E
        v = (v[0], v[1], v[2] + GROW) + v[3:]
    B[k] = v + ('E',)
B['10-inch display'] = (33.95, 34.55, 0.0, 248.096, 166.88, 15.55, 'official')

# Pi stack: NVMe Base is 87.6 long (official). Shift left 2.6 so the right end stays at x 285
# whichever end the extra length is on (Pimoroni does not say).
x, y, z, w, h, d, _ = B['Pi stack']
B['Pi stack'] = (x - 2.6, y, z, 87.6, h, d, 'E')

# D17 front strip: centers on one line below the display.
STRIP_Y = 218.5
CAP = 15.0                             # key cap, estimate (glove use)
KEY_DEPTH = 12.0                       # cap + switch + PCB behind the face, estimate
CONTROLS = [('Power', 22), ('Battery', 48), ('Menu', 92), ('Home', 120), ('Back', 148),
            ('Radio', 176), ('Vol -', 214), ('Vol +', 242)]
for name, cx in CONTROLS:
    B['Key ' + name] = (cx - CAP / 2, STRIP_Y - CAP / 2, 0.0, CAP, CAP, KEY_DEPTH, 'est')
DIAL_X, DIAL_KNOB, DIAL_BODY, DIAL_DEPTH, DIAL_PROUD = 284.0, 22.0, 14.0, 14.0, 8.0
B['Dial encoder'] = (DIAL_X - DIAL_BODY / 2, STRIP_Y - DIAL_BODY / 2, 0.0, DIAL_BODY, DIAL_BODY, DIAL_DEPTH, 'est')

# Stylus moves to the freed left margin, slot opening in the top edge.
B['Stylus'] = (9.0, 4.0, 3.0, 15.0, 150.0, 12.0, 'E')
# GPS SMA bulkhead on the top deck (D20), inside the GPS reservation's free top band.
B['GPS SMA jack'] = (151.0, 0.0, 40.0, 8.0, 15.0, 8.0, 'est')
# DigiRig Zero on the Pi header above the Active Cooler (65 x 30 official-ish, height estimate).
B['DigiRig Zero'] = (210.0, 12.0, 50.5, 65.0, 30.0, 8.5, 'est')   # sits on top of the 25 mm Pi stack reservation
B['Rear lid'] = (0.0, 0.0, DEPTH - 2.5, 316.0, 236.0, 2.5, 'E')

# Moving parts outside the shell (envelopes), from Handle L and Packaging E CAD.
HANDLE = dict(x0=84.5, x1=231.5, axis_y=-16.0, axis_z=DEPTH / 2, upright_top=-83.2, folded_rear=DEPTH / 2 + 67.2, thick=27.0)
STAND = dict(axis_y=40.0, axis_z=69.0 + GROW, reach=190.0, barrel_r=14.0, arms=((42, 54), (262, 274)))

def overlap(a, b):
    return all(max(a[i], b[i]) < min(a[i] + a[i + 3], b[i] + b[i + 3]) for i in range(3))

def gap(a, b):
    """Clear distance between two boxes (0 if touching or overlapping)."""
    d = [max(0.0, max(a[i], b[i]) - min(a[i] + a[i + 3], b[i] + b[i + 3])) for i in range(3)]
    return math.sqrt(sum(t * t for t in d))

def nearest(name):
    a = B[name]
    return min((gap(a, B[k]), k) for k in B if k != name)

def overlaps():
    return [(a, b) for a, b in itertools.combinations(B, 2) if overlap(B[a], B[b])]

def inside_body(name):
    x, y, z, w, h, d, _ = B[name]
    return x >= 0 and y >= 0 and z >= 0 and x + w <= BODY[0] and y + h <= BODY[1] and z + d <= BODY[2]

def writing_tilt():
    """Unit lying on its back, stand folded. Contacts: lower rear feet (y 230, depth 67)
    and the highest rear point near the top: folded handle grip (y ~ -13, depth 97.2)
    or, with the handle upright, the stand barrels (y 40, depth 83)."""
    feet = (230.0, 67.0 + GROW)
    folded = math.degrees(math.atan2(HANDLE['folded_rear'] - feet[1], feet[0] - (-13.0)))
    upright = math.degrees(math.atan2(83.0 + GROW - feet[1], feet[0] - 40.0))
    return folded, upright

# Printer: Bambu Lab H2C bed (Bambu Studio profile 'Bambu Lab H2C 0.4 nozzle',
# extruder_printable_area; Bambu blog 2025-11-14 agrees on 305 single / 300 dual).
BED = {'Left nozzle': (325, 320), 'Right nozzle': (305, 320), 'Both nozzles': (300, 320)}
PRINTS = [  # name, footprint W x D (mm), brim per side
    ('Front shell (one piece)', 316, 236, 3),
    ('Rear lid (one piece)', 316, 236, 3),
    ('Handle (extended)', 147, 76, 3),
    ('Stand frame', 232, 190, 3),
    ('Side W panel', 105.6, 55, 3),
]

def fits(w, d, brim, bed):
    bw, bd = bed
    W, D = w + 2 * brim, d + 2 * brim
    return (W <= bw and D <= bd) or (D <= bw and W <= bd)

if __name__ == '__main__':
    print('overlaps', overlaps())
    for k in B:
        if B[k][6] in ('est', 'H1') or k in ('Stylus', 'Pi stack', '10-inch display'):
            g, n = nearest(k)
            print(f'{k:16s} inside={inside_body(k)} nearest {n} {g:.1f}')
    print('writing tilt folded / upright: %.1f / %.1f' % writing_tilt())
    for p in PRINTS:
        print(p[0], {b: fits(p[1], p[2], p[3], BED[b]) for b in BED})
