#!/usr/bin/env python3
"""
Retake the guide pictures from the real MC-200 Command Center (KE4CON Engineering Standard,
DOCUMENTATION.md "Screenshots").

    python docs/screenshots/capture.py             # retake every AUTO picture
    python docs/screenshots/capture.py 01-start    # just the pictures made from these sources
    python docs/screenshots/capture.py --report    # list missing pictures and the owner's LIVE/PHOTO ones
    python docs/screenshots/capture.py --list      # write docs/internal/SCREENSHOT_SHOTLIST.md

The list of pictures is docs/internal/screenshots/shotlist.json (the one source). The program's
developer-only picture mode (`--screenshot <folder>`, src/MC200.App/Capture/Screenshots.cs) walks
every screen with practice data, a fixed clock and a throw-away data folder, and saves one PNG per
screen; this script copies each to the guide pictures that show it ("source" in the shot list).

LINUX ONLY (WSL on Windows works): the program runs with HOME, TMPDIR and the XDG folders pointed at
a throw-away folder created first, and from inside it, so a picture can never show your own
deployments. Windows and macOS do not allow that redirection for every program, so this refuses to
run there. Without a display it uses Xvfb (xvfb-run). Needs the .NET 10 SDK. Standard library only.
"""
import json
import os
import platform
import shutil
import subprocess
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
SHOTLIST = os.path.join(REPO, "docs", "internal", "screenshots", "shotlist.json")
SHOTLIST_MD = os.path.join(REPO, "docs", "internal", "SCREENSHOT_SHOTLIST.md")
APP = os.path.join(REPO, "src", "MC200.App", "MC200.App.csproj")
DLL = os.path.join(REPO, "src", "MC200.App", "bin", "Release", "net10.0", "MC200.dll")


def load():
    with open(SHOTLIST, encoding="utf-8") as f:
        return json.load(f)


def target(row):
    return os.path.join(REPO, "docs", row["guide"], *row["file"].split("/"))


def write_list(data):
    rows = sorted(data["shots"], key=lambda r: (r["kind"] == "AUTO", r["guide"], r["file"]))
    lines = ["# Screenshot shot list", "",
             "*Generated from docs/internal/screenshots/shotlist.json by `python docs/screenshots/capture.py --list`"
             " — do not edit by hand.*", "",
             "The owner's LIVE and PHOTO pictures come first; AUTO pictures are retaken by `capture.py`.", "",
             "| Kind | Guide | File | Shows | Used by |", "|---|---|---|---|---|"]
    for r in rows:
        mark = "" if os.path.isfile(target(r)) else " (missing)"
        lines.append(f"| {r['kind']} | {r['guide']} | {r['file']}{mark} | {r['shows']} | {r['used_by']} |")
    with open(SHOTLIST_MD, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    print("wrote", os.path.relpath(SHOTLIST_MD, REPO))


def report(data):
    missing = [r for r in data["shots"] if not os.path.isfile(target(r))]
    owner = [r for r in data["shots"] if r["kind"] != "AUTO"]
    print(f"{len(data['shots'])} pictures; {len(missing)} missing; {len(owner)} for the owner (LIVE/PHOTO).")
    for r in missing:
        print("  missing:", r["kind"], r["guide"], r["file"])
    for r in owner:
        print("  owner:  ", r["kind"], r["guide"], r["file"], "-", r["shows"])


def require_linux():
    if platform.system() != "Linux":
        sys.exit("capture.py runs on Linux only (WSL on Windows works), so that the program is fully cut off "
                 "from your own deployments. See the comment at the top of this file.")


def capture(wanted):
    require_linux()
    data = load()
    rows = [r for r in data["shots"] if r["kind"] == "AUTO" and (not wanted or r["source"][:-4] in wanted)]
    if not rows:
        sys.exit("No AUTO pictures match.")
    subprocess.run(["dotnet", "build", APP, "-c", "Release", "-nologo", "-v", "quiet"], check=True)
    home = tempfile.mkdtemp(prefix="mc200-capture-home-")
    try:
        for sub in (".config", os.path.join(".local", "share"), ".cache", "tmp"):
            os.makedirs(os.path.join(home, sub), exist_ok=True)
        out = os.path.join(home, "shots")
        env = dict(os.environ, HOME=home, TMPDIR=os.path.join(home, "tmp"),
                   XDG_CONFIG_HOME=os.path.join(home, ".config"),
                   XDG_DATA_HOME=os.path.join(home, ".local", "share"),
                   XDG_CACHE_HOME=os.path.join(home, ".cache"), DOTNET_CLI_TELEMETRY_OPTOUT="1")
        cmd = ["dotnet", DLL, "--screenshot", out]
        if not os.environ.get("DISPLAY") and not os.environ.get("WAYLAND_DISPLAY"):
            cmd = ["xvfb-run", "-a", "-s", "-screen 0 1920x1080x24"] + cmd
        subprocess.run(cmd, cwd=home, env=env, check=True, timeout=300)
        log = open(os.path.join(out, "_log.txt"), encoding="utf-8").read()
        if "DONE OK" not in log:
            sys.exit("The picture mode did not finish:\n" + log)
        for r in rows:
            src = os.path.join(out, r["source"])
            if not os.path.isfile(src):
                sys.exit(f"The program made no {r['source']} (shot list row {r['file']}).")
            os.makedirs(os.path.dirname(target(r)), exist_ok=True)
            shutil.copyfile(src, target(r))
            print("retook", r["guide"], r["file"])
    finally:
        shutil.rmtree(home, ignore_errors=True)
    write_list(data)


if __name__ == "__main__":
    args = sys.argv[1:]
    if "--list" in args:
        write_list(load())
    elif "--report" in args:
        report(load())
    else:
        capture(set(args))
