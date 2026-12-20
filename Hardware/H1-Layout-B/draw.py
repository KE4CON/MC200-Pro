import math, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import geom as G
from reportlab.lib.pagesizes import letter, landscape
from reportlab.pdfgen.canvas import Canvas
from reportlab.lib import colors
from reportlab.platypus import Paragraph, Table, TableStyle, Frame
from reportlab.lib.styles import ParagraphStyle

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'MC200-H1-Layout-B.pdf')
W, H = landscape(letter)
NAVY = colors.HexColor('#1F3A5F'); GOLD = colors.HexColor('#D9A521'); PALE = colors.HexColor('#EEF2F7')
GREY = colors.HexColor('#9AA8B8'); RED = colors.HexColor('#C0392B'); GREEN = colors.HexColor('#2E7D32')
FILL = {'official': colors.HexColor('#CFE3F5'), 'E': colors.HexColor('#E4E9EF'), 'est': colors.HexColor('#FBEBC4')}
C = Canvas(OUT, pagesize=(W, H)); C.setTitle('MC-200 Pro - H1 layout B'); C.setAuthor('KE4CON')
PAGES = 4
B = ParagraphStyle('b', fontName='Helvetica', fontSize=8.6, leading=11, spaceAfter=3)
BB = ParagraphStyle('bb', parent=B, fontName='Helvetica-Bold', textColor=NAVY, fontSize=10, spaceBefore=4)
TC = ParagraphStyle('tc', fontName='Helvetica', fontSize=7.8, leading=9.4)
TH = ParagraphStyle('th', parent=TC, fontName='Helvetica-Bold', textColor=colors.white)

def frame_page(n, title):
    C.setFillColor(GOLD); C.rect(36, H - 30, W - 72, 3, fill=1, stroke=0)
    C.setFillColor(NAVY); C.setFont('Helvetica-Bold', 15); C.drawString(36, H - 52, title)
    C.setFont('Helvetica', 7.5); C.setFillColor(colors.grey)
    C.drawString(36, 20, 'KE4CON  /  MC-200 PRO  /  H1 LAYOUT B  /  19 DEC 2026  /  REVIEW DRAFT - NOT FOR PRINTING  /  page %d of %d' % (n, PAGES))

def text_block(x, y, w, h, items):
    Frame(x, y, w, h, leftPadding=0, rightPadding=0, topPadding=0, bottomPadding=0, showBoundary=0).addFromList(list(items), C)

def dim_h(x0, x1, y, label, s=7):
    C.setStrokeColor(NAVY); C.setLineWidth(0.4); C.line(x0, y, x1, y)
    for x in (x0, x1): C.line(x, y - 3, x, y + 3)
    C.setFont('Helvetica', s); C.setFillColor(NAVY); C.drawCentredString((x0 + x1) / 2, y + 2.5, label)

def dim_v(x, y0, y1, label, s=7):
    C.setStrokeColor(NAVY); C.setLineWidth(0.4); C.line(x, y0, x, y1)
    for y in (y0, y1): C.line(x - 3, y, x + 3, y)
    C.saveState(); C.translate(x - 3, (y0 + y1) / 2); C.rotate(90)
    C.setFont('Helvetica', s); C.setFillColor(NAVY); C.drawCentredString(0, 0, label); C.restoreState()

# ---------------- Page 1: front view ----------------
frame_page(1, 'H1 layout B - front view (looking at the screen, handle up)')
S = 1.3; OX, OY = 62, 418        # OY = page y of the case top edge
fx = lambda x: OX + x * S
fy = lambda y: OY - y * S
def rect_front(x, y, w, h, fill, stroke=NAVY, dash=None, lw=0.6):
    C.setLineWidth(lw); C.setStrokeColor(stroke); C.setDash(*(dash or ()))
    if fill is not None: C.setFillColor(fill)
    C.rect(fx(x), fy(y + h), w * S, h * S, fill=1 if fill is not None else 0, stroke=1); C.setDash()

