// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;

namespace MC200.Engine.Tests;

public class RadioLibraryTests
{
    private static readonly RadioChoice Ic705 = RadioCatalog.FixedRadios[0];
    private static readonly RadioChoice Ft991 = new(RadioSource.Hamlib, "Yaesu", "FT-991", 1035);
    private static readonly RadioChoice Typed = new(RadioSource.Typed, "Acme", "Field 100");
    private static readonly InterfaceChoice SignaLink = new(InterfaceKind.SignaLinkUsb);
    private static readonly InterfaceChoice Ra1 = new(InterfaceKind.Other, "RA-1", "USB Audio CODEC", KeyingMethod.UsbSignal);

    private static RadioSetup Setup(string name, RadioChoice? radio = null, InterfaceChoice? box = null) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Radio = radio ?? Ic705,
        Interface = box ?? SignaLink,
    };

    private static RadioLibrary Saved(RadioLibrary library, RadioSetup setup)
    {
        var change = library.SaveSetup(setup);
        Assert.Equal(LibraryOutcome.Done, change.Outcome);
        return change.Library;
    }

    [Fact]
    public void Lists_start_with_the_fixed_radios_and_boxes_in_order()
    {
        Assert.Equal(["Icom IC-705", "Icom IC-7300", "Icom IC-7300MK2", "Yaesu FT-891"], RadioLibrary.Empty.RadioList().Select(r => r.DisplayName));
        Assert.Equal(["SignaLink USB", "DigiRig Mobile", "DigiRig Zero", "Radio's own USB"],
            RadioLibrary.Empty.InterfaceList().Select(b => b.DisplayName));
    }

    [Fact]
    public void Radios_from_Hamlib_or_typed_are_remembered_once()
    {
        var library = Saved(RadioLibrary.Empty, Setup("HF", Ft991));
        library = Saved(library, Setup("HF backup", Ft991 with { Label = null }));
        library = Saved(library, Setup("Field", Typed));
        library = Saved(library, Setup("Field 2", new RadioChoice(RadioSource.Typed, "ACME", "field 100")));

        Assert.Equal([Ft991, Typed], library.AddedRadios);
        Assert.Equal(["Icom IC-705", "Icom IC-7300", "Icom IC-7300MK2", "Yaesu FT-891", "Yaesu FT-991", "Acme Field 100"],
            library.RadioList().Select(r => r.DisplayName));
    }

    [Fact]
    public void An_FT891_added_before_it_was_built_in_is_listed_once_and_its_setup_keeps_it()
    {
        // A save from before the FT-891 joined the fixed list (2026-12-20) may hold it as an added radio (P4).
        var added = new RadioChoice(RadioSource.Hamlib, "Yaesu", "FT-891", RadioCatalog.HamlibFt891) { Label = "Truck radio" };
        var old = RadioLibrary.Empty with { AddedRadios = [added, Ft991], Setups = [Setup("Truck", added)] };

        Assert.Equal([Ft991], old.AddedRadios);
        Assert.Single(old.RadioList(), r => r.HamlibModel == RadioCatalog.HamlibFt891);
        Assert.Equal("Truck radio", old.Setups[0].Radio.DisplayName);
        Assert.Equal(LibraryOutcome.Fixed, old.RemoveAddedRadio(added).Outcome);
    }

    [Fact]
    public void A_fixed_radio_found_through_Hamlib_is_not_added_twice()
    {
        var library = Saved(RadioLibrary.Empty, Setup("HF", new RadioChoice(RadioSource.Hamlib, "Icom", "IC-7300", RadioCatalog.HamlibIc7300)));
        Assert.Empty(library.AddedRadios);
    }

    [Fact]
    public void Other_boxes_are_remembered_and_listed_after_the_fixed_ones()
    {
        var library = Saved(RadioLibrary.Empty, Setup("HF", box: Ra1));
        library = Saved(library, Setup("HF 2", box: Ra1 with { OtherName = "ra-1" }));
        Assert.Equal([Ra1], library.AddedInterfaces);
        Assert.Equal("RA-1", library.InterfaceList()[^1].DisplayName);
    }

    [Fact]
    public void A_setup_with_errors_changes_nothing()
    {
        var change = RadioLibrary.Empty.SaveSetup(Setup("", Typed));
        Assert.Equal(LibraryOutcome.NotValid, change.Outcome);
        Assert.Contains(RadioSetupRules.MissingName, change.Check.Errors);
        Assert.Same(RadioLibrary.Empty, change.Library);
    }

    [Fact]
    public void Saving_again_replaces_the_setup_with_the_same_id()
    {
        var setup = Setup("HF");
        var library = Saved(Saved(RadioLibrary.Empty, setup), setup with { Name = "HF Winlink" });
        Assert.Equal("HF Winlink", Assert.Single(library.Setups).Name);
    }

    [Fact]
    public void A_taken_slot_is_only_replaced_when_the_operator_agrees()
    {
        var first = Setup("HF");
        var second = Setup("VHF");
        var library = Saved(Saved(RadioLibrary.Empty, first), second);
        library = library.AssignSlot(first.Id, RadioSlot.A).Library;

        var asked = library.AssignSlot(second.Id, RadioSlot.A);
        Assert.Equal(LibraryOutcome.SlotTaken, asked.Outcome);
        Assert.Equal(["HF"], asked.Affected);
        Assert.Equal(first.Id, asked.Library.SlotA);

        var replaced = library.AssignSlot(second.Id, RadioSlot.A, replace: true);
        Assert.Equal(LibraryOutcome.Done, replaced.Outcome);
        Assert.Equal(second.Id, replaced.Library.SlotA);
    }

    [Fact]
    public void A_setup_is_never_in_both_slots()
    {
        var setup = Setup("HF");
        var library = Saved(RadioLibrary.Empty, setup).AssignSlot(setup.Id, RadioSlot.A).Library;
        library = library.AssignSlot(setup.Id, RadioSlot.B).Library;
        Assert.Null(library.SlotA);
        Assert.Equal(setup.Id, library.SlotB);
        Assert.Equal(RadioSlot.B, library.SlotOf(setup.Id));
    }

    [Fact]
    public void Deleting_a_setup_empties_its_slot_and_keeps_the_remembered_radio()
    {
        var setup = Setup("HF", Ft991);
        var library = Saved(RadioLibrary.Empty, setup).AssignSlot(setup.Id, RadioSlot.A).Library;
        library = library.DeleteSetup(setup.Id).Library;
        Assert.Empty(library.Setups);
        Assert.Null(library.SlotA);
        Assert.Equal([Ft991], library.AddedRadios);
    }

    [Fact]
    public void The_fixed_Icoms_and_boxes_cannot_be_removed_or_renamed()
    {
        var library = RadioLibrary.Empty;
        Assert.Equal(LibraryOutcome.Fixed, library.RemoveAddedRadio(Ic705, confirmed: true).Outcome);
        Assert.Equal(LibraryOutcome.Fixed, library.RenameAddedRadio(Ic705, "Mine").Outcome);
        Assert.Equal(LibraryOutcome.Fixed, library.RemoveAddedInterface(SignaLink, confirmed: true).Outcome);
        Assert.Equal(LibraryOutcome.Fixed, library.RenameAddedInterface(SignaLink, "Mine").Outcome);
    }

    [Fact]
    public void Removing_a_radio_in_use_asks_first_and_the_setup_keeps_working()
    {
        var library = Saved(RadioLibrary.Empty, Setup("HF", Ft991));
        var asked = library.RemoveAddedRadio(Ft991);
        Assert.Equal(LibraryOutcome.InUse, asked.Outcome);
        Assert.Equal(["HF"], asked.Affected);
        Assert.Equal([Ft991], asked.Library.AddedRadios);

        var removed = library.RemoveAddedRadio(Ft991, confirmed: true).Library;
        Assert.Empty(removed.AddedRadios);
        Assert.Equal(Ft991, Assert.Single(removed.Setups).Radio);
    }

    [Fact]
    public void A_radio_nobody_uses_is_removed_without_asking()
    {
        var setup = Setup("HF", Typed);
        var library = Saved(RadioLibrary.Empty, setup).DeleteSetup(setup.Id).Library;
        Assert.Equal(LibraryOutcome.Done, library.RemoveAddedRadio(Typed).Outcome);
    }

    [Fact]
    public void Renaming_an_added_radio_renames_it_everywhere_and_blank_restores_it()
    {
        var library = Saved(RadioLibrary.Empty, Setup("HF", Ft991));
        library = library.RenameAddedRadio(Ft991, "  Club FT-991 ").Library;
        Assert.Equal("Club FT-991", Assert.Single(library.AddedRadios).DisplayName);
        Assert.Equal("Club FT-991", Assert.Single(library.Setups).Radio.DisplayName);

        library = library.RenameAddedRadio(Ft991, " ").Library;
        Assert.Equal("Yaesu FT-991", Assert.Single(library.AddedRadios).DisplayName);
    }

    [Fact]
    public void Boxes_in_use_ask_before_removal_and_rename_everywhere()
    {
        var library = Saved(RadioLibrary.Empty, Setup("HF", box: Ra1));
        Assert.Equal(LibraryOutcome.InUse, library.RemoveAddedInterface(Ra1).Outcome);

        library = library.RenameAddedInterface(Ra1, "RA-1 blue").Library;
        Assert.Equal("RA-1 blue", Assert.Single(library.Setups).Interface.DisplayName);
        Assert.Equal(LibraryOutcome.NotValid, library.RenameAddedInterface(library.AddedInterfaces[0], "").Outcome);

        var removed = library.RemoveAddedInterface(library.AddedInterfaces[0], confirmed: true).Library;
        Assert.Empty(removed.AddedInterfaces);
    }

    [Fact]
    public void Unknown_entries_are_reported_not_found()
    {
        var library = RadioLibrary.Empty;
        Assert.Equal(LibraryOutcome.NotFound, library.DeleteSetup(Guid.NewGuid()).Outcome);
        Assert.Equal(LibraryOutcome.NotFound, library.AssignSlot(Guid.NewGuid(), RadioSlot.A).Outcome);
        Assert.Equal(LibraryOutcome.NotFound, library.RemoveAddedRadio(Typed).Outcome);
        Assert.Equal(LibraryOutcome.NotFound, library.RemoveAddedInterface(Ra1).Outcome);
    }
}
