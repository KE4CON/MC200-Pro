"""Builds MC200-Front-Controls.pdf (review snapshot). Needs reportlab."""
import os
from reportlab.lib.pagesizes import letter, landscape
from reportlab.platypus import SimpleDocTemplate, Paragraph, Table, TableStyle
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.units import inch

NAVY = colors.HexColor('#1F3A5F'); GOLD = colors.HexColor('#D9A521'); PALE = colors.HexColor('#EEF2F7'); GREEN = colors.HexColor('#DCEFD9')
H = ParagraphStyle('h', fontName='Helvetica-Bold', fontSize=15, textColor=NAVY, spaceAfter=6, leading=19)
H2 = ParagraphStyle('h2', fontName='Helvetica-Bold', fontSize=11, textColor=NAVY, spaceBefore=7, spaceAfter=3)
B = ParagraphStyle('b', fontName='Helvetica', fontSize=8.8, leading=11, spaceAfter=3)
C = ParagraphStyle('c', fontName='Helvetica', fontSize=8, leading=9.6)
CB = ParagraphStyle('cb', parent=C, fontName='Helvetica-Bold', textColor=colors.white)


def table(head, rows, widths, pick_rows=(1,)):
    data = [[Paragraph(h, CB) for h in head]] + [[Paragraph(('<b>%s</b>' % x) if i == 0 else x, C) for i, x in enumerate(r)] for r in rows]
    t = Table(data, colWidths=[w * inch for w in widths], repeatRows=1)
    st = [('BACKGROUND', (0, 0), (-1, 0), NAVY), ('VALIGN', (0, 0), (-1, -1), 'TOP'), ('GRID', (0, 0), (-1, -1), 0.4, colors.HexColor('#9AA8B8')),
          ('ROWBACKGROUNDS', (0, 1), (-1, -1), [colors.white, PALE]), ('TOPPADDING', (0, 0), (-1, -1), 2), ('BOTTOMPADDING', (0, 0), (-1, -1), 3)]
    for r in pick_rows:
        st.append(('BACKGROUND', (0, r), (-1, r), GREEN))
    t.setStyle(TableStyle(st))
    return t


dial = table(['Dial (encoder with push switch)', 'Clicks / turn', 'Turns / presses rated', 'Push force', 'Depth behind panel', 'Works on Pi 3.3 V', 'Where, price (19 Dec 2026)'], [
    ('Grayhill 62V15-02, cable style (chosen): -020CH or -030C', '24', '1,000,000 / 3,000,000', 'about 1 kg (firm)', '13.3 mm (fits)', 'yes, no converter', 'Newark, about $72-74 each, 2 minimum, shipped from Grayhill'),
    ('Grayhill 62V15-02-P (pin style)', '24', 'same', 'same', '20.8 mm (too deep)', 'yes', 'Newark, 8 in stock, $77.04'),
    ('Bourns PEC16-4220F-S0024 (low-cost alternative)', '24', '100,000 / 20,000', 'about 0.36 kg', 'not confirmed', 'yes', 'Arrow, 3,510 in stock, about $1.56'),
], [2.6, 0.75, 1.3, 0.95, 1.05, 1.0, 2.0])
keys = table(['Key switch', 'Press force', 'Presses rated', 'Water/dust', 'Coldest', 'Size', 'Where, price (19 Dec 2026)'], [
    ('Omron B3W-4055S + Omron B32-2000 key top (chosen)', 'about 3.4 N', '3,000,000 (Arrow listing)', 'IP67', '-13 F (-25 C)', '12 x 12 x 7.3 mm, through-hole', 'Arrow: switch 2,160 at about $1.68; key top 4,464 at about $0.17; both sold singly'),
    ('C&amp;K KSC442J70SHLFS', '4 N', '1,000,000', 'IP67', '-40 F (-40 C)', '6.2 x 6.2 x 5.2 mm, surface-mount', 'Arrow: 3,942 at about $0.51, sold singly; needs a made key top'),
    ('Storm Interface 720 GFX 4-key (bought keypad)', 'not found', '2,000,000', 'IP65', '-4 F (-20 C)', 'cutout 96 x 32 mm (lit version, one source)', 'Not at Arrow; only RS Components UK seen'),
    ('EAO Series 82, laser engraved', '3.5-7 N', 'not found', 'IP65/67 front', 'not found', '16 mm hole, depth not found', 'Not at Arrow; engraving ordered from EAO'),
], [2.6, 0.8, 1.2, 0.8, 0.9, 1.6, 1.75])

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'MC200-Front-Controls.pdf')
doc = SimpleDocTemplate(OUT, pagesize=landscape(letter), leftMargin=0.55 * inch, rightMargin=0.55 * inch, topMargin=0.5 * inch, bottomMargin=0.45 * inch,
                        title='MC-200 Pro - front controls', author='KE4CON')