# corner guards (Record H: about 328 x 248 with guards)
rect_front(-6, -6, 328, 248, None, GREY, (3, 2), 0.5)
rect_front(0, 0, 316, 236, colors.HexColor('#3A3F44'))           # dark gray ASA shell
d = G.B['10-inch display']
rect_front(d[0], d[1], d[3], d[4], colors.HexColor('#101418'))
aw, ah = 216.576, 135.36
rect_front(d[0] + (d[3] - aw) / 2, d[1] + (d[4] - ah) / 2, aw, ah, colors.HexColor('#24435F'))
C.setFillColor(colors.white); C.setFont('Helvetica-Bold', 10)
C.drawCentredString(fx(158), fy(112), '10-inch Touch Display 2  (turned to landscape)')
C.setFont('Helvetica', 8); C.drawCentredString(fx(158), fy(124), 'glass 248.1 x 166.9   /   picture 216.6 x 135.4')
# stylus slot (hidden, dashed)
st = G.B['Stylus']; rect_front(st[0], st[1], st[3], st[4], None, GOLD, (3, 2), 0.9)
C.saveState(); C.translate(fx(st[0] + st[3] / 2) + 3, fy(80)); C.rotate(90); C.setFillColor(GOLD); C.setFont('Helvetica-Bold', 7)
C.drawCentredString(0, 0, 'STYLUS 150 long, slides in from top edge'); C.restoreState()
# mic
m = G.B['Mic']; C.setFillColor(GREY); C.circle(fx(m[0] + 7), fy(m[1] + 7), 3, fill=1, stroke=0)
C.setFillColor(colors.white); C.setFont('Helvetica', 6.5); C.drawString(fx(m[0] + 12), fy(m[1] + 9), 'mic')
# controls
for name, cx in G.CONTROLS:
    k = G.B['Key ' + name]
    col = colors.HexColor('#E67E22') if name == 'Power' else colors.HexColor('#C9CED3')
    C.setFillColor(col); C.setStrokeColor(colors.black); C.setLineWidth(0.4)
    C.roundRect(fx(k[0]), fy(k[1] + k[4]), k[3] * S, k[4] * S, 3, fill=1, stroke=1)
    C.setFillColor(colors.white); C.setFont('Helvetica-Bold', 6.3)
    C.drawCentredString(fx(cx), fy(G.STRIP_Y + 13), name)
C.setFillColor(colors.HexColor('#C9CED3')); C.circle(fx(G.DIAL_X), fy(G.STRIP_Y), G.DIAL_KNOB / 2 * S, fill=1, stroke=1)
C.setFillColor(colors.HexColor('#6B7177')); C.circle(fx(G.DIAL_X), fy(G.STRIP_Y), 4, fill=1, stroke=0)
C.setFillColor(colors.white); C.setFont('Helvetica-Bold', 6.3); C.drawString(fx(G.DIAL_X + 12.5), fy(G.STRIP_Y + 2), 'Dial')
# handle upright (above the top edge) and pivots
h = G.HANDLE
rect_front(h['x0'], h['upright_top'], h['x1'] - h['x0'], -h['upright_top'], None, NAVY, (4, 2), 0.8)
for px in (94, 222): C.setFillColor(NAVY); C.circle(fx(px), fy(h['axis_y']), 2.2, fill=1, stroke=0)
C.setFillColor(NAVY); C.setFont('Helvetica', 7); C.drawCentredString(fx(158), fy(-60), 'Carry handle (upright), pivots 128 apart, 16 above the top')
# GPS SMA on the top deck
sma = G.B['GPS SMA jack']; C.setFillColor(GOLD); C.rect(fx(sma[0]), fy(0) - 1, sma[3] * S, 4, fill=1, stroke=0)
C.setFont('Helvetica', 6.5); C.setFillColor(NAVY); C.drawString(fx(sma[0]) - 4, fy(-4), 'GPS jack')
# dimensions
dim_h(fx(0), fx(316), fy(-92), '316 wide (same as Packaging E)')
dim_v(fx(-14), fy(236), fy(0), '236 tall (same)')
dim_v(fx(330), fy(201.45), fy(236), '34.6', 6.5)
dim_v(fx(330), fy(0), fy(34.55), '34.6', 6.5)
dim_h(fx(0), fx(33.95), fy(244), '34.0', 6.5)
dim_h(fx(282.05), fx(316), fy(244), '34.0', 6.5)
C.setFont('Helvetica', 6.5); C.setFillColor(NAVY)
C.drawString(fx(0), fy(252), 'Control centers from the left edge: ' + ',  '.join('%s %d' % (n, x) for n, x in G.CONTROLS) +
             ',  Dial %d.   All on one line, %.1f down from the top.' % (G.DIAL_X, G.STRIP_Y))
