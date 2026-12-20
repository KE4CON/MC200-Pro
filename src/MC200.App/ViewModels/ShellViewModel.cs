// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;
using MC200.Engine.Devices;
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

    public ShellViewModel(DeploymentStore store, TimeProvider clock, IDeviceStatusSource devices, ILinkOpener links)
    {
        _links = links;
        Store = store;
        Clock = clock;
        Devices = devices;
        _screen = new StartViewModel(this, null, null);
        OpenManualCommand = new AsyncCommand(_ => OpenAsync(AppInfo.ManualUrl), null, p => Message = p);
        OpenWhatsNewCommand = new AsyncCommand(_ => OpenAsync(AppInfo.WhatsNewUrl), null, p => Message = p);
        OpenAboutCommand = new RelayCommand(() => { if (Screen is not AboutViewModel) { Screen = new AboutViewModel(this, Screen); } });
        DismissMessageCommand = new RelayCommand(() => Message = null);
        Tick();
    }

    internal DeploymentStore Store { get; }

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
            }
        }
    }

    /// <summary>Shown in the taskbar so the operator always knows where they are.</summary>
    public string ScreenName => Screen switch
    {
        StartViewModel => "Start",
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

    /// <summary>On start-up: look for a deployment to resume, then show the Start screen.</summary>
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var found = await Store.LoadCurrentAsync(cancellationToken).ConfigureAwait(true);
        var resumable = found.Deployment is { State: DeploymentState.Active } active ? active : null;
        if (found.Deployment is { State: DeploymentState.Ended } ended)
        {
            // A power cut came between saving the end and filing it: finish filing it now.
            var filed = await Store.EndAsync(ended, cancellationToken).ConfigureAwait(true);
            ShowStart(filed.Saved ? null : filed.Problem);
            return;
        }

        ShowStart(found.Problem, resumable);
    }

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
