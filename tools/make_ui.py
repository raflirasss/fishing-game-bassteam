"""Draws the placeholder UI. Panels, buttons and paper are 9-slice sprites.

Borders used by Unity live in Assets/BassTeam/Editor/ArtImporter.cs.
Usage: python tools/make_ui.py
"""
import math

from pixel import (BROWN, BROWN_DARK, GREEN, GREEN_DARK, LEAF, LIME, OUTLINE, RED, SAND, SKIN,
                   SLATE, WHITE, add_outline, box, canvas, from_rows, put, rect, save)

INK = {"#": OUTLINE, "w": WHITE, "s": SAND, "k": SKIN, "r": RED, "g": GREEN, "d": GREEN_DARK,
       "b": BROWN, "n": BROWN_DARK, "l": LEAF}


def panel():
    img = canvas(24, 24)
    box(img, 0, 0, 24, 24, OUTLINE, cut=3)
    box(img, 2, 2, 20, 20, SAND, cut=2)
    box(img, 2, 2, 20, 18, WHITE, cut=2)
    box(img, 3, 4, 18, 16, SKIN, cut=1)
    return img


def button(face, light, lip, lip_height, drop):
    """`drop` moves the face down while `lip_height` is the visible thickness."""
    img = canvas(24, 24)
    box(img, 0, drop, 24, 24 - drop, OUTLINE, cut=2)
    box(img, 2, drop + 2, 20, 20 - drop, lip, cut=1)
    box(img, 2, drop + 2, 20, 20 - drop - lip_height, face, cut=1)
    rect(img, 3, drop + 2, 18, 1, light)
    return img


def gear():
    img = canvas(20, 20)
    for y in range(20):
        for x in range(20):
            dx, dy = x - 9.5, y - 9.5
            r = math.hypot(dx, dy)
            tooth = math.cos(8 * math.atan2(dy, dx)) > 0.1
            if 2.6 < r <= 6.4 or (tooth and 6 < r <= 8.7):
                put(img, x, y, WHITE)
    return add_outline(img)


def book_icon():
    return from_rows([
        "..........................",
        "..#########....#########..",
        ".#wwwwwwwww#..#wwwwwwwww#.",
        "##wwwwwwwwww##wwwwwwwwww##",
        "#r#wwwwwwwwww#wwwwwwwww#r#",
        "#r#wbbbbbbwww#wwbbbbbbw#r#",
        "#r#wwwwwwwwww#wwwwwwwww#r#",
        "#r#wbbbbbbbww#wwbbbbbbw#r#",
        "#r#wwwwwwwwww#wwwwwwwww#r#",
        "#r#wbbbbbwwww#wwbbbbwww#r#",
        "#r#wwwwwwwwww#wwwwwwwww#r#",
        "#r#wbbbbbbwww#wwbbbbbbw#r#",
        "#r#wwwwwwwwww#wwwwwwwww#r#",
        "#r#ssssssswww#wwwssssss#r#",
        "#r########sww#wws########r#",
        "#rrrrrrrrr###s###rrrrrrrrr#",
        "############rrr############",
        "...........#####...........",
    ], INK)


def back_icon():
    return add_outline(from_rows([
        "....................",
        "........ww..........",
        ".......www..........",
        "......wwww..........",
        ".....wwwwwwwwww.....",
        "....wwwwwwwwwwwww...",
        ".....wwwwwwwwwwwww..",
        "......wwww....wwww..",
        ".......www.....www..",
        "........ww.....www..",
        "...............www..",
        "..............wwww..",
        ".......wwwwwwwwww...",
        ".......wwwwwwwww....",
        ".......wwwwwww......",
        "....................",
    ], INK))


def play_icon():
    img = canvas(16, 16)
    for x in range(10):
        half = 6 - (x * 6) // 10
        rect(img, 3 + x, 8 - half, 1, half * 2, WHITE)
    return add_outline(img)


def pause_icon():
    img = canvas(16, 16)
    rect(img, 3, 2, 4, 12, WHITE)
    rect(img, 9, 2, 4, 12, WHITE)
    return add_outline(img)


def slider_track():
    img = canvas(12, 8)
    box(img, 0, 0, 12, 8, OUTLINE, cut=1)
    rect(img, 1, 1, 10, 6, SLATE)
    return img


def slider_fill():
    img = canvas(8, 6)
    rect(img, 0, 0, 8, 6, GREEN)
    rect(img, 0, 0, 8, 1, LEAF)
    return img


def slider_handle():
    img = canvas(12, 16)
    box(img, 0, 0, 12, 16, OUTLINE, cut=2)
    box(img, 1, 1, 10, 14, SAND, cut=1)
    box(img, 1, 1, 10, 11, WHITE, cut=1)
    return img


