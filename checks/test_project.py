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

    def test_licenses(self):
        # The official texts, checked against the publishers and SPDX on 2026-12-19; never edit them.
        expected={
            "AGPL-3.0-only.txt":"0d96a4ff68ad6d4b6f1f30f713b18d5184912ba8dd389f86aa7710db079abcb0",
            "CERN-OHL-S-2.0.txt":"253ad3f89603e728abfa60c36fbcaf8225cf55c1eab12725f19fb3d74d647f3a",
            "CC-BY-SA-4.0.txt":"28a9529c7d0bb4dc51f4bf5c116a3d16ef247a052f7591466768ddf563fd1cf5",
        }
        for name,digest in expected.items():
            data=Path("LICENSES/"+name).read_bytes().replace(b"\r\n",b"\n")  # Windows checkouts may add CR
            self.assertEqual(hashlib.sha256(data).hexdigest(),digest,name)
        notice=read("LICENSE")
        for spdx in ("AGPL-3.0-only","CERN-OHL-S-2.0","CC-BY-SA-4.0"):
            self.assertIn(spdx,notice)
            self.assertTrue(Path("LICENSES/"+spdx+".txt").exists())

    def test_quality_runs_once_per_change(self):
        # Regression: a bare "on: [push, pull_request]" ran every pull-request commit twice (2026-12-19).
        flow=read(".github/workflows/quality.yml")
        self.assertNotIn("on: [push, pull_request]",flow)
        on=flow.split("\non:\n",1)[1].split("\nconcurrency:",1)[0]
        self.assertEqual(on.count("branches: [ main ]"),2,on)
        self.assertIn("cancel-in-progress",flow)

    def test_packaging_d_copies_match(self):
        # Regression (2026-12-19): the two copies were once recorded as different documents by size.
        import base64, zlib
        def pages(path):
            raw=Path(path).read_bytes(); out=[]
            for m in re.finditer(rb"/Filter\s*\[\s*/ASCII85Decode\s*/FlateDecode\s*\][^>]*>>\s*stream\r?\n(.*?)endstream",raw,re.S):
                body=m.group(1).strip()
                if body.endswith(b"~>"): body=body[:-2]
                out.append(hashlib.sha256(zlib.decompress(base64.a85decode(body))).hexdigest())
            return out
        small=pages("Hardware/Mac-Backup-2026-12-17/Project/MC200-Packaging-D.pdf")
        large=pages("Hardware/Handoff-2026-12-17/MC200-Packaging-D.pdf")
        self.assertGreaterEqual(len(small),4)
        self.assertTrue(set(small)<=set(large),"page drawings differ")
        self.assertIn(b"Content Credentials",Path("Hardware/Handoff-2026-12-17/MC200-Packaging-D.pdf").read_bytes())

