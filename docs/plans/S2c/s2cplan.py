"""Builds MC200-S2c-Plan.pdf, the S2c plan (finding the radio boxes) for Jim's review, 2026-12-20.
Kept as the record of the question once answered; do not edit to match later decisions. Needs reportlab.
Run: python docs/plans/S2c/s2cplan.py docs/plans/S2c/MC200-S2c-Plan.pdf"""
import sys
from reportlab.lib.pagesizes import letter
from reportlab.platypus import SimpleDocTemplate, Paragraph, Table, TableStyle, Spacer, KeepTogether
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.units import inch

NAVY = colors.HexColor('#1F3A5F'); GOLD = colors.HexColor('#D9A521'); PALE = colors.HexColor('#EEF2F7'); ASK = colors.HexColor('#FFF4D6')
H = ParagraphStyle('h', fontName='Helvetica-Bold', fontSize=16, textColor=NAVY, spaceAfter=4, leading=20)
H2 = ParagraphStyle('h2', fontName='Helvetica-Bold', fontSize=11.5, textColor=NAVY, spaceBefore=6, spaceAfter=2)
B = ParagraphStyle('b', fontName='Helvetica', fontSize=8.7, leading=10.8, spaceAfter=3)
BL = ParagraphStyle('bl', parent=B, leftIndent=12, bulletIndent=2, spaceAfter=1.5)
C = ParagraphStyle('c', fontName='Helvetica', fontSize=8.1, leading=9.6)
CB = ParagraphStyle('cb', parent=C, fontName='Helvetica-Bold', textColor=colors.white)


def table(head, rows, widths):
    data = [[Paragraph(h, CB) for h in head]] + [[Paragraph(('<b>%s</b>' % x) if i == 0 else x, C) for i, x in enumerate(r)] for r in rows]
    t = Table(data, colWidths=[w * inch for w in widths], repeatRows=1)
    t.setStyle(TableStyle([('BACKGROUND', (0, 0), (-1, 0), NAVY), ('VALIGN', (0, 0), (-1, -1), 'TOP'),
                           ('GRID', (0, 0), (-1, -1), 0.4, colors.HexColor('#9AA8B8')),
                           ('ROWBACKGROUNDS', (0, 1), (-1, -1), [colors.white, PALE]),
                           ('TOPPADDING', (0, 0), (-1, -1), 2), ('BOTTOMPADDING', (0, 0), (-1, -1), 3)]))
    return t


def bullets(items):
    return [Paragraph(x, BL, bulletText='\u2022') for x in items]




cards = table(['Radio card line', 'What it says after S2c (example: VHF packet in Radio B)', 'Notes'], [
    ('Detected', '<b>SignaLink USB found</b> (in the Radio B socket) - or - <b>SignaLink USB not found</b>, with what to check',
     'Today it always says "Not checked yet". The tablet sees the box, not the radio behind it.'),
    ('Configured', 'VHF packet: Kenwood TM-D710(G), SignaLink USB', 'Unchanged from S2b.'),
    ('Tested', 'Not yet', 'Stays "Not yet" until a real receive test in S3.'),
    ('Now', 'Idle - nothing is transmitting', 'Unchanged. S2c never transmits and never sends a command to a radio.'),
], [1.0, 3.35, 2.55])

