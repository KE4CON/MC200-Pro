"""Builds S1-Pull-The-Plug-Test.pdf: Jim's hands-on S1 pass test (Work Plan A, S1). Needs reportlab.
Run: python docs/internal/testing/s1_pull_the_plug.py docs/internal/testing/S1-Pull-The-Plug-Test.pdf"""
import sys
from reportlab.lib.pagesizes import letter
from reportlab.platypus import SimpleDocTemplate, Paragraph, Table, TableStyle, KeepTogether
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.units import inch

NAVY = colors.HexColor('#1F3A5F'); GOLD = colors.HexColor('#D9A521'); PALE = colors.HexColor('#EEF2F7')
H = ParagraphStyle('h', fontName='Helvetica-Bold', fontSize=16, textColor=NAVY, leading=20, spaceAfter=4)
H2 = ParagraphStyle('h2', fontName='Helvetica-Bold', fontSize=12, textColor=NAVY, spaceBefore=8, spaceAfter=3)
B = ParagraphStyle('b', fontName='Helvetica', fontSize=9.5, leading=12, spaceAfter=3)
C = ParagraphStyle('c', fontName='Helvetica', fontSize=9.2, leading=11.4)
CB = ParagraphStyle('cb', parent=C, fontName='Helvetica-Bold', textColor=colors.white)
BOX = '[&nbsp;&nbsp;&nbsp;]'  # plain brackets: Helvetica has no ballot-box glyph


def steps(rows):
    data = [[Paragraph(x, CB) for x in ('#', 'Do this', 'You should see', 'OK?')]]
    for i, (do, see) in enumerate(rows, 1):
        data.append([Paragraph(str(i), C), Paragraph(do, C), Paragraph(see, C), Paragraph(BOX + ' yes  ' + BOX + ' no', C)])
    t = Table(data, colWidths=[0.3 * inch, 2.95 * inch, 2.65 * inch, 1.1 * inch], repeatRows=1)
    t.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), NAVY), ('VALIGN', (0, 0), (-1, -1), 'TOP'),
        ('ROWBACKGROUNDS', (0, 1), (-1, -1), [colors.white, PALE]),
        ('GRID', (0, 0), (-1, -1), 0.4, colors.HexColor('#B8C4D4')),
        ('TOPPADDING', (0, 0), (-1, -1), 3), ('BOTTOMPADDING', (0, 0), (-1, -1), 3)]))
    return t


