"""The arithmetic behind the 500 kHz Mesh Network Guide. Standard library only.

Sources: Semtech SX1261/2 data sheet rev 1.2 (time on air, sensitivity table 3-8, demodulator limits
table 6-1); MeshCore source and docs/payloads.md, 2026-12-22 (preamble, message sizes); Hata's 1980
fit to Okumura's measurements (path loss; valid 150-1500 MHz, 30-200 m base, 1-10 m mobile, 1-20 km);
NASA POWER climatology 2001-2025 at 41.9 N, 87.7 W (sunlight).
Results are estimates. Only the field test in the guide can prove a range.
"""
import math

FREQ_MHZ = 914.2
TX_DBM = 15.0
REPEATER_GAIN_DBI = 3.0      # the gain in the posted RAK4630 test-report table
CABLE_LOSS_DB = 1.0          # assumed
SENSITIVITY_DBM = -126.5     # -129 at spreading 12 / 500 kHz (data sheet) less 2.5 dB for spreading 11
SNR_LIMIT_DB = {7: -7.5, 8: -10, 9: -12.5, 10: -15, 11: -17.5, 12: -20}
SUN_VERTICAL = [2.4545, 2.9755, 2.9801, 2.7019, 2.3866, 2.399, 2.5469, 2.783, 3.2654, 3.1236, 2.7869, 2.2858]


def preamble_symbols(sf):
    """MeshCore RadioLibWrappers.h: 32 symbols at spreading 8 and below, else 16."""
    return 32 if sf <= 8 else 16


def time_on_air_ms(size, sf, bw_khz, cr=5, preamble=None):
    symbol = 2 ** sf / bw_khz
    low_rate = 1 if symbol >= 16.38 else 0
    blocks = max(math.ceil((8 * size - 4 * sf + 28 + 16) / (4 * (sf - 2 * low_rate))), 0)
    return ((preamble or preamble_symbols(sf)) + 4.25 + 8 + blocks * cr) * symbol


def time_on_air_by_counting_ms(size, sf, bw_khz, cr=5, preamble=None):
    """The same answer reached another way: fill code blocks one at a time."""
    per_block = sf - 2 if 2 ** sf / bw_khz >= 16.38 else sf      # slow symbols carry two bits fewer
    left, blocks = 2 * size + 9 - (sf - 2), 0
    while left > 0:
        left, blocks = left - per_block, blocks + 1
    return ((preamble or preamble_symbols(sf)) + 4.25 + 8 + blocks * cr) * 2 ** sf / bw_khz


def channel_message_bytes(letters, path_bytes=0):
    """header + path length + path + channel hash + check + 16-byte cipher blocks (time, flags, text)."""
    return 2 + path_bytes + 3 + 16 * math.ceil((5 + letters) / 16)


def theory_sensitivity_dbm(sf, bw_khz, noise_figure=6):
    return -174 + 10 * math.log10(bw_khz * 1000) + noise_figure + SNR_LIMIT_DB[sf]


def hata_loss_db(km, base_m, mobile_m, env):
    f = math.log10(FREQ_MHZ)
    a = (1.1 * f - .7) * mobile_m - (1.56 * f - .8)
    loss = 69.55 + 26.16 * f - 13.82 * math.log10(base_m) - a + (44.9 - 6.55 * math.log10(base_m)) * math.log10(km)
    if env == "suburban":
        return loss - 2 * math.log10(FREQ_MHZ / 28) ** 2 - 5.4
    if env == "open":
        return loss - 4.78 * f ** 2 + 18.33 * f - 40.94
    return loss


def range_miles(base_m, mobile_m, env, margin_db, tx_dbm=TX_DBM, sensitivity=SENSITIVITY_DBM):
    """Distance where the average signal still beats the receiver's limit by margin_db."""
    station_gain = 2.0 if mobile_m > 3 else 0.0     # rooftop antenna less cable, versus a handheld
    allowed = tx_dbm + REPEATER_GAIN_DBI - CABLE_LOSS_DB + station_gain - sensitivity - margin_db
    low, high = .05, 200.0
    for _ in range(60):
        mid = math.sqrt(low * high)
        low, high = (mid, high) if hata_loss_db(mid, base_m, mobile_m, env) < allowed else (low, mid)
    return low / 1.609344


