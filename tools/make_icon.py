"""Makes the game icon from Bass's head, for Unity and for the installer.

Usage: python tools/make_icon.py
"""
from PIL import Image

from pixel import ART, OUTLINE, ROOT, canvas, put, save

FRAME = 100        # Size of one Bass frame.
GRID = 64          # The head sits on a 64x64 grid, so 128 and up stay perfectly sharp.
UNITY_SIZES = [1024, 512, 256, 128, 64, 48, 32, 16]
ICO_SIZES = [256, 128, 64, 48, 32, 16]


def head():
    frame = Image.open(ART / "Bass" / "bass_idle_front.png").convert("RGBA").crop((0, 0, FRAME, FRAME))
    left, top, right, _ = frame.getbbox()
    bottom = neck(frame, top)
    part = frame.crop((left, top, right, bottom))
    part = part.crop(part.getbbox())
    icon = canvas(GRID, GRID)
    x0, y0 = (GRID - part.width) // 2, (GRID - part.height) // 2
    icon.paste(part, (x0, y0))
    for x in range(part.width):  # Close the outline where the head was cut off.
        if part.getpixel((x, part.height - 1))[3]:
            put(icon, x0 + x, y0 + part.height, OUTLINE)
    return icon


def neck(frame, top):
    """The row between chin and jersey: the first green row below the middle of the cap."""
    for y in range(top + 20, FRAME):
        greens = sum(1 for x in range(FRAME) if is_green(frame.getpixel((x, y))))
        if greens >= 3:
            return y
    raise ValueError("No jersey found below the head")


def is_green(pixel):
    r, g, b, a = pixel
    return a == 255 and g > r + 30 and g > b + 30


def scaled(icon, size):
    return icon.resize((size, size), Image.NEAREST if size % GRID == 0 else Image.BOX)


def main():
    print("Icon")
    icon = head()
    for size in UNITY_SIZES:
        save(scaled(icon, size), "Icon", f"icon_{size}.png")
    images = [scaled(icon, size) for size in ICO_SIZES]
    target = ROOT / "installer" / "BassTeam.ico"
    target.parent.mkdir(exist_ok=True)
    images[0].save(target, sizes=[(s, s) for s in ICO_SIZES], append_images=images[1:])
    print("  ", target.relative_to(ROOT).as_posix())


if __name__ == "__main__":
    main()
