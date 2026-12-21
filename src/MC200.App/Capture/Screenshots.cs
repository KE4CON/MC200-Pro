// SPDX-License-Identifier: AGPL-3.0-only
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using MC200.App.ViewModels;
using MC200.App.Views;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.Capture;

/// <summary>
/// Developer-only (STACK-DOTNET.md, "Screenshots of the program"): <c>--screenshot &lt;out folder&gt;</c> walks
/// through every screen with practice data in a throw-away folder (never the user's deployments), saves each as
/// a PNG at scale 2, writes a log, and quits. Not mentioned in user-facing help.
/// </summary>
internal static class Screenshots
{
    private const string Switch = "--screenshot";
    private const int Width = 1280;
    private const int Height = 720;
    private const int Scale = 2;

    public static string? Requested(string[]? args)
    {
        var index = args is null ? -1 : Array.IndexOf(args, Switch);
        return index >= 0 && index + 1 < args!.Length ? args[index + 1] : null;
    }

    public static void Start(IClassicDesktopStyleApplicationLifetime desktop, string outFolder)
    {
        var data = Path.Combine(Path.GetTempPath(), "mc200-screenshots", Guid.NewGuid().ToString("N"));
        var links = new NoLinks();
        var clock = new FixedClock(new DateTimeOffset(new DateTime(2026, 12, 19, 18, 42, 0, DateTimeKind.Local)));
        var shell = new ShellViewModel(new DeploymentStore(data, clock), new RadioLibraryStore(Path.Combine(data, "radios"), clock), clock,
            new SimulatedDeviceStatus(), links);
        var window = new ShellWindow { DataContext = shell, Width = Width, Height = Height, CanResize = false };
        desktop.MainWindow = window;
        window.Opened += (_, _) => Dispatcher.UIThread.Post(async () => await RunAsync(desktop, window, shell, clock, data, outFolder).ConfigureAwait(true));
    }