def deco(c, d):
    W, Ht = landscape(letter)
    c.setFillColor(GOLD); c.rect(0.55 * inch, Ht - 0.38 * inch, W - 1.1 * inch, 3, fill=1, stroke=0)
    c.setFont('Helvetica', 7.5); c.setFillColor(colors.grey)
    c.drawString(0.55 * inch, 0.28 * inch, 'KE4CON  /  MC-200 PRO  /  Front controls (D17, D30)  /  19 DEC 2026  /  review snapshot built on Mac  /  page %d' % d.page)


story = [Paragraph('Front controls - the parts chosen', H),
         Paragraph('<b>In a nutshell:</b> the dial is a Grayhill 62V optical encoder in its cable style, which fits the depth. The eight keys are Omron B3W-4055S sealed '
                   'switches under Omron B32 key tops, all bought parts, sold one at a time. The key symbols are printed into the case face in orange or white. '
                   'Nothing is bought yet; recheck price and stock first.', B),
         Paragraph('The dial', H2), dial,
         Paragraph('From Grayhill\'s drawing: the pin style is 20.8 mm deep and the battery tray starts 17 mm back, so only the cable style fits (13.3 mm). It still leaves under '
                   '1 mm to the tray, so the tray\'s front-right corner gets a notch under the dial (the cell has 29 mm of spare length). Grayhill rates it -40 to 185 F '
                   '(-40 to 85 C) with military-standard vibration and shock tests. The 2-inch (-020CH) or 3-inch (-030C) cable is chosen when the wiring is drawn.', B),
         Paragraph('The keys', H2), keys,
         Paragraph('<b>Why these:</b> Jim wanted bought keys. No catalog keypad has all eight symbols, and the bought keypads (Storm, EAO) are not stocked by the usual US sellers '
                   'for a few pieces. The Omron switch and its own key top are everyday stock, sealed against water and dust, and rated for 3 million presses. '
                   'Coldest rating -13 F (-25 C) is enough: the team does not operate outdoors in that cold (D30). Each key rides in its own guide in the case.', B),
         Paragraph('<b>Symbols</b> are printed into the case face next to each key in orange or white, by a filament change in the first layers (the case prints face-down on the '
                   'textured plate). <b>The power key</b> sits 1.5-2 mm below a raised ring. <b>Wiring:</b> eight keys plus the dial is 11 signals, possibly through a small helper '
                   'chip; settled with the pin plan (H3). No key backlighting: the team works where lighting is available.', B),
         Paragraph('<b>How these were checked:</b> makers\' datasheets (Grayhill 62A/V/D, Bourns PEC16, Omron B3W, C&amp;K KSC, Storm GFX legend sheet, EAO Series 82 page); '
                   'stock and prices read on arrow.com and newark.com on 19 December 2026. DigiKey and Mouser block automated reading and were not checked.', B)]
doc.build(story, onFirstPage=deco, onLaterPages=deco)
print('wrote', OUT)
