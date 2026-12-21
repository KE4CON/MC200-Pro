// SPDX-License-Identifier: AGPL-3.0-only
using System.Text.Json;
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.Engine.Deployments;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.Tests;

/// <summary>The S1 screens, driven the way an operator would, without opening a window.</summary>
public sealed class ScreenFlowTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "mc200-app-tests", Guid.NewGuid().ToString("N"));
    private readonly Clock _clock = new(new DateTimeOffset(2026, 12, 19, 18, 0, 0, TimeSpan.FromHours(-6)));

    public void Dispose()
    {
        try
        {
            Directory.Delete(_folder, recursive: true);
        }
        catch (IOException)
        {
            // Nothing was saved, or leftover temp files: harmless either way.
        }
    }

    private async Task<ShellViewModel> OpenAsync()
    {
        var shell = new ShellViewModel(new DeploymentStore(_folder, _clock), new RadioLibraryStore(Path.Combine(_folder, "radios"), _clock), new PracticeRigs(),
            _clock, new SimulatedDeviceStatus(), new NoLinks());
        await shell.InitializeAsync(CancellationToken.None);
        return shell;
    }

    /// <summary>Opens the program and taps the Deployment tile, which shows the Start screen (D34).</summary>
    private async Task<ShellViewModel> OpenDeploymentAsync()
    {
        var shell = await OpenAsync();
        await TapDeploymentAsync(shell);
        return shell;
    }

    private static async Task TapDeploymentAsync(ShellViewModel shell)
    {
        var home = Assert.IsType<HomeViewModel>(shell.Screen);
        await home.DeploymentCommand.RunAsync(CancellationToken.None);
        Assert.IsType<StartViewModel>(shell.Screen);
    }

    private static SetupViewModel BeginSetup(ShellViewModel shell)
    {
        var start = Assert.IsType<StartViewModel>(shell.Screen);
        start.StartPracticeCommand.Execute(null);
        return Assert.IsType<SetupViewModel>(shell.Screen);
    }

    private static async Task<ShiftViewModel> SetUpAsync(ShellViewModel shell, string callsign = "KE4CON", int assignment = 0, string? custom = null)
    {
        var setup = BeginSetup(shell);
        setup.Callsign = callsign;
        setup.NextCommand.Execute(null);
        setup.NextCommand.Execute(null);
        setup.ChooseCommand.Execute(setup.Assignments[assignment]);
        if (custom is not null)
        {
            setup.CustomAssignment = custom;
        }

        setup.NextCommand.Execute(null);
        setup.NextCommand.Execute(null);
        setup.NextCommand.Execute(null);
        Assert.Equal(SetupStep.Review, setup.Step);
        await setup.StartShiftCommand.RunAsync(CancellationToken.None);
        return Assert.IsType<ShiftViewModel>(shell.Screen);
    }

    [Fact]
    public async Task Pass_test_through_the_screens_callsign_assignment_save_restart_resume()
    {
        var first = await OpenDeploymentAsync();
        var shift = await SetUpAsync(first);
        shift.EntryText = "Checked in with net control";
        await shift.AddEntryCommand.RunAsync(CancellationToken.None);
        var before = JsonSerializer.Serialize(shift.Deployment);

        // Restart: a new window over the same folder.
        var second = await OpenDeploymentAsync();
        var start = Assert.IsType<StartViewModel>(second.Screen);
        Assert.True(start.CanResume);
        Assert.False(start.CanStart);
        Assert.Contains("KE4CON", start.ResumeSummary, StringComparison.Ordinal);
        start.ResumeCommand.Execute(null);

        var resumed = Assert.IsType<ShiftViewModel>(second.Screen);
        Assert.Equal(before, JsonSerializer.Serialize(resumed.Deployment));
        Assert.Equal("PRACTICE - Drill", resumed.Title);
        Assert.Equal("Net control", resumed.Where);
        Assert.Equal("Checked in with net control", Assert.Single(resumed.Log).Text);
    }

    [Fact]
    public async Task Nothing_open_offers_only_start()
    {
        var start = Assert.IsType<StartViewModel>((await OpenDeploymentAsync()).Screen);
        Assert.True(start.CanStart);
        Assert.False(start.ResumeCommand.CanExecute(null));
        Assert.False(start.EndDeploymentCommand.CanExecute(null));
    }

    [Fact]
    public async Task Next_without_a_callsign_says_what_is_needed_and_stays()
    {
        var setup = BeginSetup(await OpenDeploymentAsync());
        Assert.False(setup.HasBlocker);
        setup.NextCommand.Execute(null);
        Assert.Equal(SetupStep.Callsign, setup.Step);
        Assert.True(setup.HasBlocker);
        Assert.Equal(DeploymentRules.MissingCallsign, setup.Blocker);
    }

    [Fact]
    public async Task Unusual_callsign_warns_but_lets_the_operator_go_on()
    {
        var setup = BeginSetup(await OpenDeploymentAsync());
        setup.Callsign = "JIM";
        Assert.True(setup.HasWarning);
        setup.NextCommand.Execute(null);
        Assert.Equal(SetupStep.OperatorName, setup.Step);
    }

    [Fact]
    public async Task Back_keeps_answers_and_Back_on_the_first_step_returns_to_start()
    {
        var shell = await OpenDeploymentAsync();
        var setup = BeginSetup(shell);
        setup.Callsign = "KE4CON";
        setup.NextCommand.Execute(null);
        setup.BackCommand.Execute(null);
        Assert.Equal(SetupStep.Callsign, setup.Step);
        Assert.Equal("KE4CON", setup.Callsign);
        setup.BackCommand.Execute(null);
        Assert.IsType<StartViewModel>(shell.Screen);
    }

    [Fact]
    public async Task Cancel_saves_nothing()
    {
        var shell = await OpenDeploymentAsync();
        var setup = BeginSetup(shell);
        setup.Callsign = "KE4CON";
        setup.NextCommand.Execute(null);
        setup.CancelCommand.Execute(null);
        Assert.IsType<StartViewModel>(shell.Screen);
        Assert.False(Directory.Exists(_folder) && Directory.EnumerateFiles(_folder).Any());
    }

    [Fact]
    public async Task Assignment_must_be_chosen_and_the_choice_is_marked_in_words()
    {
        var setup = BeginSetup(await OpenDeploymentAsync());
        setup.Callsign = "KE4CON";
        setup.NextCommand.Execute(null);
        setup.NextCommand.Execute(null);
        Assert.Equal(SetupStep.Assignment, setup.Step);
        setup.NextCommand.Execute(null);
        Assert.Equal(SetupStep.Assignment, setup.Step);
        Assert.Equal(DeploymentRules.MissingAssignment, setup.Blocker);

        setup.ChooseCommand.Execute(setup.Assignments[2]);
        Assert.Equal("✓ Shelter", setup.Assignments[2].Label);
        Assert.Single(setup.Assignments, a => a.IsSelected);
        Assert.True(setup.CanGoNext);
    }

    [Fact]
    public async Task Custom_needs_typed_text_and_is_saved_as_custom()
    {
        var shell = await OpenDeploymentAsync();
        var setup = BeginSetup(shell);
        setup.Callsign = "KE4CON";
        setup.NextCommand.Execute(null);
        setup.NextCommand.Execute(null);
        setup.ChooseCommand.Execute(setup.Assignments[^1]);
        Assert.True(setup.IsCustomChosen);
        Assert.Equal(DeploymentRules.MissingCustomAssignment, setup.Blocker);
        setup.CustomAssignment = "Fairground gate 3";
        Assert.True(setup.CanGoNext);

        var shift = await SetUpAsync(await OpenDeploymentAsync(), assignment: PracticeAssignments.Choices.Count - 1, custom: "Fairground gate 3");
        Assert.Equal("Fairground gate 3", shift.Deployment.Assignment);
        Assert.True(shift.Deployment.AssignmentIsCustom);
    }

    [Fact]
    public async Task Help_shows_and_hides_and_closes_on_the_next_step()
    {
        var setup = BeginSetup(await OpenDeploymentAsync());
        setup.HelpCommand.Execute(null);
        Assert.True(setup.ShowHelp);
        Assert.Equal("Hide help", setup.HelpButtonText);
        setup.Callsign = "KE4CON";
        setup.NextCommand.Execute(null);
        Assert.False(setup.ShowHelp);
        Assert.All(Enum.GetValues<SetupStep>(), _ => Assert.False(string.IsNullOrWhiteSpace(setup.HelpText)));
    }

    [Fact]
    public async Task Add_entry_saves_at_once_with_24_hour_time_and_newest_first()
    {
        var shell = await OpenDeploymentAsync();
        var shift = await SetUpAsync(shell);
        Assert.True(shift.LogIsEmpty);
        Assert.False(shift.AddEntryCommand.CanExecute(null));

        _clock.Now = _clock.Now.AddMinutes(42);
        shift.EntryText = "First";
        await shift.AddEntryCommand.RunAsync(CancellationToken.None);
        _clock.Now = _clock.Now.AddMinutes(1);
        shift.EntryText = "Second";
        await shift.AddEntryCommand.RunAsync(CancellationToken.None);

        Assert.Equal("", shift.EntryText);
        Assert.Equal(["Second", "First"], shift.Log.Select(l => l.Text));
        Assert.Equal(DisplayFormats.Time(_clock.Now), shift.Log[0].Time);
        Assert.Matches("^[0-2][0-9]:[0-5][0-9]$", shift.Log[0].Time);
        var saved = await new DeploymentStore(_folder).LoadCurrentAsync(CancellationToken.None);
        Assert.Equal(2, saved.Deployment!.Log.Count);
    }

    [Fact]
    public async Task Failed_save_keeps_the_typed_entry_and_says_so()
    {
        var shell = await OpenDeploymentAsync();
        var shift = await SetUpAsync(shell);

        // Make the folder unusable: replace it with a file.
        Directory.Delete(_folder, recursive: true);
        await File.WriteAllTextAsync(_folder, "not a folder");
        shift.EntryText = "Important message";
        await shift.AddEntryCommand.RunAsync(CancellationToken.None);

        Assert.True(shift.HasProblem);
        Assert.Equal("Important message", shift.EntryText);
        Assert.True(shift.LogIsEmpty);
        File.Delete(_folder);
    }

    [Fact]
    public async Task Tiles_show_every_device_as_simulated_in_words()
    {
        var shift = await SetUpAsync(await OpenDeploymentAsync());
        Assert.Equal(["Radio A", "Radio B", "MeshCore", "GPS"], shift.Tiles.Select(t => t.Name));
        Assert.All(shift.Tiles, t => Assert.Equal("Not connected", t.StateText));
        Assert.All(shift.Tiles, t => Assert.Contains("Simulated", t.Note, StringComparison.Ordinal));
    }

    [Fact]
    public async Task End_deployment_saves_and_closes_then_start_is_offered_again()
    {
        var shell = await OpenDeploymentAsync();
        var shift = await SetUpAsync(shell);
        shift.EndDeploymentCommand.Execute(null);
        var end = Assert.IsType<EndViewModel>(shell.Screen);
        end.BackCommand.Execute(null);
        Assert.IsType<ShiftViewModel>(shell.Screen);

        ((ShiftViewModel)shell.Screen).EndDeploymentCommand.Execute(null);
        await ((EndViewModel)shell.Screen).SaveAndCloseCommand.RunAsync(CancellationToken.None);

        var start = Assert.IsType<StartViewModel>(shell.Screen);
        Assert.True(start.CanStart);
        Assert.StartsWith("Saved and closed", start.Notice, StringComparison.Ordinal);
        Assert.False((await OpenDeploymentAsync()).Screen is StartViewModel { CanResume: true });
        Assert.Equal(2, Directory.GetFiles(Path.Combine(_folder, DeploymentStore.EndedFolderName)).Length);
    }

    [Fact]
    public async Task Taskbar_always_says_practice_and_shows_24_hour_time()
    {
        var shell = await OpenDeploymentAsync();
        Assert.Equal("PRACTICE", ShellViewModel.PracticeBadge);
        Assert.Equal("Deployment", shell.ScreenName);
        Assert.Equal(DisplayFormats.DateAndTime(_clock.Now), shell.ClockText);
    }

    private sealed class NoLinks : ILinkOpener
    {
        public Task<bool> OpenAsync(Uri address) => Task.FromResult(false);
    }

    private sealed class Clock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override DateTimeOffset GetUtcNow() => Now.ToUniversalTime();
    }
}
