// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;

namespace MC200.App.ViewModels;

/// <summary>The first screen: Start practice, Resume, End deployment.</summary>
public sealed class StartViewModel : ViewModelBase
{
    private readonly ShellViewModel _shell;
    private readonly Deployment? _resumable;

    public StartViewModel(ShellViewModel shell, Deployment? resumable, string? notice)
    {
        _shell = shell;
        _resumable = resumable;
        Notice = notice;
        StartPracticeCommand = new RelayCommand(_shell.ShowSetup, () => !CanResume);
        ResumeCommand = new RelayCommand(() => _shell.ShowShift(_resumable!), () => CanResume);
        EndDeploymentCommand = new RelayCommand(() => _shell.ShowEnd(_resumable!), () => CanResume);
    }

    public RelayCommand StartPracticeCommand { get; }

    public RelayCommand ResumeCommand { get; }

    public RelayCommand EndDeploymentCommand { get; }

    /// <summary>A deployment is still open on this unit.</summary>
    public bool CanResume => _resumable is not null;

    /// <summary>One deployment at a time: a new one cannot replace an open one without ending it first.</summary>
    public bool CanStart => !CanResume;

    public string ResumeSummary => _resumable is null
        ? "No deployment is open on this unit."
        : $"{_resumable.DisplayName}\n{_resumable.OperatorCallsign} · {_resumable.Assignment} · since {DisplayFormats.DateAndTime(_resumable.ShiftStart)}";

    public string StartHint => CanResume
        ? "To start a new practice, first resume and end the open deployment."
        : "Start a practice deployment. Nothing is transmitted.";

    /// <summary>A message from the last action, such as "Saved and closed", or a problem reading the save.</summary>
    public string? Notice { get; }

    public bool HasNotice => !string.IsNullOrEmpty(Notice);
}
