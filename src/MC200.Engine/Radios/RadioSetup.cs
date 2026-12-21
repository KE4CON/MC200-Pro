// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Radios;

/// <summary>Radio A (HF by default) or Radio B (VHF/UHF by default), as labeled on the panel (D18).</summary>
public enum RadioSlot
{
    A,
    B,
}

/// <summary>What the setup is for. Only Pat with Dire Wolf in S2; others later (S2 plan).</summary>
public enum RadioProgram
{
    PatWithDireWolf,
}

/// <summary>Packet speed. 9600 only where radio, interface and the other station all support it (S2 plan).</summary>
public enum PacketSpeed
{
    Baud1200,
    Baud9600,
}

/// <summary>Who sets the radio's frequency: the operator by hand, or the tablet through Hamlib (tried in S3).</summary>
public enum FrequencyControl
{
    Manual,
    Hamlib,
}

/// <summary>Notes so a second operator can match the setup (D34). SignaLink knobs are written as clock positions.</summary>
public sealed record SetupNotes(
    string? SignaLinkTx = null,
    string? SignaLinkRx = null,
    string? SignaLinkDelay = null,
    string? Cable = null,
    string? DataPort = null,
    string? Other = null)
{
    public static SetupNotes None { get; } = new();
}

/// <summary>
/// What the setup's box said about itself when the wizard saw it in its socket (D35): learned from the box, never
/// copied from the web (P2). Used to offer this setup when a box like it is plugged in. Look-alike boxes (two
/// SignaLinks) give the same words, so a match is only an offer, never a switch.
/// </summary>
public sealed record BoxSeen(string VendorId, string ProductId, string? Maker, string? Product, bool HasSerialPort)
{
    /// <summary>The box's own words for the screen, or its codes when it gives none.</summary>
    public string Description => (Maker, Product) switch
    {
        (null, null) => $"USB device {VendorId}:{ProductId}",
        (null, var p) => p!,
        (var m, null) => m!,
        var (m, p) => p!.StartsWith(m!, StringComparison.OrdinalIgnoreCase) ? p : $"{m} {p}",
    };

    /// <summary>Same kind of box: the same codes and words, ignoring case, and both with or both without a serial port.</summary>
    public bool IsSameKindAs(BoxSeen other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return string.Equals(VendorId, other.VendorId, StringComparison.OrdinalIgnoreCase)
               && string.Equals(ProductId, other.ProductId, StringComparison.OrdinalIgnoreCase)
               && string.Equals(Maker, other.Maker, StringComparison.OrdinalIgnoreCase)
               && string.Equals(Product, other.Product, StringComparison.OrdinalIgnoreCase)
               && HasSerialPort == other.HasSerialPort;
    }
}

/// <summary>
/// One saved radio setup (the work plan's "profile"): which radio, which box, which program and speed,
/// who tunes, and notes. Immutable; the library saves every change at once. Saving it never transmits.
/// </summary>
public sealed record RadioSetup
{
    public required Guid Id { get; init; }
    public string Name { get; init; } = "";
    public required RadioChoice Radio { get; init; }
    public required InterfaceChoice Interface { get; init; }
    public RadioProgram Program { get; init; } = RadioProgram.PatWithDireWolf;
    public PacketSpeed Speed { get; init; } = PacketSpeed.Baud1200;
    public FrequencyControl FrequencyControl { get; init; } = FrequencyControl.Manual;
    public SetupNotes Notes { get; init; } = SetupNotes.None;

    /// <summary>What the box said about itself when the wizard last saw it, or null if it was not checked (older saves too).</summary>
    public BoxSeen? Seen { get; init; }
}