# notes column
text_block(560, 70, 196, 470, [
    Paragraph('<b>In a nutshell:</b> this is the first single drawing of the whole case with every decision made so far. '
              'The front stays 316 x 236 mm. The case is now about <b>65 mm deep</b> (was 60) so the DigiRig Zero plugs straight onto the Pi. '
              'The buttons move to one row below the screen (D17). The stylus moves into the side space the old button columns left free. '
              'Every part clears its neighbors on paper. Page 4 lists your decisions and what is still to measure.', B),
    Paragraph('How to read the colors', BB),
    Paragraph('<font color="#3A3F44"><b>Dark gray</b></font> = shell (ASA).  <font color="#E67E22"><b>Orange</b></font> = power button (recessed).  '
              '<font color="#D9A521"><b>Gold dashed</b></font> = hidden inside.  <font color="#1F3A5F"><b>Navy dashed</b></font> = moving part.  '
              'Grey dashed = rubber corner guards (about 328 x 248 overall).', B),
    Paragraph('What changed from Packaging E', BB),
    Paragraph('1. The two side button columns are gone. Eight controls sit in one row below the screen: power, battery check, '
              'Menu, Home, Back, Radio, Volume -, Volume +. The rotary dial is at the right end (D17).', B),
    Paragraph('2. The stylus moves from below the screen to the left side, in the freed space. It slides in from the top edge.', B),
    Paragraph('3. The GPS antenna jack goes on the top edge between the handle pivots (D20), recessed under a rubber cap.', B),
    Paragraph('4. The Pi and drive board stack shifts 2.6 mm left for the longer drive board, so it stays clear of the right port bay.', B),
    Paragraph('5. The screen uses Raspberry Pi\'s official size. It matches what Packaging E assumed.', B),
    Paragraph('6. The case is about 5 mm deeper (65). Everything at the back moves back 5 mm: back cover, stand hinges, fan inlet.', B),
    Paragraph('Measurements are in millimeters (25.4 mm = 1 inch). Key size (15 mm), key depth and dial size are estimates until parts are chosen.', B),
])
C.showPage()

# ---------------- Page 2: side section and sweeps ----------------
frame_page(2, 'H1 layout B - side cut, stand and handle swings (looking at the left side)')
S2 = 1.12; SX, SY = 95, 438     # depth z -> right, y (down the case) -> down the page
sx = lambda z: SX + z * S2
sy = lambda y: SY - y * S2
def rect_side(name, fill=None, label=None, lw=0.5):
    x, y, z, w, h, d, src = G.B[name]
    C.setFillColor(fill or FILL.get(src, PALE)); C.setStrokeColor(NAVY); C.setLineWidth(lw)
    C.rect(sx(z), sy(y + h), d * S2, h * S2, fill=1, stroke=1)
# shell outline
C.setStrokeColor(colors.black); C.setLineWidth(1.2); C.setFillColor(colors.white)
C.rect(sx(0), sy(236), G.DEPTH * S2, 236 * S2, fill=1, stroke=1)
order = ['Cell and tray', 'Cable lane', 'Power PCB', 'GPS', 'Pi carrier', 'Pi stack', 'I/O bay', 'MeshCore', 'Audio', 'Fan', 'SD',
         'Hub trial', 'Speaker L', 'Speaker R', 'Haptic', 'Handle fold', 'Powerpole', 'USB-C', 'Audio jack', '10-inch display',
         'Stylus', 'Mic', 'Rear lid']
