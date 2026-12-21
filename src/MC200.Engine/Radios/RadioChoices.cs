// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Radios;

/// <summary>Where a radio in the wizard's list came from (D34).</summary>
public enum RadioSource
{
    /// <summary>One of the fixed radios at the top of the list; cannot be removed.</summary>
    Listed,

    /// <summary>Picked from the Hamlib radio list installed on the unit.</summary>
    Hamlib,

    /// <summary>Typed by hand because Hamlib does not know it; tuned on the radio itself.</summary>
    Typed,
}

/// <summary>
/// A radio as chosen in the wizard. <see cref="HamlibModel"/> is Hamlib's model number
/// (for example 3073 for the IC-7300), or null when Hamlib does not know the radio.
/// </summary>
public sealed record RadioChoice(RadioSource Source, string Maker, string Model, int? HamlibModel = null)
{
    /// <summary>A name the operator gave instead of maker and model, or null.</summary>
    public string? Label { get; init; }

    /// <summary>True when Hamlib knows the radio, so the tablet may tune it (tried for real in S3).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool CanBeTunedByHamlib => HamlibModel is not null;

    [System.Text.Json.Serialization.JsonIgnore]
    public string DisplayName => Label ?? (Maker.Length == 0 ? Model : Maker + " " + Model);

    /// <summary>Same radio: same Hamlib model, or for typed radios the same maker and model, ignoring case.</summary>
    public bool IsSameRadioAs(RadioChoice other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (HamlibModel is not null || other.HamlibModel is not null)
        {
            return HamlibModel == other.HamlibModel;
        }

        return string.Equals(Maker, other.Maker, StringComparison.OrdinalIgnoreCase)
               && string.Equals(Model, other.Model, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>The box or cable between the radio and the tablet (D34).</summary>
public enum InterfaceKind
{
    SignaLinkUsb,
    DigiRigMobile,

    /// <summary>Inside the unit, once it passes its test (I1).</summary>
    DigiRigZero,

    /// <summary>The radio's built-in sound card over one USB cable (the three Icoms).</summary>
    RadioOwnUsb,

    /// <summary>A box the operator names; the wizard also asks its sound card and keying.</summary>
    Other,
}

/// <summary>How a box the tablet does not know keys the transmitter (D34).</summary>
public enum KeyingMethod
{
    /// <summary>By the sound itself (VOX).</summary>
    Sound,

    /// <summary>By a signal on the USB cable.</summary>
    UsbSignal,

    /// <summary>By the radio's control cable.</summary>
    RadioControlCable,
}

/// <summary>An interface as chosen in the wizard. Name, sound card and keying are used only for <see cref="InterfaceKind.Other"/>.</summary>
public sealed record InterfaceChoice(InterfaceKind Kind, string? OtherName = null, string? SoundCard = null, KeyingMethod? Keying = null)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public string DisplayName => Kind == InterfaceKind.Other ? OtherName ?? "Other" : RadioCatalog.InterfaceName(Kind);

    /// <summary>Same box: same kind, and for Other the same name, ignoring case.</summary>
    public bool IsSameBoxAs(InterfaceChoice other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Kind == other.Kind
               && (Kind != InterfaceKind.Other || string.Equals(OtherName, other.OtherName, StringComparison.OrdinalIgnoreCase));
    }
}