story = [
    Paragraph('S2c - finding the radio boxes on the tablet: plan for review', H),
    Paragraph('<b>In a nutshell:</b> S2c makes the <b>Detected</b> line on each radio card real. On the Pi, the Command Center looks at what is plugged into '
              'its USB (Universal Serial Bus) sockets and says in words whether the interface box of the saved setup is there. If it is missing, the card says '
              'what to check. It only <b>looks</b>: it never transmits and never sends a command to a radio (that is S3). On the Mac and Windows the finder stays pretend, '
              'as now. <b>Please correct anything below before any code is written.</b>', B),

    Paragraph('How we will know S2c is done (Work Plan A, S2)', H2),
    Paragraph('With the Pi on your bench: the saved setup survives a restart; unplugging the box makes the card say so, with plain recovery steps, '
              'and plugging it back in clears it; nothing transmits when the program starts. You run a short test sheet; only boxes and radios you '
              'actually test are listed as tested (P3).', B),

    Paragraph('What the radio card will say', H2), cards,

    Paragraph('The problem to solve first', H2),
    Paragraph('Many boxes look alike to the tablet. Linux logs posted by other hams show the sound card built into the Icom IC-7300 naming itself only '
              '"USB Audio CODEC" (a Texas Instruments chip), and the SignaLink USB is said to use a similar chip <i>(community reports, not yet confirmed; '
              'checked on your own boxes before anything relies on it)</i>. Two SignaLinks, one per radio, would certainly look the same. So the tablet cannot always tell <b>which</b> box is which by name alone. '
              'What Linux does see reliably is <b>which socket</b> a box is plugged into. Question 1 is about this.', B),

    Paragraph('Order of work - one piece per update on GitHub', H2),
    *bullets(['<b>S2c-1, the finder (now, before the Pi):</b> reads the list of USB sound cards and serial ports the way Linux reports them, behind the same '
              'pretend-able part used in tests; tested on the Linux test computer in the cloud. No screens.',
              '<b>S2c-2, the screens (now):</b> the Detected line, the "box missing" message and the plug-it-in step in the wizard, with pictures for you.',
              '<b>S2c-3, on the Pi (when the parts are here):</b> read your real boxes, record exactly what each reports, fix anything that differs, then you run the test sheet.']),
    Paragraph('<b>Not in S2c:</b> no transmitting, no audio, no radio control (CAT) commands, no Dire Wolf or Pat (all S3); the DigiRig Zero inside the tablet waits for its own test.', B),
]

ask = table(['Questions for Jim', ''], [
    ('1. Radio A and Radio B sockets', 'Mark two of the six USB sockets on the case <b>Radio A</b> and <b>Radio B</b>, so the tablet knows which box is which by where it is plugged in? '
     'The wizard would add one step, "Plug the box into the Radio B socket now", and check it. <b>My suggestion: yes.</b> '
     'The other way is to let any socket be used and have the wizard learn the socket each time, which is harder to get right under stress.'),
    ('2. Box unplugged during a shift', 'If a saved box disappears while the program is running: the card changes, and an orange note shows at the top of every screen '
     'until it is plugged back in or you tap OK. Should it also make a <b>sound</b>, or stay silent?'),
    ('3. What you have to test with', 'Which radios and boxes do you have at home to test with on the Pi? Records say several SignaLink USBs. '
     'Do you have an IC-7300, IC-705, TM-D710, a DigiRig Mobile, or others?'),
    ('4. Offer a setup when a box is plugged in?', 'When a box is plugged in and a saved setup uses it, should the tablet <b>offer</b> it ("SignaLink found. Put VHF packet in Radio B?" '
     'with Yes / Not now)? It would never switch on its own. Or stay quiet and leave it to Switch setup?'),
], [1.5, 5.4])
ask.setStyle(TableStyle([('BACKGROUND', (0, 1), (-1, -1), ASK)]))
story += [Spacer(1, 6), KeepTogether([ask])]


def deco(c, d):
    W, Ht = letter
    c.setFillColor(GOLD); c.rect(0.6 * inch, Ht - 0.42 * inch, W - 1.2 * inch, 3, fill=1, stroke=0)
    c.setFont('Helvetica', 7.5); c.setFillColor(colors.grey)
    c.drawString(0.6 * inch, 0.32 * inch, 'KE4CON  /  MC-200 PRO  /  S2c plan for review  /  20 DEC 2026  /  draft built on Mac  /  page %d' % d.page)


out = sys.argv[1]
SimpleDocTemplate(out, pagesize=letter, leftMargin=0.6 * inch, rightMargin=0.6 * inch, topMargin=0.5 * inch, bottomMargin=0.45 * inch,
                  title='MC-200 Pro - S2c plan for review', author='KE4CON').build(story, onFirstPage=deco, onLaterPages=deco)
print('wrote', out)
