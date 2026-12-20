// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Deployments;

/// <summary>The outcome of checking a deployment. Errors block saving; warnings never do (P4).</summary>
public sealed record CheckResult(IReadOnlyList<string> Errors, IReadOnlyList<string> Warnings)
{
    public static CheckResult Clean { get; } = new([], []);

    public bool CanSave => Errors.Count == 0;
}

/// <summary>What must be filled in before a deployment can be saved (D32). Messages are shown to the operator.</summary>
public static class DeploymentRules
{
    /// <summary>Longest typed assignment, so it fits on one line of the large shift-screen tile.</summary>
    public const int MaxAssignmentLength = 60;

    /// <summary>Longest single log entry; a longer note belongs in a message or form.</summary>
    public const int MaxLogEntryLength = 1000;

    public const string MissingCallsign = "Enter your callsign.";
    public const string MissingAssignment = "Choose an assignment, or choose Custom and type one.";
    public const string MissingCustomAssignment = "Type the assignment, or choose one from the list.";
    public const string AssignmentTooLong = "Shorten the assignment to 60 letters or fewer.";
    public const string EmptyLogEntry = "Type what happened before adding the entry.";
    public const string LogEntryTooLong = "Shorten the entry to 1000 letters or fewer.";
    public const string EndBeforeStart = "The shift end is before the shift start. Check the clock.";

    public static string UnusualCallsign(string callsign) =>
        $"\"{callsign}\" does not look like a usual callsign. Check it; you can still save.";

    public static CheckResult Check(Deployment deployment)
    {
        ArgumentNullException.ThrowIfNull(deployment);
        var errors = new List<string>();
        var warnings = new List<string>();

        if (deployment.OperatorCallsign.Length == 0)
        {
            errors.Add(MissingCallsign);
        }
        else if (!TextRules.LooksLikeCallsign(deployment.OperatorCallsign))
        {
            warnings.Add(UnusualCallsign(deployment.OperatorCallsign));
        }

        if (deployment.Assignment.Length == 0)
        {
            errors.Add(deployment.AssignmentIsCustom ? MissingCustomAssignment : MissingAssignment);
        }
        else if (deployment.Assignment.Length > MaxAssignmentLength)
        {
            errors.Add(AssignmentTooLong);
        }

        if (deployment.ShiftEnd is { } end && end < deployment.ShiftStart)
        {
            errors.Add(EndBeforeStart);
        }

        foreach (var entry in deployment.Log)
        {
            var problem = CheckEntryText(entry.Text);
            if (problem is not null && !errors.Contains(problem))
            {
                errors.Add(problem);
            }
        }

        return errors.Count == 0 && warnings.Count == 0 ? CheckResult.Clean : new CheckResult(errors, warnings);
    }

    /// <summary>Checks a log entry before it is added. Null means it is fine.</summary>
    public static string? CheckEntryText(string? text)
    {
        var tidy = TextRules.Tidy(text);
        if (tidy.Length == 0)
        {
            return EmptyLogEntry;
        }

        return tidy.Length > MaxLogEntryLength ? LogEntryTooLong : null;
    }
}
