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

    public ShellViewModel(DeploymentStore store, RadioLibraryStore radios, IHamlibRigSource rigs, TimeProvider clock, IDeviceStatusSource devices, ILinkOpener links)
    {
        _links = links;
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
        Tick();
    }

    internal DeploymentStore Store { get; }

    internal RadioLibraryStore Radios { get; }

    /// <summary>Hamlib's radio list on this unit, read only when the wizard's search is used (D34).</summary>
    internal IHamlibRigSource Rigs { get; }

    internal TimeProvider Clock { get; }

    internal IDeviceStatusSource Devices { get; }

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
        Screen = new RadioStatusViewModel(this, load.Library, load.Problem, canChange: load.Outcome != LoadOutcome.Unreadable);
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
