// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;
using MC200.Engine.Devices;
using MC200.Engine.Storage;

namespace MC200.Engine.Tests;

public class StoreTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 19, 18, 0, 0, TimeSpan.FromHours(-6));

    private static Deployment Make(string callsign = "KE4CON") =>
        Deployment.StartPractice(new PracticeSetup(callsign, "Hospital"), Start);

    [Fact]
    public async Task Nothing_saved_means_nothing_to_resume()
    {
        using var folder = new TempFolder();
        var result = await new DeploymentStore(folder.Path).LoadCurrentAsync(CancellationToken.None);
        Assert.Equal(LoadOutcome.Nothing, result.Outcome);
        Assert.Null(result.Deployment);
    }

    [Fact]
    public async Task Missing_callsign_writes_nothing()
    {
        using var folder = new TempFolder();
        var result = await new DeploymentStore(folder.Path).SaveAsync(Make(""), CancellationToken.None);
        Assert.False(result.Saved);
        Assert.Empty(folder.Files());
    }

    [Fact]
    public async Task Warning_still_saves()
    {
        using var folder = new TempFolder();
        var result = await new DeploymentStore(folder.Path).SaveAsync(Make("JIM"), CancellationToken.None);
        Assert.True(result.Saved);
        Assert.Single(result.Check.Warnings);
    }

    [Fact]
    public async Task First_save_makes_one_file_and_no_leftovers()
    {
        using var folder = new TempFolder();
        await new DeploymentStore(folder.Path).SaveAsync(Make(), CancellationToken.None);
        Assert.Equal([DeploymentStore.CurrentFileName], folder.Files());
    }

    [Fact]
    public async Task Each_save_keeps_the_previous_one_as_backup()
    {
        using var folder = new TempFolder();
        var store = new DeploymentStore(folder.Path);
        var first = Make();
        var second = first.WithEntry("Radio check good", Start.AddMinutes(5));
        await store.SaveAsync(first, CancellationToken.None);
        await store.SaveAsync(second, CancellationToken.None);

        Assert.Equal([DeploymentStore.BackupFileName, DeploymentStore.CurrentFileName], folder.Files());
        Same.Deployment(first, await DeploymentStore.TryReadAsync(store.BackupPath, CancellationToken.None));
        Same.Deployment(second, await DeploymentStore.TryReadAsync(store.CurrentPath, CancellationToken.None));
    }

    [Fact]
    public async Task Saved_file_is_readable_text()
    {
        using var folder = new TempFolder();
        var store = new DeploymentStore(folder.Path);
        await store.SaveAsync(Make(), CancellationToken.None);
        var text = await File.ReadAllTextAsync(store.CurrentPath);
        Assert.Contains("\"operatorCallsign\": \"KE4CON\"", text, StringComparison.Ordinal);
        Assert.Contains("\"state\": \"Active\"", text, StringComparison.Ordinal);
        Assert.Contains("\"isPractice\": true", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{ not json")]
    [InlineData("{\"schemaVersion\": 99, \"id\": \"6f1c8a52-0000-0000-0000-000000000000\", \"shiftStart\": \"2026-12-19T18:00:00-06:00\"}")]
    public async Task Damaged_last_save_falls_back_to_backup_and_is_kept(string damaged)
    {
        using var folder = new TempFolder();
        var store = new DeploymentStore(folder.Path, new FakeClock(Start));
        var first = Make();
        await store.SaveAsync(first, CancellationToken.None);
        await store.SaveAsync(first.WithEntry("second save", Start.AddMinutes(1)), CancellationToken.None);
        await File.WriteAllTextAsync(store.CurrentPath, damaged);

        var result = await new DeploymentStore(folder.Path, new FakeClock(Start)).LoadCurrentAsync(CancellationToken.None);

        Assert.Equal(LoadOutcome.LoadedFromBackup, result.Outcome);
        Same.Deployment(first, result.Deployment);
        Assert.NotNull(result.Problem);
        var setAside = Assert.Single(folder.Files(), f => f.Contains(".unreadable-", StringComparison.Ordinal));
        Assert.Equal(damaged, await File.ReadAllTextAsync(Path.Combine(folder.Path, setAside)));
        Same.Deployment(first, await DeploymentStore.TryReadAsync(store.CurrentPath, CancellationToken.None));
    }

    [Fact]
    public async Task Both_copies_damaged_reports_and_touches_nothing()
    {
        using var folder = new TempFolder();
        var store = new DeploymentStore(folder.Path);
        await File.WriteAllTextAsync(store.CurrentPath, "damaged 1");
        await File.WriteAllTextAsync(store.BackupPath, "damaged 2");

        var result = await store.LoadCurrentAsync(CancellationToken.None);

        Assert.Equal(LoadOutcome.Unreadable, result.Outcome);
        Assert.Equal("damaged 1", await File.ReadAllTextAsync(store.CurrentPath));
        Assert.Equal("damaged 2", await File.ReadAllTextAsync(store.BackupPath));
    }

    [Fact]
    public async Task Saving_over_a_damaged_file_keeps_it_and_keeps_the_good_backup()
    {
        using var folder = new TempFolder();
        var store = new DeploymentStore(folder.Path, new FakeClock(Start));
        var first = Make();
        await store.SaveAsync(first, CancellationToken.None);
        await store.SaveAsync(first.WithEntry("x", Start.AddMinutes(1)), CancellationToken.None);
        await File.WriteAllTextAsync(store.CurrentPath, "damaged");

        var fresh = Make("W1AW");
        Assert.True((await store.SaveAsync(fresh, CancellationToken.None)).Saved);

        Same.Deployment(fresh, await DeploymentStore.TryReadAsync(store.CurrentPath, CancellationToken.None));
        Same.Deployment(first, await DeploymentStore.TryReadAsync(store.BackupPath, CancellationToken.None));
        Assert.Contains(folder.Files(), f => f.Contains(".unreadable-", StringComparison.Ordinal));
    }

    [Fact]
    public async Task End_deployment_files_it_so_resume_finds_nothing()
    {
        using var folder = new TempFolder();
        var clock = new FakeClock(Start);
        var store = new DeploymentStore(folder.Path, clock);
        var deployment = Make();
        await store.SaveAsync(deployment, CancellationToken.None);
        deployment = deployment.WithEntry("Relieved by W1AW", Start.AddHours(4));
        await store.SaveAsync(deployment, CancellationToken.None);
        clock.Advance(TimeSpan.FromHours(4));

        var result = await store.EndAsync(deployment, CancellationToken.None);

        Assert.True(result.Saved);
        Assert.Equal(LoadOutcome.Nothing, (await store.LoadCurrentAsync(CancellationToken.None)).Outcome);
        var files = folder.Files();
        Assert.Equal(2, files.Length);
        Assert.All(files, f => Assert.StartsWith("ended/20261220-0000-", f, StringComparison.Ordinal));
        var final = await DeploymentStore.TryReadAsync(
            Path.Combine(folder.Path, files.Single(f => !f.EndsWith(".backup.json", StringComparison.Ordinal))), CancellationToken.None);
        Assert.Equal(DeploymentState.Ended, final!.State);
        Assert.Equal(Start.AddHours(4), final.ShiftEnd);
        Assert.Single(final.Log);
    }

    [Fact]
    public async Task End_deployment_cannot_save_without_a_callsign()
    {
        using var folder = new TempFolder();
        var result = await new DeploymentStore(folder.Path).EndAsync(Make(""), CancellationToken.None);
        Assert.False(result.Saved);
        Assert.Empty(folder.Files());
    }

    [Fact]
    public async Task Cancelled_save_leaves_the_last_save_alone()
    {
        using var folder = new TempFolder();
        var store = new DeploymentStore(folder.Path);
        var first = Make();
        await store.SaveAsync(first, CancellationToken.None);
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => store.SaveAsync(first.WithEntry("never saved", Start.AddMinutes(1)), cancelled.Token));

        Same.Deployment(first, (await store.LoadCurrentAsync(CancellationToken.None)).Deployment);
    }

    [Fact]
    public async Task Unwritable_folder_is_reported_not_thrown()
    {
        using var folder = new TempFolder();
        var blocker = Path.Combine(folder.Path, "not-a-folder");
        await File.WriteAllTextAsync(blocker, "a file where the folder should be");

        var result = await new DeploymentStore(blocker).SaveAsync(Make(), CancellationToken.None);

        Assert.False(result.Saved);
        Assert.NotNull(result.Problem);
    }

    [Fact]
    public void Data_folder_is_per_user_app_data()
    {
        var folder = DataFolder.Deployments();
        Assert.NotNull(folder);
        Assert.True(Path.IsPathFullyQualified(folder));
        Assert.EndsWith(Path.Combine("MC200-Pro", "deployments"), folder, StringComparison.Ordinal);
    }

    [Fact]
    public void Simulated_devices_are_all_marked_simulated_and_not_connected()
    {
        var tiles = new SimulatedDeviceStatus().Current;
        Assert.Equal(["Radio A", "Radio B", "MeshCore", "GPS"], tiles.Select(t => t.Name));
        Assert.All(tiles, t => Assert.True(t.IsSimulated));
        Assert.All(tiles, t => Assert.Equal(DeviceState.NotConnected, t.State));
    }
}
