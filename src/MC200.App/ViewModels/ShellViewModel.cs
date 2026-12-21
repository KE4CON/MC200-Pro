// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.ViewModels;

/// <summary>
/// The whole window: the taskbar along the bottom and whichever screen is showing above it.
/// Screens ask the shell to move between them; only the shell knows the store.
/// </summary>
public sealed class ShellViewModel : ViewModelBase
{
    private ViewModelBase _screen;
    private string _clock = "";
    private string? _message;
    private readonly ILinkOpener _links;
    private readonly Dictionary<RadioSlot, (Guid? SetupId, BoxCheck Check)> _checks = [];
    private readonly SortedDictionary<RadioSlot, string> _unplugged = [];
    private readonly Dictionary<RadioSlot, BoxSeen?> _inSocket = [];
    private BoxOfferViewModel? _boxOffer;
    private bool _looked;
    private bool _checking;
    private string? _boxAlert;

    public ShellViewModel(
        DeploymentStore store,
        RadioLibraryStore radios,
        IHamlibRigSource rigs,
        TimeProvider clock,
        IDeviceStatusSource devices,
        ILinkOpener links,
        IUsbDeviceSource? usb = null,
        IBeeper? beeper = null)
    {
        _links = links;
        Usb = usb ?? new NotTheTablet();
        Beeper = beeper ?? new SilentBeeper();
        Store = store;
        Radios = radios;
        Rigs = rigs;
        Clock = clock;
        Devices = devices;
        _screen = new HomeViewModel(this, null, null);
        GoHomeCommand = new AsyncCommand(ShowHomeAsync, () => CanGoHome, p => Message = p);
        OpenManualCommand = new AsyncCommand(_ => OpenAsync(AppInfo.ManualUrl), null, p => Message = p);
        OpenWhatsNewCommand = new AsyncCommand(_ => OpenAsync(AppInfo.WhatsNewUrl), null, p => Message = p);
        OpenAboutCommand = new RelayCommand(() => { if (Screen is not AboutViewModel) { Screen = new AboutViewModel(this, Screen); } });
        DismissMessageCommand = new RelayCommand(() => Message = null);
        DismissBoxAlertCommand = new RelayCommand(() =>
        {
            _unplugged.Clear();
            BoxAlert = null;
        });
        Tick();
    }

    internal DeploymentStore Store { get; }

    internal RadioLibraryStore Radios { get; }

    /// <summary>Hamlib's radio list on this unit, read only when the wizard's search is used (D34).</summary>
    internal IHamlibRigSource Rigs { get; }

    internal TimeProvider Clock { get; }

    internal IDeviceStatusSource Devices { get; }

    /// <summary>What is plugged into the tablet's USB sockets (D35); "not the tablet" on the Mac and Windows.</summary>
    internal IUsbDeviceSource Usb { get; }

    internal IBeeper Beeper { get; }

    /// <summary>The last Detected check of Radio A and Radio B, empty until the first check.</summary>
    internal IReadOnlyDictionary<RadioSlot, BoxCheck> Checks => _checks.ToDictionary(c => c.Key, c => c.Value.Check);

    /// <summary>How many times the unplugged beep was asked for (for tests).</summary>
    internal int Beeps { get; private set; }

    /// <summary>
    /// The orange note at the top of every screen when a box is unplugged during a shift (D35). It stays until the box
    /// is back or the operator taps OK.
    /// </summary>
    public string? BoxAlert
    {
        get => _boxAlert;
        private set
        {
            if (Set(ref _boxAlert, value))
            {
                Raise(nameof(HasBoxAlert));
            }
        }
    }

    public bool HasBoxAlert => BoxAlert is not null;

    public RelayCommand DismissBoxAlertCommand { get; }

    /// <summary>
    /// The offer to put a saved setup in a place when its kind of box is plugged into that place's socket (D35), or null.
    /// Shown on every screen except the wizard. Only the operator's Yes changes anything.
    /// </summary>
    public BoxOfferViewModel? BoxOffer
    {
        get => _boxOffer;
        private set
        {
            if (Set(ref _boxOffer, value))
            {
                Raise(nameof(HasBoxOffer));
            }
        }
    }

    public bool HasBoxOffer => BoxOffer is not null;

    /// <summary>Putting an offered setup in its place, so tests can wait for it.</summary>
    internal Task? PendingOffer { get; private set; }

    public ViewModelBase Screen
    {
        get => _screen;
        private set
        {
            if (Set(ref _screen, value))
            {
                Raise(nameof(ScreenName));
                Raise(nameof(CanGoHome));
                GoHomeCommand.Refresh();
            }
        }
    }

