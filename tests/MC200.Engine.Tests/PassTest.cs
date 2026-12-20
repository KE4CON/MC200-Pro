// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;
using MC200.Engine.Storage;

namespace MC200.Engine.Tests;

/// <summary>
/// Work Plan A, S1 pass test, engine half: "a user enters a callsign, selects a practice assignment, saves it,
/// restarts offline and resumes the same record." The screens half is checked by hand in S1c.
/// </summary>
public class PassTest
{
    private static readonly DateTimeOffset Start = new(2026, 12, 19, 18, 0, 0, TimeSpan.FromHours(-6));

    [Fact]
    public async Task Callsign_and_assignment_survive_a_restart()
    {
        using var folder = new TempFolder();
        var clock = new FakeClock(Start);

        // First run: start, save, add one log line.
        var firstRun = new DeploymentStore(folder.Path, clock);
        var deployment = Deployment.StartPractice(new PracticeSetup("ke4con", "Net control"), clock.GetUtcNow());
        Assert.True((await firstRun.SaveAsync(deployment, CancellationToken.None)).Saved);
        clock.Advance(TimeSpan.FromMinutes(42));
        deployment = deployment.WithEntry("Checked in with net control", clock.GetUtcNow());
        Assert.True((await firstRun.SaveAsync(deployment, CancellationToken.None)).Saved);

        // "Restart": a new store object over the same folder, no network involved anywhere.
        var secondRun = new DeploymentStore(folder.Path, clock);
        var resumed = await secondRun.LoadCurrentAsync(CancellationToken.None);

        Assert.Equal(LoadOutcome.Loaded, resumed.Outcome);
        Same.Deployment(deployment, resumed.Deployment);
        Assert.Equal("KE4CON", resumed.Deployment!.OperatorCallsign);
        Assert.Equal("Net control", resumed.Deployment.Assignment);
        Assert.Equal("PRACTICE - Drill", resumed.Deployment.DisplayName);
        Assert.Equal(DeploymentState.Active, resumed.Deployment.State);
        Assert.Single(resumed.Deployment.Log);
    }

    [Fact]
    public async Task Custom_assignment_survives_a_restart()
    {
        using var folder = new TempFolder();
        var clock = new FakeClock(Start);
        var deployment = Deployment.StartPractice(
            new PracticeSetup("KE4CON", "  Fairground gate 3 ", AssignmentIsCustom: true), clock.GetUtcNow());

        Assert.True((await new DeploymentStore(folder.Path, clock).SaveAsync(deployment, CancellationToken.None)).Saved);
        var resumed = await new DeploymentStore(folder.Path, clock).LoadCurrentAsync(CancellationToken.None);

        Assert.Equal("Fairground gate 3", resumed.Deployment!.Assignment);
        Assert.True(resumed.Deployment.AssignmentIsCustom);
    }
}
