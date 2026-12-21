// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Devices;
using MC200.Engine.Radios;

namespace MC200.App.ViewModels;

/// <summary>
/// One card on the Radio status page (D18): which radio, and its states in words — detected, configured,
/// tested, and what it is doing — never a single green light. Each card has its own Stop transmit.
/// </summary>
public sealed record RadioCard(
    string Title,
    string Band,
    string Setup,
    string Detected,
    string Configured,
    string Tested,
    string Activity,
    RelayCommand StopCommand,
    IReadOnlyList<string>? WhatToCheck = null)
{
    /// <summary>The plain things to check when the box is not found, one per line.</summary>
    public string Checks => WhatToCheck is { Count: > 0 } list ? string.Join("\n", list.Select(c => "• " + c)) : "";

    public bool HasChecks => WhatToCheck is { Count: > 0 };
}

/// <summary>A button on the Radio status page and whether it works yet.</summary>
public sealed record RadioPageButton(string Title, string Detail, bool IsAvailable, System.Windows.Input.ICommand? Command = null);

/// <summary>
/// The Radio status page (D18, D34): cards for Radio A, Radio B and the built-in MeshCore in fixed places, Stop all at
/// the top, the Radio Setup Wizard and Switch setup, and buttons to the radio programs. Nothing here can transmit.
/// </summary>
public sealed class RadioStatusViewModel : ViewModelBase
{
    public const string NotConnected = "Not connected";
    public const string NothingTransmitting =
        "Nothing is transmitting. No radio is connected to the tablet in this version, so there is nothing to stop.";

    public const string WizardDetail = "Save a new radio setup.";
    public const string SwitchDetail = "Which setup is in Radio A and B.";
    public const string SaveOneFirst = "Save a setup with the wizard first.";
    public const string CannotReadSetups = "Not while the saved setups cannot be read.";
    public const string SocketsDetail = "Which USB socket is Radio A and B.";
    public const string Checking = "Detected: checking…";

    private readonly RadioLibrary _library;
    private readonly RelayCommand _stop;
    private IReadOnlyList<RadioCard> _cards = [];

    public RadioStatusViewModel(ShellViewModel shell, RadioLibrary library, string? notice, bool canChange = true,
        IReadOnlyDictionary<RadioSlot, BoxCheck>? checks = null)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        _library = library;
        Notice = notice;
        _stop = new RelayCommand(() => shell.Tell(NothingTransmitting));
        StopAllCommand = _stop;
        ShowChecks(checks ?? new Dictionary<RadioSlot, BoxCheck>());
        Buttons =
        [
            new("Radio Setup Wizard", canChange ? WizardDetail : CannotReadSetups, canChange,
                new AsyncCommand(shell.ShowRadioWizardAsync, null, shell.Tell)),
            new("Switch setup", !canChange ? CannotReadSetups : library.Setups.Count == 0 ? SaveOneFirst : SwitchDetail,
                canChange && library.Setups.Count > 0, new AsyncCommand(shell.ShowSwitchSetupAsync, null, shell.Tell)),
            new("Set up sockets", canChange ? SocketsDetail : CannotReadSetups, canChange,
                new AsyncCommand(shell.ShowSocketsAsync, null, shell.Tell)),
            new("Winlink (Pat)", HomeViewModel.ComingLater, false),
            new("APRS", HomeViewModel.ComingLater, false),
            new("MeshCore", HomeViewModel.ComingLater, false),
            new("Radio log", HomeViewModel.ComingLater, false),
        ];
        SavedSetups = library.Setups.Count;
    }

    /// <summary>Radio A, Radio B, MeshCore, always in this order (D18).</summary>
    public IReadOnlyList<RadioCard> Cards
    {
        get => _cards;
        private set => Set(ref _cards, value);
    }

    /// <summary>Puts the latest socket check on the Radio A and Radio B cards (D35).</summary>
    internal void ShowChecks(IReadOnlyDictionary<RadioSlot, BoxCheck> checks)
    {
        ArgumentNullException.ThrowIfNull(checks);
        Cards =
        [
            SlotCard("Radio A", "HF", Setup(RadioSlot.A), checks.GetValueOrDefault(RadioSlot.A), _stop),
            SlotCard("Radio B", "VHF/UHF", Setup(RadioSlot.B), checks.GetValueOrDefault(RadioSlot.B), _stop),
            new RadioCard("MeshCore", "Built in", NotConnected, "Detected: not checked yet", "Set up in a later step", "Not yet", "Idle", _stop),
        ];
    }

    private RadioSetup? Setup(RadioSlot slot) => _library.InSlot(slot) is { } id ? _library.Find(id) : null;

    public IReadOnlyList<RadioPageButton> Buttons { get; }

    public RelayCommand StopAllCommand { get; }

    public int SavedSetups { get; }

    public string SavedSummary => SavedSetups switch
    {
        0 => "No radio setups saved yet.",
        1 => "1 radio setup saved.",
        _ => $"{SavedSetups} radio setups saved.",
    };

    public string? Notice { get; }

    public bool HasNotice => !string.IsNullOrEmpty(Notice);

    private static RadioCard SlotCard(string title, string band, RadioSetup? setup, BoxCheck? check, RelayCommand stop) => setup is null
        ? new RadioCard(title, band, NotConnected, BoxFinder.NothingInPlace, "No setup in this slot", "Not yet", "Idle", stop)
        : new RadioCard(title, band, setup.Name, check?.Words ?? Checking,
            $"Yes: {setup.Radio.DisplayName}, {setup.Interface.DisplayName}", "Not yet", "Idle", stop, check?.WhatToCheck);
}
