"""
Draws the app's toolbar icons as SVG, once per colour they are shown in.

One line weight, one corner radius, one 24-unit grid: a row of them reads as a set, which emoji
never did — they changed with every phone's font and sat at different sizes and weights. Each icon
comes out in the ink of the light theme, the ink of the dark one, and the two "on accent" colours
for the filled play button and the amber of the play control in the reader, because a MAUI image is rasterised at build time and cannot be recoloured
per theme afterwards. Run from the repository root:  python tools/icons/make_icons.py
"""
import os

OUT = os.path.join("src", "AudioBookReader.App", "Resources", "Images")

COLOURS = {
    "": "#241F1A",        # Ink
    "_dk": "#E9E4DA",     # InkDark
    "_acc": "#FFFDF8",    # OnAccent
    "_acc_dk": "#1A1509", # OnAccentDark
    "_amb": "#B26A00",    # Accent
    "_amb_dk": "#E8A945", # AccentDark
}

# Stroke unless marked filled. Paths in a 24x24 box with a 2-unit margin.
ICONS = {
    "close": '<path d="M6.5 6.5l11 11M17.5 6.5l-11 11"/>',
    "menu": '<path d="M4 7h16M4 12h16M4 17h16"/>',
    "chapters": '<path d="M9 7h11M9 12h11M9 17h11M4.5 7h.01M4.5 12h.01M4.5 17h.01"/>',
    "bookmark": '<path d="M7 4h10a1 1 0 0 1 1 1v15l-6-4.2L6 20V5a1 1 0 0 1 1-1z"/>',
    "headphones": '<path d="M4 15v-3a8 8 0 0 1 16 0v3"/>'
                  '<path d="M4 14h2.5A1.5 1.5 0 0 1 8 15.5v3A1.5 1.5 0 0 1 6.5 20H5a1 1 0 0 1-1-1z"/>'
                  '<path d="M20 14h-2.5a1.5 1.5 0 0 0-1.5 1.5v3a1.5 1.5 0 0 0 1.5 1.5H19a1 1 0 0 0 1-1z"/>',
    "book": '<path d="M12 6.8C10 5.2 7 4.6 3.5 5v13c3.5-.4 6.5.2 8.5 1.8 2-1.6 5-2.2 8.5-1.8V5C17 4.6 14 5.2 12 6.8z"/>'
            '<path d="M12 6.8v13"/>',
    "cloud": '<path d="M7.2 18.5h10.3a4 4 0 0 0 .5-7.97A6 6 0 0 0 6.5 9.3a4.6 4.6 0 0 0 .7 9.2z"/>',
    "crown": '<path d="M4.5 19h15M5.5 16 4 7.5l4.8 3.7L12 5l3.2 6.2L20 7.5 18.5 16z"/>',
    "refresh": '<path d="M19.5 10.5A7.7 7.7 0 0 0 6 7.2L4.5 9"/><path d="M4.5 4.5V9H9"/>'
               '<path d="M4.5 13.5A7.7 7.7 0 0 0 18 16.8l1.5-1.8"/><path d="M19.5 19.5V15H15"/>',
    "timer": '<circle cx="12" cy="13.5" r="7"/><path d="M12 10v3.5l2.4 1.8M9.5 3h5"/>',
    "back10": '<path d="M5.2 9.2A7.5 7.5 0 1 1 4.5 12.5"/><path d="M4.6 5.6l.6 3.6 3.6-.6"/>'
              '<path d="M10.2 10.6v4.8"/><rect x="12.5" y="10.6" width="2.8" height="4.8" rx="1.4"/>',
    "forward10": '<path d="M18.8 9.2A7.5 7.5 0 1 0 19.5 12.5"/><path d="M19.4 5.6l-.6 3.6-3.6-.6"/>'
                 '<path d="M9.4 10.6v4.8"/><rect x="11.7" y="10.6" width="2.8" height="4.8" rx="1.4"/>',
    "theme": '<path d="M3.5 18.5 8.2 6h.6l4.7 12.5M5.3 14h6.4"/><circle cx="17.6" cy="15.6" r="2.9"/><path d="M20.5 12.4v6.1"/>',
    "play": ('fill', '<path d="M8 5.2c0-.8.9-1.3 1.6-.9l10 6.4c.6.4.6 1.3 0 1.7l-10 6.4c-.7.4-1.6-.1-1.6-.9z"/>'),
    "pause": ('fill', '<rect x="6.5" y="5" width="4" height="14" rx="1.2"/><rect x="13.5" y="5" width="4" height="14" rx="1.2"/>'),
    "folder": '<path d="M3.5 7.5A1.5 1.5 0 0 1 5 6h4.2l2 2.5H19a1.5 1.5 0 0 1 1.5 1.5v7.5A1.5 1.5 0 0 1 19 19H5a1.5 1.5 0 0 1-1.5-1.5z"/>',
    "lock": '<rect x="5" y="10.5" width="14" height="9.5" rx="2"/><path d="M8.5 10.5V8a3.5 3.5 0 0 1 7 0v2.5"/>',
    "check": '<path d="M5 12.5l4.3 4.3L19 7.2"/>',
    "search": '<circle cx="10.8" cy="10.8" r="6.3"/><path d="M15.5 15.5 20 20"/>',
    "chevron_down": '<path d="M6.5 9.5 12 15l5.5-5.5"/>',
    "chevron_up": '<path d="M6.5 14.5 12 9l5.5 5.5"/>',
    "page": '<path d="M7 3.5h7l4 4v12a1 1 0 0 1-1 1H7a1 1 0 0 1-1-1v-15a1 1 0 0 1 1-1z"/><path d="M13.5 3.5V8H18M9 12h6M9 15.5h6"/>',
    "more": ('fill', '<circle cx="5.5" cy="12" r="1.7"/><circle cx="12" cy="12" r="1.7"/><circle cx="18.5" cy="12" r="1.7"/>'),
}

def svg(body, colour, filled):
    paint = f'fill="{colour}" stroke="none"' if filled else \
        f'fill="none" stroke="{colour}" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"'
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24">'
            f'<g {paint}>{body}</g></svg>\n')

for name, spec in ICONS.items():
    filled, body = (True, spec[1]) if isinstance(spec, tuple) else (False, spec)
    for suffix, colour in COLOURS.items():
        # The on-accent colours are only wanted where an icon sits on the filled button.
        if suffix.startswith("_acc") and name not in ("play", "pause"):
            continue
        if suffix.startswith("_amb") and name not in ("play", "pause", "check"):
            continue
        with open(os.path.join(OUT, f"ic_{name}{suffix}.svg"), "w", encoding="utf-8") as f:
            f.write(svg(body, colour, filled))

print(f"{len(ICONS)} icons written to {OUT}")
