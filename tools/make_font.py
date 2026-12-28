"""Builds Jersey10-px16.ttf: at size 16, one font pixel equals one game pixel.

Usage: python tools/make_font.py
"""
from pathlib import Path
import shutil

from fontTools.ttLib import TTFont

ROOT = Path(__file__).resolve().parent.parent
SOURCE = ROOT / "RawAssets" / "fonts"
TARGET = ROOT / "Assets" / "BassTeam" / "Fonts"

UNITS_PER_EM = 1200
PIXEL = UNITS_PER_EM // 16


def main():
    TARGET.mkdir(parents=True, exist_ok=True)
    font = TTFont(SOURCE / "Jersey10-Regular.ttf")
    print("source unitsPerEm:", font["head"].unitsPerEm)
    font["head"].unitsPerEm = UNITS_PER_EM

    off_grid = 0
    glyphs = font["glyf"]
    for name in font.getGlyphOrder():
        glyph = glyphs[name]
        if glyph.numberOfContours <= 0:
            continue
        if any(x % PIXEL or y % PIXEL for x, y in glyph.coordinates):
            off_grid += 1
    hhea = font["hhea"]
    print("glyphs:", len(font.getGlyphOrder()), "off grid:", off_grid)
    print("ascent/descent/gap in px:", hhea.ascent / PIXEL, hhea.descent / PIXEL, hhea.lineGap / PIXEL)

    font.save(TARGET / "Jersey10-px16.ttf")
    shutil.copyfile(SOURCE / "OFL.txt", TARGET / "OFL.txt")
    print("wrote", TARGET / "Jersey10-px16.ttf")


if __name__ == "__main__":
    main()
