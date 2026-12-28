"""Rebuilds every generated placeholder. This overwrites files in Assets/BassTeam/Art.

Once final art is in place, run only the script for the group you still need.
Usage: python tools/make_all.py
"""
import make_bass
import make_fishing
import make_font
import make_items
import make_ui

if __name__ == "__main__":
    make_font.main()
    make_bass.main()
    make_fishing.main()
    make_ui.main()
    make_items.main()
