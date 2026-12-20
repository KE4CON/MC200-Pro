// SPDX-License-Identifier: AGPL-3.0-only
using System.Collections.ObjectModel;
using MC200.Engine.Deployments;
using MC200.Engine.Devices;

namespace MC200.App.ViewModels;

/// <summary>One status tile. The words carry the state, not just the colour.</summary>
public sealed record DeviceTile(string Name, string StateText, string Note)
{
    public static DeviceTile From(DeviceStatus status) => new(
        status.Name,
        status.State switch
        {
            DeviceState.Detected => "Detected",
            DeviceState.Configured => "Configured",
            DeviceState.Tested => "Tested",
            _ => "Not connected",
        },
        status.IsSimulated ? "Simulated (practice)" : "");
}

/// <summary>One line of the log as shown: time and text.</summary>
public sealed record LogLine(string Time, string Text, string Operator)
{
    public static LogLine From(LogEntry entry) => new(DisplayFormats.Time(entry.Time), entry.Text, entry.Operator);
}

/// <summary>The working screen: who, where, device tiles, the activity log and the Add entry button.</summary>
public sealed class ShiftViewModel : ViewModelBase
{
    private readonly ShellViewModel _shell;
    private Deployment _deployment;
    private string _entryText = "";
    private string? _problem;

    public ShiftViewModel(ShellViewModel shell, Deployment deployment)
    {
        _shell = shell;
        _deployment = deployment;
        Tiles = [.. shell.Devices.Current.Select(DeviceTile.From)];

        // Newest first, so the last thing logged is always in view.
        Log = [.. deployment.Log.Reverse().Select(LogLine.From)];
        AddEntryCommand = new AsyncCommand(AddEntryAsync, () => EntryText.Trim().Length > 0, p => Problem = p);
        EndDeploymentCommand = new RelayCommand(() => _shell.ShowEnd(_deployment));
    }

    public Deployment Deployment => _deployment;

    public string Title => _deployment.DisplayName;

    public string Who => _deployment.OperatorName is { } name
        ? $"{_deployment.OperatorCallsign} · {name}"
        : _deployment.OperatorCallsign;

    public string Where => _deployment.Location is { } place
        ? $"{_deployment.Assignment} · {place}"
        : _deployment.Assignment;

    public string Since => "Shift started " + DisplayFormats.DateAndTime(_deployment.ShiftStart);

    public IReadOnlyList<DeviceTile> Tiles { get; }

    public ObservableCollection<LogLine> Log { get; }

    public bool LogIsEmpty => Log.Count == 0;

    public AsyncCommand AddEntryCommand { get; }

    public RelayCommand EndDeploymentCommand { get; }

    public string EntryText
    {
        get => _entryText;
        set
        {
            if (Set(ref _entryText, value))
            {
                Problem = null;
                AddEntryCommand.Refresh();
            }
        }
    }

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

    private async Task AddEntryAsync(CancellationToken cancellationToken)
    {
        if (DeploymentRules.CheckEntryText(EntryText) is { } refused)
        {
            Problem = refused;
            return;
        }

        var next = _deployment.WithEntry(EntryText, _shell.Clock.GetUtcNow());
        var saved = await _shell.Store.SaveAsync(next, cancellationToken).ConfigureAwait(true);
        if (!saved.Saved)
        {
            // Keep the typed text so nothing is lost; the operator can try again.
            Problem = saved.Problem ?? string.Join(" ", saved.Check.Errors);
            return;
        }

        _deployment = next;
        Log.Insert(0, LogLine.From(next.Log[^1]));
        Raise(nameof(LogIsEmpty));
        EntryText = "";
    }
}
