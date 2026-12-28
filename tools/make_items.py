"""Draws one 64x64 placeholder box per colleague. Final art simply replaces the file.

Usage: python tools/make_items.py
"""
from PIL import Image, ImageDraw, ImageFont

from pixel import (BROWN, GREEN, NAVY, OUTLINE, RED, ROOT, SLATE, TEAL_DARK, WHITE, box, canvas,
                   rect, rgba, save)

PEOPLE = [
    ("Ben", "BN"), ("Saff", "SA"), ("Jay", "JA"), ("Tee", "TE"), ("Dev", "DE"),
    ("Ricardo", "RI"), ("Brooke", "BK"), ("Rhylee", "RH"), ("Matt", "MA"), ("Brent", "BT"),
    ("Brendan", "BD"), ("Bella", "BL"), ("Britt", "BR"), ("George", "GE"), ("Jason", "JN"),
]
COLORS = [RED, GREEN, NAVY, BROWN, TEAL_DARK, SLATE]
FONT = ROOT / "Assets" / "BassTeam" / "Fonts" / "Jersey10-px16.ttf"


def item(initials, color, font):
    img = canvas(64, 64)
    box(img, 6, 10, 52, 48, OUTLINE, cut=3)
    box(img, 8, 12, 48, 44, color, cut=2)
    rect(img, 10, 12, 44, 2, WHITE)
    rect(img, 8, 20, 48, 2, OUTLINE)

    layer = Image.new("1", (64, 64), 0)
    draw = ImageDraw.Draw(layer)
    draw.fontmode = "1"
    left, top, right, bottom = draw.textbbox((0, 0), initials, font=font)
    draw.text((32 - (left + right) // 2, 39 - (top + bottom) // 2), initials, font=font, fill=1)
    for y in range(64):
        for x in range(64):
            if layer.getpixel((x, y)):
                img.putpixel((x, y), rgba(WHITE))
    return img


def items():
    """Yields the name and picture of every placeholder."""
    font = ImageFont.truetype(str(FONT), 32)
    for i, (name, initials) in enumerate(PEOPLE):
        yield name, item(initials, COLORS[i % len(COLORS)], font)


def main():
    print("Items")
    for name, picture in items():
        save(picture, "Items", f"{name}_item.png")


if __name__ == "__main__":
    main()
