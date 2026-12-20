// SPDX-License-Identifier: AGPL-3.0-only
using System.Collections.ObjectModel;
using MC200.Engine.Deployments;

namespace MC200.App.ViewModels;

/// <summary>The set-up questions, in the order asked.</summary>
public enum SetupStep
{
    Callsign,
    OperatorName,
    Assignment,
    Location,
    IncidentName,
    Review,
}

/// <summary>One button in the assignment list.</summary>
public sealed class AssignmentChoice(string name) : ViewModelBase
{
    private bool _isSelected;

    public string Name { get; } = name;

    public bool IsCustom => Name == PracticeAssignments.CustomChoice;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (Set(ref _isSelected, value))
            {
                Raise(nameof(Label));
            }
        }
    }

    /// <summary>The tick shows the choice in words as well as colour (Record H: never colour alone).</summary>
    public string Label => IsSelected ? "✓ " + Name : Name;
}

/// <summary>Asks one question per screen, with Back, Cancel and Help, then starts the shift.</summary>
public sealed class SetupViewModel : ViewModelBase
{
    private static readonly SetupStep[] Steps = Enum.GetValues<SetupStep>();
    private readonly ShellViewModel _shell;
    private SetupStep _step;
    private bool _showHelp;
    private string _callsign = "";
    private string _operatorName = "";
    private string _customAssignment = "";
    private string _location = "";
    private string _incidentName = "";
    private string? _problem;
    private bool _triedNext;

    public SetupViewModel(ShellViewModel shell)
    {
        _shell = shell;
        Assignments = [.. PracticeAssignments.Choices.Select(name => new AssignmentChoice(name))];
        BackCommand = new RelayCommand(Back);
        CancelCommand = new RelayCommand(() => _shell.ShowStart());
        // Next is always pressable: if something is missing, pressing it says what (better than a dead button).
        NextCommand = new RelayCommand(Next);
        HelpCommand = new RelayCommand(() => ShowHelp = !ShowHelp);
        ChooseCommand = new RelayCommand(p => Choose(p as AssignmentChoice));
        StartShiftCommand = new AsyncCommand(StartShiftAsync, () => Step == SetupStep.Review, p => Problem = p);
    }

    public ObservableCollection<AssignmentChoice> Assignments { get; }

    public RelayCommand BackCommand { get; }

    public RelayCommand CancelCommand { get; }

    public RelayCommand NextCommand { get; }

    public RelayCommand HelpCommand { get; }

    public RelayCommand ChooseCommand { get; }

    public AsyncCommand StartShiftCommand { get; }

    public SetupStep Step
    {
        get => _step;
        private set
        {
            if (Set(ref _step, value))
            {
                ShowHelp = false;
                Problem = null;
                _triedNext = false;
                RaiseStep();
            }
        }
    }

    public bool ShowHelp
    {
        get => _showHelp;
        private set
        {
            if (Set(ref _showHelp, value))
            {
                Raise(nameof(HelpButtonText));
            }
        }
    }

    public string HelpButtonText => ShowHelp ? "Hide help" : "Help";

    public string StepText => $"Step {Array.IndexOf(Steps, Step) + 1} of {Steps.Length}";

    public bool IsCallsignStep => Step == SetupStep.Callsign;

    public bool IsOperatorNameStep => Step == SetupStep.OperatorName;

    public bool IsAssignmentStep => Step == SetupStep.Assignment;

    public bool IsLocationStep => Step == SetupStep.Location;

    public bool IsIncidentNameStep => Step == SetupStep.IncidentName;

    public bool IsReviewStep => Step == SetupStep.Review;

    public bool ShowNext => Step != SetupStep.Review;

    public string Question => Step switch
    {
        SetupStep.Callsign => "What is your callsign?",
        SetupStep.OperatorName => "What is your name? (optional)",
        SetupStep.Assignment => "What is your assignment?",
        SetupStep.Location => "Where are you working? (optional)",
        SetupStep.IncidentName => "Name this practice incident (optional)",
        _ => "Check everything, then start the shift",
    };

    public string HelpText => Step switch
    {
        SetupStep.Callsign => "Type your amateur radio callsign, for example KE4CON. It goes on every log entry. Capital letters are added for you.",
        SetupStep.OperatorName => "Your first and last name, as on the ICS-214 unit log. You can leave it blank.",
        SetupStep.Assignment => "Tap where you have been sent. If it is not on the list, tap Custom and type it, for example \"Fairground gate 3\".",
        SetupStep.Location => "Type where you are, such as a building or street corner. Leave it blank if the assignment already says where. GPS will fill this in later.",
        SetupStep.IncidentName => "Leave it blank to use \"Drill\". The word PRACTICE is always added in front, so nobody mistakes it for a real incident.",
        _ => "Tap Back to change an answer. Start shift saves everything on this unit; nothing is transmitted and no internet is needed.",
    };

