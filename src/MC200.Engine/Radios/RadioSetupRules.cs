// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;

namespace MC200.Engine.Radios;

/// <summary>What must be right before a radio setup can be saved. Errors block saving; warnings never do (P4).</summary>
public static class RadioSetupRules
{
    /// <summary>Longest setup name, so it fits on one line of a Radio status card.</summary>
    public const int MaxNameLength = 40;

    /// <summary>Longest typed radio, box or sound card name.</summary>
    public const int MaxTypedLength = 60;

    /// <summary>Longest single note.</summary>
    public const int MaxNoteLength = 500;

    public const string MissingName = "Give the setup a name, for example \"HF Winlink\".";
    public const string NameTooLong = "Shorten the setup name to 40 letters or fewer.";
    public const string MissingRadio = "Type the radio's make and model, or pick one from the list.";
    public const string RadioTooLong = "Shorten the radio's name to 60 letters or fewer.";
    public const string MissingBoxName = "Type the name of the interface box.";
    public const string BoxNameTooLong = "Shorten the interface box's name to 60 letters or fewer.";
    public const string MissingKeying = "Choose how the interface box keys the transmitter.";
    public const string NoteTooLong = "Shorten each note to 500 letters or fewer.";
    public const string CannotTune =
        "The tablet cannot tune this radio, because Hamlib does not know it. Choose \"I set the radio myself\".";
    public const string FastSpeed =
        "9600 works only when the radio, the interface box and the other station all support it. Check before you rely on it.";

    public static CheckResult Check(RadioSetup setup)
    {
        ArgumentNullException.ThrowIfNull(setup);
        var errors = new List<string>();
        var warnings = new List<string>();

        if (setup.Name.Length == 0)
        {
            errors.Add(MissingName);
        }
        else if (setup.Name.Length > MaxNameLength)
        {
            errors.Add(NameTooLong);
        }

        if (setup.Radio.Model.Length == 0)
        {
            errors.Add(MissingRadio);
        }
        else if (setup.Radio.DisplayName.Length > MaxTypedLength)
        {
            errors.Add(RadioTooLong);
        }

        if (setup.Interface.Kind == InterfaceKind.Other)
        {
            if (string.IsNullOrEmpty(setup.Interface.OtherName))
            {
                errors.Add(MissingBoxName);
            }
            else if (setup.Interface.OtherName.Length > MaxTypedLength)
            {
                errors.Add(BoxNameTooLong);
            }

            if (setup.Interface.Keying is null)
            {
                errors.Add(MissingKeying);
            }
        }

        if (setup.FrequencyControl == FrequencyControl.Hamlib && !setup.Radio.CanBeTunedByHamlib)
        {
            errors.Add(CannotTune);
        }

        var notes = setup.Notes;
        if (new[] { notes.SignaLinkTx, notes.SignaLinkRx, notes.SignaLinkDelay, notes.Cable, notes.DataPort, notes.Other }
            .Any(n => n is { Length: > MaxNoteLength }))
        {
            errors.Add(NoteTooLong);
        }

        if (setup.Speed == PacketSpeed.Baud9600)
        {
            warnings.Add(FastSpeed);
        }

        return errors.Count == 0 && warnings.Count == 0 ? CheckResult.Clean : new CheckResult(errors, warnings);
    }

    /// <summary>
    /// Tidies what the operator typed: trims text, drops SignaLink knob notes unless the box is a SignaLink,
    /// and drops the Other-box fields unless the box is Other. Nothing is checked here.
    /// </summary>
    public static RadioSetup Tidy(RadioSetup setup)
    {
        ArgumentNullException.ThrowIfNull(setup);
        var isSignaLink = setup.Interface.Kind == InterfaceKind.SignaLinkUsb;
        var box = setup.Interface.Kind == InterfaceKind.Other
            ? setup.Interface with
            {
                OtherName = TextRules.TidyOptional(setup.Interface.OtherName),
                SoundCard = TextRules.TidyOptional(setup.Interface.SoundCard),
            }
            : new InterfaceChoice(setup.Interface.Kind);
        var notes = setup.Notes;
        return setup with
        {
            Name = TextRules.Tidy(setup.Name),
            Radio = setup.Radio with
            {
                Maker = TextRules.Tidy(setup.Radio.Maker),
                Model = TextRules.Tidy(setup.Radio.Model),
                Label = TextRules.TidyOptional(setup.Radio.Label),
            },
            Interface = box,
            Notes = new SetupNotes(
                isSignaLink ? TextRules.TidyOptional(notes.SignaLinkTx) : null,
                isSignaLink ? TextRules.TidyOptional(notes.SignaLinkRx) : null,
                isSignaLink ? TextRules.TidyOptional(notes.SignaLinkDelay) : null,
                TextRules.TidyOptional(notes.Cable),
                TextRules.TidyOptional(notes.DataPort),
                TextRules.TidyOptional(notes.Other)),
        };
    }
}