    /// <summary>Shown in the taskbar so the operator always knows where they are.</summary>
    public string ScreenName => Screen switch
    {
        HomeViewModel => "Home",
        StartViewModel => "Deployment",
        RadioStatusViewModel => "Radios",
        SocketsViewModel => "Set up sockets",
        RadioWizardViewModel { IsChanging: true } => "Change setup",
        RadioWizardViewModel => "Radio Setup Wizard",
        AddedItemsViewModel => "Added radios and boxes",
        SwitchSetupViewModel => "Switch setup",
        HelpViewModel => "Help",
        SetupViewModel => "Set up",
        ShiftViewModel => "Shift",
        EndViewModel => "End deployment",
        AboutViewModel => "About",
        _ => "",
    };

    /// <summary>The taskbar clock: 24-hour time and date (D32).</summary>
    public string ClockText
    {
        get => _clock;
        private set => Set(ref _clock, value);
    }

    /// <summary>S1 has only practice deployments, so the taskbar always says so (D32).</summary>
    public static string PracticeBadge => "PRACTICE";

    /// <summary>
    /// The Home button on the taskbar, on every screen except while setting up a deployment, where Cancel is the way
    /// out so typed answers are never dropped by accident.
    /// </summary>
    public AsyncCommand GoHomeCommand { get; }

    /// <summary>Home is gray while answering set-up questions, so the answers are not lost by a stray tap; Cancel is the way out.</summary>
    public bool CanGoHome => Screen is not (SetupViewModel or RadioWizardViewModel);

    /// <summary>Help ▾, first entry: the web manual.</summary>
    public AsyncCommand OpenManualCommand { get; }

    /// <summary>Help ▾, second entry: the Change Log section of the web manual.</summary>
    public AsyncCommand OpenWhatsNewCommand { get; }

    /// <summary>Help ▾, third entry.</summary>
    public RelayCommand OpenAboutCommand { get; }

    public RelayCommand DismissMessageCommand { get; }

    /// <summary>A short message above the taskbar, such as why the manual did not open.</summary>
    public string? Message
    {
        get => _message;
        private set
        {
            if (Set(ref _message, value))
            {
                Raise(nameof(HasMessage));
            }
        }
    }

    public bool HasMessage => Message is not null;

    /// <summary>Called by the window's timer.</summary>
    public void Tick() => ClockText = DisplayFormats.DateAndTime(Clock.GetUtcNow());

    /// <summary>On start-up: look for a deployment to resume, then show the Home screen (D34).</summary>
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var found = await Store.LoadCurrentAsync(cancellationToken).ConfigureAwait(true);
        var resumable = found.Deployment is { State: DeploymentState.Active } active ? active : null;
        if (found.Deployment is { State: DeploymentState.Ended } ended)
        {
            // A power cut came between saving the end and filing it: finish filing it now.
            var filed = await Store.EndAsync(ended, cancellationToken).ConfigureAwait(true);
            Screen = new HomeViewModel(this, null, filed.Saved ? null : filed.Problem);
            return;
        }

