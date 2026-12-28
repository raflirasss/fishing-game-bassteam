"""Small helpers shared by all the scripts here."""
import hashlib
import io
import json
import math
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
RAW = ROOT / "RawAssets"
ART = ROOT / "Assets" / "BassTeam" / "Art"

# Remembers what the scripts wrote, so files that people replaced can be told apart.
WRITTEN = ROOT / "tools" / "generated.json"

OUTLINE = "#110703"
RED = "#9f4641"
GREEN = "#55a84e"
GREEN_DARK = "#36892f"
SKIN = "#f3d3b9"
BROWN = "#8b5248"
BROWN_DARK = "#5b3b30"
SLATE = "#3d4553"
WHITE = "#ededed"
SAND = "#e8d2ab"
MINT = "#daf4d8"
FOAM = "#b0dfdc"
TEAL = "#92ceca"
TEAL_DARK = "#7bb9b5"
LIME = "#b5dc84"
LEAF = "#99cb74"
SKY = "#81a5bf"
NAVY = "#677a9d"

CLEAR = (0, 0, 0, 0)


def rgba(color, alpha=255):
    if isinstance(color, tuple):
        return color
    return tuple(int(color[i:i + 2], 16) for i in (1, 3, 5)) + (alpha,)


def canvas(width, height):
    return Image.new("RGBA", (width, height), CLEAR)


def put(img, x, y, color):
    if 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((x, y), rgba(color))


def rect(img, x, y, w, h, color):
    for yy in range(y, y + h):
        for xx in range(x, x + w):
            put(img, xx, yy, color)


def box(img, x, y, w, h, color, cut=0):
    """Filled rectangle whose corners are cut diagonally by `cut` pixels."""
    for yy in range(h):
        edge = min(yy, h - 1 - yy)
        inset = max(0, cut - edge)
        rect(img, x + inset, y + yy, w - 2 * inset, 1, color)


def add_outline(img, color=OUTLINE):
    """Adds a one pixel outline around every opaque area, inside the same canvas."""
    src = img.copy()
    for y in range(img.height):
        for x in range(img.width):
            if src.getpixel((x, y))[3]:
                continue
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < img.width and 0 <= ny < img.height and src.getpixel((nx, ny))[3]:
                    put(img, x, y, color)
                    break
    return img


def from_rows(rows, colors):
    img = canvas(max(len(r) for r in rows), len(rows))
    for y, row in enumerate(rows):
        for x, key in enumerate(row):
            if key in colors:
                put(img, x, y, colors[key])
    return img


def sheet(frames):
    """Joins equally sized frames into one horizontal strip."""
    width, height = frames[0].size
    out = canvas(width * len(frames), height)
    for i, frame in enumerate(frames):
        out.paste(frame, (i * width, 0))
    return out


def segment_distance(px, py, a, b):
    ax, ay = a
    bx, by = b
    dx, dy = bx - ax, by - ay
    length = dx * dx + dy * dy
    t = 0 if length == 0 else max(0, min(1, ((px - ax) * dx + (py - ay) * dy) / length))
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy)), t


def save(img, *parts):
    data = io.BytesIO()
    img.save(data, "PNG")
    write(ART.joinpath(*parts), data.getvalue(), img.size)


def write(path, data, info=""):
    """Writes a generated file, but never over a file that somebody replaced by hand.

    To get the generated version back, delete the file and run the script again.
    """
    name = path.relative_to(ROOT).as_posix()
    written = json.loads(WRITTEN.read_text(encoding="utf-8")) if WRITTEN.exists() else {}
    old = path.read_bytes() if path.exists() else None
    if old is not None and old != data and digest(old) != written.get(name):
        print("   KEPT", name, "(replaced by hand)")
        return False

    if old != data:
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)
    if written.get(name) != digest(data):
        written[name] = digest(data)
        WRITTEN.write_text(json.dumps(written, indent=2, sort_keys=True) + "\n", encoding="utf-8", newline="\n")
    print("  ", name, info)
    return True


def digest(data):
    return hashlib.sha256(data).hexdigest()
