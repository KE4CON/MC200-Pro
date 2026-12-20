// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;

namespace MC200.App.ViewModels;

/// <summary>End deployment: review, then save and close (D32). A handover sheet comes later.</summary>
public sealed class EndViewModel : ViewModelBase
{
    private readonly ShellViewModel _shell;
    private readonly Deployment _deployment;
    private string? _problem;

    public EndViewModel(ShellViewModel shell, Deployment deployment)
    {
        _shell = shell;
        _deployment = deployment;
        BackCommand = new RelayCommand(() => _shell.ShowShift(_deployment));
        SaveAndCloseCommand = new AsyncCommand(SaveAndCloseAsync, null, p => Problem = p);
    }

    public RelayCommand BackCommand { get; }

    public AsyncCommand SaveAndCloseCommand { get; }

    public string Title => _deployment.DisplayName;

    public IReadOnlyList<ReviewLine> Summary =>
    [
        new("Callsign", _deployment.OperatorCallsign),
        new("Assignment", _deployment.Assignment),
        new("Shift started", DisplayFormats.DateAndTime(_deployment.ShiftStart)),
        new("Ending at", DisplayFormats.DateAndTime(_shell.Clock.GetUtcNow())),
        new("Log entries", _deployment.Log.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
    ];

    public static string Explanation =>
        "Save and close keeps this deployment's record on the unit and closes it. You can then start a new practice. Nothing is transmitted.";

    public string? Problem
    {
        get => _problem;
        private set
        {
            if (Set(ref _problem, value))
            {
                Raise(nameof(HasProblem));
            }
        }
    }

    public bool HasProblem => Problem is not null;

    private async Task SaveAndCloseAsync(CancellationToken cancellationToken)
    {
        var result = await _shell.Store.EndAsync(_deployment, cancellationToken).ConfigureAwait(true);
        if (result.Saved)
        {
            _shell.ShowStart("Saved and closed: " + _deployment.DisplayName + ".");
        }
        else
        {
            Problem = result.Problem ?? string.Join(" ", result.Check.Errors);
        }
    }
}
