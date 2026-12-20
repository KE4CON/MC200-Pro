// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Deployments;

/// <summary>Whether a deployment is still running or has been closed out.</summary>
public enum DeploymentState
{
    Active,
    Ended,
}

/// <summary>One line of the activity log (like an ICS-214 unit log line): when, what, who.</summary>
public sealed record LogEntry(DateTimeOffset Time, string Text, string Operator);

/// <summary>
/// One deployment: who is working, where, on what assignment, and what happened (D32).
/// Immutable: every change makes a new copy, which the caller saves at once.
/// </summary>
public sealed record Deployment
{
    /// <summary>File format version. Raise it only with a migration and a test.</summary>
    public const int CurrentSchemaVersion = 1;

    /// <summary>Shown in front of every practice incident name (D32).</summary>
    public const string PracticePrefix = "PRACTICE - ";

    /// <summary>Used when the operator leaves the incident name empty.</summary>
    public const string DefaultPracticeIncidentName = "Drill";

    public int SchemaVersion { get; init; } = CurrentSchemaVersion;
    public required Guid Id { get; init; }

    /// <summary>Always true in S1: there is no real deployment yet (D32).</summary>
    public bool IsPractice { get; init; } = true;

    /// <summary>The name as typed, without the PRACTICE prefix. See <see cref="DisplayName"/>.</summary>
    public string IncidentName { get; init; } = DefaultPracticeIncidentName;

    public string OperatorCallsign { get; init; } = "";
    public string? OperatorName { get; init; }
    public string Assignment { get; init; } = "";

    /// <summary>True when the operator typed the assignment instead of picking one from the list.</summary>
    public bool AssignmentIsCustom { get; init; }

    public string? Location { get; init; }
    public required DateTimeOffset ShiftStart { get; init; }
    public DateTimeOffset? ShiftEnd { get; init; }
    public DeploymentState State { get; init; } = DeploymentState.Active;
    public IReadOnlyList<LogEntry> Log { get; init; } = [];

    /// <summary>The name to show everywhere: "PRACTICE - Drill" for a practice incident.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string DisplayName => IsPractice ? PracticePrefix + IncidentName : IncidentName;

    /// <summary>Starts a practice deployment. Text is tidied; nothing is checked here (see <see cref="DeploymentRules"/>).</summary>
    public static Deployment StartPractice(PracticeSetup setup, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(setup);
        return new Deployment
        {
            Id = Guid.NewGuid(),
            IsPractice = true,
            IncidentName = TidyIncidentName(setup.IncidentName),
            OperatorCallsign = TextRules.TidyCallsign(setup.OperatorCallsign),
            OperatorName = TextRules.TidyOptional(setup.OperatorName),
            Assignment = TextRules.Tidy(setup.Assignment),
            AssignmentIsCustom = setup.AssignmentIsCustom,
            Location = TextRules.TidyOptional(setup.Location),
            ShiftStart = now,
        };
    }

    /// <summary>Adds one log line, stamped with the time and this deployment's operator.</summary>
    public Deployment WithEntry(string text, DateTimeOffset now)
    {
        if (State != DeploymentState.Active)
        {
            throw new InvalidOperationException("This deployment has ended; its log is closed.");
        }

        return this with { Log = [.. Log, new LogEntry(now, TextRules.Tidy(text), OperatorCallsign)] };
    }

    /// <summary>Closes the deployment: sets the shift end. Saving and filing it is the store's job.</summary>
    public Deployment End(DateTimeOffset now) =>
        State == DeploymentState.Ended ? this : this with { State = DeploymentState.Ended, ShiftEnd = now };

    private static string TidyIncidentName(string? typed)
    {
        // Someone may type "Practice" themselves; never show it twice.
        var name = TextRules.StripLeadingPracticeWords(TextRules.Tidy(typed));
        return name.Length == 0 ? DefaultPracticeIncidentName : name;
    }
}

/// <summary>What the operator answered in the set-up screens.</summary>
public sealed record PracticeSetup(
    string? OperatorCallsign,
    string? Assignment,
    bool AssignmentIsCustom = false,
    string? OperatorName = null,
    string? Location = null,
    string? IncidentName = null);