        Screen = new HomeViewModel(this, resumable, found.Problem);
    }

    /// <summary>
    /// Home, from anywhere. The open deployment is read again from its save, so the Home screen and a later
    /// Resume always show what is on the card, never an older copy held by a screen.
    /// </summary>
    internal async Task ShowHomeAsync(CancellationToken cancellationToken)
    {
        var found = await Store.LoadCurrentAsync(cancellationToken).ConfigureAwait(true);
        Screen = new HomeViewModel(this, found.Deployment is { State: DeploymentState.Active } open ? open : null, found.Problem);
    }

    /// <summary>The Deployment tile: the Start screen, with the open deployment read again from its save.</summary>
    internal async Task ShowDeploymentAsync(CancellationToken cancellationToken)
    {
        var found = await Store.LoadCurrentAsync(cancellationToken).ConfigureAwait(true);
        ShowStart(found.Problem, found.Deployment is { State: DeploymentState.Active } open ? open : null);
    }

    /// <summary>The Radios tile: the Radio status page with the saved radio setups (D18).</summary>
    internal async Task ShowRadiosAsync(CancellationToken cancellationToken)
    {
        var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        Screen = new RadioStatusViewModel(this, load.Library, load.Problem, canChange: load.Outcome != LoadOutcome.Unreadable, Checks);
        await CheckBoxesAsync(cancellationToken).ConfigureAwait(true);
    }

    /// <summary>Set up sockets: which USB socket is Radio A and which is Radio B on this tablet (D35).</summary>
    internal async Task ShowSocketsAsync(CancellationToken cancellationToken)
    {
        var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        if (load.Outcome == LoadOutcome.Unreadable)
        {
            Tell(load.Problem ?? "The saved radio setups could not be read.");
            return;
        }

        Screen = new SocketsViewModel(this, load.Library);
    }

    /// <summary>
    /// Looks at the USB sockets (every 2 seconds, from the window's timer, and when the Radios page opens). Updates the
    /// Radios page, and when a box that was found in its socket is gone, shows the orange note on every screen and
    /// beeps once (D35). Reads only. Never throws: a failure shows as "not checked" on the cards (P6).
    /// </summary>
    public async Task CheckBoxesAsync(CancellationToken cancellationToken)
    {
        if (_checking)
        {
            return;
        }

        _checking = true;
        try
        {
            var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
            if (load.Outcome == LoadOutcome.Unreadable)
            {
                return;
            }

            var listing = await Usb.ReadAsync(cancellationToken).ConfigureAwait(true);
            var library = load.Library;
            var newlyGone = false;
            if (Screen is RadioWizardViewModel { IsPlugInStep: true, ChosenSlot: { } plugSlot } wizard)
            {
                wizard.Look(listing, library.SocketPorts(plugSlot), library.SocketPorts(plugSlot == RadioSlot.A ? RadioSlot.B : RadioSlot.A));
            }

            foreach (var slot in new[] { RadioSlot.A, RadioSlot.B })
            {
                // A box just plugged into this socket (seen now, not at the last look): offer the setups with a box like it.
                // Not on the first look after start, and not while the wizard is open, where boxes are plugged in on purpose.
                var seenNow = BoxFinder.SeenIn(listing, library.SocketPorts(slot));
                var seenBefore = _inSocket.TryGetValue(slot, out var b) ? b : null;
                if (seenNow is null && BoxOffer?.Slot == slot)
                {
                    BoxOffer = null;
                }
                else if (seenNow is not null && seenBefore is null && _looked && Screen is not RadioWizardViewModel
                         && BoxFinder.SetupsToOffer(library, slot, seenNow) is { Count: > 0 } offered)
                {
                    var offerSlot = slot;
                    BoxOffer = new BoxOfferViewModel(slot, seenNow, offered,
                        id => PendingOffer = AcceptOfferAsync(id, offerSlot, CancellationToken.None),
                        () => BoxOffer = null);
                }

                _inSocket[slot] = seenNow;

                var setup = library.InSlot(slot) is { } id ? library.Find(id) : null;
                var other = slot == RadioSlot.A ? RadioSlot.B : RadioSlot.A;
                var check = BoxFinder.Check(slot, setup, listing, library.SocketPorts(slot), library.SocketPorts(other), library.InSlot(other) is not null);
                var was = _checks.TryGetValue(slot, out var before) ? before : default;
                if (was.Check is { IsFound: true } && was.SetupId == setup?.Id
                    && check.Outcome is BoxOutcome.Missing or BoxOutcome.InAnotherSocket
                    && _unplugged.TryAdd(slot, $"{BoxFinder.PlaceName(slot)}: the {UnpluggedName(setup!)} was unplugged. Plug it back into the socket marked {BoxFinder.PlaceName(slot)}."))
                {
                    newlyGone = true;
                }

                if (check.IsFound || setup is null || setup.Id != was.SetupId)
                {
                    _unplugged.Remove(slot);
                }

                _checks[slot] = (setup?.Id, check);
            }

            if (newlyGone)
            {
                Beeps++;
                Beeper.Beep();
            }

            _looked = listing.Problem is null;
            BoxAlert = _unplugged.Count == 0 ? null : string.Join(" ", _unplugged.Values);
            (Screen as RadioStatusViewModel)?.ShowChecks(Checks);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Last guard: the cards say why, the program carries on (P6).
            foreach (var slot in new[] { RadioSlot.A, RadioSlot.B })
            {
                _checks[slot] = (null, new BoxCheck(BoxOutcome.NotChecked, "Detected: not checked. " + ex.Message, [], []));
            }

            (Screen as RadioStatusViewModel)?.ShowChecks(Checks);
        }
        finally
        {
            _checking = false;
        }
    }

    /// <summary>
    /// The operator said Yes to the offer: put the setup in the place. Reads the saved setups again first and saves at
    /// once (P4); the setup that was there stays saved. Changes only which setup is where; nothing is transmitted.
    /// </summary>
    private async Task AcceptOfferAsync(Guid id, RadioSlot slot, CancellationToken cancellationToken)
    {
        BoxOffer = null;
        try
        {
            var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
            if (load.Outcome == LoadOutcome.Unreadable)
            {
                Tell(load.Problem ?? "The saved radio setups could not be read.");
                return;
            }

            var library = load.Library;
            var place = BoxFinder.PlaceName(slot);
            if (library.Find(id) is not { } setup)
            {
                Tell("That setup is no longer saved. Nothing was changed.");
                return;
            }

            var before = library.InSlot(slot) is { } was && was != id ? library.Find(was) : null;
            var from = library.SlotOf(id) is { } old && old != slot ? old : (RadioSlot?)null;
            var placed = library.AssignSlot(id, slot, replace: true);
            if (await Radios.SaveAsync(placed.Library, cancellationToken).ConfigureAwait(true) is { } problem)
            {
                Tell(problem);
                return;
            }

            var words = $"Put \"{setup.Name}\" in {place}.";
            if (before is not null)
            {
                words += $" \"{before.Name}\" stays saved.";
            }

            if (from is { } emptied)
            {
                words += $" {BoxFinder.PlaceName(emptied)} is now empty.";
            }

            if (Screen is RadioStatusViewModel)
            {
                await ShowRadiosAsync(cancellationToken).ConfigureAwait(true);
            }

            Tell(words + " Nothing was transmitted.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Shown on the screen; the program carries on (P6).
            Tell("The setup could not be put in its place: " + ex.Message);
        }
    }

    /// <summary>What was unplugged, in words: the box, or for a radio with its own USB, that radio's cable.</summary>
    private static string UnpluggedName(RadioSetup setup) =>
        setup.Interface.Kind == InterfaceKind.RadioOwnUsb ? setup.Radio.DisplayName + "'s USB cable" : setup.Interface.DisplayName;

    /// <summary>Used when no device list is given: says it is not the tablet.</summary>
    private sealed class NotTheTablet : IUsbDeviceSource
    {
        public Task<UsbListing> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(UsbListing.NotOnThisComputer);
    }

    /// <summary>
    /// The Radio Setup Wizard. Not opened while the saved setups cannot be read, so a new save never hides them (P4).
    /// </summary>
    internal async Task ShowRadioWizardAsync(CancellationToken cancellationToken)
    {
        var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        if (load.Outcome == LoadOutcome.Unreadable)
        {
            Tell(load.Problem ?? "The saved radio setups could not be read.");
            return;
        }

        Screen = new RadioWizardViewModel(this, load.Library, Rigs);
    }

    /// <summary>The wizard with a saved setup's answers filled in, to change it (from Switch setup).</summary>
    internal async Task ShowChangeSetupAsync(Guid id, CancellationToken cancellationToken)
    {
        var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        if (load.Outcome == LoadOutcome.Unreadable)
        {
            Tell(load.Problem ?? "The saved radio setups could not be read.");
            return;
        }

        if (load.Library.Find(id) is not { } setup)
        {
            Tell("That setup is no longer saved on this unit.");
            Screen = new SwitchSetupViewModel(this, load.Library);
            return;
        }

        Screen = new RadioWizardViewModel(this, load.Library, Rigs, setup);
    }

    /// <summary>The radios and boxes the operator added, to rename or remove them (D34).</summary>
    internal async Task ShowAddedItemsAsync(CancellationToken cancellationToken)
    {
        var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        if (load.Outcome == LoadOutcome.Unreadable)
        {
            Tell(load.Problem ?? "The saved radio setups could not be read.");
            return;
        }

        Screen = new AddedItemsViewModel(this, load.Library);
    }

    /// <summary>Switch setup: which saved setup is in Radio A and Radio B.</summary>
    internal async Task ShowSwitchSetupAsync(CancellationToken cancellationToken)
    {
        var load = await Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        if (load.Outcome == LoadOutcome.Unreadable)
        {
            Tell(load.Problem ?? "The saved radio setups could not be read.");
            return;
        }

        Screen = new SwitchSetupViewModel(this, load.Library);
    }

    internal void ShowHelp() => Screen = new HelpViewModel(this);

    /// <summary>A short message above the taskbar, from any screen.</summary>
    internal void Tell(string message) => Message = message;

    internal void ShowStart(string? notice = null, Deployment? resumable = null) =>
        Screen = new StartViewModel(this, resumable, notice);

    internal void ShowSetup() => Screen = new SetupViewModel(this);

    internal void ShowShift(Deployment deployment) => Screen = new ShiftViewModel(this, deployment);

    internal void ShowEnd(Deployment deployment) => Screen = new EndViewModel(this, deployment);

    /// <summary>Back from About to the screen the operator was on.</summary>
    internal void Return(ViewModelBase screen) => Screen = screen;

    private async Task OpenAsync(string address)
    {
        Message = null;
        if (!await _links.OpenAsync(new Uri(address)).ConfigureAwait(true))
        {
            // The usual reason in the field: no internet. Everything else keeps working offline.
            Message = "The manual could not be opened on this unit. It needs an internet connection and a web browser. "
                      + "Address: " + address;
        }
    }
}
