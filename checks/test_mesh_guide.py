"""The 500 kHz mesh guide's printed numbers must match its own arithmetic (radio_math.py)."""
import importlib.util
import json
import re
import unittest
from pathlib import Path

GUIDE = Path("docs/mesh-network-guide")
_spec = importlib.util.spec_from_file_location("radio_math", GUIDE / "radio_math.py")
M = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(M)


def chapters():
    return {p.name: json.loads(p.read_text(encoding="utf-8")) for p in sorted((GUIDE / "chapters").glob("*.json"))}


def table_row(name, first):
    for block in chapters()[name]["blocks"]:
        for row in block.get("table", {}).get("rows", []):
            if row[0].strip("*") == first:
                return [c.strip("*") for c in row]
    raise AssertionError(f"{name}: no table row starting {first!r}")


class MeshGuide(unittest.TestCase):
    def test_air_time_two_ways_and_published_example(self):
        self.assertAlmostEqual(M.time_on_air_ms(23, 7, 125, preamble=8), 61.696, places=2)
        for sf in range(7, 13):
            for bw in (62.5, 125, 250, 500):
                for size in (20, 85, 149, 200):
                    self.assertAlmostEqual(M.time_on_air_ms(size, sf, bw), M.time_on_air_by_counting_ms(size, sf, bw), places=6)

    def test_spreading_factor_table(self):
        for sf in (9, 10, 11, 12):
            row = table_row("1210-design-and-why.json", str(sf))
            self.assertEqual(row[1], f"{M.theory_sensitivity_dbm(sf, 500):.1f} dBm".replace("-", "\u2212"))
            self.assertEqual(row[2], f"{M.time_on_air_ms(M.channel_message_bytes(60), sf, 500) / 1000:.2f} s")

    def test_reach_table(self):
        for name, mobile, env in (("Handheld, in town", 1.5, "suburban"), ("Handheld, open farmland", 1.5, "open"),
                                  ("Rooftop station, in town", 9, "suburban"), ("Rooftop station, open farmland", 9, "open")):
            row = table_row("1220-how-far.json", name)
            for cell, feet in zip(row[1:], (100, 150, 200)):
                self.assertAlmostEqual(float(cell.split()[0]), M.planned_range_miles(feet, mobile, env), delta=.6 if "." not in cell else .06)

    def test_portable_repeater_table(self):
        for feet, first in ((20, "20 feet"), (30, "30 feet"), (40, "40 feet")):
            row = table_row("1220-how-far.json", first)
            for cell, want in zip(row[1:], M.portable_range_miles(feet)):
                self.assertEqual([float(x) for x in re.findall(r"[\d.]+", cell)], [float(f"{w:.1f}") for w in want], first)

    def test_exposure_figure(self):
        self.assertEqual(round(M.exposure_percent_of_public_limit()), 2)
        self.assertIn("about **2 percent** of the limit", json.dumps(chapters()["1120-the-rule.json"]))

    def test_drive_test_odds(self):
        self.assertEqual([M.likely_delivery_range(n, 20) for n in (20, 19, 18, 17, 16, 15)],
                         [(83, 100), (75, 100), (68, 99), (62, 97), (56, 94), (51, 91)])
        for rate, words in ((.95, "95 of 100"), (.9, "90 of 100"), (.8, "80 of 100")):
            row = table_row("1330-field-tests.json", words)
            one = M.pass_chance(rate)
            self.assertEqual([int(re.match(r"\d+", c)[0]) for c in row[1:]], [round(100 * one), round(100 * one * one + 1e-9)])

    def test_settings_stay_inside_the_module_approval(self):
        text = json.dumps(chapters())
        for mhz, bw in re.findall(r"set radio ([\d.]+),([\d.]+),", text):
            self.assertTrue(903.0 <= float(mhz) <= 914.2, mhz)
            self.assertEqual(bw, "500")
        self.assertIsNone(re.search(r"set tx (1[6-9]|[2-9]\d)", text))

    def test_words_images_and_cross_references(self):
        chs = chapters()
        titles = {c["title"] for c in chs.values()}
        for name, ch in chs.items():
            text = json.dumps(ch, ensure_ascii=False)
            self.assertIn("In a nutshell", json.dumps(ch["blocks"][0]), name)
            self.assertNotRegex(text, r"TODO|TBD|XXXX|lorem", name)
            for image in re.findall(r"images/[\w-]+\.png", text):
                self.assertTrue((GUIDE / image).is_file(), image)
            for full, short in (("Federal Communications Commission", "FCC"),):
                if name != "1930-glossary.json" and re.search(rf"\b{short}\b", text):
                    self.assertIn(f"=={'**'}{full} ({short}){'**'}==", text, name)
            for ref in re.findall(r'(?:see|in|See|chapter|with) \\"([A-Z][^"\\]+?)[.,]?\\"', text):
                self.assertIn(ref, titles, f"{name} points to a chapter that does not exist")


if __name__ == "__main__":
    unittest.main()
