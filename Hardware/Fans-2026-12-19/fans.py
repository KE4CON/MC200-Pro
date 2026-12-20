from reportlab.lib.pagesizes import letter, landscape
from reportlab.platypus import SimpleDocTemplate, Paragraph, Table, TableStyle
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.units import inch
NAVY=colors.HexColor('#1F3A5F'); GOLD=colors.HexColor('#D9A521'); PALE=colors.HexColor('#EEF2F7'); GREEN=colors.HexColor('#DCEFD9')
H=ParagraphStyle('h',fontName='Helvetica-Bold',fontSize=15,textColor=NAVY,spaceAfter=8,leading=19)
H2=ParagraphStyle('h2',fontName='Helvetica-Bold',fontSize=11,textColor=NAVY,spaceBefore=8,spaceAfter=3)
B=ParagraphStyle('b',fontName='Helvetica',fontSize=9,leading=11.5,spaceAfter=3)
C=ParagraphStyle('c',fontName='Helvetica',fontSize=8.2,leading=10)
CB=ParagraphStyle('cb',parent=C,fontName='Helvetica-Bold',textColor=colors.white)
rows=[
 ('Noctua NF-A4x20 5V PWM  (pick)','40 x 40 x 20','5.5','14.9','0.5','Over 150,000 h','IP50 (one source)'),
 ('Noctua NF-A4x10 5V PWM  (thin backup)','40 x 40 x 10','5.2','19.6','0.35','Over 150,000 h','IP50 (one source)'),
 ('Same Sky CFM-4020CF-055-212-22','40 x 40 x 20','6.9','21.2','0.85','40,000 h at 40 C','none'),
 ('Same Sky CFM-4020CF-035-114-22','40 x 40 x 20','4.4','11.4 *','0.45','40,000 h at 40 C','none'),
 ('Same Sky CFM-4010B-050-195-22','40 x 40 x 10','4.2','19.5','0.40','70,000 h at 40 C','none'),
 ('Same Sky CFM-3007CF-060-188-22','30 x 30 x 7','2.0','18.8','0.45','40,000 h at 40 C','none'),
]
head=['Fan (all 5 volt, 4-wire with speed control)','Size, mm','Air, CFM','Noise, dB(A) at full speed','Power, W','Rated life','Dust rating']
data=[[Paragraph(h,CB) for h in head]]+[[Paragraph(('<b>%s</b>'%x) if i==0 else x,C) for i,x in enumerate(r)] for r in rows]
t=Table(data,colWidths=[2.6*inch,0.95*inch,0.7*inch,1.25*inch,0.7*inch,1.3*inch,1.2*inch],repeatRows=1)
t.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),NAVY),('VALIGN',(0,0),(-1,-1),'TOP'),('GRID',(0,0),(-1,-1),0.4,colors.HexColor('#9AA8B8')),
  ('BACKGROUND',(0,1),(-1,1),GREEN),('ROWBACKGROUNDS',(0,2),(-1,-1),[colors.white,PALE]),('TOPPADDING',(0,0),(-1,-1),3),('BOTTOMPADDING',(0,0),(-1,-1),4)]))
import os
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'MC200-Quiet-Fans.pdf')
doc=SimpleDocTemplate(OUT,pagesize=landscape(letter),leftMargin=0.55*inch,rightMargin=0.55*inch,topMargin=0.5*inch,bottomMargin=0.5*inch,title='MC-200 Pro - quiet case fans',author='KE4CON')
def deco(c,d):
    W,Ht=landscape(letter); c.setFillColor(GOLD); c.rect(0.55*inch,Ht-0.38*inch,W-1.1*inch,3,fill=1,stroke=0)
    c.setFont('Helvetica',7.5); c.setFillColor(colors.grey); c.drawString(0.55*inch,0.3*inch,'KE4CON  /  MC-200 PRO  /  Quiet case fans (D28)  /  19 DEC 2026  /  draft built on Mac')
story=[Paragraph('Quiet case fans - which to use',H),
 Paragraph('<b>In a nutshell:</b> use two <b>Noctua NF-A4x20 5V PWM</b> fans, with room for a third. It is the quietest fan here with useful airflow: '
  '14.9 decibels at full speed, very quiet for its size, and the fan service runs it slower (quieter) most of the time. Two of them give '
  '11 CFM on paper. A closed case with grilles roughly halves that, which still covers the 4-6 CFM our 20-30 watts of heat needs.',B),
 t,
 Paragraph('Every number comes from the maker\'s datasheet or product page and was confirmed in a second place (QuietPC-USA for Noctua; Same Sky\'s datasheet PDF for Same Sky). '
  '"One source" marks the exceptions. * Same Sky measured in a room louder than the fan itself, so its 11.4 is not a real comparison; compare noise only between fans of the same maker.',B),
 Paragraph('What this means for the case',H2),
 Paragraph('1. <b>Thickness.</b> The pick is 20 mm thick; the old space was 14 mm. The case is now 65 mm deep, so I will make room when fan positions are drawn. '
  'If a spot is too thin, the 10 mm NF-A4x10 fits, a little louder.',B),
 Paragraph('2. <b>Speed control.</b> These fans can stop completely when cool and speed up as it warms. The Pi\'s fan plug is taken by the Active Cooler, so the case fans '
  'get their speed signal from the Pi\'s pins or from the power board. That gets settled with the GPS and DigiRig pin plan (H3).',B),
 Paragraph('3. <b>Not checked:</b> fans from Sunon, Delta, Sanyo Denki, Nidec and Orion (distributor sites blocked automated reading), and prices. I check price and stock before anything is bought.',B),
 Paragraph('Sources: noctua.at product specifications for NF-A4x20 5V PWM and NF-A4x10 5V PWM; quietpc-usa.com listings; sameskydevices.com product pages and datasheets cfm-40cf, cfm-40b, cfm-30cf.',B)]
doc.build(story,onFirstPage=deco,onLaterPages=deco); print('ok')
