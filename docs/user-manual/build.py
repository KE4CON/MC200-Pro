"""
MC-200 Command Center User Manual — builder (KE4CON Engineering Standard, DOCUMENTATION.md
"House doc pipeline"; adapted from IcomRigControl's docs/user-manual/build.py).

The chapters in ./chapters/*.json are the one source. This writes the Markdown mirror next to itself
(the drift guard compares it), the Look B .docx into ../published/, and the printable .pdf beside it
through ../docs_generators/make_pdf.py (Word on Windows; LibreOffice elsewhere; skipped with a warning
if neither is there). The web reader (../build_reader.py) reads the same chapters.

==text== marks an acronym's first definition in a chapter (DOCUMENTATION.md): the reader shows it as a
highlight, and this builder turns it into a yellow Word highlight. The model style.py has no such
markup, so it is added here rather than by editing the shared style file.

Run:  python build.py        Env: GUIDE_NO_PDF=1 skips the PDF; MANUAL_OUT overrides the .docx path.
"""
import os
import sys
import glob
import json
import re
import datetime
import subprocess

HERE = os.path.dirname(__file__)
sys.path.insert(0, os.path.abspath(os.path.join(HERE, "..", "docs_generators")))
import style as S  # noqa: E402
import make_pdf  # noqa: E402
from docx.enum.text import WD_COLOR_INDEX  # noqa: E402

NAME = "MC200-Pro_User_Manual"

# ---- ==highlight== for acronym definitions (Word side) ------------------------------------------
_HL = re.compile(r"==(?!\s)(.+?)(?<!\s)==")
_plain_parse = S.parse_inline


def _parse_with_highlight(text):
    """Like style.parse_inline, but ==...== pieces come back flagged 'h' (inner **bold** kept)."""
    text = str(text)
    parts, pos = [], 0
    for m in _HL.finditer(text):
        if m.start() > pos:
            parts += _plain_parse(text[pos:m.start()])
        for piece in _plain_parse(m.group(1)):
            parts.append((piece[0], piece[1] + "h") if isinstance(piece, tuple) else (piece, "h"))
        pos = m.end()
    if pos < len(text):
        parts += _plain_parse(text[pos:])
    return parts or [text]


_plain_add_runs = S.add_runs


def _add_runs_with_highlight(p, parts):
    if not isinstance(parts, list):
        parts = [parts]
    for part in parts:
        if isinstance(part, tuple) and "h" in part[1]:
            before = len(p.runs)
            _plain_add_runs(p, [(part[0], part[1].replace("h", ""))] if part[1] != "h" else [part[0]])
            for r in p.runs[before:]:
                r.font.highlight_color = WD_COLOR_INDEX.YELLOW
        else:
            _plain_add_runs(p, [part])


S.parse_inline = _parse_with_highlight
S.add_runs = _add_runs_with_highlight


def load_chapters():
    out = []
    for path in sorted(glob.glob(os.path.join(HERE, "chapters", "*.json"))):
        with open(path, encoding="utf-8") as f:
            raw = json.load(f)
        ch = raw.get("chapter", raw)
        order = int(raw.get("order", ch.get("order", 999)))
        out.append((order, ch))
    out.sort(key=lambda x: x[0])
    return out


def _md_inline(text):
    text = _HL.sub(r'<mark class="acro">\1</mark>', str(text))
    return re.sub(r"__(.+?)__", r"*\1*", text)


