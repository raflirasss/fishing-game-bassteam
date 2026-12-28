"""Draws the rod, bobber, shadow, alert and splash placeholders.

Usage: python tools/make_fishing.py
"""
import math
import shutil

from pixel import (ART, BROWN, BROWN_DARK, CLEAR, FOAM, MINT, OUTLINE, RAW, RED, SLATE, WHITE,
                   add_outline, box, canvas, from_rows, put, rect, save, sheet)


def rod():
    """Handle at the bottom left, tip at the top right (pixel 45, 2)."""
    img = canvas(48, 88)
    x0, y0, x1, y1 = 5, 83, 45, 2
    for step in range(y0 - y1 + 1):
        t = step / (y0 - y1)
        x = round(x0 + (x1 - x0) * (t ** 1.25))
        y = y0 - step
        if t < 0.2:
            rect(img, x - 1, y, 3, 1, SLATE)
        elif t < 0.65:
            rect(img, x, y, 2, 1, BROWN)
        else:
            put(img, x, y, BROWN)
        if t >= 0.2 and step % 18 < 2:
            rect(img, x, y, 2 if t < 0.65 else 1, 1, WHITE)
    rect(img, 11, 66, 4, 4, WHITE)
    return add_outline(img)


def bobber():
    return from_rows([
        ".....##.....",
        ".....##.....",
        "...######...",
        "..#rrrrrr#..",
        ".#rwwrrrrr#.",
        ".#rwrrrrrr#.",
        ".#rrrrrrrr#.",
        ".##########.",
        ".#wwwwwwww#.",
        "..#wwwwss#..",
        "...######...",
        "............",
    ], {"#": OUTLINE, "r": RED, "w": WHITE, "s": "#b0dfdc"})


def shadow():
    img = canvas(64, 10)
    for y in range(10):
        for x in range(64):
            if ((x - 31.5) / 32) ** 2 + ((y - 4.5) / 5) ** 2 <= 1:
                img.putpixel((x, y), (17, 7, 3, 90))
    return img


def alert():
    img = canvas(16, 28)
    box(img, 4, 1, 8, 16, RED, cut=1)
    rect(img, 5, 2, 2, 12, "#ededed")
    box(img, 4, 20, 8, 7, RED, cut=1)
    rect(img, 5, 21, 2, 2, "#ededed")
    return add_outline(img)


def ring(img, cx, cy, rx, ry, color):
    for step in range(720):
        a = math.radians(step / 2)
        put(img, round(cx + math.cos(a) * rx), round(cy + math.sin(a) * ry), color)


def splash():
    frames = []
    drops = ((-13, 17), (-7, 24), (0, 28), (7, 23), (13, 16))
    for i in range(6):
        img = canvas(48, 40)
        ring(img, 24, 32, 5 + i * 3, 2 + i, MINT if i < 4 else FOAM)
        if i >= 2:
            ring(img, 24, 32, 2 + (i - 2) * 3, 1 + (i - 2) // 2, FOAM)
        t = (i + 1) / 6
        for dx, height in drops:
            x = round(24 + dx * t)
            y = round(32 - height * 4 * t * (1 - t))
            if i < 5:
                rect(img, x, y, 2, 3 if i < 3 else 2, WHITE if abs(dx) < 10 else MINT)
        frames.append(img)
    return sheet(frames)


def main():
    print("Fishing")
    ART.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(RAW / "bg-bass.png", ART / "bg-bass.png")
    save(rod(), "Fishing", "rod.png")
    save(bobber(), "Fishing", "bobber.png")
    save(shadow(), "Fishing", "shadow.png")
    save(alert(), "Fishing", "alert.png")
    save(splash(), "Fishing", "splash.png")


if __name__ == "__main__":
    main()