def horizon_miles(a_m, b_m):
    return 4.12 * (math.sqrt(a_m) + math.sqrt(b_m)) / 1.609344


def free_space_loss_db(miles):
    return 32.45 + 20 * math.log10(miles * 1.609344) + 20 * math.log10(FREQ_MHZ)


def _at_least(k, n, p):
    return sum(math.comb(n, i) * p ** i * (1 - p) ** (n - i) for i in range(k, n + 1))


def likely_delivery_range(received, sent, confidence=.95):
    """Exact (Clopper-Pearson) interval for the true delivery rate, in percent; never falsely narrow."""
    tail = (1 - confidence) / 2

    def solve(k, target):
        low, high = 0.0, 1.0
        for _ in range(60):
            mid = (low + high) / 2
            low, high = (mid, high) if _at_least(k, sent, mid) < target else (low, mid)
        return low
    low = 0.0 if received == 0 else solve(received, tail)
    high = 1.0 if received == sent else solve(received + 1, 1 - tail)
    return round(100 * low), round(100 * high)


def pass_chance(true_rate, needed=18, sent=20):
    """How often a path with this true delivery rate passes the drive test in one direction."""
    return _at_least(needed, sent, true_rate)


# Okumura-Hata overstates long open paths. For the rooftop station in open farmland the guide uses the
# lower Longley-Rice answer (itmlogic, area mode, 914.2 MHz, vertical, average ground, 10 m roughness,
# 50 % of places and times, same power budget and 20 dB cushion), run 2026-12-22.
LONGLEY_RICE_ROOFTOP_OPEN_MILES = {100: 11.3, 150: 12.9, 200: 14.1}
LONGLEY_RICE_ROOFTOP_OPEN_NOISY_100FT = 7.1


def egli_range_miles(base_m, mobile_m, margin_db=20):
    """A third method (J. Egli, 1957), as a cross-check on the other two."""
    gain = 2.0 if mobile_m > 3 else 0.0
    allowed = TX_DBM + REPEATER_GAIN_DBI - CABLE_LOSS_DB + gain - SENSITIVITY_DBM - margin_db
    fixed = 20 * math.log10(FREQ_MHZ) - 20 * math.log10(base_m) + 76.3 - 10 * math.log10(mobile_m)
    return 10 ** ((allowed - fixed) / 40) / 1.609344


def planned_range_miles(base_ft, mobile_m, env):
    """The number printed in the guide: Okumura-Hata, held down to Longley-Rice where that is lower."""
    miles = range_miles(base_ft * .3048, mobile_m, env, 20)
    if env == "open" and mobile_m > 3:
        return min(miles, LONGLEY_RICE_ROOFTOP_OPEN_MILES[base_ft])
    return miles


# Portable repeater to a handheld at 5 ft: Longley-Rice (as above, both ends sited at random; "town" adds
# 15 dB), run 2026-12-22. Feet: (town, open) in miles. The guide prints these beside Egli's answer.
LONGLEY_RICE_PORTABLE_MILES = {10: (.47, 1.4), 20: (.62, 2.02), 30: (.78, 2.64), 40: (1.09, 3.11)}


def portable_range_miles(feet):
    """((town low, high), (open low, high)) from the two methods."""
    egli = egli_range_miles(feet * .3048, 1.5)
    return tuple(tuple(sorted((v, egli))) for v in LONGLEY_RICE_PORTABLE_MILES[feet])


def exposure_percent_of_public_limit(cm=20):
    """Far-field power density, nonstop sending, against 47 CFR 1.1310's public limit (MHz / 1500 mW/cm2)."""
    density = 10 ** ((TX_DBM + REPEATER_GAIN_DBI) / 10) / (4 * math.pi * cm ** 2)
    return 100 * density / (FREQ_MHZ / 1500)