for k in order: rect_side(k)
for name, _ in G.CONTROLS[:1]: rect_side('Key ' + name)
rect_side('Dial encoder'); rect_side('GPS SMA jack')
rect_side('DigiRig Zero', fill=colors.HexColor('#DCEFD9'), lw=1.0)
# knob proud of the face
C.setFillColor(colors.HexColor('#C9CED3')); C.rect(sx(-G.DIAL_PROUD), sy(G.STRIP_Y + 11), G.DIAL_PROUD * S2, 22 * S2, fill=1, stroke=1)
# labels on the side view
def lab(z, y, s, col=NAVY, size=6.5):
    C.setFillColor(col); C.setFont('Helvetica', size); C.drawString(sx(z), sy(y), s)
lab(1, 120, 'screen', colors.HexColor('#24435F'))
lab(17.5, 160, 'battery', NAVY); lab(36.5, 130, 'rear modules', NAVY)
lab(-11, G.STRIP_Y + 18, 'dial', NAVY)
C.setFillColor(GREEN); C.setFont('Helvetica-Bold', 7); C.drawString(sx(G.DEPTH + 2), sy(24), '<- DigiRig Zero on the Pi: fits at 65 deep')
# stand: pivot, folded and swept positions
st = G.STAND
C.setFillColor(NAVY); C.circle(sx(st['axis_z']), sy(st['axis_y']), st['barrel_r'] * S2, fill=0, stroke=1)
C.circle(sx(st['axis_z']), sy(st['axis_y']), 1.6, fill=1, stroke=0)
for a, col, dash in ((0, NAVY, ()), (30, GREY, (3, 2)), (60, GREEN, ()), (90, GREY, (3, 2))):
    t = math.radians(a)
    ey, ez = st['axis_y'] + st['reach'] * math.cos(t), st['axis_z'] + st['reach'] * math.sin(t)
    C.setStrokeColor(col); C.setLineWidth(2.2 if a in (0, 60) else 1.0); C.setDash(*dash)
    C.line(sx(st['axis_z']), sy(st['axis_y']), sx(ez), sy(ey)); C.setDash()
    C.setFillColor(col); C.setFont('Helvetica', 7); C.drawString(sx(ez) + 3, sy(ey) - 3, 'stand %d deg' % a + (' (folded)' if a == 0 else ' (start here)' if a == 60 else ''))
# sweep arc
C.setStrokeColor(GREY); C.setLineWidth(0.5); C.setDash(1, 2)
p = C.beginPath()
for i in range(91):
    t = math.radians(i); y = st['axis_y'] + st['reach'] * math.cos(t); z = st['axis_z'] + st['reach'] * math.sin(t)
    (p.moveTo if i == 0 else p.lineTo)(sx(z), sy(y))
