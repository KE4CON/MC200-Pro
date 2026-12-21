// SPDX-License-Identifier: AGPL-3.0-only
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
    RelayCommand StopCommand);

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

    public RadioStatusViewModel(ShellViewModel shell, RadioLibrary library, string? notice, bool canChange = true)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        Notice = notice;
        var stop = new RelayCommand(() => shell.Tell(NothingTransmitting));
        StopAllCommand = stop;
        Cards =
        [
            SlotCard("Radio A", "HF", library.InSlot(RadioSlot.A) is { } a ? library.Find(a) : null, stop),
            SlotCard("Radio B", "VHF/UHF", library.InSlot(RadioSlot.B) is { } b ? library.Find(b) : null, stop),
            new RadioCard("MeshCore", "Built in", NotConnected, "Not checked yet", "Set up in a later step", "Not yet", "Idle", stop),
        ];
        Buttons =
        [
            new("Radio Setup Wizard", canChange ? WizardDetail : CannotReadSetups, canChange,
                new AsyncCommand(shell.ShowRadioWizardAsync, null, shell.Tell)),
            new("Switch setup", !canChange ? CannotReadSetups : library.Setups.Count == 0 ? SaveOneFirst : SwitchDetail,
                canChange && library.Setups.Count > 0, new AsyncCommand(shell.ShowSwitchSetupAsync, null, shell.Tell)),
            new("Winlink (Pat)", HomeViewModel.ComingLater, false),
            new("APRS", HomeViewModel.ComingLater, false),
            new("MeshCore", HomeViewModel.ComingLater, false),
            new("Radio log", HomeViewModel.ComingLater, false),
        ];
        SavedSetups = library.Setups.Count;
    }

    /// <summary>Radio A, Radio B, MeshCore, always in this order (D18).</summary>
    public IReadOnlyList<RadioCard> Cards { get; }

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

    private static RadioCard SlotCard(string title, string band, RadioSetup? setup, RelayCommand stop) => setup is null
        ? new RadioCard(title, band, NotConnected, "Not checked yet", "No setup in this slot", "Not yet", "Idle", stop)
        : new RadioCard(title, band, setup.Name, "Not checked yet",
            $"Yes: {setup.Radio.DisplayName}, {setup.Interface.DisplayName}", "Not yet", "Idle", stop);
}
