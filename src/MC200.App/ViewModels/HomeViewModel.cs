// SPDX-License-Identifier: AGPL-3.0-only
using System.Windows.Input;
using MC200.Engine.Deployments;

namespace MC200.App.ViewModels;

/// <summary>One large tile on the Home screen. A tile for a part not built yet stays in place and says so (D34).</summary>
public sealed record HomeTile(string Title, string Detail, ICommand? Command, bool IsAvailable, bool IsAlert = false);

/// <summary>
/// The first screen (D34): large tiles in a fixed order — Deployment, Radios, Winlink, APRS, MeshCore, Help — so the
/// radios and other programs can be reached without starting a deployment.
/// </summary>
public sealed class HomeViewModel : ViewModelBase
{
    public const string ComingLater = "Coming in a later step.";

    public HomeViewModel(ShellViewModel shell, Deployment? open, string? notice)
    {
        ArgumentNullException.ThrowIfNull(shell);
        Open = open;
        Notice = notice;
        var showProblem = new Action<string>(shell.Tell);
        DeploymentCommand = new AsyncCommand(shell.ShowDeploymentAsync, null, showProblem);
        RadiosCommand = new AsyncCommand(shell.ShowRadiosAsync, null, showProblem);
        HelpCommand = new RelayCommand(shell.ShowHelp);
        Tiles =
        [
            new("Deployment", DeploymentDetail(open), DeploymentCommand, true, open is not null),
            new("Radios", "Radio A, Radio B and MeshCore: what is set up, and Stop transmit.", RadiosCommand, true),
            new("Winlink", ComingLater, null, false),
            new("APRS", ComingLater, null, false),
            new("MeshCore", ComingLater, null, false),
            new("Help", "User manual, what's new, and about this program.", HelpCommand, true),
        ];
    }

    public AsyncCommand DeploymentCommand { get; }

    public AsyncCommand RadiosCommand { get; }

    public RelayCommand HelpCommand { get; }

    /// <summary>In this order, always (D34). Positions never move, so hands learn them (P17).</summary>
    public IReadOnlyList<HomeTile> Tiles { get; }

    /// <summary>The deployment open on this unit, or null.</summary>
    public Deployment? Open { get; }

    public string? Notice { get; }

    public bool HasNotice => !string.IsNullOrEmpty(Notice);

    private static string DeploymentDetail(Deployment? open) => open is null
        ? "Start a practice deployment, or resume one."
        : $"OPEN: {open.DisplayName}\n{open.OperatorCallsign} · {open.Assignment}";
}
