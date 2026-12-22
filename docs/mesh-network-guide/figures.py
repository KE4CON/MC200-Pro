"""Draws every picture in the 500 kHz Mesh Network Guide from the numbers in radio_math.py.

Run:  python figures.py     (needs matplotlib; only for redrawing, never for building the guide)
"""
import os

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402
from matplotlib.patches import FancyBboxPatch  # noqa: E402

import radio_math as M  # noqa: E402

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "images")
NAVY, BLUE, ORANGE, GRAY, INK, MUTED = "#1F3A5F", "#257de0", "#f47230", "#9AA7B8", "#222B38", "#64748B"
plt.rcParams.update({"font.family": ["Arial", "DejaVu Sans"], "font.size": 11, "text.color": INK,
                     "axes.edgecolor": "#CBD5E1", "axes.labelcolor": INK, "xtick.color": INK,
                     "ytick.color": INK, "axes.spines.top": False, "axes.spines.right": False})


def save(fig, name):
    fig.savefig(os.path.join(OUT, name), dpi=170, bbox_inches="tight", facecolor="white",
                metadata={"Software": None})
    plt.close(fig)


def band():
    rows = [("Philadelphia's first MeshCore 500 setting", 902.25, .5, GRAY),
            ("LoRaWAN sub-band 2 (busy sensor channels)", 904.6, 1.4, GRAY),
            ("Meshtastic Long Fast (default slot)", 906.875, .25, GRAY),
            ("Meshtastic Long Turbo", 908.75, .5, GRAY),
            ("Chicago-area MeshCore", 910.525, .0625, GRAY),
            ("Our backup: 912.6 MHz", 912.6, .5, BLUE),
            ("Our choice: 914.2 MHz", 914.2, .5, ORANGE)]
    fig, ax = plt.subplots(figsize=(8, 3.9))
    for i, (lab, f, w, c) in enumerate(rows):
        ax.barh(i, max(w, .09), left=f - max(w, .09) / 2, height=.55, color=c)
        left = f > 909
        ax.text(f - w / 2 - .15 if left else f + w / 2 + .15, i, lab, va="center",
                ha="right" if left else "left", fontweight="bold" if c != GRAY else "normal")
    ax.set_xlim(901.7, 915)
    ax.set_xticks(range(902, 916))
    ax.set_yticks([])
    ax.spines["left"].set_visible(False)
    ax.grid(axis="x", color="#E8EDF3")
    ax.set_axisbelow(True)
    ax.set_xlabel("Frequency (MHz)")
    save(fig, "110-band-map.png")


def hbars(labels, values, colors, xlabel, name, fmt):
    fig, ax = plt.subplots(figsize=(8, .55 * len(labels) + 1.1))
    y = list(range(len(labels)))[::-1]
    ax.barh(y, values, height=.55, color=colors)
    for yy, v in zip(y, values):
        ax.text(v + max(values) * .012, yy, fmt(v), va="center")
    ax.set_yticks(y, labels)
    ax.set_xlim(0, max(values) * 1.15)
    ax.grid(axis="x", color="#E8EDF3")
    ax.set_axisbelow(True)
    ax.tick_params(length=0)
    ax.set_xlabel(xlabel)
    save(fig, name)


def airtime():
    rows = [("Chicago: 62.5 kHz, spreading 7", 7, 62.5), ("500 kHz, spreading 9", 9, 500),
            ("500 kHz, spreading 10 (backup)", 10, 500), ("500 kHz, spreading 11 (our choice)", 11, 500),
            ("500 kHz, spreading 12", 12, 500)]
    n = M.channel_message_bytes(60)
    hbars([r[0] for r in rows], [M.time_on_air_ms(n, r[1], r[2]) / 1000 for r in rows],
          [ORANGE if r[1] == 11 else BLUE if r[1] == 10 else GRAY for r in rows],
          "Seconds on the air for one 60-letter channel message", "230-air-time.png", lambda v: f"{v:.2f} s")