def _md_blocks(blocks):
    lines = []
    for blk in blocks:
        if not isinstance(blk, dict):
            continue
        if "h1" in blk:
            lines.append(f"\n## {blk['h1']}\n")
        elif "h2" in blk:
            lines.append(f"\n### {blk['h2']}\n")
        elif "p" in blk:
            lines.append(_md_inline(blk["p"]) + "\n")
        elif "steps" in blk:
            lines += [f"{i}. {_md_inline(s)}" for i, s in enumerate(blk["steps"], 1)]
            lines.append("")
        elif "bullets" in blk:
            lines += [f"- {_md_inline(b)}" for b in blk["bullets"]]
            lines.append("")
        elif "callout" in blk:
            c = blk["callout"] if isinstance(blk["callout"], dict) else {}
            label = c.get("label", c.get("kind", "NOTE").upper())
            lines.append(f"> **{label}** — {_md_inline(c.get('text', ''))}\n")
        elif "screenshot" in blk:
            lines.append(f"> _[Figure: {blk['screenshot']}]_\n")
        elif "image" in blk:
            img = blk["image"] if isinstance(blk["image"], dict) else {}
            path, cap = img.get("path", ""), img.get("caption", "")
            lines.append(f"![{cap}]({path})\n" if path else f"> _[Figure: {cap}]_\n")
        elif "code" in blk:
            code = blk["code"]
            code = "\n".join(code) if isinstance(code, list) else str(code)
            lines.append("```\n" + code + "\n```\n")
        elif "table" in blk:
            t = blk["table"] if isinstance(blk["table"], dict) else {}
            headers = [str(h) for h in t.get("headers", [])]
            rows = t.get("rows", [])
            if headers:
                lines.append("| " + " | ".join(headers) + " |")
                lines.append("| " + " | ".join(["---"] * len(headers)) + " |")
                for r in rows:
                    lines.append("| " + " | ".join(_md_inline(c) for c in r) + " |")
                lines.append("")
    return "\n".join(lines)


def to_markdown(chapters):
    parts = [
        "# MC-200 Command Center User Manual\n",
        "*How to use the MC-200 Pro field tablet's Command Center, screen by screen, step by step.*\n",
        "*Generated from docs/user-manual/chapters/*.json — do not edit this file by hand.*\n",
        "\n---\n",
    ]
    for number, (_order, ch) in enumerate(chapters, 1):
        parts.append(f"\n# {number}. {ch.get('title', 'Untitled')}\n")
        if ch.get("subtitle"):
            parts.append(f"*{_md_inline(ch['subtitle'])}*\n")
        parts.append(_md_blocks(ch.get("blocks", [])))
    return "\n".join(parts)


def build_docx(chapters):
    doc = S.new_document(
        header_title="MC-200 Command Center — User Manual",
        header_sub="MC-200 Pro emergency communications field tablet",
        footer_left="MC-200 Pro  ·  KE4CON",
    )
    S.cover(
        doc,
        kicker="MC-200 PRO · EMERGENCY COMMUNICATIONS FIELD TABLET",
        big_title="MC-200 Command Center",
        subtitle="Practice deployments, shift log and status",
        doc_kind="USER MANUAL",
        version="program 0.1.0",
        tagline="How to use the Command Center, screen by screen, step by step.",
        author="KE4CON",
        date_str=datetime.date.today().strftime("%B %d, %Y"),
    )
    S.section_title(doc, "Contents")
    S.toc(doc)
    for number, (_order, ch) in enumerate(chapters, 1):
        S.render_chapter(doc, ch, number, image_base=HERE)
    out = os.environ.get("MANUAL_OUT") or os.path.join(
        HERE, "..", "published", NAME + ".docx")
    out = os.path.abspath(out)
    doc.save(out)
    return out


def export_pdf(docx_path):
    """The printable PDF beside the .docx, through the standard's make_pdf.py (fills in Contents)."""
    written = make_pdf.convert([docx_path])
    if not written:
        print("PDF not written here; build it on Windows with Word (DOCUMENTATION.md: final files on Windows).")


def main():
    chapters = load_chapters()
    if not chapters:
        print("No chapters found in ./chapters/*.json — nothing to build yet.")
        return
    md = to_markdown(chapters)
    md_path = os.path.abspath(os.path.join(HERE, NAME + ".md"))
    with open(md_path, "w", encoding="utf-8") as f:
        f.write(md)
    docx_path = build_docx(chapters)
    print(f"OK — {len(chapters)} chapter(s)")
    print(f"  Markdown: {md_path}")
    print(f"  Word:     {docx_path}")
    if os.environ.get("GUIDE_NO_PDF") != "1":
        export_pdf(docx_path)


if __name__ == "__main__":
    main()
