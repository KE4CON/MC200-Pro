// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;

namespace MC200.Engine.Tests;

public class RadioSetupRulesTests
{
    private static RadioSetup Good() => new()
    {
        Id = Guid.NewGuid(),
        Name = "HF Winlink",
        Radio = RadioCatalog.FixedRadios[1],
        Interface = new InterfaceChoice(InterfaceKind.SignaLinkUsb),
    };

    [Fact]
    public void A_complete_setup_is_clean() => Assert.Same(Deployments.CheckResult.Clean, RadioSetupRules.Check(Good()));

    [Fact]
    public void Missing_name_and_radio_block_saving()
    {
        var check = RadioSetupRules.Check(Good() with { Name = "", Radio = new RadioChoice(RadioSource.Typed, "", "") });
        Assert.False(check.CanSave);
        Assert.Equal([RadioSetupRules.MissingName, RadioSetupRules.MissingRadio], check.Errors);
    }

    [Fact]
    public void Long_names_block_saving()
    {
        var check = RadioSetupRules.Check(Good() with
        {
            Name = new string('A', RadioSetupRules.MaxNameLength + 1),
            Radio = new RadioChoice(RadioSource.Typed, "Acme", new string('B', RadioSetupRules.MaxTypedLength)),
        });
        Assert.Equal([RadioSetupRules.NameTooLong, RadioSetupRules.RadioTooLong], check.Errors);
    }

    [Fact]
    public void An_Other_box_needs_a_name_and_a_keying_method()
    {
        var check = RadioSetupRules.Check(Good() with { Interface = new InterfaceChoice(InterfaceKind.Other) });
        Assert.Equal([RadioSetupRules.MissingBoxName, RadioSetupRules.MissingKeying], check.Errors);
        Assert.True(RadioSetupRules.Check(Good() with
        {
            Interface = new InterfaceChoice(InterfaceKind.Other, "RA-1", null, KeyingMethod.Sound),
        }).CanSave);
    }

    [Fact]
    public void A_typed_radio_cannot_be_tuned_by_the_tablet()
    {
        var typed = Good() with
        {
            Radio = new RadioChoice(RadioSource.Typed, "Acme", "Field 100"),
            FrequencyControl = FrequencyControl.Hamlib,
        };
        Assert.Equal([RadioSetupRules.CannotTune], RadioSetupRules.Check(typed).Errors);
        Assert.True(RadioSetupRules.Check(typed with { FrequencyControl = FrequencyControl.Manual }).CanSave);
        Assert.True(RadioSetupRules.Check(Good() with { FrequencyControl = FrequencyControl.Hamlib }).CanSave);
    }

    [Fact]
    public void Speed_9600_warns_but_still_saves()
    {
        var check = RadioSetupRules.Check(Good() with { Speed = PacketSpeed.Baud9600 });
        Assert.True(check.CanSave);
        Assert.Equal([RadioSetupRules.FastSpeed], check.Warnings);
    }

    [Fact]
    public void A_very_long_note_blocks_saving()
    {
        var check = RadioSetupRules.Check(Good() with { Notes = new SetupNotes(Other: new string('x', RadioSetupRules.MaxNoteLength + 1)) });
        Assert.Equal([RadioSetupRules.NoteTooLong], check.Errors);
    }

    [Fact]
    public void Tidy_keeps_SignaLink_knobs_only_for_a_SignaLink()
    {
        var notes = new SetupNotes(" 10 o'clock ", "12 o'clock", "9 o'clock", " Cable 3 ", "DATA jack", "\tUSB audio 50%\n");
        var signaLink = RadioSetupRules.Tidy(Good() with { Name = "  HF Winlink ", Notes = notes });
        Assert.Equal("HF Winlink", signaLink.Name);
        Assert.Equal(new SetupNotes("10 o'clock", "12 o'clock", "9 o'clock", "Cable 3", "DATA jack", "USB audio 50%"), signaLink.Notes);

        var digiRig = RadioSetupRules.Tidy(Good() with { Interface = new InterfaceChoice(InterfaceKind.DigiRigMobile), Notes = notes });
        Assert.Equal(new SetupNotes(null, null, null, "Cable 3", "DATA jack", "USB audio 50%"), digiRig.Notes);
    }

    [Fact]
    public void Tidy_drops_Other_box_fields_from_a_known_box()
    {
        var setup = RadioSetupRules.Tidy(Good() with
        {
            Interface = new InterfaceChoice(InterfaceKind.DigiRigMobile, "left over", "card", KeyingMethod.Sound),
        });
        Assert.Equal(new InterfaceChoice(InterfaceKind.DigiRigMobile), setup.Interface);
    }
}
