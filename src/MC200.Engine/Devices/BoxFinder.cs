// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;

namespace MC200.Engine.Devices;

/// <summary>What the Detected line says for one radio place (D35).</summary>
public enum BoxOutcome
{
    /// <summary>Not looked for: this is not the tablet, or the list could not be read.</summary>
    NotChecked,

    /// <summary>No setup is in this place.</summary>
    NoSetup,

    /// <summary>The box is inside the tablet (DigiRig Zero); it is checked by its own test, not here.</summary>
    BuiltIn,

    /// <summary>The marked socket has not been taught to this tablet yet, so it cannot be told which socket is which.</summary>
    SocketNotTaught,

    /// <summary>A sound card is in this place's marked socket.</summary>
    Found,

    /// <summary>Nothing is in this place's socket, but a sound card is plugged in elsewhere.</summary>
    InAnotherSocket,

    /// <summary>No sound card in this place's socket and none elsewhere.</summary>
    Missing,
}

/// <summary>The Detected line for one place: the outcome, the words for the card, and what to check when the box is not found.</summary>
public sealed record BoxCheck(BoxOutcome Outcome, string Words, IReadOnlyList<string> WhatToCheck, IReadOnlyList<UsbItem> InSocket)
{
    public bool IsFound => Outcome == BoxOutcome.Found;
}

/// <summary>The result of teaching a marked socket: the ports learned, or why nothing was learned.</summary>
public sealed record SocketLesson(IReadOnlyList<string> Ports, string? Problem)
{
    public bool IsLearned => Problem is null;
}

/// <summary>
/// Says whether a place's box is plugged into its marked socket (D35). Look-alike boxes cannot be told apart by name,
/// so the tablet goes by the socket, and every box carries the radio's audio, so the box counts as found when a USB
/// sound card is in that socket. The box's own words (maker, product) are shown as reported; no box is named from a
/// list of codes copied from the web (P2). What each of Jim's boxes reports is read on the tablet in S2c-3.
/// </summary>
public static class BoxFinder
{
    public const string NothingInPlace = "Detected: no setup in this place.";
    public const string BuiltInWords = "Detected: built into the tablet; checked by its own test.";
    /// <summary>The words when the marked socket of a place has not been taught yet.</summary>
    public static string NotTaughtWords(string place) => $"Detected: cannot tell yet. The marked {place} socket has not been set up on this tablet.";

    /// <summary>Teaching asks for one box at a time, so a change in more places than one box is refused.</summary>
    public const string NothingNew = "No new sound card appeared. Plug the box into the marked socket, wait a moment and try again.";

    public const string TooMany = "More than one new device appeared. Unplug everything except the one box, then try again.";

    /// <summary>
    /// What the card's Detected line says. A sound card in the other radio's marked socket counts as that radio's box
    /// when that place has a setup (<paramref name="otherPlaceInUse"/>), so it is not reported as this radio's.
    /// </summary>
    public static BoxCheck Check(RadioSlot slot, RadioSetup? setup, UsbListing listing, IReadOnlyList<string> socketPorts, IReadOnlyList<string> otherSocketPorts, bool otherPlaceInUse = false)
    {
        ArgumentNullException.ThrowIfNull(listing);
        ArgumentNullException.ThrowIfNull(socketPorts);
        ArgumentNullException.ThrowIfNull(otherSocketPorts);
        var place = PlaceName(slot);
        if (setup is null)
        {
            return new BoxCheck(BoxOutcome.NoSetup, NothingInPlace, [], []);
        }

        if (setup.Interface.Kind == InterfaceKind.DigiRigZero)
        {
            return new BoxCheck(BoxOutcome.BuiltIn, BuiltInWords, [], []);
        }

        if (listing.Problem is { } problem)
        {
            return new BoxCheck(BoxOutcome.NotChecked, "Detected: not checked. " + problem, [], []);
        }

        if (socketPorts.Count == 0)
        {
            return new BoxCheck(BoxOutcome.SocketNotTaught, NotTaughtWords(place), [], []);
        }

        var inSocket = listing.Items.Where(i => socketPorts.Any(i.IsIn)).ToList();
        var box = setup.Interface.DisplayName;
        if (inSocket.FirstOrDefault(i => i.Function == UsbFunction.SoundCard) is { } card)
        {
            var serial = inSocket.Any(i => i.Function == UsbFunction.SerialPort) ? ", with a serial port" : "";
            return new BoxCheck(BoxOutcome.Found, $"Detected: a sound card is in the {place} socket ({card.Description}{serial}).", [], inSocket);
        }

        var elsewhere = listing.Items
            .Where(i => i.Function == UsbFunction.SoundCard && !socketPorts.Any(i.IsIn) && !(otherPlaceInUse && otherSocketPorts.Any(i.IsIn)))
            .ToList();
        var checks = WhatToCheck(setup, place);
        if (elsewhere.Count > 0)
        {
            var where = elsewhere.Any(i => otherSocketPorts.Any(i.IsIn)) ? $"the {PlaceName(Other(slot))} socket" : "another socket";
            return new BoxCheck(
                BoxOutcome.InAnotherSocket,
                $"Detected: nothing in the {place} socket. A sound card is plugged into {where}.",
                [$"If it is this radio's box, move it to the {place} socket.", .. checks],
                inSocket);
        }

        return new BoxCheck(BoxOutcome.Missing, $"Detected: {box} not found in the {place} socket.", checks, inSocket);
    }