def reach():
    cases = [("Handheld, in town", 1.5, "suburban"), ("Handheld, open farmland", 1.5, "open"),
             ("Rooftop station, in town", 9, "suburban"), ("Rooftop station, open farmland", 9, "open")]
    fig, ax = plt.subplots(figsize=(8, 4))
    for i, (lab, hm, env) in enumerate(cases[::-1]):
        for k, (mg, c) in enumerate(((30, GRAY), (20, ORANGE))):
            v = M.range_miles(30.48, hm, env, mg)
            if hm > 3 and env == "open":      # the lower Longley-Rice answer; see radio_math.py
                v = M.planned_range_miles(100, hm, env) if mg == 20 else min(v, M.LONGLEY_RICE_ROOFTOP_OPEN_NOISY_100FT)
            y = i + (k - .5) * .38
            ax.barh(y, v, height=.34, color=c, label=None if i else
                    ("Normal conditions" if mg == 20 else "Noisy air (10 dB worse)"))
            ax.text(v + .15, y, f"{v:.1f} mi", va="center", fontsize=10)
    ax.set_yticks(range(4), [c[0] for c in cases[::-1]])
    ax.tick_params(length=0)
    ax.set_xlim(0, 15)
    ax.grid(axis="x", color="#E8EDF3")
    ax.set_axisbelow(True)
    ax.set_xlabel("Estimated miles from a repeater antenna 100 ft up")
    h, lab = ax.get_legend_handles_labels()
    ax.legend(h[::-1], lab[::-1], frameon=False, loc="upper right")
    save(fig, "220-reach.png")


def sun():
    fig, ax = plt.subplots(figsize=(8, 3))
    months = "Jan Feb Mar Apr May Jun Jul Aug Sep Oct Nov Dec".split()
    vals = M.SUN_VERTICAL
    ax.bar(months, vals, width=.6, color=[ORANGE if v == min(vals) else GRAY for v in vals])
    for i, v in enumerate(vals):
        ax.text(i, v + .06, f"{v:.1f}", ha="center", fontsize=10)
    ax.set_yticks([])
    ax.spines["left"].set_visible(False)
    ax.tick_params(length=0)
    ax.set_ylabel("Hours of full sun a day")
    save(fig, "250-sun.png")


def box(ax, x, y, w, h, title, sub, color):
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle="round,pad=0.02,rounding_size=0.08",
                                fc=color, ec=NAVY, lw=1.4))
    dark = color == NAVY
    ax.text(x + w / 2, y + h * .64, title, ha="center", va="center", fontweight="bold",
            color="white" if dark else INK)
    ax.text(x + w / 2, y + h * .3, sub, ha="center", va="center", fontsize=9, color="white" if dark else MUTED)


def layout():
    fig, ax = plt.subplots(figsize=(8, 4.5))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 5.6)
    ax.axis("off")
    lines = [((2.3, 4.6), (4, 4.6)), ((6, 4.6), (7.7, 4.6)), ((1.25, 1.9), (4.6, 4.1)),
             ((3.75, 1.9), (4.9, 4.1)), ((6.25, 1.9), (5.2, 4.1)), ((8.75, 1.9), (8.75, 4.1))]
    for a, b in lines:
        ax.plot(*zip(a, b), color=GRAY, lw=2, zorder=0)
    box(ax, .3, 4.1, 2, 1, "Message board", "room server, stage 3", "#EAF0F6")
    box(ax, 4, 4.1, 2, 1, "Repeater 1", "high and central", NAVY)
    box(ax, 7.7, 4.1, 2, 1, "Repeater 2", "only if tests need it", "#EAF0F6")
    for x, t, s in ((.3, "EOC desk", "rooftop antenna"), (2.8, "MC-200 Pro", "field tablet"),
                    (5.3, "Field team", "handheld + phone"), (7.8, "Shelter", "window or roof")):
        box(ax, x, .9, 1.95, 1, t, s, "white")
    ax.text(5, .35, "Every radio: 914.2 MHz, 500 kHz, spreading 11, coding rate 5, 15 dBm",
            ha="center", color=INK)
    save(fig, "240-layout.png")


def gates():
    fig, ax = plt.subplots(figsize=(8, 3.6))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 4.2)
    ax.axis("off")
    g = [("Gate 1", "People agree"), ("Gate 2", "Two radios talk\non the bench"), ("Gate 3", "Quiet channel\npicked"),
         ("Gate 4", "Drive test\npasses"), ("Gate 5", "One repeater,\n30-day trial"), ("Gate 6", "EMA adopts it")]
    for i, (t, s) in enumerate(g):
        x, y = .3 + (i % 3) * 3.3, 2.5 if i < 3 else .4
        box(ax, x, y, 2.7, 1.35, t, s, "#EAF0F6")
        if i % 3 < 2:
            ax.annotate("", (x + 3.25, y + .68), (x + 2.75, y + .68), arrowprops={"arrowstyle": "->", "color": NAVY, "lw": 2})
    ax.plot([8.25, 8.25, 1.65], [2.45, 2.12, 2.12], color=NAVY, lw=2)
    ax.annotate("", (1.65, 1.8), (1.65, 2.13), arrowprops={"arrowstyle": "->", "color": NAVY, "lw": 2})
    save(fig, "290-gates.png")


if __name__ == "__main__":
    for draw in (band, airtime, reach, sun, layout, gates):
        draw()
    print("Pictures drawn in", OUT)
