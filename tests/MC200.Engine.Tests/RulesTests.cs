// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;

namespace MC200.Engine.Tests;

public class RulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 18, 0, 0, TimeSpan.Zero);

    private static Deployment Make(string? callsign = "KE4CON", string? assignment = "Shelter", bool custom = false) =>
        Deployment.StartPractice(new PracticeSetup(callsign, assignment, custom), Now);

    [Fact]
    public void Assignment_list_is_Jims_list_then_Custom()
    {
        Assert.Equal(
            ["Net control", "EOC radio room", "Shelter", "Hospital", "Field team", "Relay", "Custom"],
            PracticeAssignments.Choices);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Missing_callsign_blocks(string? callsign)
    {
        var check = DeploymentRules.Check(Make(callsign));
        Assert.False(check.CanSave);
        Assert.Contains(DeploymentRules.MissingCallsign, check.Errors);
    }

    [Theory]
    [InlineData("KE4CON")]
    [InlineData("W1AW")]
    [InlineData("9A1A")]
    [InlineData("KE4CON/M")]
    [InlineData("VE3/KE4CON")]
    public void Usual_callsigns_pass_cleanly(string callsign)
    {
        Assert.Same(CheckResult.Clean, DeploymentRules.Check(Make(callsign)));
    }

    [Theory]
    [InlineData("JIM")]
    [InlineData("12345")]
    [InlineData("KE4CON-TEST")]
    public void Unusual_callsign_warns_but_never_blocks(string callsign)
    {
        var check = DeploymentRules.Check(Make(callsign));
        Assert.True(check.CanSave);
        Assert.Single(check.Warnings);
    }

    [Fact]
    public void Callsign_is_tidied()
    {
        Assert.Equal("KE4CON", Make(" ke 4con\t").OperatorCallsign);
    }

    [Fact]
    public void Missing_assignment_blocks()
    {
        Assert.Contains(DeploymentRules.MissingAssignment, DeploymentRules.Check(Make(assignment: "")).Errors);
    }

    [Fact]
    public void Empty_custom_assignment_asks_to_type_one()
    {
        Assert.Contains(DeploymentRules.MissingCustomAssignment, DeploymentRules.Check(Make(assignment: " ", custom: true)).Errors);
    }

    [Fact]
    public void Overlong_custom_assignment_blocks()
    {
        var check = DeploymentRules.Check(Make(assignment: new string('x', DeploymentRules.MaxAssignmentLength + 1), custom: true));
        Assert.Contains(DeploymentRules.AssignmentTooLong, check.Errors);
        Assert.True(DeploymentRules.Check(Make(assignment: new string('x', DeploymentRules.MaxAssignmentLength), custom: true)).CanSave);
    }

    [Theory]
    [InlineData(null, "PRACTICE - Drill")]
    [InlineData("", "PRACTICE - Drill")]
    [InlineData("Ice storm", "PRACTICE - Ice storm")]
    [InlineData("PRACTICE - Ice storm", "PRACTICE - Ice storm")]
    [InlineData("practice-practice Ice storm", "PRACTICE - Ice storm")]
    [InlineData("Practice", "PRACTICE - Drill")]
    [InlineData("Practiceville flood", "PRACTICE - Practiceville flood")]
    public void Practice_marker_is_always_shown_once(string? typed, string shown)
    {
        var deployment = Deployment.StartPractice(new PracticeSetup("KE4CON", "Relay", IncidentName: typed), Now);
        Assert.True(deployment.IsPractice);
        Assert.Equal(shown, deployment.DisplayName);
    }

    [Fact]
    public void Blank_optional_fields_stay_empty()
    {
        var deployment = Deployment.StartPractice(new PracticeSetup("KE4CON", "Relay", OperatorName: "  ", Location: ""), Now);
        Assert.Null(deployment.OperatorName);
        Assert.Null(deployment.Location);
    }

    [Fact]
    public void Log_entry_is_stamped_with_time_and_operator()
    {
        var later = Now.AddMinutes(42);
        var entry = Assert.Single(Make().WithEntry("  Shelter open\n50 cots ", later).Log);
        Assert.Equal(later, entry.Time);
        Assert.Equal("Shelter open 50 cots", entry.Text);
        Assert.Equal("KE4CON", entry.Operator);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \n ")]
    public void Empty_log_entry_is_refused(string text)
    {
        Assert.Equal(DeploymentRules.EmptyLogEntry, DeploymentRules.CheckEntryText(text));
        Assert.False(DeploymentRules.Check(Make().WithEntry(text, Now)).CanSave);
    }

    [Fact]
    public void Ended_log_is_closed()
    {
        var ended = Make().End(Now.AddHours(4));
        Assert.Equal(DeploymentState.Ended, ended.State);
        Assert.Equal(Now.AddHours(4), ended.ShiftEnd);
        Assert.Throws<InvalidOperationException>(() => ended.WithEntry("late", Now.AddHours(5)));
        Assert.Same(ended, ended.End(Now.AddHours(6)));
    }

    [Fact]
    public void End_before_start_blocks()
    {
        Assert.Contains(DeploymentRules.EndBeforeStart, DeploymentRules.Check(Make().End(Now.AddMinutes(-1))).Errors);
    }

    [Fact]
    public void Times_show_in_24_hour_form()
    {
        var evening = new DateTimeOffset(2026, 12, 19, 18, 42, 0, TimeZoneInfo.Local.GetUtcOffset(new DateTime(2026, 12, 19, 18, 42, 0)));
        Assert.Equal("18:42", DisplayFormats.Time(evening));
        Assert.Equal("19 Dec 2026 18:42", DisplayFormats.DateAndTime(evening));
    }
}
