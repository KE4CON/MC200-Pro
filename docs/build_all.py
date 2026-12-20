#!/usr/bin/env python3
"""
Regenerate EVERY published document of this project from its single source of truth.
(KE4CON Engineering Standard — WORKFLOW.md §5, PRINCIPLES.md P13. Template: copy to docs/build_all.py.)

Each guide lives in docs/<guide>/ with a build.py and chapters/*.json; its build.py writes a Markdown
mirror next to itself (docs/<guide>/*.md — the deterministic text the drift guard compares) and a .docx
(and usually .pdf) into docs/published/. Guides are found automatically. A docs/test-checklist/build.py,
if present, is built too, and its checks are run in --check mode when it exposes check functions.

Usage:
    python docs/build_all.py            # rebuild everything (guides incl. PDF, then checklists)
    python docs/build_all.py --no-pdf   # guides' .md + .docx only (sets NO_PDF_ENV_VARS below)
    python docs/build_all.py --check    # DRIFT GUARD (CI): rebuild each guide's Markdown, compare with the
                                        # committed copy with VOLATILE lines masked (e.g. "Generated <date>"),
                                        # put every touched file back, and fail if anything differs.

Adapting to a project — edit only this block:
"""
import os
import re
import shutil
import subprocess
import sys
import tempfile

# ---- project settings ----------------------------------------------------------------------------------
# Environment variables that make the guide builders skip the PDF step. Set every name your builders use
# (e.g. one shared GUIDE_NO_PDF, or one per guide such as MANUAL_DOCX_ONLY / GUIDE_DOCX_ONLY).
NO_PDF_ENV_VARS = ["GUIDE_NO_PDF"]
# Lines in a Markdown mirror that change on every build and are not content. Masked before comparing.
VOLATILE_LINES = [
    re.compile(r"^\*Generated .*\*$", re.M),
]
# Optional: Python run inside docs/test-checklist in --check mode (None to skip). The default calls the house
# checklist builder's checks: every starred item must still quote a real line of CLAUDE.md's Unverified list.
CHECKLIST_CHECK = "import build; build.check_stars(); build.resolve_unverified()"
# ---------------------------------------------------------------------------------------------------------

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, ".."))
PUBLISHED = os.path.join(HERE, "published")


def guides():
    out = []
    for name in sorted(os.listdir(HERE)):
        d = os.path.join(HERE, name)
        if os.path.isfile(os.path.join(d, "build.py")) and os.path.isdir(os.path.join(d, "chapters")):
            out.append(name)
    return out


def mirrors(guide):
    d = os.path.join(HERE, guide)
    return sorted(os.path.join(d, f) for f in os.listdir(d) if f.endswith(".md") and f.lower() != "readme.md")


def run(args, cwd, env=None):
    print(f"\n=== {os.path.relpath(cwd, REPO)}: {' '.join(args[1:]) or 'build'} ===", flush=True)
    return subprocess.run(args, cwd=cwd, env=env).returncode


def no_pdf_env():
    return dict(os.environ, **{v: "1" for v in NO_PDF_ENV_VARS})


def build_guides(env):
    failed = [g for g in guides() if run([sys.executable, "build.py"], os.path.join(HERE, g), env) != 0]
    if failed:
        sys.exit("\nBUILD FAILED for: " + ", ".join(failed))


def build_checklists():
    d = os.path.join(HERE, "test-checklist")
    if os.path.isfile(os.path.join(d, "build.py")) and run([sys.executable, "build.py"], d) != 0:
        sys.exit("\nBUILD FAILED for: test-checklist")


def mask(text):
    for rx in VOLATILE_LINES:
        text = rx.sub("<volatile line>", text)
    return text


def snapshot(paths):
    """Copies of every file a check may overwrite, so the check leaves the working tree untouched."""
    tmp = tempfile.mkdtemp()
    saved = {}
    for p in paths:
        if os.path.isfile(p):
            dst = os.path.join(tmp, str(len(saved)))
            shutil.copy2(p, dst)
            saved[p] = dst
    return tmp, saved


def check_drift():
    gs = guides()
    if not gs:
        print("No docs/<guide>/build.py + chapters/ found — nothing to check.")
        return
    watched = [m for g in gs for m in mirrors(g)]
    pub_before = set(os.listdir(PUBLISHED)) if os.path.isdir(PUBLISHED) else set()
    watched += [os.path.join(PUBLISHED, f) for f in pub_before]
    committed = {m: open(m, encoding="utf-8").read() for g in gs for m in mirrors(g)}
    tmp, saved = snapshot(watched)
    drifted = []
    try:
        build_guides(no_pdf_env())
        for g in gs:
            for m in mirrors(g):
                fresh = open(m, encoding="utf-8").read()
                if m not in committed or mask(fresh) != mask(committed[m]):
                    drifted.append(os.path.relpath(m, REPO))
    finally:
        for p, copy in saved.items():          # restore everything the rebuild touched
            shutil.copy2(copy, p)
        if os.path.isdir(PUBLISHED):
            for f in set(os.listdir(PUBLISHED)) - pub_before:
                os.remove(os.path.join(PUBLISHED, f))
        shutil.rmtree(tmp, ignore_errors=True)
    cl = os.path.join(HERE, "test-checklist")
    if CHECKLIST_CHECK and os.path.isfile(os.path.join(cl, "build.py")):
        if run([sys.executable, "-c", CHECKLIST_CHECK], cl) != 0:
            sys.exit("\nCHECKLIST CHECK FAILED (see above).")
    if drifted:
        sys.exit("\n*** DOCS DRIFT DETECTED ***\nThese generated Markdown mirrors do not match a fresh rebuild:\n  "
                 + "\n  ".join(drifted) +
                 "\nDo NOT hand-edit generated docs. Edit docs/<guide>/chapters/*.json, run\n"
                 "    python docs/build_all.py\n"
                 "and commit the regenerated files in the SAME commit as the source change.")
    print("\nNo docs drift: every generated Markdown mirror matches its source.")


def main():
    args = set(sys.argv[1:])
    if "--check" in args:
        check_drift()
    elif "--no-pdf" in args:
        build_guides(no_pdf_env())
        print("\nGuides built (.md + .docx); PDFs and checklists skipped (--no-pdf).")
    else:
        build_guides(dict(os.environ))
        build_checklists()
        print("\nAll documents built.")


if __name__ == "__main__":
    main()
