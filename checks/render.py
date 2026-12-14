"""Internal field worksheet. Run on Windows from repository root with ReportLab."""
from pathlib import Path
from textwrap import wrap
from reportlab.pdfgen.canvas import Canvas

def main():
    source = Path("Hardware/Qualification.md")
    sections = source.read_text(encoding="utf8").split("## ")
    doc = Canvas(str(source.with_suffix(".pdf")), pagesize=(612,792), invariant=1, pageCompression=0)
    doc.setTitle("MC-200 Pro | Hardware qualification")
    for page, group in enumerate([sections[1:5], sections[5:9], sections[9:]],1):
        doc.setFillColorRGB(.12,.23,.37)
        doc.setFont("Helvetica-Bold",19)
        doc.drawString(42,740,"MC-200 Pro   /   Hardware qualification")
        doc.setFont("Helvetica",11)
        doc.drawString(42,28,f"KE4CON    /    Internal field worksheet    /    1.4.0                                  {page} of 3")
        doc.setStrokeColorRGB(.85,.65,.13)
        doc.line(42,726,570,726)
        y=702
        if page==1:
            group=[sections[0]]+group
        for item in group:
            title,body=item.strip().split("\n",1)
            if not title.startswith("#"):
                doc.setFont("Helvetica-Bold",14)
                doc.drawString(42,y,title)
                y-=21
            doc.setFont("Helvetica",12)
            for line in body.splitlines():
                for row in wrap(line,83):
                    assert doc.stringWidth(row,"Helvetica",12)<528
                    doc.drawString(42,y,row)
                    y-=15
                if title=="Session record":
                    doc.line(42,y-7,570,y-7)
                    y-=23
            y-=16
        assert y>32,y
        doc.showPage()
    doc.save()

if __name__=="__main__":
    main()