story = [
    Paragraph('MC-200 S1 test: pull the plug', H),
    Paragraph('<b>In a nutshell.</b> Start a practice deployment with no internet, add a log entry, cut the program off '
              'without closing it properly, start it again, and check that the same deployment and entry come back. '
              'This is the Work Plan A pass test for S1. About 10 minutes. Nothing is transmitted.', B),
    Paragraph('<b>Before you start.</b> On the Mac, a real power cut is not possible (the battery keeps it running), so '
              'Force Quit stands in for it: the program gets no chance to save or tidy up, the same as pulling the plug. '
              'On a Windows desktop computer you can pull the power cord instead. The real Raspberry Pi test comes later.', B),
    KeepTogether([Paragraph('Part A. Start with no internet', H2), steps([
        ('Turn Wi-Fi off: click the Wi-Fi symbol at the top right of the screen and switch Wi-Fi off. Unplug any network cable.',
         'The Wi-Fi symbol turns gray or shows a line through it.'),
        ('In Finder, open your Developer folder, then MC200-Pro, then scripts. Double-click <b>Start-Command-Center.command</b>. '
         '(If the Mac asks whether to open it, click <b>Open</b>.)',
         'A Terminal window opens and says "Building…", then "Starting". After a few seconds the MC-200 Command Center window opens.'),
        ('Look at the program window.',
         'The Home screen: six large tiles (Deployment, Radios, Winlink, APRS, MeshCore, Help). Along the bottom: a <b>Home</b> button, '
         '"MC-200 Command Center", "Home", an orange <b>PRACTICE</b> badge, the date and time in 24-hour form, and the <b>Help</b> button (with a small down arrow) at the right end.'),
    ])]),
    KeepTogether([Paragraph('Part B. Make a record', H2), steps([
        ('Tap the <b>Deployment</b> tile, then <b>Start practice</b>. Type your callsign. Tap <b>Next</b>. Leave the name blank or type it, tap <b>Next</b>.',
         'Step 3 of 6, "What is your assignment?", with seven buttons.'),
        ('Tap <b>Custom</b>, type <b>Pull-plug test</b>, tap <b>Next</b>. Tap <b>Next</b> twice more (location and incident name blank).',
         'Step 6 of 6. Incident "PRACTICE - Drill", your callsign, assignment "Pull-plug test (custom)".'),
        ('Tap <b>Start shift</b>.', 'The shift screen. Four tiles say "Not connected" and "Simulated (practice)".'),
        ('In the box at the bottom type <b>Entry before the power cut</b> and tap <b>Add entry</b>. Write the time shown: ______',
         'The entry appears in the log with that time, and the box empties.'),
    ])]),
    KeepTogether([Paragraph('Part C. Cut it off and start again', H2), steps([
        ('Press <b>Option + Command + Esc</b> together. In the list choose <b>MC200</b>, click <b>Force Quit</b>, then '
         '<b>Force Quit</b> again. Close the Terminal window if it stays open.',
         'The program window disappears at once, without asking anything.'),
        ('Wi-Fi still off. Double-click <b>Start-Command-Center.command</b> again.',
         'The program opens on the Home screen. The <b>Deployment</b> tile has a thick orange border and says OPEN: PRACTICE - Drill, '
         'with your callsign and Pull-plug test.'),
        ('Tap the <b>Deployment</b> tile.',
         'The Start screen. <b>Resume</b> is lit and shows the same deployment. <b>Start practice</b> is gray.'),
        ('Tap <b>Resume</b>.', 'The shift screen with <b>Entry before the power cut</b> at the time you wrote down.'),
        ('Type <b>Entry after the restart</b> and tap <b>Add entry</b>.', 'Two entries; the new one on top.'),
        ('Tap <b>Home</b> at the bottom left, then the <b>Radios</b> tile.',
         'Three cards: Radio A, Radio B, MeshCore, each "Not connected", with dark red <b>STOP TRANSMIT</b> buttons and <b>STOP ALL</b> at the top.'),
        ('Tap <b>STOP ALL</b>.', 'A message says nothing is transmitting. Tap <b>OK</b>.'),
        ('Tap <b>Home</b>, then <b>Deployment</b>, then <b>Resume</b>.', 'The shift screen with both entries.'),
    ])]),
    KeepTogether([Paragraph('Part D. Help, then close out', H2), steps([
        ('Tap the <b>Help</b> button at the bottom right, then <b>User Manual (online)</b>.',
         'With Wi-Fi off: an orange-edged message says the manual could not be opened and needs an internet connection. '
         'Tap <b>OK</b>.'),
        ('Tap <b>Help</b>, then <b>What\'s new</b>.', 'The same kind of message. Tap <b>OK</b>.'),
        ('Tap <b>Help</b>, then <b>About MC-200 Command Center</b>.',
         '"MC-200 Command Center 0.1.0", the copyright, the license, and where deployments are saved. Tap <b>Back</b>: you return to the shift screen.'),
        ('Tap <b>End deployment</b>, check the summary, tap <b>Save and close</b>.',
         'Start screen: "Saved and closed: PRACTICE - Drill." Start practice is lit again.'),
        ('Close the program window. Turn Wi-Fi back on.', 'Wi-Fi reconnects.'),
    ])]),
    Paragraph('Result', H2),
    Paragraph(BOX + ' <b>Pass</b>: the deployment and the entry came back after Force Quit with no internet.   '
              + BOX + ' <b>Fail</b>: say which step, and what you saw instead, in the chat with Claude.', B),
    Paragraph('Date: ____________   Computer: ____________________   macOS version: __________   Notes: '
              '______________________________________________', B),
]

doc = SimpleDocTemplate(sys.argv[1], pagesize=letter, leftMargin=0.6 * inch, rightMargin=0.6 * inch,
                        topMargin=0.55 * inch, bottomMargin=0.55 * inch, title='MC-200 S1 pull-the-plug test',
                        author='KE4CON')


def footer(canvas, d):
    canvas.saveState(); canvas.setStrokeColor(GOLD); canvas.line(0.6 * inch, 0.45 * inch, 7.9 * inch, 0.45 * inch)
    canvas.setFont('Helvetica', 8); canvas.setFillColor(colors.HexColor('#64748B'))
    canvas.drawString(0.6 * inch, 0.32 * inch, 'MC-200 Pro · S1 pull-the-plug test · program 0.1.0 · 19 DEC 2026')
    canvas.drawRightString(7.9 * inch, 0.32 * inch, 'Page %d' % d.page); canvas.restoreState()


doc.build(story, onFirstPage=footer, onLaterPages=footer)
