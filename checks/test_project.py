import hashlib
import json
import re
import unittest
from pathlib import Path

def read(name):
    return Path(name).read_text(encoding="utf-8-sig")

class Project(unittest.TestCase):
    def test_standard(self):
        self.assertEqual(read("standards/VERSION").strip(),"1.5.0")
        self.assertIn("## P17 ·", read("standards/PRINCIPLES.md"))
        self.assertIn("P17 Emergency operations", read("standards/ESSENTIALS.md"))
        for name in "ESSENTIALS ADOPTION PRINCIPLES QA AUDIT-TRAIL WORKFLOW DOCUMENTATION STACK-DOTNET DISTRIBUTION CHANGELOG".split():
            self.assertGreater(len(read("standards/"+name+".md")),500)
        for name in ("AGENTS.md","CLAUDE.md"):
            self.assertIn("standards/ESSENTIALS.md",read(name))
            self.assertIn("Hardware/Qualification.md",read(name))
        for name in ("docs/CHANGELOG.md","docs/internal/audit/FINDINGS.md"):
            self.assertTrue(read(name).strip())

    def test_hardware(self):
        self.assertEqual(re.findall(r"^## H(\d+)",read("Hardware/Qualification.md"),re.M),
                         [f"{i:02}" for i in range(1,11)])
        self.assertIn("Unverified on hardware",read("CLAUDE.md"))

    def test_manifest(self):
        rows=json.loads(read("docs/manifest.json"))
        self.assertEqual(len(rows),3)
        for row in rows:
            for key in ("source","output"):
                path=Path(row[key])
                data=path.read_bytes() if key=="output" else read(path).encode()
                self.assertEqual(hashlib.sha256(data).hexdigest(),row[key+"_sha256"],str(path))
                if key=="output":
                    self.assertTrue(data.startswith(b"%PDF-") and data.rstrip().endswith(b"%%EOF"))
