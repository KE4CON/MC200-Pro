"""Builds MC200-S2-Plan.pdf, the S2 plan (radio setup) for Jim's review, 2026-12-20.
Kept as the record of the question once answered; do not edit to match later decisions. Needs reportlab.
Run: python docs/plans/S2/s2plan.py docs/plans/S2/MC200-S2-Plan.pdf"""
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



profile = table(['A radio setup holds', 'Example (the first one)', 'Notes'], [
    ('Name', 'D710 packet 1200', 'Filled in for you from the choices below; you can change it. Shown on the radio card.'),
    ('Slot', 'Radio B (VHF/UHF)', 'Radio A = HF, Radio B = VHF/UHF by default (D18). The wizard offers the free slot and asks before replacing one.'),
    ('Radio', 'Kenwood TM-D710', 'Picked from a short list (question 2).'),
    ('Interface', 'SignaLink USB', 'The box between radio and tablet (question 3). SignaLink knob positions (TX, RX, delay) kept as a note.'),
    ('Program', 'Pat with Dire Wolf', 'What the setup is for. Others later: APRS, Winlink Express (D31), Icom Rig Control.'),
    ('Speed', '1200 baud packet', '9600 only where radio, interface and the other station all support it.'),
    ('Frequency control', 'Manual (you set the radio)', 'Or Hamlib, where the program tunes the radio over a second cable. Saved in S2, tried in S3.'),
    ('State', 'Detected / Configured / Tested', 'Three separate words on the card, never one green light. Tested stays "not yet" until S3.'),
], [1.25, 1.75, 3.9])

story = [
    Paragraph('S2 - radio setup and saved setups: plan for review', H),
    Paragraph('<b>In a nutshell:</b> S2 adds a <b>Radio Setup Wizard</b> that asks, one question per screen, which radio, which interface box, '
              'which program and which speed, then saves that as a named <b>radio setup</b> (the work plan calls it a profile). '
              'It adds the <b>Radio status page</b> you designed on 19 December (D18), and a way to reach it from the Start screen '
              'without starting a practice deployment. <b>S2 never transmits.</b> Talking to a real radio is S3. '
              '<b>Please correct anything below before any code is written.</b>', B),

    Paragraph('How we will know S2 is done (from Work Plan A)', H2),
    Paragraph('The saved setup survives a restart; a missing device (cable unplugged) gives plain recovery steps; nothing transmits when the program starts. '
              'The wizard is then checked on the Pi touchscreen before other screens are polished, so S2 is only fully done once the Pi is here.', B),

    Paragraph('What a radio setup holds (proposed)', H2), profile,

    Paragraph('The screens', H2),
    *bullets(['<b>Start screen:</b> a <b>Radios</b> button beside Start practice and Resume, always there, with or without a deployment (question 1).',
              '<b>Radio status page (D18):</b> cards for Radio A, Radio B and MeshCore in fixed places; each says Detected, Configured and Tested in words, and has its own STOP TRANSMIT; Stop all at the top. '
              'Buttons for the Radio Setup Wizard and Switch setup now; Winlink (Pat), APRS, MeshCore and the radio log appear as "coming in a later step" until each is built.',
              '<b>Radio Setup Wizard:</b> slot, radio, interface, program, speed, frequency control, name, then a review. Back, Cancel and Help in the same places as S1.',
              '<b>Plugged in or not:</b> on the Pi the program looks for the interface (for example the SignaLink\'s sound card). If it is missing, the card says so and lists what to check: cable, power, which USB socket.']),

    Paragraph('Order of work - one piece per update on GitHub', H2),
    *bullets(['<b>S2a - the engine:</b> the radio setup record, saving with a backup copy (as in S1), the slot rules, and a pretend "device finder" for tests. No screens.',
              '<b>S2b - the screens:</b> Radios button, Radio status page and the wizard, with pictures for you to review.',
              '<b>S2c - finding real devices on the Pi</b> (Linux), the manual chapter, and a test sheet for you with the SignaLink plugged in and unplugged. '
              'On Mac and Windows the device finder stays pretend.']),
    Paragraph('<b>Not in S2:</b> no transmitting, no audio, no Dire Wolf or Pat connection (all S3); no MeshCore, APRS or maps programs; no FieldCommand IMS (S4).', B),
]

ask = table(['Questions for Jim', ''], [
    ('1. Start screen', 'Add a <b>Radios</b> button to the Start screen that is always available, even with no deployment, leading to the Radio status page (and from there Winlink, APRS and MeshCore, as you chose in D18)? Or would you rather have a separate "home" screen of big tiles before Start practice?'),
    ('2. Radios in the list', 'My starting list: Kenwood TM-D710, Kenwood TM-D700A, Icom IC-705, Icom IC-7300, plus <b>Other</b> (type make and model, manual tuning). Add or remove? (The FT-8800 stays out until its abilities are checked.)'),
    ('3. Interface boxes', 'SignaLink USB, DigiRig Mobile, DigiRig Zero (inside the tablet, once it passes its test), and "Radio\'s own USB" for the Icoms. Should the D710\'s built-in packet controller be a choice now, or later?'),
    ('4. SignaLink notes', 'Keep the TX, RX and delay knob positions as a note in each setup, so a second operator can match them? Anything else to note (cable name, which radio data port)?'),
], [1.5, 5.4])
ask.setStyle(TableStyle([('BACKGROUND', (0, 1), (-1, -1), ASK)]))
story += [Spacer(1, 6), KeepTogether([ask])]


def deco(c, d):
    W, Ht = letter
    c.setFillColor(GOLD); c.rect(0.6 * inch, Ht - 0.42 * inch, W - 1.2 * inch, 3, fill=1, stroke=0)
    c.setFont('Helvetica', 7.5); c.setFillColor(colors.grey)
    c.drawString(0.6 * inch, 0.32 * inch, 'KE4CON  /  MC-200 PRO  /  S2 plan for review  /  20 DEC 2026  /  draft built on Mac  /  page %d' % d.page)


out = sys.argv[1]
SimpleDocTemplate(out, pagesize=letter, leftMargin=0.6 * inch, rightMargin=0.6 * inch, topMargin=0.5 * inch, bottomMargin=0.45 * inch,
                  title='MC-200 Pro - S2 plan for review', author='KE4CON').build(story, onFirstPage=deco, onLaterPages=deco)
print('wrote', out)