    /// <summary>
    /// Learns which ports are the marked socket, from what is plugged in before and after the operator plugs one box
    /// into it. A box with a hub inside shows several devices; the socket is the port they share ("1-1.3.1" and
    /// "1-1.3.2" are in "1-1.3"). The same socket can show under two bus numbers (USB 2 and USB 3 boxes), so the
    /// lesson adds to the ports already known for that socket.
    /// </summary>
    public static SocketLesson Teach(UsbListing before, UsbListing after, IReadOnlyList<string> knownPorts)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        ArgumentNullException.ThrowIfNull(knownPorts);
        if (after.Problem is { } problem)
        {
            return new SocketLesson(knownPorts, problem);
        }

        var old = before.Items.Select(i => (i.Function, i.Name, i.Port)).ToHashSet();
        var appeared = after.Items.Where(i => !old.Contains((i.Function, i.Name, i.Port))).ToList();
        if (!appeared.Any(i => i.Function == UsbFunction.SoundCard))
        {
            return new SocketLesson(knownPorts, NothingNew);
        }

        var port = SharedPort(appeared.Select(i => i.Port).Distinct(StringComparer.Ordinal).ToList());
        if (port is null)
        {
            return new SocketLesson(knownPorts, TooMany);
        }

        return new SocketLesson([.. knownPorts.Where(p => !p.Equals(port, StringComparison.Ordinal)), port], null);
    }

    /// <summary>The longest port that holds every new device, when they are all behind one socket; null when they are not.</summary>
    internal static string? SharedPort(IReadOnlyList<string> ports)
    {
        if (ports.Count == 0)
        {
            return null;
        }

        var parts = ports[0].Split('-', 2);
        if (parts.Length != 2)
        {
            return null;
        }

        var bus = parts[0];
        var path = parts[1].Split('.').ToList();
        foreach (var port in ports.Skip(1))
        {
            var other = port.Split('-', 2);
            if (other.Length != 2 || other[0] != bus)
            {
                return null;
            }

            var steps = other[1].Split('.');
            var same = 0;
            while (same < path.Count && same < steps.Length && path[same] == steps[same])
            {
                same++;
            }

            path = path.Take(same).ToList();
        }

        // Every box hangs off some socket: an empty shared path means the devices are on different sockets.
        return path.Count == 0 ? null : $"{bus}-{string.Join('.', path)}";
    }

    /// <summary>What the sound card in the socket says about itself (and whether a serial port came with it), or null if none is there.</summary>
    public static BoxSeen? SeenIn(UsbListing listing, IReadOnlyList<string> socketPorts)
    {
        ArgumentNullException.ThrowIfNull(listing);
        ArgumentNullException.ThrowIfNull(socketPorts);
        if (listing.Problem is not null || socketPorts.Count == 0)
        {
            return null;
        }

        var inSocket = listing.Items.Where(i => socketPorts.Any(i.IsIn)).ToList();
        return inSocket.FirstOrDefault(i => i.Function == UsbFunction.SoundCard) is { } card
            ? new BoxSeen(card.VendorId, card.ProductId, card.Maker, card.Product, inSocket.Any(i => i.Function == UsbFunction.SerialPort))
            : null;
    }

    /// <summary>
    /// The saved setups to offer when a box that says <paramref name="seen"/> is plugged into the socket of
    /// <paramref name="slot"/> (D35): those whose box was seen saying the same, not already in that place. None when
    /// the setup already there has a box like it. The operator chooses; nothing switches on its own.
    /// </summary>
    public static IReadOnlyList<RadioSetup> SetupsToOffer(RadioLibrary library, RadioSlot slot, BoxSeen seen)
    {
        ArgumentNullException.ThrowIfNull(library);
        ArgumentNullException.ThrowIfNull(seen);
        var current = library.InSlot(slot) is { } id ? library.Find(id) : null;
        if (current?.Seen is { } there && there.IsSameKindAs(seen))
        {
            return [];
        }

        return [.. library.Setups.Where(s => s.Id != current?.Id && s.Seen is { } box && box.IsSameKindAs(seen) && s.Interface.Kind != InterfaceKind.DigiRigZero)];
    }

    public static string PlaceName(RadioSlot slot) => slot == RadioSlot.A ? "Radio A" : "Radio B";

    private static RadioSlot Other(RadioSlot slot) => slot == RadioSlot.A ? RadioSlot.B : RadioSlot.A;

    private static List<string> WhatToCheck(RadioSetup setup, string place)
    {
        // Short, one line each on the card, so the card's STOP TRANSMIT stays on the screen.
        var checks = new List<string>
        {
            $"In the socket marked {place}?",
            "USB cable pushed in at both ends?",
            setup.Interface.Kind == InterfaceKind.RadioOwnUsb
                ? $"{setup.Radio.DisplayName} switched on?"
                : "Cable to the radio plugged in?",
            "Unplug, wait 5 seconds, plug in again.",
        };
        return checks;
    }
}
