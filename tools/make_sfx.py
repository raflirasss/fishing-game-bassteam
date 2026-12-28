"""Synthesizes the 8-bit sound effects as 44.1 kHz mono WAV files.

Final sounds can simply overwrite the files, the names stay the same. Replaced files are kept.
Usage: python tools/make_sfx.py
"""
import io
import math
import random
import wave
from array import array

from pixel import ROOT, write

TARGET = ROOT / "Assets" / "BassTeam" / "Audio" / "Sfx"
RATE = 44100
NOTES = {name: i for i, name in enumerate("C C# D D# E F F# G G# A A# B".split())}


def pitch(note):
    """'A4' -> 440.0"""
    return 440.0 * 2 ** ((NOTES[note[:-1]] - 9) / 12 + int(note[-1]) - 4)


def silence(seconds):
    return [0.0] * int(seconds * RATE)


def envelope(t, length, attack, release):
    return min(1.0, t / attack if attack else 1.0, max(0.0, (length - t) / release))


def tone(out, start, length, freq, volume=1.0, shape="pulse", duty=0.25, to=None, attack=0.004, release=None):
    """Adds a pulse or stepped triangle wave. `to` slides the pitch."""
    release = release or length * 0.6
    first, count, phase = int(start * RATE), int(length * RATE), 0.0
    for i in range(min(count, len(out) - first)):
        t = i / RATE
        now = freq if to is None else freq * (to / freq) ** (t / length)
        phase = (phase + now / RATE) % 1.0
        if shape == "pulse":
            value = 1.0 if phase < duty else -1.0
        else:
            value = round((4 * abs(phase - 0.5) - 1) * 7.5) / 7.5
        out[first + i] += value * volume * envelope(t, length, attack, release)


def noise(out, start, length, low, high, volume=1.0, attack=0.004, release=None, seed=1):
    """Adds filtered noise. The filter slides from `low` to `high` Hz."""
    rng = random.Random(seed)
    release = release or length * 0.8
    first, count, smooth, slow = int(start * RATE), int(length * RATE), 0.0, 0.0
    held = 0.0
    for i in range(min(count, len(out) - first)):
        t = i / RATE
        if i % 3 == 0:  # A lower sample rate keeps the crunchy 8-bit sound.
            held = rng.uniform(-1, 1)
        cutoff = low * (high / low) ** (t / length)
        smooth += (held - smooth) * (1 - math.exp(-2 * math.pi * cutoff / RATE))
        slow += (smooth - slow) * (1 - math.exp(-2 * math.pi * cutoff * 0.2 / RATE))
        out[first + i] += (smooth - slow) * 2 * volume * envelope(t, length, attack, release)


def cast():
    out = silence(0.42)
    noise(out, 0, 0.4, 500, 3800, 1.0, attack=0.12, release=0.2)
    tone(out, 0.02, 0.34, 220, 0.18, "triangle", to=720, attack=0.05)
    return out


def splash():
    out = silence(0.6)
    noise(out, 0, 0.5, 4200, 500, 1.0, attack=0.002, release=0.48, seed=2)
    for start, freq in ((0.1, 420), (0.2, 560), (0.31, 700)):
        tone(out, start, 0.09, freq, 0.25, "triangle", to=freq * 1.7)
    return out


def bar_appear():
    out = silence(0.24)
    tone(out, 0, 0.09, pitch("E5"), 0.6)
    tone(out, 0.08, 0.16, pitch("A5"), 0.6)
    return out


def hit():
    out = silence(0.4)
    tone(out, 0, 0.07, pitch("B5"), 0.7, duty=0.5)
    tone(out, 0.07, 0.32, pitch("E6"), 0.7, duty=0.5, release=0.28)
    return out


def reel():
    out = silence(0.5)
    for i in range(9):
        noise(out, i * 0.054, 0.022, 2600, 1800, 1.2, attack=0.001, seed=i)
        tone(out, i * 0.054, 0.035, 300 + i * 45, 0.35, duty=0.5)
    return out


def miss():
    out = silence(0.2)
    tone(out, 0, 0.18, 200, 0.8, "triangle", to=120, attack=0.006)
    return out


def lost():
    out = silence(0.75)
    for i, note in enumerate(("G4", "E4", "C4")):
        tone(out, i * 0.15, 0.24, pitch(note), 0.8, "triangle", attack=0.01)
    noise(out, 0.46, 0.24, 1800, 400, 0.5, seed=5)
    return out


