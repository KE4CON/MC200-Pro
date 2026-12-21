// SPDX-License-Identifier: AGPL-3.0-only
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.Tests;

/// <summary>The Detected line, the unplugged note and beep, and Set up sockets (D35), with a pretend device list.</summary>
public sealed class SocketCheckTests : IDisposable
{
    private static readonly CancellationToken None = CancellationToken.None;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "mc200-app-tests", Guid.NewGuid().ToString("N"));
    private readonly PracticeUsb _usb = new();
    private readonly CountingBeeper _beeper = new();

    private string RadiosFolder => Path.Combine(_folder, "radios");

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

    private static RadioSetup Setup(string name, InterfaceKind box = InterfaceKind.RadioOwnUsb) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Radio = RadioCatalog.FixedRadios[1],
        Interface = new InterfaceChoice(box),
    };

    /// <summary>Saves "HF Winlink" in Radio A, with the Radio A socket taught as 1-1.3 and Radio B as 1-1.4 unless told otherwise.</summary>
    private async Task<RadioSetup> SaveAsync(bool teach = true)
    {
        var setup = Setup("HF Winlink");
        var library = RadioLibrary.Empty.SaveSetup(setup).Library.AssignSlot(setup.Id, RadioSlot.A).Library;
        if (teach)
        {
            library = library.SetSocketPorts(RadioSlot.A, ["1-1.3"]).Library.SetSocketPorts(RadioSlot.B, ["1-1.4"]).Library;
        }

        Assert.Null(await new RadioLibraryStore(RadiosFolder).SaveAsync(library, None));
        return setup;
    }

    private async Task<ShellViewModel> OpenAsync(IUsbDeviceSource? usb = null)
    {
        var shell = new ShellViewModel(new DeploymentStore(_folder), new RadioLibraryStore(RadiosFolder), new PracticeRigs(),
            TimeProvider.System, new SimulatedDeviceStatus(), new NoLinks(), usb ?? _usb, _beeper);
        await shell.InitializeAsync(None);
        return shell;
    }

    private static async Task<RadioStatusViewModel> RadiosAsync(ShellViewModel shell)
    {
        await shell.ShowRadiosAsync(None);
        return Assert.IsType<RadioStatusViewModel>(shell.Screen);
    }

    [Fact]
    public async Task The_card_says_found_and_then_what_to_check_when_the_box_is_gone()
    {
        await SaveAsync();
        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        var shell = await OpenAsync();
        var radios = await RadiosAsync(shell);
        Assert.Equal("Detected: a sound card is in the Radio A socket (Burr-Brown from TI USB Audio CODEC, with a serial port).", radios.Cards[0].Detected);
        Assert.False(radios.Cards[0].HasChecks);
        Assert.Equal(BoxFinder.NothingInPlace, radios.Cards[1].Detected);

        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        var card = radios.Cards[0];
        Assert.Equal("Detected: Radio's own USB not found in the Radio A socket.", card.Detected);
        Assert.True(card.HasChecks);
        Assert.Contains("• Icom IC-7300 switched on?", card.Checks, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unplugging_during_a_shift_shows_the_note_and_beeps_once_and_plugging_back_clears_it()
    {
        await SaveAsync();
        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        var shell = await OpenAsync();
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxAlert);

        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        Assert.Equal("Radio A: the Icom IC-7300's USB cable was unplugged. Plug it back into the socket marked Radio A.", shell.BoxAlert);
        Assert.Equal(1, _beeper.Count);
        Assert.Equal(1, shell.Beeps);

        // Still gone: the note stays, no second beep.
        await shell.CheckBoxesAsync(None);
        Assert.True(shell.HasBoxAlert);
        Assert.Equal(1, _beeper.Count);

        // Plugged back in: the note goes away by itself.
        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxAlert);

        // Gone again: a new note and a new beep; OK clears the note.
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        Assert.Equal(2, _beeper.Count);
        shell.DismissBoxAlertCommand.Execute(null);
        Assert.False(shell.HasBoxAlert);
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxAlert);
        Assert.Equal(2, _beeper.Count);
    }

    [Fact]
    public async Task No_note_or_beep_when_the_box_was_never_found_or_the_setup_was_switched()
    {
        var first = await SaveAsync();
        var shell = await OpenAsync();
        await shell.CheckBoxesAsync(None); // never found: nothing to warn about
        Assert.False(shell.HasBoxAlert);

        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        await shell.CheckBoxesAsync(None);

        // The operator switches Radio A to another setup and unplugs the old box: no alarm for the old one.
        var store = new RadioLibraryStore(RadiosFolder);
        var other = Setup("HF spare", InterfaceKind.SignaLinkUsb);
        var library = (await store.LoadAsync(None)).Library.SaveSetup(other).Library.AssignSlot(other.Id, RadioSlot.A, replace: true).Library;
        Assert.Null(await store.SaveAsync(library, None));
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxAlert);
        Assert.Equal(0, _beeper.Count);
        Assert.NotEqual(first.Id, other.Id);
    }

    [Fact]
    public async Task An_untaught_socket_says_so_and_a_failing_reader_never_stops_the_program()
    {
        await SaveAsync(teach: false);
        var shell = await OpenAsync();
        var radios = await RadiosAsync(shell);
        Assert.Equal(BoxFinder.NotTaughtWords("Radio A"), radios.Cards[0].Detected);

        var broken = await OpenAsync(new BrokenUsb());
        var cards = await RadiosAsync(broken);
        Assert.Equal("Detected: not checked. The device list broke.", cards.Cards[0].Detected);
    }

    [Fact]
    public async Task Set_up_sockets_learns_a_socket_from_the_box_plugged_in_and_saves_it()
    {
        await SaveAsync(teach: false);
        var shell = await OpenAsync();
        var radios = await RadiosAsync(shell);
        Assert.Equal(RadioStatusViewModel.SocketsDetail, radios.Buttons.Single(b => b.Title == "Set up sockets").Detail);
        await shell.ShowSocketsAsync(None);
        var s = Assert.IsType<SocketsViewModel>(shell.Screen);
        Assert.Equal("Set up sockets", shell.ScreenName);
        Assert.Equal("Radio A socket: " + SocketsViewModel.NotSet, s.StatusA);

        s.TeachACommand.Execute(null);
        Assert.Equal(SocketStep.Empty, s.Step);
        Assert.Contains("Unplug", s.Instruction, StringComparison.Ordinal);
        await s.StepCommand.RunAsync(None); // the socket is empty
        Assert.Equal(SocketStep.Plug, s.Step);
        Assert.Equal("It is plugged in", s.ButtonText);

        await s.StepCommand.RunAsync(None); // nothing plugged in yet
        Assert.Equal(BoxFinder.NothingNew, s.Notice);
        Assert.Equal(SocketStep.Plug, s.Step);

        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        await s.StepCommand.RunAsync(None);
        Assert.Equal(SocketStep.Choose, s.Step);
        Assert.Equal("Radio A socket: " + SocketsViewModel.IsSet, s.StatusA);
        Assert.Equal(["1-1.3"], (await new RadioLibraryStore(RadiosFolder).LoadAsync(None)).Library.SocketA);

        // The same socket cannot also be Radio B: refused, nothing saved.
        s.TeachBCommand.Execute(null);
        _usb.Listing = PracticeUsb.Nothing;
        await s.StepCommand.RunAsync(None);
        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        await s.StepCommand.RunAsync(None);
        Assert.Equal(RadioLibrary.SocketUsedByOther, s.Notice);
        Assert.Empty((await new RadioLibraryStore(RadiosFolder).LoadAsync(None)).Library.SocketB);

        // Forget it clears the socket.
        await s.ClearACommand.RunAsync(None);
        Assert.Equal("Radio A socket: " + SocketsViewModel.NotSet, s.StatusA);
        Assert.Empty((await new RadioLibraryStore(RadiosFolder).LoadAsync(None)).Library.SocketA);
    }

    [Fact]
    public async Task Set_up_sockets_on_a_computer_that_is_not_the_tablet_says_so_and_changes_nothing()
    {
        await SaveAsync(teach: false);
        var shell = await OpenAsync(new LinuxUsbDeviceSource(isLinux: false));
        await shell.ShowSocketsAsync(None);
        var s = Assert.IsType<SocketsViewModel>(shell.Screen);
        s.TeachBCommand.Execute(null);
        await s.StepCommand.RunAsync(None);
        Assert.Equal(UsbDeviceList.NotLinux, s.Notice);
        Assert.Equal(SocketStep.Choose, s.Step);
        Assert.Empty((await new RadioLibraryStore(RadiosFolder).LoadAsync(None)).Library.SocketB);
    }

    [Fact]
    public void Each_card_puts_STOP_TRANSMIT_above_the_lines_that_can_grow()
    {
        // Found in the 10-inch picture: four what-to-check lines pushed STOP TRANSMIT below the bottom edge (D18, P10).
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MC200.slnx")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        var xaml = File.ReadAllText(Path.Combine(dir.FullName, "src", "MC200.App", "Views", "RadioStatusView.axaml"));
        var stop = xaml.IndexOf("Content=\"STOP TRANSMIT\"", StringComparison.Ordinal);
        Assert.True(stop > 0, "each card must have STOP TRANSMIT");
        foreach (var growing in new[] { "{Binding Detected}", "{Binding Checks}", "Configured: {0}", "Tested: {0}" })
        {
            var at = xaml.IndexOf(growing, StringComparison.Ordinal);
            Assert.True(at > stop, $"STOP TRANSMIT must come before {growing}");
        }
    }

    [Fact]
    public void The_beep_is_a_valid_short_wave_file()
    {
        var wave = Tone.Wave(880, 0.25);
        Assert.Equal("RIFF"u8.ToArray(), wave[..4]);
        Assert.Equal("WAVE"u8.ToArray(), wave[8..12]);
        Assert.Equal(44 + ((int)(Tone.Rate * 0.25) * 2), wave.Length);
        Assert.Equal(wave.Length - 8, BitConverter.ToInt32(wave, 4));
    }

    private sealed class CountingBeeper : IBeeper
    {
        public int Count { get; private set; }

        public bool Beep()
        {
            Count++;
            return true;
        }
    }

    private sealed class BrokenUsb : IUsbDeviceSource
    {
        public Task<UsbListing> ReadAsync(CancellationToken cancellationToken) => throw new IOException("The device list broke.");
    }

    private sealed class NoLinks : ILinkOpener
    {
        public Task<bool> OpenAsync(Uri address) => Task.FromResult(false);
    }
}
