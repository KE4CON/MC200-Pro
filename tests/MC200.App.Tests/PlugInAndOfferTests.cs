// SPDX-License-Identifier: AGPL-3.0-only
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.Tests;

/// <summary>
/// The wizard's "Plug the box into the Radio A socket now" step and the offer of a matching setup when a box is
/// plugged in (D35), acted out with a pretend device list as if on the tablet.
/// </summary>
public sealed class PlugInAndOfferTests : IDisposable
{
    private static readonly CancellationToken None = CancellationToken.None;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "mc200-app-tests", Guid.NewGuid().ToString("N"));
    private readonly PracticeUsb _usb = new();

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

    private static readonly BoxSeen Codec = new("08bb", "29b3", "Burr-Brown from TI", "USB Audio CODEC", HasSerialPort: true);

    private static RadioSetup Setup(string name, BoxSeen? seen = null) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Radio = RadioCatalog.FixedRadios[1],
        Interface = new InterfaceChoice(InterfaceKind.RadioOwnUsb),
        Seen = seen,
    };

    /// <summary>Saves the library with the Radio A socket taught as 1-1.3 and Radio B as 1-1.4 unless told otherwise.</summary>
    private async Task SaveAsync(RadioLibrary library, bool teach = true)
    {
        if (teach)
        {
            library = library.SetSocketPorts(RadioSlot.A, ["1-1.3"]).Library.SetSocketPorts(RadioSlot.B, ["1-1.4"]).Library;
        }

        Assert.Null(await new RadioLibraryStore(RadiosFolder).SaveAsync(library, None));
    }

    private Task<RadioLibrary> SavedAsync() =>
        new RadioLibraryStore(RadiosFolder).LoadAsync(None).ContinueWith(t => t.Result.Library, TaskScheduler.Default);

    private async Task<ShellViewModel> OpenAsync()
    {
        var shell = new ShellViewModel(new DeploymentStore(_folder), new RadioLibraryStore(RadiosFolder), new PracticeRigs(),
            TimeProvider.System, new SimulatedDeviceStatus(), new NoLinks(), _usb, new SilentBeeper());
        await shell.InitializeAsync(None);
        return shell;
    }

    /// <summary>Radios → Radio Setup Wizard → Radio A → IC-7300 → the given box → the plug-in step.</summary>
    private static async Task<RadioWizardViewModel> ToPlugInAsync(ShellViewModel shell, string box = "Radio's own USB")
    {
        await shell.ShowRadioWizardAsync(None);
        var w = Assert.IsType<RadioWizardViewModel>(shell.Screen);
        w.ChooseCommand.Execute(w.SlotChoices.Single(c => c.Title == "Radio A"));
        w.NextCommand.Execute(null);
        w.ChooseCommand.Execute(w.RadioChoices.Single(c => c.Title == "Icom IC-7300"));
        w.NextCommand.Execute(null);
        w.ChooseCommand.Execute(w.InterfaceChoices.Single(c => c.Title == box));
        w.NextCommand.Execute(null);
        if (w.Step == RadioWizardStep.PlugIn)
        {
            await w.PendingLook!;
        }

        return w;
    }

    /// <summary>From the program question to Save, with a name.</summary>
    private static async Task FinishAsync(RadioWizardViewModel w, string name)
    {
        while (w.Step != RadioWizardStep.Name)
        {
            w.NextCommand.Execute(null);
        }

        w.SetupName = name;
        w.NextCommand.Execute(null);
        Assert.Equal(RadioWizardStep.Review, w.Step);
        await w.SaveCommand.RunAsync(None);
    }

    [Fact]
    public async Task The_wizard_waits_for_the_box_in_its_socket_and_saves_what_it_says()
    {
        await SaveAsync(RadioLibrary.Empty);
        var shell = await OpenAsync();
        var w = await ToPlugInAsync(shell);
        Assert.Equal("Step 4 of 10", w.StepText);
        Assert.Equal("Plug the box into the Radio A socket now", w.Question);
        Assert.StartsWith("Not seen yet. Plug the box's USB cable into the socket marked Radio A.", w.PlugWords, StringComparison.Ordinal);
        w.NextCommand.Execute(null);
        Assert.Equal(RadioWizardStep.PlugIn, w.Step);
        Assert.Equal(RadioWizardViewModel.PlugOrSkip, w.Blocker);

        // In the wrong socket: says which, and still waits.
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        await shell.CheckBoxesAsync(None);
        Assert.Equal("A sound card is in the Radio B socket, not the Radio A socket. Move it to the socket marked Radio A.", w.PlugWords);
        Assert.False(w.IsBoxFound);

        // In the right socket: found, in words, and Next goes on.
        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        await shell.CheckBoxesAsync(None);
        Assert.Equal("Found: a sound card is in the Radio A socket (Burr-Brown from TI USB Audio CODEC, with a serial port). Tap Next.", w.PlugWords);
        Assert.True(w.IsBoxFound);
        w.NextCommand.Execute(null);
        Assert.Equal(RadioWizardStep.Program, w.Step);

        await FinishAsync(w, "HF Winlink");
        var saved = Assert.Single((await SavedAsync()).Setups);
        Assert.Equal(Codec, saved.Seen);
    }

    [Fact]
    public async Task The_check_can_be_skipped_and_the_review_says_so()
    {
        await SaveAsync(RadioLibrary.Empty);
        var shell = await OpenAsync();
        var w = await ToPlugInAsync(shell);
        w.SkipPlugCommand.Execute(null);
        Assert.Equal(RadioWizardStep.Program, w.Step);
        while (w.Step != RadioWizardStep.Review)
        {
            if (w.Step == RadioWizardStep.Name)
            {
                w.SetupName = "HF Winlink";
            }

            w.NextCommand.Execute(null);
        }

        Assert.Contains(w.Review, l => l is { Label: "Box checked", Value: "Skipped" });
        await w.SaveCommand.RunAsync(None);
        Assert.Null(Assert.Single((await SavedAsync()).Setups).Seen);
    }

    [Fact]
    public async Task An_untaught_socket_or_a_box_inside_the_unit_does_not_hold_up_the_wizard()
    {
        await SaveAsync(RadioLibrary.Empty, teach: false);
        var shell = await OpenAsync();
        var w = await ToPlugInAsync(shell);
        Assert.StartsWith("The Radio A socket has not been set up on this tablet", w.PlugWords, StringComparison.Ordinal);
        Assert.Null(w.Blocker);

        // The DigiRig Zero is inside the unit: no plug-in step, one step fewer.
        var zero = await ToPlugInAsync(shell, "DigiRig Zero");
        Assert.Equal(RadioWizardStep.Program, zero.Step);
        Assert.Equal("Step 4 of 9", zero.StepText);
        zero.BackCommand.Execute(null);
        Assert.Equal(RadioWizardStep.Interface, zero.Step);
    }

    [Fact]
    public async Task A_new_box_offers_its_setup_and_only_Yes_puts_it_in_the_place()
    {
        var hf = Setup("HF Winlink");
        var vhf = Setup("VHF packet", Codec);
        await SaveAsync(RadioLibrary.Empty with { Setups = [hf, vhf], SlotB = hf.Id });
        var shell = await OpenAsync();
        await shell.ShowRadiosAsync(None);

        // A box already plugged in when the program starts is not offered.
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        var fresh = await OpenAsync();
        await fresh.CheckBoxesAsync(None);
        Assert.False(fresh.HasBoxOffer);

        // Plugged in during the shift: offered, nothing changed yet.
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        await shell.CheckBoxesAsync(None);
        Assert.True(shell.HasBoxOffer);
        Assert.Equal("A box was plugged into the Radio B socket. It looks like the box of \"VHF packet\". Put \"VHF packet\" in Radio B?", shell.BoxOffer!.Words);
        Assert.Equal(["Yes"], shell.BoxOffer.Choices.Select(c => c.Text));
        Assert.Equal(hf.Id, (await SavedAsync()).SlotB);

        // Not now changes nothing; unplugging takes an offer away.
        shell.BoxOffer.NotNowCommand.Execute(null);
        Assert.False(shell.HasBoxOffer);
        Assert.Equal(hf.Id, (await SavedAsync()).SlotB);
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        await shell.CheckBoxesAsync(None);
        Assert.True(shell.HasBoxOffer);
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxOffer);

        // Yes: put in its place and saved at once; the setup that was there stays saved.
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        await shell.CheckBoxesAsync(None);
        shell.BoxOffer!.Choices[0].Command.Execute(null);
        await shell.PendingOffer!;
        Assert.False(shell.HasBoxOffer);
        Assert.Equal("Put \"VHF packet\" in Radio B. \"HF Winlink\" stays saved. Nothing was transmitted.", shell.Message);
        var saved = await SavedAsync();
        Assert.Equal(vhf.Id, saved.SlotB);
        Assert.Equal(2, saved.Setups.Count);
        Assert.Equal("VHF packet", Assert.IsType<RadioStatusViewModel>(shell.Screen).Cards[1].Setup);

        // Already in its place: nothing more to offer.
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxOffer);
    }

    [Fact]
    public async Task Look_alike_boxes_offer_a_choice_and_the_wizard_is_never_interrupted()
    {
        var vhf = Setup("VHF packet", Codec);
        var aprs = Setup("APRS", Codec);
        await SaveAsync(RadioLibrary.Empty with { Setups = [vhf, aprs] });
        var shell = await OpenAsync();
        await shell.CheckBoxesAsync(None);

        // Plugged in while the wizard is open: that is the wizard's job, no offer.
        await ToPlugInAsync(shell);
        _usb.Listing = PracticeUsb.BoxIn("1-1.3");
        await shell.CheckBoxesAsync(None);
        Assert.False(shell.HasBoxOffer);

        await shell.ShowRadiosAsync(None);
        _usb.Listing = PracticeUsb.Nothing;
        await shell.CheckBoxesAsync(None);
        _usb.Listing = PracticeUsb.BoxIn("1-1.4");
        await shell.CheckBoxesAsync(None);
        Assert.Equal("A box was plugged into the Radio B socket. It looks like the box of 2 setups. Which one should be in Radio B?", shell.BoxOffer!.Words);
        Assert.Equal(["Put \"VHF packet\" in Radio B", "Put \"APRS\" in Radio B"], shell.BoxOffer.Choices.Select(c => c.Text));
        shell.BoxOffer.Choices[1].Command.Execute(null);
        await shell.PendingOffer!;
        Assert.Equal(aprs.Id, (await SavedAsync()).SlotB);
        Assert.Equal("Put \"APRS\" in Radio B. Nothing was transmitted.", shell.Message);
    }

    private sealed class NoLinks : ILinkOpener
    {
        public Task<bool> OpenAsync(Uri address) => Task.FromResult(false);
    }
}