C.drawPath(p); C.setDash()
# handle: upright and folded
h = G.HANDLE
C.setStrokeColor(NAVY); C.setLineWidth(2.2)
C.line(sx(h['axis_z']), sy(h['axis_y']), sx(h['axis_z']), sy(h['upright_top']))
C.setDash(3, 2); C.line(sx(h['axis_z']), sy(h['axis_y']), sx(h['folded_rear']), sy(h['axis_y'])); C.setDash()
C.setFillColor(NAVY); C.circle(sx(h['axis_z']), sy(h['axis_y']), 2, fill=1, stroke=0)
C.setFont('Helvetica', 7); C.drawString(sx(h['axis_z']) + 4, sy(h['upright_top']) - 2, 'handle upright, 83 above the top')
C.drawString(sx(h['folded_rear']) + 3, sy(h['axis_y']) - 2, 'handle folded back: %.0f past the rear' % (h['folded_rear'] - G.DEPTH))
# dimensions
dim_h(sx(0), sx(G.DEPTH), sy(256), '65 deep (was 60)')
dim_v(sx(-22), sy(236), sy(0), '236 tall')
C.setFont('Helvetica', 6.5); C.setFillColor(NAVY)
C.drawString(sx(0), sy(272), 'front (glass) at left  ->  rear at right.   Stand hinge at 40 down, 74 back.   Handle pivot at 16 above the top, 32.5 back (centered).')
fold, up = G.writing_tilt()
text_block(450, 70, 306, 470, [
    Paragraph('What this page checks', BB),
    Paragraph('<b>Stand.</b> The two stand arms hinge near the top of the back and swing the lower bar outward. '
              'The last study\'s computer model (Packaging E) checks every 1 degree from folded to 90: the arms clear the back. '
              'I re-ran it on this Mac today at 60 mm deep and again with the back moved to 65: both passed. Start with 60 degrees on a weighted dummy.', B),
    Paragraph('<b>Handle.</b> The extended handle you already printed and passed pivots 16 mm above the top edge. Upright, it stands 83 mm tall. '
              'Folded, it lies flat and reaches about 35 mm past the back. It never reaches the stand hinges: the handle stays above the top edge, '
              'the stand hinges start 26 mm below it, and their side-to-side positions do not overlap.', B),
    Paragraph('<b>Writing flat on a table.</b> With the handle folded back, the unit rests on the handle and the lower feet: '
              'about %.1f degrees of tilt toward you (you chose this). A rubber pad on the grip a few mm thick brings it to about 7. '
              'With the handle upright it rests on the stand hinges instead: about %.0f degrees.' % (fold, up), B),
    Paragraph('<b>Buttons and dial.</b> The key switches need about 12 mm behind the face; the battery tray starts 17 mm back, leaving 5 mm. '
              'The dial needs about 14 mm, leaving 3 mm (estimate until the part is chosen). The knob stands about 8 mm proud of the face, '
              'so the snap-on screen cover must have a pocket over it.', B),
    Paragraph('<b>Screen.</b> The official screen is 15.55 mm deep with its posts. The Pi tray starts at 16.5: <b>0.9 mm</b> to spare. '
              'Tight but positive; measure the real screen first.', B),
    Paragraph('<b>Stylus.</b> In its new place it is 2 mm in front of the left power jacks and 10 mm from the screen edge.', B),
    Paragraph('<font color="#2E7D32"><b>DigiRig Zero.</b></font> At 60 mm deep, a board on the Pi pins ran into the back cover. At 65 it clears: '
              '3.5 mm to the back cover, 2 mm to the fan inlet and 1 mm to the right stand hinge pocket. Those use estimated heights, so the '
              'final depth is set after measuring the real Pi stack and DigiRig (65 to 70).', B),
])
C.showPage()

