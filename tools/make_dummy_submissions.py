"""Fills Submissions/ with 15 clearly marked DUMMY entries for testing.

Real submissions are never overwritten: the script stops as soon as people.csv
contains an item that is not marked DUMMY. Needs ffmpeg for the voice notes.
Usage: python tools/make_dummy_submissions.py
"""
import csv
import math
import random
import shutil
import struct
import subprocess
import sys
import tempfile
import wave
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

from pixel import ART, GREEN, NAVY, RED, ROOT, SAND, SKY, TEAL, WHITE, rgba

TARGET = ROOT / "Submissions"
FONT = ROOT / "Assets" / "BassTeam" / "Fonts" / "Jersey10-px16.ttf"
RATE = 44100

SHORT = "Thanks for everything, Bass."
NORMAL = (
    "Dear Bass,\n\n"
    "This is a DUMMY letter, so please do not get emotional yet. The real one will be here soon.\n\n"
    "Thank you for every coffee, every quick chat that took an hour, and every time you had our backs. "
    "The team will not be the same without you.\n\n"
    "Take care, and catch something big."
)
SPECIAL = (
    "Dear Bass,\n\n"
    "This DUMMY letter tests characters: “curly quotes”, it’s, café, naïve, señor, 100 €, 5 < 10, "
    "I <3 this team, <b>not bold</b>, a\\nb, and an ellipsis…\n\n"
    "– The end – • bullet • bullet"
)
LONG = "Dear Bass,\n\nThis DUMMY letter is too long on purpose, so it has to scroll.\n\n" + "\n\n".join(
    f"Paragraph {i}. We started this project with nothing but a whiteboard and a bad idea. You looked at it, "
    "smiled, and asked the one question nobody else dared to ask. That is how every good thing here began."
    for i in range(1, 8)) + "\n\nLAST LINE: if you can read this, scrolling works."

# name, item, letter, photo size or None, voice seconds or None
PEOPLE = [
    ("Ben", "DUMMY Coffee Mug", NORMAL, (800, 600), 8),
    ("Saff", "DUMMY Umbrella", NORMAL, None, 12),
    ("Jay", "DUMMY Kitchen Knife", NORMAL, (600, 600), 5),
    ("Tee", "DUMMY Tea Pot", NORMAL, (640, 480), None),
    ("Dev", "DUMMY Keyboard", NORMAL, None, None),
    ("Ricardo", "DUMMY Football", LONG, (800, 600), 20),
    ("Brooke", "DUMMY Surfboard", LONG, None, None),
    ("Rhylee", "DUMMY Camera", NORMAL, (450, 800), 6),
    ("Matt", "DUMMY Panorama", NORMAL, (1200, 400), 9),
    ("Brent", "DUMMY Extremely Long Item Name That Hardly Fits Anywhere", NORMAL, (800, 600), 7),
    ("Brendan", "DUMMY Guitar", NORMAL, (500, 700), 35),
    ("Bella", "DUMMY Notebook", SPECIAL, None, 10),
    ("Britt", "DUMMY Plant", SHORT, None, None),
    ("George", "DUMMY Hat", SHORT, (800, 600), 4),
    ("Jason", "DUMMY Motorbike", NORMAL, (800, 533), 15),
]


def stop_if_real():
    listing = TARGET / "people.csv"
    if not listing.exists():
        return
    with open(listing, newline="", encoding="utf-8-sig") as file:
        for row in csv.DictReader(file):
            if "DUMMY" not in row["item_name"]:
                sys.exit(f"Stopped: {row['name']} already has a real item, nothing was changed.")


def photo(name, size, index):
    width, height = size
    img = Image.new("RGB", size, rgba((SKY, TEAL, SAND, NAVY)[index % 4])[:3])
    draw = ImageDraw.Draw(img)
    sun = min(size) // 4
    draw.ellipse((width - sun * 2, sun // 2, width - sun, sun // 2 + sun), fill=rgba(WHITE)[:3])
    draw.polygon([(0, height), (width * 0.4, height * 0.35), (width * 0.8, height)], fill=rgba(GREEN)[:3])
    draw.polygon([(width * 0.4, height), (width * 0.75, height * 0.5), (width, height)], fill=rgba(RED)[:3])
    font = ImageFont.truetype(str(FONT), min(size) // 4)
    draw.text((width / 2, height * 0.8), "DUMMY", font=font, anchor="mm", fill=rgba(WHITE)[:3])
    img.save(TARGET / f"{name}_photo.jpg", quality=90)


def voice(name, seconds, folder):
    """Speech-like beeps, so the waveform has words and pauses to show."""
    rng = random.Random(name)
    samples = [0.0] * int(seconds * RATE)
    at = 0.15
    while at < seconds - 0.4:
        for _ in range(rng.randint(2, 6)):
            length, pitch, loud = rng.uniform(0.08, 0.2), rng.uniform(110, 240), rng.uniform(0.2, 0.8)
            first = int(at * RATE)
            count = int(length * RATE)
            for i in range(count):
                if first + i < len(samples):
                    envelope = math.sin(math.pi * i / count)
                    t = i / RATE
                    tone = math.sin(2 * math.pi * pitch * t) + 0.4 * math.sin(4 * math.pi * pitch * t)
                    samples[first + i] = tone * envelope * loud * 0.6
            at += length + 0.03
        at += rng.uniform(0.15, 0.6)
    raw = Path(folder) / f"{name}.wav"
    with wave.open(str(raw), "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(b"".join(struct.pack("<h", int(max(-1, min(1, s)) * 32000)) for s in samples))
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(raw), "-c:a", "libvorbis", "-q:a", "4",
                    str(TARGET / f"{name}_voice.ogg")], check=True)


def main():
    stop_if_real()
    TARGET.mkdir(exist_ok=True)
    with open(TARGET / "people.csv", "w", newline="", encoding="utf-8") as file:
        writer = csv.writer(file)
        writer.writerow(["name", "item_name"])
        writer.writerows((name, item) for name, item, *_ in PEOPLE)
    with tempfile.TemporaryDirectory() as folder:
        for index, (name, item, letter, photo_size, seconds) in enumerate(PEOPLE):
            shutil.copyfile(ART / "Items" / f"{name}_item.png", TARGET / f"{name}_item.png")
            (TARGET / f"{name}_letter.txt").write_text(letter, encoding="utf-8")
            if photo_size:
                photo(name, photo_size, index)
            if seconds:
                voice(name, seconds, folder)
            print(f"{name}: {item}, {len(letter.split())} words, photo {photo_size}, voice {seconds}")


if __name__ == "__main__":
    main()
