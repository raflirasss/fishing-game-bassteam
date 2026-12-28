"""Rebuilds every generated placeholder in Assets/BassTeam/Art, Audio/Sfx and Fonts.

Safe to run at any time: files that were replaced by hand are kept.
To get a placeholder back, delete the file and run this again.
Usage: python tools/make_all.py
"""
import make_bass
import make_fishing
import make_font
import make_icon
import make_items
import make_sfx
import make_ui
import make_vfx

if __name__ == "__main__":
    make_font.main()
    make_bass.main()
    make_fishing.main()
    make_ui.main()
    make_items.main()
    make_icon.main()
    make_vfx.main()
    make_sfx.main()