def paper():
    img = canvas(48, 48)
    box(img, 0, 0, 48, 48, OUTLINE, cut=2)
    box(img, 1, 1, 46, 46, SAND, cut=1)
    rect(img, 2, 1, 43, 43, WHITE)
    return img


def open_book():
    """Two pages for the 576x324 book panel, spine in the exact middle."""
    width, height = 576, 324
    img = canvas(width, height)
    box(img, 0, 0, width, height, OUTLINE, cut=4)
    box(img, 2, 2, width - 4, height - 4, BROWN, cut=3)
    rect(img, 2, height - 6, width - 4, 2, BROWN_DARK)
    for left in (8, 290):
        rect(img, left - 1, 7, 279, 309, OUTLINE)
        rect(img, left, 8, 277, 307, SAND)
        rect(img, left, 8, 277, 303, SKIN)
    rect(img, 285, 2, 6, height - 4, BROWN_DARK)
    rect(img, 287, 8, 2, 307, OUTLINE)
    for step, color in ((0, SAND), (3, SAND)):
        rect(img, 281 - step, 8, 1, 303, color)
        rect(img, 294 + step, 8, 1, 303, color)
    return img


def slot(selected):
    img = canvas(16, 16)
    box(img, 0, 0, 16, 16, OUTLINE if selected else BROWN, cut=1)
    if selected:
        rect(img, 1, 1, 14, 14, WHITE)
        rect(img, 3, 3, 10, 10, OUTLINE)
        rect(img, 4, 4, 8, 8, SAND)
    else:
        rect(img, 1, 1, 14, 14, SAND)
    return img


def scroll_track():
    img = canvas(8, 12)
    box(img, 0, 0, 8, 12, BROWN, cut=1)
    rect(img, 1, 1, 6, 10, SAND)
    return img


def scroll_handle():
    img = canvas(8, 12)
    box(img, 0, 0, 8, 12, OUTLINE, cut=1)
    rect(img, 1, 1, 6, 10, GREEN)
    rect(img, 1, 1, 6, 1, LEAF)
    rect(img, 1, 9, 6, 2, GREEN_DARK)
    return img


def bar_frame():
    img = canvas(24, 24)
    box(img, 0, 0, 24, 24, OUTLINE, cut=2)
    box(img, 1, 1, 22, 22, WHITE, cut=1)
    rect(img, 3, 3, 18, 18, OUTLINE)
    rect(img, 4, 4, 16, 16, SLATE)
    return img


def bar_zone():
    img = canvas(12, 16)
    rect(img, 0, 0, 12, 16, GREEN)
    rect(img, 0, 0, 12, 3, LIME)
    rect(img, 0, 13, 12, 3, GREEN_DARK)
    rect(img, 0, 0, 1, 16, LIME)
    rect(img, 11, 0, 1, 16, LIME)
    return img


def bar_zone_flash():
    img = canvas(12, 16)
    rect(img, 0, 0, 12, 16, WHITE)
    return img


def bar_marker():
    img = canvas(7, 32)
    box(img, 0, 0, 7, 32, OUTLINE, cut=1)
    rect(img, 1, 1, 5, 30, WHITE)
    rect(img, 1, 1, 5, 4, RED)
    rect(img, 1, 27, 5, 4, RED)
    return img


def main():
    print("UI")
    save(panel(), "UI", "panel.png")
    save(button(GREEN, LEAF, GREEN_DARK, 3, 0), "UI", "button_normal.png")
    save(button(LEAF, LIME, GREEN_DARK, 3, 0), "UI", "button_hover.png")
    save(button(GREEN_DARK, GREEN_DARK, GREEN_DARK, 0, 2), "UI", "button_pressed.png")
    save(gear(), "UI", "icon_gear.png")
    save(book_icon(), "UI", "icon_book.png")
    save(back_icon(), "UI", "icon_back.png")
    save(play_icon(), "UI", "icon_play.png")
    save(pause_icon(), "UI", "icon_pause.png")
    save(slider_track(), "UI", "slider_track.png")
    save(slider_fill(), "UI", "slider_fill.png")
    save(slider_handle(), "UI", "slider_handle.png")
    save(paper(), "UI", "paper.png")
    save(open_book(), "UI", "book_open.png")
    save(slot(False), "UI", "slot.png")
    save(slot(True), "UI", "slot_selected.png")
    save(scroll_track(), "UI", "scroll_track.png")
    save(scroll_handle(), "UI", "scroll_handle.png")
    save(bar_frame(), "UI", "bar_frame.png")
    save(bar_zone(), "UI", "bar_zone.png")
    save(bar_zone_flash(), "UI", "bar_zone_flash.png")
    save(bar_marker(), "UI", "bar_marker.png")


if __name__ == "__main__":
    main()
