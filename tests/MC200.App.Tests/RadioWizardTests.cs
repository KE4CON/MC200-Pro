// SPDX-License-Identifier: AGPL-3.0-only
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.Tests;

/// <summary>The Radio Setup Wizard and Switch setup (D34, S2 plan), driven the way an operator would.</summary>
public sealed class RadioWizardTests : IDisposable
{
    private static readonly CancellationToken None = CancellationToken.None;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "mc200-app-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            Directory.Delete(_folder, recursive: true);
        }
        catch (IOException)
        {
            // Leftover temp files are harmless.
        }
    }

    private string RadiosFolder => Path.Combine(_folder, "radios");

    private async Task<ShellViewModel> OpenAsync(IHamlibRigSource? rigs = null)
    {
        var shell = new ShellViewModel(new DeploymentStore(_folder), new RadioLibraryStore(RadiosFolder), rigs ?? new PracticeRigs(),
            TimeProvider.System, new SimulatedDeviceStatus(), new NoLinks());
        await shell.InitializeAsync(None);
        return shell;
    }

    /// <summary>Home → Radios → Radio Setup Wizard.</summary>
    private static async Task<RadioWizardViewModel> WizardAsync(ShellViewModel shell)
    {
        await shell.GoHomeCommand.RunAsync(None);
        await Assert.IsType<HomeViewModel>(shell.Screen).RadiosCommand.RunAsync(None);
        var wizard = Assert.IsType<RadioStatusViewModel>(shell.Screen).Buttons[0];
        Assert.True(wizard.IsAvailable);
        await ((AsyncCommand)wizard.Command!).RunAsync(None);
        return Assert.IsType<RadioWizardViewModel>(shell.Screen);
    }

    private static void Pick(RadioWizardViewModel w, IEnumerable<WizardChoice> list, string title) =>
        w.ChooseCommand.Execute(list.Single(c => c.Title == title));

    private static void Next(RadioWizardViewModel w, RadioWizardStep expected)
    {
        w.NextCommand.Execute(null);
        Assert.Equal(expected, w.Step);
    }

    /// <summary>
    /// The plug-in step (D35). These tests run off the tablet, where the socket cannot be looked at, so the step says so
    /// and Next goes on to the program question.
    /// </summary>
    private static async Task PlugInAsync(RadioWizardViewModel w)
    {
        Next(w, RadioWizardStep.PlugIn);
        await w.PendingLook!;
        Assert.StartsWith("Not checked: ", w.PlugWords, StringComparison.Ordinal);
        Next(w, RadioWizardStep.Program);
    }

    /// <summary>The D710-style example from the plan, but with an IC-7300 and a SignaLink, all the way to Save.</summary>
    private static async Task SaveIc7300Async(RadioWizardViewModel w, string name, string? slot = null)
    {
        if (slot is not null)
        {
            Pick(w, w.SlotChoices, slot);
        }

        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, "Icom IC-7300");
        Next(w, RadioWizardStep.Interface);
        Pick(w, w.InterfaceChoices, "SignaLink USB");
        await PlugInAsync(w);
        Next(w, RadioWizardStep.Speed);
        Next(w, RadioWizardStep.FrequencyControl);
        Next(w, RadioWizardStep.Notes);
        w.SignaLinkTx = "10 o'clock";
        w.Cable = "Mini-DIN data cable";
        Next(w, RadioWizardStep.Name);
        w.SetupName = name;
        Next(w, RadioWizardStep.Review);
        await w.SaveCommand.RunAsync(None);
    }

    private async Task<RadioLibrary> SavedAsync() => (await new RadioLibraryStore(RadiosFolder).LoadAsync(None)).Library;

    [Fact]
    public async Task The_wizard_asks_its_questions_in_order_and_saves_the_setup_in_its_place()
    {
        var shell = await OpenAsync();
        var w = await WizardAsync(shell);
        Assert.Equal("Radio Setup Wizard", shell.ScreenName);
        Assert.Equal("Step 1 of 10", w.StepText);
        Assert.Equal(RadioSlot.A, w.ChosenSlot);
        Assert.Equal(["Icom IC-705", "Icom IC-7300", "Icom IC-7300MK2", "Yaesu FT-891", RadioWizardViewModel.SearchHamlib, RadioWizardViewModel.TypeRadio],
            w.RadioChoices.Select(c => c.Title));
        Assert.Equal(["SignaLink USB", "DigiRig Mobile", "DigiRig Zero", "Radio's own USB", "Other"], w.InterfaceChoices.Select(c => c.Title));

        await SaveIc7300Async(w, "HF Winlink");

        var page = Assert.IsType<RadioStatusViewModel>(shell.Screen);
        Assert.Equal("Saved \"HF Winlink\" in Radio A. Nothing was transmitted.", shell.Message);
        Assert.Equal("HF Winlink", page.Cards[0].Setup);
        Assert.Equal("Yes: Icom IC-7300, SignaLink USB", page.Cards[0].Configured);
        Assert.True(page.Buttons[1].IsAvailable);

        // The S2 pass test: the setup survives a restart.
        var saved = await SavedAsync();
        var setup = Assert.Single(saved.Setups);
        Assert.Equal(setup.Id, saved.SlotA);
        Assert.Equal(3073, setup.Radio.HamlibModel);
        Assert.Equal("10 o'clock", setup.Notes.SignaLinkTx);
        Assert.Equal("Mini-DIN data cable", setup.Notes.Cable);
        Assert.Equal(PacketSpeed.Baud1200, setup.Speed);
        Assert.Equal(FrequencyControl.Manual, setup.FrequencyControl);
    }

    [Fact]
    public async Task Next_says_what_is_missing_and_stays_on_the_question()
    {
        var w = await WizardAsync(await OpenAsync());
        Next(w, RadioWizardStep.Radio);
        w.NextCommand.Execute(null);
        Assert.Equal(RadioWizardStep.Radio, w.Step);
        Assert.True(w.HasBlocker);
        Assert.Equal(RadioWizardViewModel.ChooseRadio, w.Blocker);

        Pick(w, w.RadioChoices, RadioWizardViewModel.TypeRadio);
        w.NextCommand.Execute(null);
        Assert.Equal(RadioSetupRules.MissingRadio, w.Blocker);
        w.TypedMaker = "Yaesu";
        w.TypedModel = "FT-857D";
        Next(w, RadioWizardStep.Interface);
        w.NextCommand.Execute(null);
        Assert.Equal(RadioWizardViewModel.ChooseBox, w.Blocker);
    }

    [Fact]
    public async Task A_radio_found_in_Hamlibs_list_is_saved_and_remembered_for_next_time()
    {
        var rigs = new PracticeRigs();
        var shell = await OpenAsync(rigs);
        var w = await WizardAsync(shell);
        Assert.Equal(0, rigs.Reads);
        Pick(w, w.SlotChoices, "Radio B");
        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, RadioWizardViewModel.SearchHamlib);
        await w.PendingRead!;
        Assert.Equal(1, rigs.Reads);
        w.SearchText = "d710";
        var found = Assert.Single(w.SearchResults);
        Assert.Equal("Kenwood TM-D710(G)", found.Title);
        Assert.Equal("Hamlib says: well tested", found.Detail);
        w.NextCommand.Execute(null);
        Assert.Equal(RadioWizardViewModel.PickSearchResult, w.Blocker);
        w.ChooseCommand.Execute(found);
        Next(w, RadioWizardStep.Interface);

        // An interface box not on the list: named, with its keying, and remembered.
        Pick(w, w.InterfaceChoices, "Other");
        w.NextCommand.Execute(null);
        Assert.Equal(RadioSetupRules.MissingBoxName, w.Blocker);
        w.OtherBoxName = "RigBlaster Advantage";
        Assert.Equal(RadioSetupRules.MissingKeying, w.Blocker);
        Pick(w, w.KeyingChoices, RadioCatalog.KeyingName(KeyingMethod.UsbSignal));
        await PlugInAsync(w);
        Next(w, RadioWizardStep.Speed);
        Next(w, RadioWizardStep.FrequencyControl);
        Pick(w, w.TuningChoices, "The tablet sets the radio (Hamlib)");
        Assert.Equal(RadioWizardViewModel.NotYetTried, w.Warning);
        Next(w, RadioWizardStep.Notes);
        Assert.False(w.IsSignaLinkChosen);
        Next(w, RadioWizardStep.Name);
        w.SetupName = "VHF packet";
        Next(w, RadioWizardStep.Review);
        Assert.Contains(w.Review, l => l is { Label: "Keys the transmitter", Value: "By a signal on the USB cable" });
        await w.SaveCommand.RunAsync(None);
        Assert.IsType<RadioStatusViewModel>(shell.Screen);

        var saved = await SavedAsync();
        Assert.Equal(saved.Setups[0].Id, saved.SlotB);
        Assert.Equal(2034, Assert.Single(saved.AddedRadios).HamlibModel);
        Assert.Equal("RigBlaster Advantage", Assert.Single(saved.AddedInterfaces).OtherName);

        var again = await WizardAsync(shell);
        Assert.Contains(again.RadioChoices, c => c.Title == "Kenwood TM-D710(G) " + RadioWizardViewModel.AddedByYou);
        Assert.Contains(again.InterfaceChoices, c => c.Title == "RigBlaster Advantage " + RadioWizardViewModel.AddedByYou);
    }

    [Fact]
    public async Task Without_Hamlib_the_search_says_so_and_typing_a_radio_still_works()
    {
        var w = await WizardAsync(await OpenAsync(new PracticeRigs(RigctlRigSource.NotInstalled)));
        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, RadioWizardViewModel.SearchHamlib);
        await w.PendingRead!;
        Assert.True(w.HasHamlibProblem);
        Assert.Equal(RigctlRigSource.NotInstalled, w.HamlibProblem);
        w.SearchText = "991";
        Assert.Empty(w.SearchResults);

        Pick(w, w.RadioChoices, RadioWizardViewModel.TypeRadio);
        w.TypedMaker = "Yaesu";
        w.TypedModel = "FT-857D";
        Next(w, RadioWizardStep.Interface);
    }

    [Fact]
    public async Task A_typed_radio_cannot_be_set_by_the_tablet()
    {
        var w = await WizardAsync(await OpenAsync());
        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, RadioWizardViewModel.TypeRadio);
        w.TypedMaker = "Yaesu";
        w.TypedModel = "FT-857D";
        Assert.False(w.TuningChoices[1].IsAvailable);
        Assert.True(w.TuningChoices[0].IsSelected);
        w.ChooseCommand.Execute(w.TuningChoices[1]);
        Assert.True(w.TuningChoices[0].IsSelected);

        // Back to a listed Icom: the tablet choice is offered again.
        Pick(w, w.RadioChoices, "Icom IC-705");
        Assert.True(w.TuningChoices[1].IsAvailable);
    }

    [Fact]
    public async Task SignaLink_knobs_are_asked_only_for_a_SignaLink_and_9600_warns_but_saves()
    {
        var shell = await OpenAsync();
        var w = await WizardAsync(shell);
        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, "Icom IC-705");
        Next(w, RadioWizardStep.Interface);
        Pick(w, w.InterfaceChoices, "Radio's own USB");
        await PlugInAsync(w);
        Next(w, RadioWizardStep.Speed);
        Pick(w, w.SpeedChoices, "9600 baud");
        Assert.Equal(RadioSetupRules.FastSpeed, w.Warning);
        Next(w, RadioWizardStep.FrequencyControl);
        Next(w, RadioWizardStep.Notes);
        Assert.False(w.IsSignaLinkChosen);
        w.SignaLinkTx = "left over from an earlier choice";
        Next(w, RadioWizardStep.Name);
        w.SetupName = "Portable";
        Next(w, RadioWizardStep.Review);
        Assert.DoesNotContain(w.Review, l => l.Label == "SignaLink knobs");
        await w.SaveCommand.RunAsync(None);

        var setup = Assert.Single((await SavedAsync()).Setups);
        Assert.Equal(PacketSpeed.Baud9600, setup.Speed);
        Assert.Null(setup.Notes.SignaLinkTx);
    }

    [Fact]
    public async Task A_taken_place_is_named_before_saving_and_the_old_setup_stays_saved()
    {
        var shell = await OpenAsync();
        await SaveIc7300Async(await WizardAsync(shell), "HF Winlink");
        await SaveIc7300Async(await WizardAsync(shell), "Second HF", slot: null);
        // Radio A was taken, so the free Radio B was offered; now choose Radio A on purpose.
        var w = await WizardAsync(shell);
        Assert.Equal(RadioSlot.A, w.ChosenSlot); // both taken: Radio A is offered
        Assert.Contains("\"HF Winlink\"", w.Warning, StringComparison.Ordinal);
        Assert.Contains("stays saved", w.Warning, StringComparison.Ordinal);
        await SaveIc7300Async(w, "Replacement");

        var saved = await SavedAsync();
        Assert.Equal(3, saved.Setups.Count);
        Assert.Equal("Replacement", saved.Find(saved.SlotA!.Value)!.Name);
        Assert.Equal("Second HF", saved.Find(saved.SlotB!.Value)!.Name);
        Assert.Contains(saved.Setups, s => s.Name == "HF Winlink" && saved.SlotOf(s.Id) is null);
    }

    [Fact]
    public async Task Cancel_and_Back_from_the_first_question_save_nothing()
    {
        var shell = await OpenAsync();
        var w = await WizardAsync(shell);
        Assert.False(shell.CanGoHome);
        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, "Icom IC-705");
        await w.CancelCommand.RunAsync(None);
        Assert.IsType<RadioStatusViewModel>(shell.Screen);
        Assert.True(shell.CanGoHome);
        Assert.False(File.Exists(Path.Combine(RadiosFolder, RadioLibraryStore.CurrentFileName)));

        w = await WizardAsync(shell);
        w.BackCommand.Execute(null);
        await w.CancelCommand.RunAsync(None); // Back on step 1 runs the same Cancel; wait for it here.
        Assert.IsType<RadioStatusViewModel>(shell.Screen);
    }

    [Fact]
    public async Task Switch_setup_asks_before_replacing_and_saves_each_change_at_once()
    {
        var shell = await OpenAsync();
        await SaveIc7300Async(await WizardAsync(shell), "HF Winlink");
        await SaveIc7300Async(await WizardAsync(shell), "VHF packet");
        await ((AsyncCommand)Assert.IsType<RadioStatusViewModel>(shell.Screen).Buttons[1].Command!).RunAsync(None);
        var s = Assert.IsType<SwitchSetupViewModel>(shell.Screen);
        Assert.Equal("Switch setup", shell.ScreenName);
        Assert.Equal("HF Winlink", s.InA);
        Assert.Equal("VHF packet", s.InB);

        // Putting VHF packet in Radio A asks first; Keep it changes nothing.
        s.Rows.Single(r => r.Name == "VHF packet").PutInACommand.Execute(null);
        Assert.True(s.IsAsking);
        Assert.Contains("\"HF Winlink\"", s.Question, StringComparison.Ordinal);
        s.KeepCommand.Execute(null);
        Assert.False(s.IsAsking);
        Assert.Equal("HF Winlink", (await SavedAsync()).Find((await SavedAsync()).SlotA!.Value)!.Name);

        // Replace: it moves to Radio A, and is never in both places.
        s.Rows.Single(r => r.Name == "VHF packet").PutInACommand.Execute(null);
        await s.ConfirmCommand.RunAsync(None);
        Assert.Equal("VHF packet", s.InA);
        Assert.Equal("Empty", s.InB);
        Assert.Equal("\"VHF packet\" is now in Radio A.", s.Notice);
        var saved = await SavedAsync();
        Assert.Equal("VHF packet", saved.Find(saved.SlotA!.Value)!.Name);
        Assert.Null(saved.SlotB);

        // An empty place takes a setup without asking.
        s.Rows.Single(r => r.Name == "HF Winlink").PutInBCommand.Execute(null);
        await s.LastChange;
        Assert.False(s.IsAsking);
        Assert.Equal("HF Winlink", s.InB);

        await s.EmptyACommand.RunAsync(None);
        Assert.Equal("Empty", s.InA);
        Assert.Null((await SavedAsync()).SlotA);
        Assert.Equal(2, (await SavedAsync()).Setups.Count);

        await s.BackCommand.RunAsync(None);
        Assert.IsType<RadioStatusViewModel>(shell.Screen);
    }

    private static async Task<SwitchSetupViewModel> SwitchAsync(ShellViewModel shell)
    {
        await shell.ShowSwitchSetupAsync(None);
        return Assert.IsType<SwitchSetupViewModel>(shell.Screen);
    }

    /// <summary>Saves "VHF packet": the Kenwood TM-D710(G) from Hamlib's list and a RigBlaster under Other, in Radio B.</summary>
    private static async Task SaveKenwoodAsync(RadioWizardViewModel w)
    {
        Pick(w, w.SlotChoices, "Radio B");
        Next(w, RadioWizardStep.Radio);
        Pick(w, w.RadioChoices, RadioWizardViewModel.SearchHamlib);
        await w.PendingRead!;
        w.SearchText = "d710";
        w.ChooseCommand.Execute(w.SearchResults[0]);
        Next(w, RadioWizardStep.Interface);
        Pick(w, w.InterfaceChoices, "Other");
        w.OtherBoxName = "RigBlaster Advantage";
        Pick(w, w.KeyingChoices, RadioCatalog.KeyingName(KeyingMethod.RadioControlCable));
        await PlugInAsync(w);
        Next(w, RadioWizardStep.Speed);
        Next(w, RadioWizardStep.FrequencyControl);
        Pick(w, w.TuningChoices, "The tablet sets the radio (Hamlib)");
        Next(w, RadioWizardStep.Notes);
        w.Cable = "Kenwood data cable";
        Next(w, RadioWizardStep.Name);
        w.SetupName = "VHF packet";
        Next(w, RadioWizardStep.Review);
        await w.SaveCommand.RunAsync(None);
    }

    [Fact]
    public async Task Change_opens_the_wizard_with_every_answer_filled_in_and_saves_the_same_setup()
    {
        var shell = await OpenAsync();
        await SaveIc7300Async(await WizardAsync(shell), "HF Winlink");
        await SaveKenwoodAsync(await WizardAsync(shell));
        var before = await SavedAsync();
        var id = before.Setups.Single(x => x.Name == "VHF packet").Id;

        var s = await SwitchAsync(shell);
        await s.Rows.Single(r => r.Name == "VHF packet").ChangeCommand.RunAsync(None);
        var w = Assert.IsType<RadioWizardViewModel>(shell.Screen);
        Assert.True(w.IsChanging);
        Assert.Equal("Change setup", shell.ScreenName);
        Assert.False(shell.CanGoHome);
        Assert.Equal(RadioSlot.B, w.ChosenSlot);
        Assert.Equal(2034, w.ChosenRadio!.HamlibModel);
        Assert.Equal("RigBlaster Advantage", w.ChosenInterface!.OtherName);
        Assert.Equal(KeyingMethod.RadioControlCable, w.ChosenInterface.Keying);
        Assert.Equal(FrequencyControl.Hamlib, w.Draft.FrequencyControl);
        Assert.Equal("Kenwood data cable", w.Cable);
        Assert.Equal("VHF packet", w.SetupName);
        Assert.Null(w.Warning); // its own place is not "taken"

        // Change the name and the speed only, then save from the review.
        for (var i = 0; i < 2; i++)
        {
            w.NextCommand.Execute(null);
        }

        await PlugInAsync(w);
        Next(w, RadioWizardStep.Speed);
        Pick(w, w.SpeedChoices, "9600 baud");
        for (var i = 0; i < 3; i++)
        {
            w.NextCommand.Execute(null);
        }

        w.SetupName = "VHF packet fast";
        Next(w, RadioWizardStep.Review);
        Assert.Equal("Save changes", w.SaveButtonText);
        await w.SaveCommand.RunAsync(None);

        Assert.IsType<SwitchSetupViewModel>(shell.Screen);
        Assert.Equal("Saved the changes to \"VHF packet fast\", now in Radio B. Nothing was transmitted.", shell.Message);
        var after = await SavedAsync();
        Assert.Equal(2, after.Setups.Count);
        var changed = after.Find(id)!;
        Assert.Equal("VHF packet fast", changed.Name);
        Assert.Equal(PacketSpeed.Baud9600, changed.Speed);
        Assert.Equal("Kenwood data cable", changed.Notes.Cable);
        Assert.Equal(id, after.SlotB);
        Assert.Single(after.AddedRadios);
        Assert.Single(after.AddedInterfaces);
    }

    [Fact]
    public async Task Cancel_while_changing_goes_back_to_Switch_setup_and_changes_nothing()
    {
        var shell = await OpenAsync();
        await SaveIc7300Async(await WizardAsync(shell), "HF Winlink");
        var s = await SwitchAsync(shell);
        await s.Rows[0].ChangeCommand.RunAsync(None);
        var w = Assert.IsType<RadioWizardViewModel>(shell.Screen);
        w.SetupName = "Something else";
        await w.CancelCommand.RunAsync(None);
        Assert.IsType<SwitchSetupViewModel>(shell.Screen);
        Assert.Equal("HF Winlink", Assert.Single((await SavedAsync()).Setups).Name);
    }

    [Fact]
    public async Task A_setup_whose_radio_was_removed_from_the_list_keeps_it_when_changed()
    {
        var shell = await OpenAsync();
        await SaveKenwoodAsync(await WizardAsync(shell));
        await (await SwitchAsync(shell)).AddedCommand.RunAsync(None);
        var added = Assert.IsType<AddedItemsViewModel>(shell.Screen);
        added.Radios[0].RemoveCommand.Execute(null);
        await added.ConfirmCommand.RunAsync(None);
        Assert.Empty((await SavedAsync()).AddedRadios);

        var s = await SwitchAsync(shell);
        await s.Rows[0].ChangeCommand.RunAsync(None);
        var w = Assert.IsType<RadioWizardViewModel>(shell.Screen);
        Assert.Equal(2034, w.ChosenRadio!.HamlibModel);
        Assert.Contains(w.RadioChoices, c => c.Title == "Kenwood TM-D710(G)" && c.IsSelected);
    }

    [Fact]
    public async Task Delete_asks_first_and_then_removes_the_setup_and_empties_its_place()
    {
        var shell = await OpenAsync();
        await SaveIc7300Async(await WizardAsync(shell), "HF Winlink");
        await SaveKenwoodAsync(await WizardAsync(shell));
        var s = await SwitchAsync(shell);

        s.Rows.Single(r => r.Name == "VHF packet").DeleteCommand.Execute(null);
        Assert.True(s.IsAsking);
        Assert.Equal("Delete", s.ConfirmLabel);
        Assert.Contains("Radio B will be empty", s.Question, StringComparison.Ordinal);
        Assert.Contains("cannot be undone", s.Question, StringComparison.Ordinal);
        s.KeepCommand.Execute(null);
        Assert.Equal(2, (await SavedAsync()).Setups.Count);

        s.Rows.Single(r => r.Name == "VHF packet").DeleteCommand.Execute(null);
        await s.ConfirmCommand.RunAsync(None);
        Assert.Equal("\"VHF packet\" was deleted.", s.Notice);
        Assert.Equal("Empty", s.InB);
        var saved = await SavedAsync();
        Assert.Equal("HF Winlink", Assert.Single(saved.Setups).Name);
        Assert.Null(saved.SlotB);
        Assert.Single(saved.AddedRadios); // the radio and box stay in the lists
        Assert.Single(saved.AddedInterfaces);
    }

    [Fact]
    public async Task Added_radios_and_boxes_can_be_renamed_everywhere_and_removed_asking_first_when_used()
    {
        var shell = await OpenAsync();
        await (await SwitchAsync(shell)).AddedCommand.RunAsync(None);
        Assert.True(Assert.IsType<AddedItemsViewModel>(shell.Screen).HasNone);

        await SaveKenwoodAsync(await WizardAsync(shell));
        await (await SwitchAsync(shell)).AddedCommand.RunAsync(None);
        var a = Assert.IsType<AddedItemsViewModel>(shell.Screen);
        Assert.Equal("Added radios and boxes", shell.ScreenName);
        var radio = Assert.Single(a.Radios);
        Assert.Equal("Kenwood TM-D710(G)", radio.Name);
        Assert.Equal("Used by: \"VHF packet\".", radio.UsedBy);

        // Rename the radio: the new name shows in the list and on the setup.
        radio.RenameCommand.Execute(null);
        Assert.True(a.IsRenaming);
        a.NewName = "Mobile D710";
        await a.SaveNameCommand.RunAsync(None);
        Assert.Equal("Mobile D710", a.Radios[0].Name);
        Assert.Equal("Mobile D710", Assert.Single((await SavedAsync()).Setups).Radio.DisplayName);

        // A blank name brings back maker and model.
        a.Radios[0].RenameCommand.Execute(null);
        a.NewName = " ";
        await a.SaveNameCommand.RunAsync(None);
        Assert.Equal("Kenwood TM-D710(G)", a.Radios[0].Name);

        // A box needs a name: blank is refused and nothing changes.
        a.Boxes[0].RenameCommand.Execute(null);
        a.NewName = "";
        await a.SaveNameCommand.RunAsync(None);
        Assert.Equal(RadioSetupRules.MissingBoxName, a.Notice);
        Assert.Equal("RigBlaster Advantage", Assert.Single((await SavedAsync()).AddedInterfaces).OtherName);
        a.NewName = "RigBlaster";
        await a.SaveNameCommand.RunAsync(None);
        Assert.Equal("RigBlaster", Assert.Single((await SavedAsync()).Setups).Interface.OtherName);

        // Removing a box that a setup uses asks first; Keep it changes nothing; Remove keeps the setup working.
        a.Boxes[0].RemoveCommand.Execute(null);
        Assert.True(a.IsAsking);
        Assert.Contains("\"VHF packet\"", a.Question, StringComparison.Ordinal);
        a.KeepCommand.Execute(null);
        Assert.Single((await SavedAsync()).AddedInterfaces);
        a.Boxes[0].RemoveCommand.Execute(null);
        await a.ConfirmCommand.RunAsync(None);
        var saved = await SavedAsync();
        Assert.Empty(saved.AddedInterfaces);
        Assert.Equal("RigBlaster", Assert.Single(saved.Setups).Interface.OtherName);
        Assert.False(a.HasBoxes);

        await a.BackCommand.RunAsync(None);
        Assert.IsType<SwitchSetupViewModel>(shell.Screen);
    }

    [Fact]
    public async Task An_added_radio_no_setup_uses_is_removed_without_asking()
    {
        var shell = await OpenAsync();
        await SaveKenwoodAsync(await WizardAsync(shell));
        var s = await SwitchAsync(shell);
        s.Rows[0].DeleteCommand.Execute(null);
        await s.ConfirmCommand.RunAsync(None);
        await s.AddedCommand.RunAsync(None);
        var a = Assert.IsType<AddedItemsViewModel>(shell.Screen);
        Assert.Equal(AddedItemsViewModel.NotUsed, a.Radios[0].UsedBy);
        a.Radios[0].RemoveCommand.Execute(null);
        Assert.False(a.IsAsking);
        await a.LastChange;
        Assert.Empty((await SavedAsync()).AddedRadios);
        Assert.False(a.HasRadios);
    }

    private sealed class NoLinks : ILinkOpener
    {
        public Task<bool> OpenAsync(Uri address) => Task.FromResult(false);
    }
}
