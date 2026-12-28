"""Draws the effect animations as horizontal sheets, meant for 8 to 12 frames per second.

Usage: python tools/make_vfx.py
"""
import math
import random

from make_fishing import ring
from pixel import FOAM, LIME, MINT, NAVY, SAND, SKIN, TEAL, WHITE, add_outline, canvas, put, rect, save, sheet


def star(img, x, y, size, color, core=WHITE):
    """Four pointed star. Size 0 is a single pixel, a negative size is empty."""
    if size < 0:
        return
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        for i in range(1, size + 1):
            put(img, x + dx * i, y + dy * i, core if i <= size // 2 else color)
    if size >= 3:
        block = 1 if size < 6 else 2
        for dy in range(-block, block + 1):
            for dx in range(-block, block + 1):
                if abs(dx) + abs(dy) <= block + 1:
                    put(img, x + dx, y + dy, core if abs(dx) + abs(dy) <= block else color)
    put(img, x, y, core)


def sparkle():
    """Glint on the water."""
    frames = []
    for reach in (0, 1, 3, 4, 2, 0):
        img = canvas(11, 7)
        rect(img, 5 - reach, 3, reach * 2 + 1, 1, MINT)
        if reach >= 3:
            rect(img, 5, 2, 1, 3, WHITE)
            rect(img, 4, 3, 3, 1, WHITE)
        if reach == 4:
            rect(img, 5, 1, 1, 5, WHITE)
        frames.append(img)
    return sheet(frames)


def ripple():
    frames = []
    for i in range(7):
        img = canvas(72, 20)
        for delay, color in ((0, MINT), (2, FOAM)):
            step = i - delay
            if 0 <= step < 5:
                ring(img, 36, 10, 7 + step * 6, 2 + step * 1.5, color if step < 3 else TEAL)
        frames.append(img)
    return sheet(frames)


def splash_drops(width, height, base, drops, count, ring_step):
    frames = []
    for i in range(count):
        img = canvas(width, height)
        center = width // 2
        if i < count - 1:
            ring(img, center, base, 4 + i * ring_step, 1.5 + i * 0.9, MINT if i < count // 2 else FOAM)
        for index, (dx, lift, size) in enumerate(drops):
            t = (i + 1) / count
            y = round(base - lift * 4 * t * (1 - t))
            if y < base:
                shape = size if t < 0.7 else max(1, size - 1)
                rect(img, round(center + dx * t), y, shape, shape + (1 if t < 0.4 else 0),
                     (WHITE, MINT, FOAM)[index % 3])
        frames.append(img)
    return sheet(frames)


def splash_small():
    return splash_drops(40, 28, 22, ((-10, 9, 1), (-5, 15, 2), (1, 18, 2), (6, 13, 2), (11, 8, 1)), 6, 2.5)


def splash_big():
    """A crown of water with drops, for the item jumping out."""
    rng = random.Random(4)
    drops = [(rng.uniform(-44, 44), rng.uniform(26, 70), rng.uniform(0, 0.25), rng.choice((2, 2, 3, 3, 4)))
             for _ in range(26)]
    crown = (16, 34, 40, 32, 18, 6, 0, 0)
    width, height, base = 104, 88, 78
    frames = []
    for i in range(8):
        img = canvas(width, height)
        if i < 7:
            ring(img, 52, base, 10 + i * 6, 2 + i * 1.1, MINT if i < 4 else FOAM)
            ring(img, 52, base, 6 + i * 5, 1 + i * 0.8, FOAM)
        half = 9 + i * 2
        for x in range(-half, half + 1):
            jag = (0, 5, 2, 8, 3, 6, 1)[(x + half) % 7]
            top = round(crown[i] * (0.45 + 0.55 * (x / half) ** 2) - jag)
            for up in range(max(0, top)):
                put(img, 52 + x, base - up, WHITE if up >= top - 3 else (FOAM if (x + up) % 5 else MINT))
        for index, (dx, lift, delay, size) in enumerate(drops):
            t = ((i + 1) / 8 - delay) / (1 - delay)
            y = round(base - lift * 4 * t * (1 - t))
            if 0 < t < 1 and y < base:
                shape = size if t < 0.65 else max(1, size - 1)
                rect(img, round(52 + dx * t), y, shape, shape, (WHITE, MINT, FOAM)[index % 3])
        frames.append(img)
    return sheet(frames)


def ray(img, angle, start, end, thick, color):
    for step in range(round((end - start) * 2)):
        r = start + step / 2
        x, y = 84 + math.cos(angle) * r, 84 + math.sin(angle) * r
        rect(img, round(x - thick / 2), round(y - thick / 2), thick, thick, color)


def burst():
    """One flash of rays and stars flying outwards when the item arrives."""
    frames = []
    for i in range(8):
        img = canvas(168, 168)
        spread = 1 - (1 - (i + 1) / 8) ** 2
        if i < 4:
            for k in range(12):
                angle = 2 * math.pi * k / 12
                length = (18, 26, 18, 8)[i] * (1 if k % 2 else 0.6)
                start = (38, 42, 54, 66)[i]
                ray(img, angle, start, start + length, (4, 4, 3, 2)[i], (WHITE, SAND)[k % 2])
        for k in range(14):
            angle = 2 * math.pi * k / 14 + 0.22
            far = k % 2 == 0
            reach = 32 + spread * (44 if far else 28)
            size = (4, 6, 7, 6, 5, 3, 1, 0)[i] - (0 if far else 2)
            star(img, round(84 + math.cos(angle) * reach), round(84 + math.sin(angle) * reach), size,
                 (SAND, LIME, SKIN, MINT)[k % 4])
        frames.append(add_outline(img, NAVY))  # Readable on bright water and clouds.
    return sheet(frames)


def shine():
    """Loops around the item while it is held up."""
    spots = ((10, 26, 0), (92, 14, 3), (100, 62, 6), (6, 70, 4), (22, 6, 7), (84, 90, 1), (74, 4, 5), (16, 94, 2))
    sizes = (0, 2, 4, 6, 4, 2, 0, -1, -1, -1)
    frames = []
    for i in range(len(sizes)):
        img = canvas(108, 108)
        for index, (x, y, phase) in enumerate(spots):
            star(img, x, y, sizes[(i + phase) % len(sizes)], (SAND, MINT, LIME)[index % 3])
        frames.append(add_outline(img, NAVY))  # Readable on bright water and clouds.
    return sheet(frames)


def main():
    print("Effects")
    save(sparkle(), "Vfx", "sparkle.png")
    save(ripple(), "Vfx", "ripple.png")
    save(splash_small(), "Vfx", "splash_small.png")
    save(splash_big(), "Vfx", "splash_big.png")
    save(burst(), "Vfx", "burst.png")
    save(shine(), "Vfx", "shine.png")


if __name__ == "__main__":
    main()
