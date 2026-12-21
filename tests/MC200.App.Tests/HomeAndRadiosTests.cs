// SPDX-License-Identifier: AGPL-3.0-only
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.Tests;

/// <summary>The Home screen (D34) and the Radio status page (D18), driven the way an operator would.</summary>
public sealed class HomeAndRadiosTests : IDisposable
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

    private async Task<ShellViewModel> OpenAsync()
    {
        var shell = new ShellViewModel(new DeploymentStore(_folder), new RadioLibraryStore(Path.Combine(_folder, "radios")), new PracticeRigs(),
            TimeProvider.System, new SimulatedDeviceStatus(), new NoLinks());
        await shell.InitializeAsync(None);
        return shell;
    }

    private static async Task<ShiftViewModel> StartPracticeAsync(ShellViewModel shell)
    {
        await Assert.IsType<HomeViewModel>(shell.Screen).DeploymentCommand.RunAsync(None);
        Assert.IsType<StartViewModel>(shell.Screen).StartPracticeCommand.Execute(null);
        var setup = Assert.IsType<SetupViewModel>(shell.Screen);
        setup.Callsign = "KE4CON";
        setup.NextCommand.Execute(null);
        setup.NextCommand.Execute(null);
        setup.ChooseCommand.Execute(setup.Assignments[0]);
        for (var i = 0; i < 3; i++)
        {
            setup.NextCommand.Execute(null);
        }

        await setup.StartShiftCommand.RunAsync(None);
        return Assert.IsType<ShiftViewModel>(shell.Screen);
    }

    [Fact]
    public async Task The_program_opens_on_Home_with_six_tiles_in_order()
    {
        var shell = await OpenAsync();
        var home = Assert.IsType<HomeViewModel>(shell.Screen);
        Assert.Equal("Home", shell.ScreenName);
        Assert.Equal(["Deployment", "Radios", "Winlink", "APRS", "MeshCore", "Help"], home.Tiles.Select(t => t.Title));
        Assert.Equal([true, true, false, false, false, true], home.Tiles.Select(t => t.IsAvailable));
        Assert.All(home.Tiles.Where(t => !t.IsAvailable), t => Assert.Equal(HomeViewModel.ComingLater, t.Detail));
        Assert.False(home.Tiles[0].IsAlert);
    }

    [Fact]
    public async Task An_open_deployment_shows_on_its_tile_after_a_restart()
    {
        await StartPracticeAsync(await OpenAsync());
        var home = Assert.IsType<HomeViewModel>((await OpenAsync()).Screen);
        Assert.True(home.Tiles[0].IsAlert);
        Assert.StartsWith("OPEN: PRACTICE - Drill", home.Tiles[0].Detail, StringComparison.Ordinal);
        Assert.Contains("KE4CON", home.Tiles[0].Detail, StringComparison.Ordinal);
    }

    /// <summary>
    /// Regression guard: going Home mid-shift and back through Deployment → Resume must bring back every entry,
    /// read from the save, never an older copy (losing log entries would break P4).
    /// </summary>
    [Fact]
    public async Task Home_mid_shift_then_Resume_keeps_every_entry()
    {
        var shell = await OpenAsync();
        var shift = await StartPracticeAsync(shell);
        shift.EntryText = "Checked in with net control";
        await shift.AddEntryCommand.RunAsync(None);

        await shell.GoHomeCommand.RunAsync(None);
        var home = Assert.IsType<HomeViewModel>(shell.Screen);
        Assert.True(home.Tiles[0].IsAlert);
        await home.DeploymentCommand.RunAsync(None);
        Assert.IsType<StartViewModel>(shell.Screen).ResumeCommand.Execute(null);
        var resumed = Assert.IsType<ShiftViewModel>(shell.Screen);
        resumed.EntryText = "Radio check good";
        await resumed.AddEntryCommand.RunAsync(None);

        var saved = (await new DeploymentStore(_folder).LoadCurrentAsync(None)).Deployment;
        Assert.Equal(["Checked in with net control", "Radio check good"], saved!.Log.Select(e => e.Text));
    }

    [Fact]
    public async Task Home_is_unavailable_only_while_setting_up_a_deployment()
    {
        var shell = await OpenAsync();
        Assert.True(shell.CanGoHome);
        await Assert.IsType<HomeViewModel>(shell.Screen).DeploymentCommand.RunAsync(None);
        Assert.True(shell.CanGoHome);
        Assert.IsType<StartViewModel>(shell.Screen).StartPracticeCommand.Execute(null);
        Assert.False(shell.CanGoHome);
        Assert.False(shell.GoHomeCommand.CanExecute(null));
        await shell.GoHomeCommand.RunAsync(None);
        Assert.IsType<SetupViewModel>(shell.Screen);
    }

    [Fact]
    public async Task Radios_with_nothing_saved_shows_three_cards_not_connected()
    {
        var shell = await OpenAsync();
        await Assert.IsType<HomeViewModel>(shell.Screen).RadiosCommand.RunAsync(None);
        var radios = Assert.IsType<RadioStatusViewModel>(shell.Screen);
        Assert.Equal("Radios", shell.ScreenName);
        Assert.Equal(["Radio A", "Radio B", "MeshCore"], radios.Cards.Select(c => c.Title));
        Assert.Equal(["HF", "VHF/UHF", "Built in"], radios.Cards.Select(c => c.Band));
        Assert.All(radios.Cards, c => Assert.Equal(RadioStatusViewModel.NotConnected, c.Setup));
        Assert.All(radios.Cards, c => Assert.Equal("Not yet", c.Tested));
        Assert.Equal("No radio setups saved yet.", radios.SavedSummary);
        Assert.Equal(["Radio Setup Wizard", "Switch setup", "Set up sockets", "Winlink (Pat)", "APRS", "MeshCore", "Radio log"], radios.Buttons.Select(b => b.Title));
        Assert.Equal([true, false, true, false, false, false, false], radios.Buttons.Select(b => b.IsAvailable));
        Assert.All(radios.Cards.Take(2), c => Assert.Equal(BoxFinder.NothingInPlace, c.Detected));
        Assert.Equal(RadioStatusViewModel.SaveOneFirst, radios.Buttons[1].Detail);
    }

    [Fact]
    public async Task A_saved_setup_in_Radio_A_shows_on_its_card_in_words()
    {
        var setup = new RadioSetup
        {
            Id = Guid.NewGuid(),
            Name = "HF Winlink",
            Radio = RadioCatalog.FixedRadios[1],
            Interface = new InterfaceChoice(InterfaceKind.SignaLinkUsb),
        };
        var library = RadioLibrary.Empty.SaveSetup(setup).Library.AssignSlot(setup.Id, RadioSlot.A).Library;
        Assert.Null(await new RadioLibraryStore(Path.Combine(_folder, "radios")).SaveAsync(library, None));

        var shell = await OpenAsync();
        await Assert.IsType<HomeViewModel>(shell.Screen).RadiosCommand.RunAsync(None);
        var card = Assert.IsType<RadioStatusViewModel>(shell.Screen).Cards[0];
        Assert.Equal("HF Winlink", card.Setup);
        Assert.Equal("Yes: Icom IC-7300, SignaLink USB", card.Configured);
        // On a computer that is not the tablet, the card says so instead of pretending (D35).
        Assert.Equal("Detected: not checked. " + UsbDeviceList.NotLinux, card.Detected);
        Assert.False(card.HasChecks);
        Assert.Equal("Not yet", card.Tested);
        Assert.Equal(RadioStatusViewModel.NotConnected, Assert.IsType<RadioStatusViewModel>(shell.Screen).Cards[1].Setup);
    }

    [Fact]
    public async Task Stop_transmit_always_answers_and_says_nothing_is_transmitting()
    {
        var shell = await OpenAsync();
        await Assert.IsType<HomeViewModel>(shell.Screen).RadiosCommand.RunAsync(None);
        var radios = Assert.IsType<RadioStatusViewModel>(shell.Screen);
        Assert.True(radios.StopAllCommand.CanExecute(null));
        radios.Cards[0].StopCommand.Execute(null);
        Assert.Equal(RadioStatusViewModel.NothingTransmitting, shell.Message);
        shell.DismissMessageCommand.Execute(null);
        radios.StopAllCommand.Execute(null);
        Assert.Equal(RadioStatusViewModel.NothingTransmitting, shell.Message);
    }

    [Fact]
    public async Task A_damaged_radio_save_is_reported_on_the_Radios_page()
    {
        var radios = Path.Combine(_folder, "radios");
        Directory.CreateDirectory(radios);
        await File.WriteAllTextAsync(Path.Combine(radios, RadioLibraryStore.CurrentFileName), "{ half");
        var shell = await OpenAsync();
        await Assert.IsType<HomeViewModel>(shell.Screen).RadiosCommand.RunAsync(None);
        var page = Assert.IsType<RadioStatusViewModel>(shell.Screen);
        Assert.True(page.HasNotice);
        Assert.Contains(radios, page.Notice, StringComparison.Ordinal);

        // Nothing new is saved over setups that cannot be read (P4): both buttons stay gray and say why.
        Assert.False(page.Buttons[0].IsAvailable);
        Assert.False(page.Buttons[1].IsAvailable);
        Assert.Equal(RadioStatusViewModel.CannotReadSetups, page.Buttons[0].Detail);
        await shell.ShowRadioWizardAsync(None);
        Assert.IsType<RadioStatusViewModel>(shell.Screen);
        Assert.Contains(radios, shell.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_Help_tile_offers_the_same_three_entries_as_the_Help_button()
    {
        var shell = await OpenAsync();
        Assert.IsType<HomeViewModel>(shell.Screen).HelpCommand.Execute(null);
        var help = Assert.IsType<HelpViewModel>(shell.Screen);
        Assert.Equal("Help", shell.ScreenName);
        Assert.Same(shell.OpenManualCommand, help.OpenManualCommand);
        Assert.Same(shell.OpenWhatsNewCommand, help.OpenWhatsNewCommand);
        Assert.Same(shell.OpenAboutCommand, help.OpenAboutCommand);
    }

    private sealed class NoLinks : ILinkOpener
    {
        public Task<bool> OpenAsync(Uri address) => Task.FromResult(false);
    }
}