def catch():
    out = silence(1.05)
    for i, note in enumerate(("G4", "C5", "E5", "G5")):
        tone(out, i * 0.09, 0.12, pitch(note), 0.5)
    for note, duty, volume in (("C6", 0.25, 0.5), ("G5", 0.5, 0.3), ("E5", 0.5, 0.25)):
        tone(out, 0.36, 0.66, pitch(note), volume, duty=duty, release=0.5)
    tone(out, 0, 0.34, pitch("C3"), 0.7, "triangle")
    tone(out, 0.36, 0.66, pitch("C3"), 0.7, "triangle", release=0.5)
    return out


def page():
    out = silence(0.24)
    noise(out, 0, 0.1, 1800, 4200, 0.8, attack=0.03, seed=7)
    noise(out, 0.09, 0.13, 4800, 1500, 1.0, attack=0.01, seed=8)
    return out


def click():
    out = silence(0.06)
    tone(out, 0, 0.05, 900, 0.8, duty=0.5, to=620, attack=0.001)
    return out


def finale():
    out = silence(3.4)
    melody = (("C5", 0, .16), ("C5", .18, .1), ("C5", .3, .16), ("E5", .48, .3), ("D5", .8, .16), ("E5", .98, .16),
              ("F5", 1.16, .16), ("G5", 1.34, .44), ("E5", 1.8, .16), ("G5", 1.98, .16), ("C6", 2.16, 1.2))
    harmony = (("G4", 0, .3), ("G4", .3, .16), ("C5", .48, .3), ("B4", .8, .34), ("D5", 1.16, .16), ("E5", 1.34, .44),
               ("C5", 1.8, .34), ("G5", 2.16, 1.2), ("E5", 2.16, 1.2))
    bass = (("C3", 0, .46), ("C3", .48, .3), ("G3", .8, .34), ("D3", 1.16, .16), ("C3", 1.34, .44), ("G3", 1.8, .34),
            ("C3", 2.16, 1.2))
    for note, start, length in melody:
        tone(out, start, length, pitch(note), 0.5, duty=0.25)
    for note, start, length in harmony:
        tone(out, start, length, pitch(note), 0.22, duty=0.5)
    for note, start, length in bass:
        tone(out, start, length, pitch(note), 0.6, "triangle")
    return out


def water_loop():
    """Soft waves. The end is blended into the start, so the loop has no seam."""
    seconds, blend = 6.0, 1.0
    raw = silence(seconds + blend)
    noise(raw, 0, seconds + blend, 700, 700, 1.0, attack=0.0, release=0.0001, seed=11)
    count, fade = int(seconds * RATE), int(blend * RATE)
    out = []
    for i in range(count):
        value = raw[i]
        if i < fade:
            mix = i / fade
            value = raw[i] * math.sqrt(mix) + raw[count + i] * math.sqrt(1 - mix)
        wave_shape = 0.6 + 0.28 * math.sin(2 * math.pi * i / count * 2) + 0.12 * math.sin(2 * math.pi * i / count * 5)
        out.append(value * wave_shape)
    return out


# Loudness of the busiest part in dB, so nothing sticks out.
SOUNDS = {
    "cast": (cast, -23), "splash": (splash, -21), "bar_appear": (bar_appear, -23), "hit": (hit, -20),
    "reel": (reel, -23), "miss": (miss, -25), "lost": (lost, -23), "catch": (catch, -18), "page": (page, -25),
    "click": (click, -26), "finale": (finale, -18), "water_loop": (water_loop, -36),
}


def loudness(samples):
    window = min(len(samples), int(0.1 * RATE))
    return max(math.sqrt(sum(s * s for s in samples[i:i + window]) / window)
               for i in range(0, len(samples) - window + 1, max(1, window // 2)))


def main():
    print("Sound effects")
    for name, (build, level) in SOUNDS.items():
        samples = build()
        gain = 10 ** (level / 20) / loudness(samples)
        gain = min(gain, 0.89 / max(abs(s) for s in samples))
        data = array("h", (round(s * gain * 32767) for s in samples))
        file = io.BytesIO()
        with wave.open(file, "wb") as out:
            out.setnchannels(1)
            out.setsampwidth(2)
            out.setframerate(RATE)
            out.writeframes(data.tobytes())
        write(TARGET / f"{name}.wav", file.getvalue(),
              f"{len(samples) / RATE:.2f} s, peak {max(map(abs, data)) / 32767:.2f}, "
              f"level {20 * math.log10(loudness(samples) * gain):.1f} dB, first/last {data[0]}/{data[-1]}")


if __name__ == "__main__":
    main()
