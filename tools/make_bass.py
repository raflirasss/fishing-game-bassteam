"""Converts bass.gif to a sprite sheet and derives the placeholder poses from it.

Every sheet has two 100x100 frames side by side, feet on the bottom edge.
Usage: python tools/make_bass.py
"""
import math

from PIL import Image, ImageSequence

from pixel import (BROWN, CLEAR, OUTLINE, RAW, RED, SKIN, WHITE, put, rgba, save,
                   segment_distance, sheet)

# Extra shades that already exist in the original sprite.
RED_DARK = "#8a3c37"
RED_DEEP = "#74322e"
SKIN_SHADE = "#dda48e"
HAIR_LIGHT = "#755b4d"
HAIR_A = "#3c2b2a"
HAIR_B = "#383136"
HAIR_LINE = "#2f2322"

CENTER = 45            # vertical middle of the head
HEAD_SHIFT = (0, 2)    # how far the head moves down per frame
BODY_SHIFT = (0, 1)    # how far the shirt moves down per frame


def load_frames():
    gif = Image.open(RAW / "bass.gif")
    return [frame.convert("RGBA").copy() for frame in ImageSequence.Iterator(gif)]


def hair_color(x, y, top):
    """Vertical strands: light near the cap, dark and dithered further down."""
    strand = (x * 7 + (x // 3) * 5) % 11
    if y < top + 9 + strand:
        return HAIR_LIGHT
    if strand in (2, 7) and top + 14 + strand < y < top + 34:
        return HAIR_LINE
    return HAIR_A if (x + y) % 2 else HAIR_B


def hair_bottom(x):
    """Lower edge of the long hair, uneven so it reads as strands."""
    edge = max(0, abs(x - CENTER) - 11) // 2
    return 60 - edge + (0, 1, 2, 1, 0, 2, 3, 1)[x % 8]


def turn_around(front, index):
    img = front.copy()
    head, body = HEAD_SHIFT[index], BODY_SHIFT[index]

    # Shirt: drop the bib and logos so the stripes run across the back.
    keep = {rgba(RED), rgba(RED_DARK), rgba("#55a84e"), rgba("#36892f")}
    for y in range(58 + body, 72 + body):
        stripe = front.getpixel((39, y))
        for x in range(36, 56):
            if front.getpixel((x, y)) not in keep:
                put(img, x, y, stripe)

    # Head: hair replaces the face and the ears.
    top = 21 + head
    for y in range(top, 51 + head):
        for x in range(22, 69):
            put(img, x, y, hair_color(x, y, top))

    # Long hair falls over the neck and the collar.
    for x in range(30, 61):
        bottom = hair_bottom(x) + head
        for y in range(51 + head, bottom):
            put(img, x, y, hair_color(x, y, top))
        put(img, x, bottom, OUTLINE)

    # Cap is worn backwards, so the opening disappears and the bill shows.
    for y in range(15 + head, 21 + head):
        for x in range(38, 53):
            put(img, x, y, RED)
    for y in range(4 + head, 19 + head):
        put(img, CENTER, y, RED_DARK)
    draw_bill(img, 19 + head)
    return img


def draw_bill(img, top):
    half, drop = 19, 11
    for y in range(top, top + drop + 2):
        for x in range(CENTER - half - 1, CENTER + half + 2):
            dx = (x - CENTER) / half
            if abs(dx) > 1:
                if y <= top + 2:
                    put(img, x, y, OUTLINE)
                continue
            limit = top + 1 + drop * math.sqrt(1 - dx * dx)
            if y > limit + 1:
                continue
            if y > limit:
                color = OUTLINE
            elif y == top:
                color = RED_DEEP
            elif y > limit - 2:
                color = RED_DEEP
            elif abs(dx) > 0.72 or y > limit - 4:
                color = RED_DARK if (x + y) % 2 else RED
            else:
                color = RED
            put(img, x, y, color)


def remove_arm(img, body, right):
    """Clears a hanging arm and closes the side of the shirt."""
    edge = 58 if right else 32
    outside = range(edge + 1, 100) if right else range(0, edge)
    for y in range(61 + body, 76 + body):
        for x in outside:
            put(img, x, y, CLEAR)
        put(img, edge, y, OUTLINE)


def draw_arm(img, shoulder, elbow, hand):
    """Bent arm in the style of the original: sleeve, forearm, round fist."""
    for y in range(100):
        for x in range(100):
            upper, t = segment_distance(x, y, shoulder, elbow)
            fore, _ = segment_distance(x, y, elbow, hand)
            fist = math.hypot(x - hand[0], y - hand[1]) - 1.2
            d = min(upper, fore, fist)
            if d > 5:
                continue
            sleeve = upper <= min(fore, fist) and t < 0.62
            if d > 4:
                color = OUTLINE
            elif sleeve:
                color = RED_DARK if d > 2.8 else RED
                if t > 0.45:
                    color = WHITE
            elif d > 2.7:
                color = BROWN
            elif x + y > hand[0] + hand[1] + 14:
                color = SKIN_SHADE
            else:
                color = SKIN
            put(img, x, y, color)


def fishing(front, index):
    img = turn_around(front, index)
    remove_arm(img, BODY_SHIFT[index], right=True)
    # The fist stays on the same pixel in both frames, so the rod never slips.
    draw_arm(img, (58, 61 + BODY_SHIFT[index]), (67, 66), (74, 58))
    return img


def holding(front, index):
    img = front.copy()
    body, lift = BODY_SHIFT[index], (0, 1)[index]
    remove_arm(img, body, right=True)
    remove_arm(img, body, right=False)
    draw_arm(img, (31, 62 + body), (14, 58 + lift), (9, 38 + lift))
    draw_arm(img, (59, 62 + body), (76, 58 + lift), (81, 38 + lift))
    return img


def main():
    print("Bass")
    front = load_frames()
    save(sheet(front), "Bass", "bass_idle_front.png")
    save(sheet([turn_around(f, i) for i, f in enumerate(front)]), "Bass", "bass_idle_back.png")
    save(sheet([fishing(f, i) for i, f in enumerate(front)]), "Bass", "bass_fish_back.png")
    save(sheet([holding(f, i) for i, f in enumerate(front)]), "Bass", "bass_hold_front.png")


if __name__ == "__main__":
    main()
