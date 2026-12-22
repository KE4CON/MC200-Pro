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


dial = table(['Dial (encoder with push switch)', 'Clicks / turn', 'Turns / presses rated', 'Push force', 'Depth behind panel', 'Coldest', 'Where, price (19 Dec 2026)'], [
    ('Bourns PEC16-4220F-S0024 (chosen)', '24', '100,000 / 20,000', 'about 3.5 N', 'about 11.5 mm (fits)', '-22 F (-30 C)', 'Mouser 9,975 in stock, $2.12; Newark $2.88; sold singly'),
    ('Grayhill 62V15-02, cable style (upgrade path)', '24', '1,000,000 / 3,000,000', 'about 10 N (firm)', '13.3 mm (fits)', '-40 F (-40 C)', 'About $72-79; none at Arrow, Newark, DigiKey; Mouser 14 weeks'),
    ('Grayhill 62V15-02-P (pin style)', '24', 'same', 'same', '20.8 mm (too deep)', '-40 F (-40 C)', 'Newark 8 in stock, $77.04'),
], [2.6, 0.75, 1.3, 0.95, 1.1, 0.95, 2.0])
keys = table(['Key switch', 'Press force', 'Presses rated', 'Water/dust', 'Coldest', 'Size', 'Where, price (19 Dec 2026)'], [
    ('Omron B3W-4055S + Omron B32-13x0 key top, 12 mm square (chosen)', 'about 3.4 N', '3,000,000 (Arrow listing)', 'IP67', '-13 F (-25 C)', '12 x 12 x 7.3 mm, through-hole', 'Arrow: switch 2,160 at about $1.68, sold singly; key top not checked'),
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
    c.drawString(0.55 * inch, 0.28 * inch, 'KE4CON  /  MC-200 PRO  /  Front controls (D17, D30)  /  19 DEC 2026, CORRECTED 21 DEC 2026  /  review snapshot built on Mac  /  page %d' % d.page)


story = [Paragraph('Front controls - the parts chosen', H),
         Paragraph('<b>In a nutshell:</b> the dial is a Bourns PEC16 encoder, on the shelf for about $2, which fits the depth. The eight keys are Omron B3W-4055S sealed '
                   'switches under Omron B32-13x0 key tops (12 mm square), all bought parts. <b>Corrected 21 December 2026:</b> the B32-2000 named before does not fit this switch. The key symbols are printed into the case face in orange or white. '
                   'Nothing is bought yet; recheck price and stock first.', B),
         Paragraph('The dial', H2), dial,
         Paragraph('From Bourns\' drawing: 8 mm of body plus 3.5 mm of pins behind the panel. With the 3 mm panel that leaves about 2.5 mm to the battery tray before the wire '
                   'joints, so the small notch in the tray corner stays. It mounts in a 9.3 mm hole with an anti-turn pin and its own nut. It is not sealed (IP40): a rubber seal '
                   'or the cover pocket keeps rain out. Bourns does not recommend hand soldering, so solder quickly and keep two or three spares. The Grayhill stays the upgrade '
                   'path: tougher, but about $75 each and not on the shelf anywhere checked.', B),
         Paragraph('The keys', H2), keys,
         Paragraph('<b>Why these:</b> Jim wanted bought keys. No catalog keypad has all eight symbols, and the bought keypads (Storm, EAO) are not stocked by the usual US sellers '
                   'for a few pieces. The Omron switch is everyday stock, sealed against water and dust, and rated for 3 million presses. '
                   'Coldest rating -13 F (-25 C) is enough: the team does not operate outdoors in that cold (D30). Each key rides in its own guide in the case.', B),
         Paragraph('<b>Symbols</b> are printed into the case face next to each key in orange or white, by a filament change in the first layers (the case prints face-down on the '
                   'textured plate). <b>The power key</b> sits 1.5-2 mm below a raised ring. <b>Wiring:</b> eight keys plus the dial is 11 signals, possibly through a small helper '
                   'chip; settled with the pin plan (H3). No key backlighting: the team works where lighting is available.', B),
         Paragraph('<b>How these were checked:</b> makers\' datasheets (Grayhill 62A/V/D, Bourns PEC16, Omron B3W, C&amp;K KSC, Storm GFX legend sheet, EAO Series 82 page); '
                   'stock and prices read on arrow.com, newark.com and mouser.com on 19 December 2026; DigiKey checked by Jim (Grayhill 0 in stock).', B)]
doc.build(story, onFirstPage=deco, onLaterPages=deco)
print('wrote', OUT)
