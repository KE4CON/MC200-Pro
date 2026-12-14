"""Print the dated SSD review. Run from root with the same ReportLab as render.py."""
from pathlib import Path
from textwrap import wrap
from reportlab.pdfgen.canvas import Canvas

p = Path("Hardware/SSD-2026-12-14.md")
c = Canvas(str(p.with_suffix(".pdf")), pagesize=(612,792), invariant=1, pageCompression=0)
c.setTitle("MC-200 Pro | SSD pricing")
y = 742
links = 0
for line in p.read_text(encoding="utf-8-sig").strip().splitlines():
    if line.startswith("["):
        name, url = line.strip()[1:-1].split("](")
        x = 40 + 134*(links%4)
        h = y - 16*(links//4)
        assert h > 32
        c.setFillColorRGB(.06,.36,.55)
        c.setFont("Helvetica-Bold",10)
        c.drawString(x,h,name)
        c.linkURL(url,(x,h-2,x+125,h+11))
        links += 1
    elif line.startswith("#"):
        c.setFillColorRGB(.12,.23,.37)
        c.setFont("Helvetica-Bold",15 if line.startswith("##") else 21)
        c.drawString(40,y,line.lstrip("# "))
        y -= 23
    elif " | " in line:
        c.setFont("Helvetica-Bold" if line.startswith("Brand") else "Helvetica",11)
        for x,v in zip([40,295,384,477],line.split(" | ")):
            c.drawString(x,y,v)
        y -= 18
    else:
        c.setFont("Helvetica",11)
        for row in wrap(line,94):
            assert c.stringWidth(row,"Helvetica",11)<532
            c.drawString(40,y,row)
            y -= 14
        y -= 7
assert links == 12
c.save()