    public string Callsign
    {
        get => _callsign;
        set
        {
            if (Set(ref _callsign, value))
            {
                Problem = null;
                RaiseChecks();
            }
        }
    }

    public string OperatorName
    {
        get => _operatorName;
        set => Set(ref _operatorName, value);
    }

    public string CustomAssignment
    {
        get => _customAssignment;
        set
        {
            if (Set(ref _customAssignment, value))
            {
                RaiseChecks();
            }
        }
    }

    public string Location
    {
        get => _location;
        set => Set(ref _location, value);
    }

    public string IncidentName
    {
        get => _incidentName;
        set => Set(ref _incidentName, value);
    }

    public AssignmentChoice? SelectedAssignment => Assignments.FirstOrDefault(a => a.IsSelected);

    public bool IsCustomChosen => SelectedAssignment?.IsCustom == true;

    /// <summary>What the operator would be starting, from the answers so far.</summary>
    public Deployment Draft => Deployment.StartPractice(
        new PracticeSetup(
            Callsign,
            IsCustomChosen ? CustomAssignment : SelectedAssignment?.Name,
            IsCustomChosen,
            OperatorName,
            Location,
            IncidentName),
        _shell.Clock.GetUtcNow());

    /// <summary>Why Next is not available on this step, in words; null when it is.</summary>
    public string? Blocker
    {
        get
        {
            var errors = DeploymentRules.Check(Draft).Errors;
            return Step switch
            {
                SetupStep.Callsign => errors.FirstOrDefault(e => e == DeploymentRules.MissingCallsign),
                SetupStep.Assignment => errors.FirstOrDefault(e => e is DeploymentRules.MissingAssignment
                    or DeploymentRules.MissingCustomAssignment or DeploymentRules.AssignmentTooLong),
                _ => null,
            };
        }
    }

    /// <summary>A warning for this step that never blocks (P4), such as an unusual-looking callsign.</summary>
    public string? Warning => Step is SetupStep.Callsign or SetupStep.Review
        ? DeploymentRules.Check(Draft).Warnings is [var first, ..] ? first : null
        : null;

    public bool HasWarning => Warning is not null;

    public bool HasBlocker => _triedNext && Blocker is not null;

    public bool CanGoNext => Step != SetupStep.Review && Blocker is null;

    /// <summary>A save that failed, shown on the screen.</summary>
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

    /// <summary>Review lines: label and answer.</summary>
    public IReadOnlyList<ReviewLine> Review
    {
        get
        {
            var d = Draft;
            return
            [
                new("Incident", d.DisplayName),
                new("Callsign", d.OperatorCallsign),
                new("Name", d.OperatorName ?? "(blank)"),
                new("Assignment", d.AssignmentIsCustom ? d.Assignment + " (custom)" : d.Assignment),
                new("Location", d.Location ?? "(blank)"),
                new("Shift starts", DisplayFormats.DateAndTime(d.ShiftStart)),
            ];
        }
    }

    private void Back()
    {
        var index = Array.IndexOf(Steps, Step);
        if (index == 0)
        {
            _shell.ShowStart();
        }
        else
        {
            Step = Steps[index - 1];
        }
    }

    private void Next()
    {
        _triedNext = true;
        if (!CanGoNext)
        {
            RaiseChecks();
            return;
        }

        _triedNext = false;
        Step = Steps[Array.IndexOf(Steps, Step) + 1];
    }

    private void Choose(AssignmentChoice? choice)
    {
        if (choice is null)
        {
            return;
        }

        foreach (var a in Assignments)
        {
            a.IsSelected = ReferenceEquals(a, choice);
        }

        Raise(nameof(SelectedAssignment));
        Raise(nameof(IsCustomChosen));
        RaiseChecks();
    }

    private async Task StartShiftAsync(CancellationToken cancellationToken)
    {
        var draft = Draft;
        var saved = await _shell.Store.SaveAsync(draft, cancellationToken).ConfigureAwait(true);
        if (saved.Saved)
        {
            _shell.ShowShift(draft);
        }
        else
        {
            Problem = saved.Problem ?? string.Join(" ", saved.Check.Errors);
        }
    }

    private void RaiseChecks()
    {
        Raise(nameof(Blocker));
        Raise(nameof(HasBlocker));
        Raise(nameof(Warning));
        Raise(nameof(HasWarning));
        Raise(nameof(CanGoNext));
        NextCommand.Refresh();
    }

    private void RaiseStep()
    {
        foreach (var name in new[]
                 {
                     nameof(StepText), nameof(IsCallsignStep), nameof(IsOperatorNameStep), nameof(IsAssignmentStep),
                     nameof(IsLocationStep), nameof(IsIncidentNameStep), nameof(IsReviewStep), nameof(ShowNext),
                     nameof(Question), nameof(HelpText), nameof(Review),
                 })
        {
            Raise(name);
        }

        RaiseChecks();
        StartShiftCommand.Refresh();
    }
}

/// <summary>One line on the review screen.</summary>
public sealed record ReviewLine(string Label, string Value);