    private static async Task RunAsync(
        IClassicDesktopStyleApplicationLifetime desktop, Window window, ShellViewModel shell, FixedClock clock, string data, string outFolder)
    {
        var log = new StringBuilder();
        try
        {
            Directory.CreateDirectory(outFolder);
            var none = CancellationToken.None;
            await shell.InitializeAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "00-home", log).ConfigureAwait(true);
            await ((HomeViewModel)shell.Screen).RadiosCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "20-radios-empty", log).ConfigureAwait(true);
            await shell.GoHomeCommand.RunAsync(none).ConfigureAwait(true);
            ((HomeViewModel)shell.Screen).HelpCommand.Execute(null);
            await ShotAsync(window, outFolder, "21-help", log).ConfigureAwait(true);
            await shell.GoHomeCommand.RunAsync(none).ConfigureAwait(true);
            await ((HomeViewModel)shell.Screen).DeploymentCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "01-start", log).ConfigureAwait(true);

            ((StartViewModel)shell.Screen).StartPracticeCommand.Execute(null);
            var setup = (SetupViewModel)shell.Screen;
            setup.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "02-setup-callsign-missing", log).ConfigureAwait(true);
            setup.Callsign = "KE4CON";
            setup.HelpCommand.Execute(null);
            await ShotAsync(window, outFolder, "03-setup-callsign-help", log).ConfigureAwait(true);
            setup.HelpCommand.Execute(null);
            setup.Callsign = "JIM";
            await ShotAsync(window, outFolder, "04-setup-callsign-warning", log).ConfigureAwait(true);
            setup.Callsign = "KE4CON";
            setup.NextCommand.Execute(null);
            setup.OperatorName = "Jim";
            await ShotAsync(window, outFolder, "05-setup-name", log).ConfigureAwait(true);
            setup.NextCommand.Execute(null);
            setup.ChooseCommand.Execute(setup.Assignments[0]);
            await ShotAsync(window, outFolder, "06-setup-assignment", log).ConfigureAwait(true);
            setup.ChooseCommand.Execute(setup.Assignments[^1]);
            setup.CustomAssignment = "Fairground gate 3";
            await ShotAsync(window, outFolder, "07-setup-assignment-custom", log).ConfigureAwait(true);
            setup.ChooseCommand.Execute(setup.Assignments[0]);
            setup.NextCommand.Execute(null);
            setup.Location = "County EOC, Woodstock";
            await ShotAsync(window, outFolder, "08-setup-location", log).ConfigureAwait(true);
            setup.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "09-setup-incident", log).ConfigureAwait(true);
            setup.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "10-setup-review", log).ConfigureAwait(true);
            await setup.StartShiftCommand.RunAsync(none).ConfigureAwait(true);

            var shift = (ShiftViewModel)shell.Screen;
            await ShotAsync(window, outFolder, "11-shift-empty", log).ConfigureAwait(true);
            foreach (var (minutes, text) in new[]
                     {
                         (2, "Checked in with net control"),
                         (9, "Radio check good on 147.000"),
                         (21, "Relayed shelter count: 42 cots in use"),
                     })
            {
                clock.Now = clock.Now.AddMinutes(minutes);
                shift.EntryText = text;
                await shift.AddEntryCommand.RunAsync(none).ConfigureAwait(true);
            }

            shift.EntryText = "Shelter asks for 10 more cots";
            await ShotAsync(window, outFolder, "12-shift-log", log).ConfigureAwait(true);
            shift.EntryText = "";

            // Restart: a new shell over the same folder resumes the same record.
            var restarted = new ShellViewModel(new DeploymentStore(data, clock), new RadioLibraryStore(Path.Combine(data, "radios"), clock), clock,
                new SimulatedDeviceStatus(), new NoLinks());
            window.DataContext = restarted;
            await restarted.InitializeAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "18-home-deployment-open", log).ConfigureAwait(true);

            // A saved radio setup in Radio A, to show a configured card (practice data only).
            var radioSetup = new RadioSetup
            {
                Id = Guid.NewGuid(),
                Name = "HF Winlink",
                Radio = RadioCatalog.FixedRadios[1],
                Interface = new InterfaceChoice(InterfaceKind.SignaLinkUsb),
            };
            var library = RadioLibrary.Empty.SaveSetup(radioSetup).Library.AssignSlot(radioSetup.Id, RadioSlot.A).Library;
            await restarted.Radios.SaveAsync(library, none).ConfigureAwait(true);
            await ((HomeViewModel)restarted.Screen).RadiosCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "22-radios-setup-in-a", log).ConfigureAwait(true);
            ((RadioStatusViewModel)restarted.Screen).StopAllCommand.Execute(null);
            await ShotAsync(window, outFolder, "23-radios-stop-message", log).ConfigureAwait(true);
            restarted.DismissMessageCommand.Execute(null);
            await restarted.GoHomeCommand.RunAsync(none).ConfigureAwait(true);
            await ((HomeViewModel)restarted.Screen).DeploymentCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "13-start-resume", log).ConfigureAwait(true);

            clock.Now = clock.Now.AddHours(3);
            ((StartViewModel)restarted.Screen).EndDeploymentCommand.Execute(null);
            await ShotAsync(window, outFolder, "14-end", log).ConfigureAwait(true);
            await ((EndViewModel)restarted.Screen).SaveAndCloseCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "15-start-saved-and-closed", log).ConfigureAwait(true);
            await restarted.OpenManualCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "16-manual-offline-message", log).ConfigureAwait(true);
            restarted.DismissMessageCommand.Execute(null);
            restarted.OpenAboutCommand.Execute(null);
            await ShotAsync(window, outFolder, "17-about", log).ConfigureAwait(true);
            log.AppendLine("DONE OK");
        }
#pragma warning disable CA1031 // Developer tool: record any failure in the log, then quit.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            log.AppendLine("FAILED: " + ex);
        }
        finally
        {
            await File.WriteAllTextAsync(Path.Combine(outFolder, "_log.txt"), log.ToString()).ConfigureAwait(true);
            try
            {
                Directory.Delete(data, recursive: true);
            }
            catch (IOException)
            {
                // Leftover practice data in the temp folder is harmless.
            }

            desktop.Shutdown();
        }
    }

    private static async Task ShotAsync(Window window, string outFolder, string name, StringBuilder log)
    {
        (window.DataContext as ShellViewModel)?.Tick();

        // Let layout and drawing finish: run queued work, then wait for the next frames.
        Dispatcher.UIThread.RunJobs();
        await Task.Delay(300).ConfigureAwait(true);
        Dispatcher.UIThread.RunJobs();
        window.Measure(new Size(Width, Height));
        window.Arrange(new Rect(0, 0, Width, Height));
        Dispatcher.UIThread.RunJobs();

        using var bitmap = new RenderTargetBitmap(new PixelSize(Width * Scale, Height * Scale), new Vector(96 * Scale, 96 * Scale));
        bitmap.Render(window);
        var path = Path.Combine(outFolder, name + ".png");
        bitmap.Save(path, new PngBitmapEncoderOptions());
        log.AppendLine("saved " + name);
    }

    /// <summary>The picture run never opens a browser; it shows the "could not be opened" message instead.</summary>
    private sealed class NoLinks : ILinkOpener
    {
        public Task<bool> OpenAsync(Uri address) => Task.FromResult(false);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override DateTimeOffset GetUtcNow() => Now.ToUniversalTime();
    }
}