# ---------------- Page 3: checks table ----------------
frame_page(3, 'H1 layout B - every clearance checked, and the printer bed')
rows = [
 ('Screen to Pi tray', 'depth', '0.9', 'Fits - tight', 'Official screen depth vs Packaging E tray'),
 ('Keys to battery tray', 'depth', '5.0', 'Fits', 'Key depth is an estimate'),
 ('Dial to battery tray', 'depth', '3.0', 'Fits', 'Dial part not chosen'),
 ('Stylus to left power jacks', 'depth', '2.0', 'Fits - tight', 'New stylus place'),
 ('GPS jack to GPS board space', 'any', '1.0', 'Fits', 'The GPS board is far smaller than its space'),
 ('Pi stack to right port bay', 'side', '0.0 (touching)', 'Fits', 'After the 2.6 mm shift; same as Packaging E'),
 ('Stand arms through 0-90 deg', 'swing', 'clear', 'Fits', 'Packaging E CAD, re-run today at 60 and 65, PASS'),
 ('Handle upright to folded', 'swing', 'clear', 'Fits', 'Handle L CAD (1 degree steps)'),
 ('Folded handle to stand hinges', 'swing', '26 + no side overlap', 'Fits', 'New check in this layout'),
 ('Right radio bay to right speaker', 'down', '95', 'Fits', 'Bay ends 71 down, speaker starts 166'),
 ('Right radio bay to battery tray', 'down', '19', 'Fits', 'Tray starts 90 down'),
 ('Side W panel to corner guard', 'side', 'not drawn', 'Open', 'Panel position on the wall not yet fixed'),
 ('Screen cover over dial and keys', 'depth', 'raised pocket', 'Decided', 'Knob about 8 proud; pocket in the cover'),
 ('DigiRig Zero on the Pi pins', 'depth', '1.0 hinge / 2.0 inlet / 3.5 lid', 'Fits - tight', 'At 65 deep; heights estimated, measure'),
 ('Writing tilt, handle folded', 'angle', '%.1f deg' % G.writing_tilt()[0], 'Decided', 'About 7 with a grip pad; handle stop test (H2)'),
]
data = [[Paragraph(x, TH) for x in ('Pair of parts', 'Direction', 'Clear gap, mm', 'Result', 'Notes')]]
st = [('BACKGROUND', (0, 0), (-1, 0), NAVY), ('GRID', (0, 0), (-1, -1), 0.4, GREY), ('VALIGN', (0, 0), (-1, -1), 'TOP'),
      ('TOPPADDING', (0, 0), (-1, -1), 2), ('BOTTOMPADDING', (0, 0), (-1, -1), 3)]
colr = {'Fits': colors.HexColor('#DCEFD9'), 'Fits - tight': colors.HexColor('#FBEBC4'), 'Open': colors.HexColor('#FBEBC4'),
        'Decided': colors.HexColor('#DCEFD9'), 'CONFLICT': colors.HexColor('#F6D3D0')}
for i, r in enumerate(rows, 1):
    data.append([Paragraph(x, TC) for x in r]); st.append(('BACKGROUND', (3, i), (3, i), colr[r[3]]))
t = Table(data, colWidths=[150, 52, 82, 62, 190]); t.setStyle(TableStyle(st))
tw, th = t.wrap(0, 0); t.drawOn(C, 36, H - 70 - th)
# printer table
data2 = [[Paragraph(x, TH) for x in ('Printed piece', 'Size, mm', 'Left nozzle 325 x 320', 'Right nozzle 305 x 320', 'Both nozzles 300 x 320')]]
st2 = list(st[:5])
for i, p in enumerate(G.PRINTS, 1):
    cells = [Paragraph(p[0], TC), Paragraph('%g x %g + %g brim' % (p[1], p[2], p[3]), TC)]
    for j, b in enumerate(('Left nozzle', 'Right nozzle', 'Both nozzles')):
        ok = G.fits(p[1], p[2], p[3], G.BED[b]); cells.append(Paragraph('Yes' if ok else 'No', TC))
        st2.append(('BACKGROUND', (2 + j, i), (2 + j, i), colors.HexColor('#DCEFD9') if ok else colors.HexColor('#F6D3D0')))
    data2.append(cells)
t2 = Table(data2, colWidths=[130, 110, 92, 96, 96]); t2.setStyle(TableStyle(st2))
tw2, th2 = t2.wrap(0, 0); t2.drawOn(C, 36, 50)
C.setFillColor(NAVY); C.setFont('Helvetica-Bold', 10); C.drawString(36, 50 + th2 + 8, 'Bambu Lab H2C bed for each piece (3 mm brim each side)')
text_block(580, 60, 176, 480, [
    Paragraph('How the checks were made', BB),
    Paragraph('Every part is a box with its official size where one is published, or Packaging E\'s reserved space, or an estimate (marked). '
              'A small program checks every pair of boxes for overlap and measures the gap. The stand and handle swings come from the '
              'earlier computer models, which check every 1 degree.', B),
    Paragraph('Printer bed', BB),
    Paragraph('Bed sizes come from two places that agree: Bambu Lab\'s H2C announcement (305 one nozzle, 300 both) and the H2C profile in '
              'Bambu Studio on this Mac (left 325 x 320, right 305 x 320). The full-size front shell and rear lid fit only on the '
              '<b>left</b> nozzle with a brim. Your plan adds margin: the same dark gray ASA loaded for both nozzles, same nozzle size, so the left nozzle covers what the right cannot reach. Confirm by slicing the shell in Bambu Studio before printing. Black is for the TPU parts. Two-color pieces (dark gray with orange trim) '
              'must be printed as separate parts: the case is too wide for both nozzles at once.', B),
    Paragraph('Not covered', BB),
    Paragraph('Wall thickness, screw bosses, ribs, cable bend room, plug reach, fastener access and tolerance stack-up. '
              'Those come in H2 and H3 with the real parts in hand.', B),
])
C.showPage()

