// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Radios;

/// <summary>
/// The fixed parts of the wizard's lists (D34). Hamlib model numbers are from Hamlib's
/// include/hamlib/riglist.h (RIG_MAKE_MODEL(RIG_ICOM = 3, n) = 3000 + n), checked against the
/// model names in rigs/icom/ic7300.c at tag 4.7.2. The IC-7300MK2 needs Hamlib 4.7.0 or newer.
/// The Yaesu FT-891 is RIG_MAKE_MODEL(RIG_YAESU = 1, 36) = 1036, model name "FT-891", status stable, in
/// rigs/yaesu/ft891.c at tag 4.7.2 (GitHub) and in Debian's hamlib 4.6.2-1 source (sources.debian.org), 2026-12-20.
/// </summary>
public static class RadioCatalog
{
    public const int HamlibIc7300 = 3073;
    public const int HamlibIc705 = 3085;
    public const int HamlibIc7300Mk2 = 3094;
    public const int HamlibFt891 = 1036;

    /// <summary>Always at the top of the radio list, in this order, and never removable (D34).</summary>
    public static IReadOnlyList<RadioChoice> FixedRadios { get; } =
    [
        new(RadioSource.Listed, "Icom", "IC-705", HamlibIc705),
        new(RadioSource.Listed, "Icom", "IC-7300", HamlibIc7300),
        new(RadioSource.Listed, "Icom", "IC-7300MK2", HamlibIc7300Mk2),
        new(RadioSource.Listed, "Yaesu", "FT-891", HamlibFt891),
    ];

    /// <summary>The fixed interface boxes, in list order; Other comes after any the operator added (D34).</summary>
    public static IReadOnlyList<InterfaceKind> FixedInterfaces { get; } =
        [InterfaceKind.SignaLinkUsb, InterfaceKind.DigiRigMobile, InterfaceKind.DigiRigZero, InterfaceKind.RadioOwnUsb];

    public static string InterfaceName(InterfaceKind kind) => kind switch
    {
        InterfaceKind.SignaLinkUsb => "SignaLink USB",
        InterfaceKind.DigiRigMobile => "DigiRig Mobile",
        InterfaceKind.DigiRigZero => "DigiRig Zero",
        InterfaceKind.RadioOwnUsb => "Radio's own USB",
        InterfaceKind.Other => "Other",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static string KeyingName(KeyingMethod keying) => keying switch
    {
        KeyingMethod.Sound => "By the sound itself (VOX)",
        KeyingMethod.UsbSignal => "By a signal on the USB cable",
        KeyingMethod.RadioControlCable => "By the radio's control cable",
        _ => throw new ArgumentOutOfRangeException(nameof(keying)),
    };
}
