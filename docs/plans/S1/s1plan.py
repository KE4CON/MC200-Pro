"""Builds MC200-S1-Plan.pdf, the S1 plan as Jim reviewed it on 2026-12-19 (answers recorded in CLAUDE.md, D32).
Kept as the record of the question; do not edit to match later decisions. Needs reportlab.
Run: python docs/plans/S1/s1plan.py docs/plans/S1/MC200-S1-Plan.pdf"""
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


fields = table(['What it holds', 'Example', 'Required?', 'Notes'], [
    ('PRACTICE marker', 'PRACTICE', 'always on', 'Shown in a bar across the top of every screen. Cannot be turned off in S1.'),
    ('Incident name', 'PRACTICE - Winter storm drill', 'yes', 'Starts with the word PRACTICE automatically.'),
    ('Operator callsign', 'KE4CON', 'yes', 'A wrong-looking callsign gives a warning, never a block (some members may use a unit ID instead).'),
    ('Operator name', 'first name only', 'no', 'Stays on the tablet.'),
    ('Assignment', 'Net control', 'yes', 'Picked from a short practice list (question 1 below).'),
    ('Location', 'EOC radio room', 'no', 'Typed for now; GPS fills it in a later step.'),
    ('Shift start and end', '19 Dec 2026 18:00 - 22:00', 'start: yes', 'Start is filled in for you. End is set when you end the deployment.'),
    ('Radio', 'Radio A: not connected (simulated)', 'shown only', 'Pretend radio and GPS states in S1; real ones come in S2.'),
    ('Activity log', '18:42  Checked in with net control', 'grows', 'Each entry: time, text, operator. Saved the moment you tap Add. Like an ICS-214 unit log.'),
], [1.35, 1.75, 0.8, 3.0])

story = [
    Paragraph('S1 - the first Command Center program: plan for review', H),
    Paragraph('<b>In a nutshell:</b> S1 is the smallest useful version of the MC-200 Command Center. You start a clearly marked <b>practice</b> incident, '
              'enter your callsign, pick an assignment and keep a log. Turn it off - even by pulling the power - and when it comes back the same incident '
              'is still there. It runs on your Mac and Windows computers now, with pretend radio and GPS, and moves to the Pi when it arrives. '
              '<b>Please correct anything below before any code is written.</b>', B),

    Paragraph('How we will know S1 is done (from Work Plan A)', H2),
    Paragraph('A user enters a callsign, selects a practice assignment, saves it, restarts with no internet, and resumes the same record. '
              'No terminal, no transmitter and no server needed.', B),

    Paragraph('What a practice incident holds (proposed)', H2), fields,

    Paragraph('The screens', H2),
    *bullets(['<b>Start:</b> three big buttons - <b>Start practice</b>, <b>Resume</b> (shows the saved incident by name) and <b>End deployment</b>.',
              '<b>Set up, one question per screen:</b> callsign, then assignment, then a summary to confirm. Every screen has <b>Back</b>, <b>Cancel</b> and <b>Help</b> in the same places.',
              '<b>Shift screen:</b> the PRACTICE bar, the incident and assignment, simulated status tiles (power, location, network, radios) and the log with a large <b>Add entry</b> button.',
              '<b>End deployment:</b> review the log, then save and close. The incident stays on the tablet.',
              '<b>Help menu:</b> User Manual, What\'s new and About, as the standard requires, with offline help built in.']),

    Paragraph('Keeping your records safe', H2),
    *bullets(['Saved after every change, with the previous copy kept as a backup before each save, so a power cut loses at most the entry being typed.',
              'Stored on the tablet itself as an ordinary readable file. Nothing is sent anywhere.',
              'A missing callsign stops the save and says why; anything that only looks odd is a warning and never stops you.']),

    Paragraph('Order of work - one piece per update on GitHub', H2),
    *bullets(['<b>S1a - the engine:</b> the incident record, saving, the backup copy and resuming, with automatic tests on Windows, Mac and Linux. No screens yet.',
              '<b>S1b - the screens:</b> Start, set-up, shift and end screens on top of the engine, with large controls.',
              '<b>S1c - Help and the first manual pages,</b> and the test you can run yourself: start, pull the plug, resume.']),
    Paragraph('<b>Not in S1:</b> no radio control (S2), no sending messages (S3), no FieldCommand IMS connection (S4), no maps or real GPS.', B),
]

ask = table(['Questions for Jim', ''], [
    ('1. Practice assignments', 'What should the list hold? My starting guess: Net control, EOC radio room, Shelter, Hospital, Field team, Relay. Add, remove or rename.'),
    ('2. Time format', 'Log times in 24-hour local time (18:42), as ICS forms do? Or 12-hour (6:42 PM)?'),
    ('3. Fields', 'Anything to add or remove in the table above (for example, a tactical call or the served agency)?'),
    ('4. Handover', 'At the end of a shift, is "save and close" enough for S1, or do you want a printable handover sheet now? (Otherwise it comes later.)'),
], [1.5, 5.4])
ask.setStyle(TableStyle([('BACKGROUND', (0, 1), (-1, -1), ASK)]))
story += [Spacer(1, 6), KeepTogether([ask])]


def deco(c, d):
    W, Ht = letter
    c.setFillColor(GOLD); c.rect(0.6 * inch, Ht - 0.42 * inch, W - 1.2 * inch, 3, fill=1, stroke=0)
    c.setFont('Helvetica', 7.5); c.setFillColor(colors.grey)
    c.drawString(0.6 * inch, 0.32 * inch, 'KE4CON  /  MC-200 PRO  /  S1 plan for review  /  19 DEC 2026  /  draft built on Mac  /  page %d' % d.page)


out = sys.argv[1]
SimpleDocTemplate(out, pagesize=letter, leftMargin=0.6 * inch, rightMargin=0.6 * inch, topMargin=0.5 * inch, bottomMargin=0.45 * inch,
                  title='MC-200 Pro - S1 plan for review', author='KE4CON').build(story, onFirstPage=deco, onLaterPages=deco)
print('wrote', out)
