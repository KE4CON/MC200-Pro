"""Builds S2c3-Radio-Box-Test.pdf: Jim's hands-on S2c-3 test on the Pi (decision D35). Needs reportlab.
Run: python docs/internal/testing/s2c3_box_test.py docs/internal/testing/S2c3-Radio-Box-Test.pdf
Same layout as s1_pull_the_plug.py. The screen words quoted here are copied from the program (BoxFinder.cs,
SocketsViewModel.cs, RadioWizardViewModel.cs, BoxOfferViewModel.cs, ShellViewModel.cs) as of PR #64."""
import sys
from reportlab.lib.pagesizes import letter
from reportlab.platypus import SimpleDocTemplate, Paragraph, Table, TableStyle, KeepTogether, Spacer
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.units import inch

NAVY = colors.HexColor('#1F3A5F'); GOLD = colors.HexColor('#D9A521'); PALE = colors.HexColor('#EEF2F7')
WARN = colors.HexColor('#FFF4E0'); RED = colors.HexColor('#8B1A1A')
H = ParagraphStyle('h', fontName='Helvetica-Bold', fontSize=16, textColor=NAVY, leading=20, spaceAfter=4)
H2 = ParagraphStyle('h2', fontName='Helvetica-Bold', fontSize=12, textColor=NAVY, spaceBefore=8, spaceAfter=3)
B = ParagraphStyle('b', fontName='Helvetica', fontSize=9.5, leading=12, spaceAfter=3)
C = ParagraphStyle('c', fontName='Helvetica', fontSize=9.2, leading=11.4)
CB = ParagraphStyle('cb', parent=C, fontName='Helvetica-Bold', textColor=colors.white)
BOX = '[&nbsp;&nbsp;&nbsp;]'  # plain brackets: Helvetica has no ballot-box glyph
LINE = '_' * 58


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


def boxed(text, fill=WARN, edge=GOLD):
    t = Table([[Paragraph(text, B)]], colWidths=[7.0 * inch])
    t.setStyle(TableStyle([('BACKGROUND', (0, 0), (-1, -1), fill), ('BOX', (0, 0), (-1, -1), 1.2, edge),
                           ('TOPPADDING', (0, 0), (-1, -1), 5), ('BOTTOMPADDING', (0, 0), (-1, -1), 5),
                           ('LEFTPADDING', (0, 0), (-1, -1), 8), ('RIGHTPADDING', (0, 0), (-1, -1), 8)]))
    return t


def record_table():
    head = ['Radio and box', 'Words in brackets after "Found: a sound card is in the … socket (", exactly as shown', 'Serial port?']
    rows = ['Icom IC-7300 (its own USB cable)', 'Icom IC-7300MK2 (its own USB cable)', 'Icom IC-705 (its own USB cable)',
            'Yaesu FT-891 with DigiRig Mobile (the DigiRig\'s USB cable)', 'SignaLink USB no. 1 (if on hand)',
            'SignaLink USB no. 2 (if on hand)']
    data = [[Paragraph(x, CB) for x in head]]
    for r in rows:
        data.append([Paragraph(r, C), Paragraph('<br/><br/>', C), Paragraph(BOX + ' yes ' + BOX + ' no', C)])
    t = Table(data, colWidths=[2.0 * inch, 3.9 * inch, 1.1 * inch], repeatRows=1)
    t.setStyle(TableStyle([
        ('BACKGROUND', (0, 0), (-1, 0), NAVY), ('VALIGN', (0, 0), (-1, -1), 'TOP'),
        ('GRID', (0, 0), (-1, -1), 0.4, colors.HexColor('#B8C4D4')),
        ('TOPPADDING', (0, 0), (-1, -1), 4), ('BOTTOMPADDING', (0, 0), (-1, -1), 4)]))
    return t


