from reportlab.lib.pagesizes import letter, landscape
from reportlab.platypus import KeepTogether, SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.units import inch
NAVY=colors.HexColor('#1F3A5F'); GOLD=colors.HexColor('#D9A521'); PALE=colors.HexColor('#EEF2F7')
GREEN=colors.HexColor('#DCEFD9'); AMBER=colors.HexColor('#FBEBC4'); RED=colors.HexColor('#F6D3D0')
H=ParagraphStyle('h',fontName='Helvetica-Bold',fontSize=15,textColor=NAVY,spaceAfter=8,leading=19)
H2=ParagraphStyle('h2',fontName='Helvetica-Bold',fontSize=11,textColor=NAVY,spaceBefore=8,spaceAfter=3)
B=ParagraphStyle('b',fontName='Helvetica',fontSize=9,leading=11.5,spaceAfter=3)
C=ParagraphStyle('c',fontName='Helvetica',fontSize=8.2,leading=10)
CB=ParagraphStyle('cb',parent=C,fontName='Helvetica-Bold',textColor=colors.white)
rows=[
 ('10-inch Touch Display 2','248.1 x 166.9 mm glass. 15.55 mm deep counting the posts the Pi screws to. 1200 x 1920 pixels. Uses 5.1 watts.','Two ways: Raspberry Pi drawing and its 3D model agree exactly.','248.1 x 166.9 x 15.5 mm','Yes - same size',GREEN),
 ('Raspberry Pi 5 (16 GB)','85 x 56 mm board. Screw holes 58 x 49 mm apart, 2.7 mm across. Part heights are not published.','One Raspberry Pi drawing (printed in two documents).','85 x 56 mm, 25 mm tall stack','Footprint yes. Height is an estimate',AMBER),
 ('Pimoroni NVMe Base (drive board under the Pi)','87.6 x 56 mm. Sits 7 mm under the Pi. Takes 2230 to 2280 drives.','Two ways: Pimoroni drawing and its 3D model.','Counted as 85 mm long','2.6 mm longer than planned. The 98 mm tray has room - fix on the drawing',AMBER),
 ('GPS board, Adafruit #746','25.4 x 34.3 mm, about 6.5 mm thick. Two screw holes 20.3 mm apart. Antenna plug on top.','Two ways: Adafruit board file and printed drawing (they differ by 0.25 mm).','42 x 44 x 21 mm space','Yes - plenty of room',GREEN),
 ('DigiRig Zero (radio interface)','65 x 30 mm. Plugs onto the Pi pin header. Height not known.','One source only (the supplier guide ChatGPT read). It is not listed on DigiRig\'s public website.','Rides on the Pi stack','Measure it when it arrives',AMBER),
 ('MeshCore radio (RAK4631 on RAK19007 base)','20 x 30 mm radio on a 60 x 30 mm base. Heights not published.','RAKwireless datasheet only.','74 x 47 x 14 mm space','Footprint yes. Height unknown',AMBER),
 ('Battery cell, Grepow GRPA3C0246','245 x 119 x 9.7 mm, 570 g (1.26 lb). Tab positions not published.','Two Grepow pages agree.','274 x 128 x 17 mm cell and tray','Yes - 29 mm and 9 mm spare',GREEN),
 ('Front controls: 8 buttons + rotary dial','Not chosen yet.','-','Two tall button columns beside the screen','No - you chose one row below the screen',RED),
]
head=['Part','Official size','How it was checked','Room in the last layout (Packaging E)','Does it fit?']
data=[[Paragraph(h,CB) for h in head]]
st=[('BACKGROUND',(0,0),(-1,0),NAVY),('VALIGN',(0,0),(-1,-1),'TOP'),
    ('GRID',(0,0),(-1,-1),0.4,colors.HexColor('#9AA8B8')),
    ('TOPPADDING',(0,0),(-1,-1),3),('BOTTOMPADDING',(0,0),(-1,-1),4)]
for i,r in enumerate(rows,1):
    data.append([Paragraph('<b>%s</b>'%r[0],C)]+[Paragraph(x,C) for x in r[1:5]])
    st.append(('BACKGROUND',(4,i),(4,i),r[5]))
t=Table(data,colWidths=[1.55*inch,2.65*inch,2.0*inch,1.6*inch,2.1*inch],repeatRows=1); t.setStyle(TableStyle(st))
doc=SimpleDocTemplate(__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'MC200-H1-Part-Sizes.pdf'),pagesize=landscape(letter),
    leftMargin=0.55*inch,rightMargin=0.55*inch,topMargin=0.5*inch,bottomMargin=0.5*inch,title='MC-200 Pro - H1 part sizes',author='KE4CON')
def deco(c,d):
    W,Ht=landscape(letter)
    c.setFillColor(GOLD); c.rect(0.55*inch,Ht-0.38*inch,W-1.1*inch,3,fill=1,stroke=0)
    c.setFont('Helvetica',7.5); c.setFillColor(colors.grey)
    c.drawString(0.55*inch,0.3*inch,'KE4CON  /  MC-200 PRO  /  H1 part sizes  /  19 DEC 2026  /  draft built on Mac  /  page %d'%d.page)
story=[Paragraph('H1 - Official sizes of the parts inside the case',H),
 Paragraph('<b>In a nutshell:</b> the parts we have chosen fit the space the last layout study (Packaging E) gave them. The screen size matches exactly. The one real change is the front buttons: the last layout put them in two columns beside the screen, but you chose one row of eight below it, with the dial at the right end. The new drawing must add that row, so the case will probably get a little taller. That is allowed: size is a goal, not a limit (decision D19).',B),
 Paragraph('Green = fits, checked. Gold = fits as far as we know, but something is not yet published or measured. Red = must change. Sizes are in millimeters (25.4 mm = 1 inch). Manufacturers call their drawings "approximate", so every gold item gets measured on the real part before anything is printed to fit it.',B),
 t,
 Paragraph('Things I found along the way',H2),
 Paragraph('1. <b>DigiRig Zero.</b> It is not on DigiRig\'s public website, so the 65 x 30 mm size comes from one source. When it arrives, a ruler measurement of length, width and height (with the pins) is all I need.',B),
 Paragraph('2. <b>The two backup battery choices.</b> The model numbers ChatGPT gave (GRPA988188 and GRP95C0200) are not on Grepow\'s website. The selected cell, GRPA3C0246, is. I will list the two backups as "not verified"; they matter only if the selected cell falls through.',B),
 Paragraph('3. <b>Rotary dial and buttons.</b> No part is chosen yet. I will suggest two or three real parts with published drawings when we lay out the button row.',B),
 Paragraph('4. <b>Other parts in the last layout</b> (speakers, fan, USB hub, audio board, power board, microphone) are placeholder boxes. They stay as placeholders, marked as estimates, until those parts are chosen.',B),
 KeepTogether([Paragraph("What happens next",H2),
 Paragraph('I draw the combined layout: front view with the new button row and dial, side cuts through the screen, buttons, stylus and speakers, the stand and handle swinging through their full travel, the right radio bay, and each printed piece checked against the printer bed. You get it as a PDF with a list of any conflicts and a proposed fix for each.',B)])]
doc.build(story,onFirstPage=deco,onLaterPages=deco); print('ok')