# ---------------- Page 4: conflicts and fixes ----------------
frame_page(4, 'H1 layout B - your decisions, and what is still to measure')
text_block(36, 50, 720, 490, [
    Paragraph('Decided on 19 December 2026', BB),
    Paragraph('<b>1. Deeper case.</b> The case becomes about 65 mm deep so the DigiRig Zero plugs straight onto the Pi, as DigiRig designed it. '
              'No ribbon cable: no extra plug to work loose and no cable to pick up radio energy. The DigiRig is powered from the Pi, with its own '
              'power jack left unused (as the project record already says). The final depth, 65 to 70 mm, is set after measuring the real Pi, '
              'cooler, drive board and DigiRig. Extra weight is small: about 15 g of wall. A ribbon cable stays only as a fallback if the heat test fails.', B),
    Paragraph('<b>2. Screen cover pocket.</b> The snap-on screen cover gets a raised pocket over the button row and dial.', B),
    Paragraph('<b>3. Writing tilt.</b> Lying flat with the handle folded back, the unit tilts toward you. At 65 deep that is about %.1f degrees; '
              'a rubber pad on the handle grip brings it to about 7. The handle stop test (H2) includes leaning on it.' % G.writing_tilt()[0], B),
    Paragraph('<b>4. Cooling.</b> The Pi 5 runs hot. Keep the Active Cooler, and allow up to two case fans in addition to it, not just one. '
              'Where the second fan goes is drawn once the fans are chosen. The back fan inlet sits right over the Pi and DigiRig.', B),
    Paragraph('<b>5. Printing the case.</b> Dark gray ASA for the case, black TPU for the rubber parts. The same dark gray ASA is loaded for both '
              'nozzles, with the same nozzle size, so the left nozzle covers what the right cannot reach. Your second AMS HT feeds the left nozzle; the first stays dedicated to TPU on the right (D23). '
              'The full shell also fits the left nozzle by itself (322 of 325 mm with brim). Check by slicing the shell in Bambu Studio before printing. '
              'Print a complete test case first in light gray PETG or PLA (H4), then the final case in ASA. ASA shrinks more, so tight spots get a small ASA test piece first.', B),
    Paragraph('Still to measure or check (H3, when the parts arrive)', BB),
    Paragraph('Pi 5 with Active Cooler and NVMe Base: total height. DigiRig Zero: length, width and height with pins. Whether the DigiRig passes the '
              'Pi pins through to its top side, since the screen power, GPS and buttons also use them. The tight gaps: screen to Pi tray 0.9 mm, '
              'stylus to power jacks 2 mm, DigiRig to the right stand hinge pocket 1 mm.', B),
    Paragraph('Smaller items', BB),
    Paragraph('The GPS jack sits under the handle grip: carry the unit with the external antenna unplugged, or move the jack to the right side panel. '
              'The right side panel (Side W) position on the wall is not drawn yet.', B),
    Paragraph('Parts still to choose before the next drawing', BB),
    Paragraph('Rotary dial (I will suggest two or three with published drawings), key switches and caps, speakers, case fans, USB hub, audio board, '
              'power board. Until then they are estimates or Packaging E spaces.', B),
])
C.showPage(); C.save(); print('wrote', OUT)