story = [
    Paragraph('MC-200 S2c-3 test: are the radio boxes seen?', H),
    Paragraph('<b>In a nutshell.</b> On the Pi tablet, teach it which USB socket is Radio A and which is Radio B, then plug in '
              'each of your radios one at a time and write down exactly what the screen says about it. Then check the '
              'unplugged note and its beep, the offer to use a matching setup, and that the sockets keep their places '
              'after a restart. About 45 minutes. The program only looks at what is plugged in; it never sends anything '
              'to a radio.', B),
    Paragraph('<b>Before you start.</b>', B),
    Paragraph('&bull; The Pi with its screen, running the MC-200 Command Center 0.1.0 or newer. Claude gives the steps to put the '
              'program on the Pi before this test; it is not set up yet.<br/>'
              '&bull; Two of the Pi\'s USB sockets marked with masking tape: <b>Radio A</b> and <b>Radio B</b>. Any two will do; '
              'write which ones here: Radio A = ____________ Radio B = ____________ (for example "top left").<br/>'
              '&bull; Your Icom IC-7300, IC-7300MK2 and IC-705, each with its own USB cable; the Yaesu FT-891 with its DigiRig '
              'Mobile, the DigiRig FT-891 cable and the DigiRig\'s USB cable; and any SignaLink USB boxes on hand.<br/>'
              '&bull; A <b>dummy load</b> on each radio\'s antenna socket, and each radio\'s power turned to its lowest setting. '
              '(Why: see the box below.)<br/>'
              '&bull; A phone, to photograph any screen that says something unexpected.', B),
    Spacer(1, 4),
    boxed('<b>Safety: the beep.</b> When a box is unplugged, the tablet beeps once. The beep is played on the Pi\'s '
          'default sound output. Nobody has checked yet which output that is on the Pi. If it is a radio\'s USB sound card '
          'or a SignaLink, the beep could make that radio transmit for a moment (a SignaLink and most radios\' VOX key on '
          'sound). That is why every radio has a dummy load and low power for this test. Part D checks where the beep '
          'comes out. <b>If any radio\'s transmit light comes on at any time, unplug that radio\'s USB cable at once</b> and '
          'write down when it happened. (STOP TRANSMIT on the screen does not control a radio yet.)'),
    Spacer(1, 4),
    KeepTogether([Paragraph('Part A. Teach the sockets', H2), steps([
        ('Switch the IC-7300 on. Open the program. Tap the <b>Radios</b> tile, then <b>Set up sockets</b> (bottom row).',
         'The "Set up sockets" page. Two rows: "Radio A socket: not set up yet" and "Radio B socket: not set up yet".'),
        ('Tap <b>Set up Radio A</b>. Make sure nothing is in the socket marked Radio A. Tap <b>The socket is empty</b>.',
         'It now asks you to plug one radio\'s USB cable into the socket marked Radio A, and the button says '
         '<b>It is plugged in</b>.'),
        ('Plug the IC-7300\'s USB cable into the socket marked <b>Radio A</b>. Wait five seconds. Tap <b>It is plugged in</b>.',
         '"The Radio A socket is set up. A radio plugged into it will show on the Radio A card." The row says "Radio A socket: set up".'),
        ('Unplug the cable. Tap <b>Set up Radio B</b> and do the same with the socket marked <b>Radio B</b>.',
         '"The Radio B socket is set up. …" Both rows say "set up".'),
        ('Tap <b>Set up Radio B</b> again, tap <b>The socket is empty</b>, but plug the cable into the <b>Radio A</b> socket, '
         'wait five seconds and tap <b>It is plugged in</b>.',
         'It refuses: "That socket is already set up as the other radio\'s socket. …". Nothing changes. Tap <b>Cancel</b> and unplug the cable.'),
    ])]),
    KeepTogether([Paragraph('Part B. Save a setup with the plug-in step (IC-7300 in Radio A)', H2), steps([
        ('Tap <b>Back</b>, then <b>Radio Setup Wizard</b>. Choose <b>Radio A</b>, tap <b>Next</b>. Tap <b>Icom IC-7300</b>, <b>Next</b>. '
         'Tap <b>Radio\'s own USB</b>, <b>Next</b>.',
         '"Step 4 of 10", "Plug the box into the Radio A socket now", and below it "Not seen yet. Plug the box\'s USB cable into the socket marked Radio A. …" '
         'and a <b>Skip this check</b> button.'),
        ('Plug the IC-7300\'s USB cable into the socket marked <b>Radio B</b> (the wrong one). Wait five seconds.',
         '"A sound card is in the Radio B socket, not the Radio A socket. Move it to the socket marked Radio A."'),
        ('Move the cable to the socket marked <b>Radio A</b>. Wait five seconds.',
         '"Found: a sound card is in the Radio A socket (…). Tap Next." Write the words in the brackets in the table on the last page.'),
        ('Tap <b>Next</b> through the questions, name it <b>IC-7300 test</b>, and on the last step look at the line <b>Box checked</b>. '
         'Tap <b>Save setup</b>.',
         '"Box checked: Yes: …" with the same words. Then the Radios page: "Saved "IC-7300 test" in Radio A. Nothing was transmitted."'),
        ('On the Radio A card read the <b>Detected</b> line.',
         '"Detected: a sound card is in the Radio A socket (…)" with the same words.'),
        ('Switch the IC-7300 <b>off</b> (leave the cable in). Wait five seconds and read the Detected line again. Then switch it back on.',
         'Write what it says with the radio off: ' + '_' * 30 + ' (Nobody knows yet whether an Icom\'s sound card shows when the radio is off.)'),
    ])]),
    KeepTogether([Paragraph('Part C. The other radios, one at a time', H2), Paragraph(
        'For each one: unplug the radio before it, switch this one on, plug its USB cable into the socket marked <b>Radio B</b>, '
        'and run the wizard: <b>Radio B</b>, the radio, the box below, the plug-in step until "Found", then <b>Next</b> to the end '
        'and <b>Save setup</b>. Write the words from "Found: …" in the table on the last page. On the first step an orange-edged '
        'note says Radio B already has a setup and saving puts this one there instead; that is expected, the other setup stays saved.', B), steps([
        ('<b>IC-7300MK2</b>: radio <b>Icom IC-7300MK2</b>, box <b>Radio\'s own USB</b>, name <b>IC-7300MK2 test</b>.',
         '"Found: a sound card is in the Radio B socket (…)".'),
        ('<b>IC-705</b>: radio <b>Icom IC-705</b>, box <b>Radio\'s own USB</b>, name <b>IC-705 test</b>.',
         'The same kind of "Found" line.'),
        ('<b>FT-891</b>: radio <b>Yaesu FT-891</b>, box <b>DigiRig Mobile</b>, Cable note <b>DigiRig FT-891 cable</b>, name '
         '<b>FT-891 truck</b>. Plug in the DigiRig\'s USB cable (not the FT-891\'s own USB socket).',
         '"Found: …" Write whether it says ", with a serial port".'),
        ('Each SignaLink on hand (optional): radio of your choice, box <b>SignaLink USB</b>, names <b>SignaLink 1 test</b>, '
         '<b>SignaLink 2 test</b>.',
         '"Found: …". Two SignaLinks are expected to give the same words.'),
    ])]),
    KeepTogether([Paragraph('Part D. Unplugged during a shift, and the beep', H2), steps([
        ('Tap <b>Radios</b>. On <b>Switch setup</b> put <b>IC-7300 test</b> in Radio A and <b>IC-705 test</b> in Radio B. '
         'Plug each radio into its marked socket, both switched on.',
         'Both cards: "Detected: a sound card is in the Radio A socket (…)" and the same for Radio B.'),
        ('Watch both radios\' transmit lights. Unplug the IC-7300\'s USB cable.',
         'Within two seconds an orange note at the top: "Radio A: the Icom IC-7300\'s USB cable was unplugged. Plug it back into the socket marked Radio A." '
         'and <b>one</b> short beep. Did any transmit light come on? ' + BOX + ' no ' + BOX + ' yes (which radio: ________)'),
        ('Where did the beep come out?',
         BOX + ' the tablet\'s speaker ' + BOX + ' the IC-705\'s speaker or headphones ' + BOX + ' nowhere (no sound) '
         + BOX + ' somewhere else: ____________'),
        ('Tap <b>Home</b>, then <b>Deployment</b>.', 'The orange note is still at the top of this screen too.'),
        ('Plug the IC-7300 back into the <b>Radio A</b> socket.', 'Within two seconds the note goes away by itself, with no beep.'),
        ('Unplug it again, then tap <b>OK</b> on the note. Plug it back in.', 'OK hides the note; plugging back in brings no new note.'),
    ])]),
    KeepTogether([Paragraph('Part E. The offer when a box is plugged in', H2), steps([
        ('Go to the <b>Radios</b> page. Unplug the IC-705 from the Radio B socket. Plug the <b>IC-7300MK2</b> into the <b>Radio B</b> socket.',
         'First the unplugged note for Radio B and one beep (expected: the IC-705 was found there); it goes when the IC-7300MK2 is in. '
         'Then an orange note: "A box was plugged into the Radio B socket. It looks like the box of …" Write which setups it names: '
         '____________________________ (If the Icoms give the same words, it names several, one button each. If no note appears at all, write "none": '
         'the IC-705 and IC-7300MK2 then give the same words.)'),
        ('Tap <b>Not now</b>.', 'The note goes. Radio B still has <b>IC-705 test</b>.'),
        ('Unplug the IC-7300MK2 (the unplugged note and a beep again, as before) and plug it into the <b>Radio B</b> socket again. Tap the button for <b>IC-7300MK2 test</b> '
         '(it says <b>Yes</b> if only one setup is named).',
         '"Put "IC-7300MK2 test" in Radio B. "IC-705 test" stays saved. Nothing was transmitted." The Radio B card shows IC-7300MK2 test.'),
        ('Unplug and plug the IC-7300MK2 back into the Radio B socket once more.', 'No offer: that setup is already there.'),
        ('Open the <b>Radio Setup Wizard</b>, and while it is open unplug and plug a radio. Then tap <b>Cancel</b>.',
         'No offer while the wizard is open.'),
    ])]),
    KeepTogether([Paragraph('Part F. Do the sockets keep their places after a restart?', H2), steps([
        ('With the IC-7300 in the <b>Radio A</b> socket and the IC-7300MK2 in the <b>Radio B</b> socket, shut the Pi down '
         'properly, wait ten seconds, and start it again. Open the program and tap <b>Radios</b>.',
         'Both cards say "Detected: a sound card is in the …" for the right socket.'),
        ('Unplug both radios and plug them back into the <b>same</b> marked sockets.', 'Both still found in the right socket.'),
        ('Plug the IC-7300 into a USB socket that is <b>not</b> marked (and nothing into Radio A).',
         'The orange unplugged note for Radio A, and the Radio A card: "Detected: nothing in the Radio A socket. A sound card is plugged into another socket." with orange things to check.'),
    ])]),
    Paragraph('What each radio says about itself', H2),
    Paragraph('Copy the words exactly, including capitals and spaces. These words are what the tablet uses to tell boxes apart, '
              'so they go into the project record as found on your gear (they are not copied from the web).', B),
    record_table(),
    Paragraph('Result', H2),
    Paragraph(BOX + ' <b>Pass</b>: every radio was found in its marked socket, the note and one beep came when unplugged, no '
              'transmit light came on, and the sockets kept their places after the restart.   '
              + BOX + ' <b>Fail</b>: say which part and step, and what you saw instead, in the chat with Claude.', B),
    Paragraph('Date: ____________   Pi and screen: ____________________   Raspberry Pi OS version: __________   '
              'Program version (Help, About): __________   Room temperature: ______ °F (____ °C)', B),
    Paragraph('Notes: ' + LINE + LINE, B),
]

doc = SimpleDocTemplate(sys.argv[1], pagesize=letter, leftMargin=0.6 * inch, rightMargin=0.6 * inch,
                        topMargin=0.55 * inch, bottomMargin=0.55 * inch, title='MC-200 S2c-3 radio box test',
                        author='KE4CON')


def footer(canvas, d):
    canvas.saveState(); canvas.setStrokeColor(GOLD); canvas.line(0.6 * inch, 0.45 * inch, 7.9 * inch, 0.45 * inch)
    canvas.setFont('Helvetica', 8); canvas.setFillColor(colors.HexColor('#64748B'))
    canvas.drawString(0.6 * inch, 0.32 * inch, 'MC-200 Pro · S2c-3 radio box test · program 0.1.0 · 20 DEC 2026')
    canvas.drawRightString(7.9 * inch, 0.32 * inch, 'Page %d' % d.page); canvas.restoreState()


doc.build(story, onFirstPage=footer, onLaterPages=footer)
