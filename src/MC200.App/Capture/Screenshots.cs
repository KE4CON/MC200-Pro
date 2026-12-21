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
        var shell = new ShellViewModel(new DeploymentStore(data, clock), new RadioLibraryStore(Path.Combine(data, "radios"), clock), new PracticeRigs(), clock,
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
            // From here the tablet "sees" a plain sound card in the Radio A socket (practice list; no real box implied).
            var usb = new PracticeUsb(PracticeUsb.PlainCardIn("1-1.3"));
            var restarted = new ShellViewModel(new DeploymentStore(data, clock), new RadioLibraryStore(Path.Combine(data, "radios"), clock), new PracticeRigs(), clock,
                new SimulatedDeviceStatus(), new NoLinks(), usb);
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
            var library = RadioLibrary.Empty.SaveSetup(radioSetup).Library.AssignSlot(radioSetup.Id, RadioSlot.A).Library
                .SetSocketPorts(RadioSlot.A, ["1-1.3"]).Library.SetSocketPorts(RadioSlot.B, ["1-1.4"]).Library;
            await restarted.Radios.SaveAsync(library, none).ConfigureAwait(true);
            await ((HomeViewModel)restarted.Screen).RadiosCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "22-radios-setup-in-a", log).ConfigureAwait(true);
            ((RadioStatusViewModel)restarted.Screen).StopAllCommand.Execute(null);
            await ShotAsync(window, outFolder, "23-radios-stop-message", log).ConfigureAwait(true);
            restarted.DismissMessageCommand.Execute(null);

            // The Radio Setup Wizard: a second setup, for Radio B, with a radio found in Hamlib's list (practice list).
            await restarted.ShowRadioWizardAsync(none).ConfigureAwait(true);
            var w = (RadioWizardViewModel)restarted.Screen;
            await ShotAsync(window, outFolder, "24-wizard-place", log).ConfigureAwait(true);
            w.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "25-wizard-radio", log).ConfigureAwait(true);
            w.ChooseCommand.Execute(w.RadioChoices.Single(c => c.Title == RadioWizardViewModel.SearchHamlib));
            await (w.PendingRead ?? Task.CompletedTask).ConfigureAwait(true);
            w.SearchText = "710";
            w.ChooseCommand.Execute(w.SearchResults[0]);
            await ShotAsync(window, outFolder, "26-wizard-search", log).ConfigureAwait(true);
            w.NextCommand.Execute(null);
            w.ChooseCommand.Execute(w.InterfaceChoices.Single(c => c.Title == "SignaLink USB"));
            await ShotAsync(window, outFolder, "27-wizard-interface", log).ConfigureAwait(true);

            // The plug-in step (D35): the box is plugged into the Radio B socket and found.
            var both = new UsbListing([.. PracticeUsb.PlainCardIn("1-1.3").Items, .. PracticeUsb.PlainCardIn("1-1.4").Items]);
            usb.Listing = both;
            w.NextCommand.Execute(null);
            await (w.PendingLook ?? Task.CompletedTask).ConfigureAwait(true);
            await restarted.CheckBoxesAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "41-wizard-plug-in", log).ConfigureAwait(true);
            w.NextCommand.Execute(null);
            w.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "28-wizard-speed", log).ConfigureAwait(true);
            w.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "29-wizard-frequency", log).ConfigureAwait(true);
            w.NextCommand.Execute(null);
            w.SignaLinkTx = "10 o'clock";
            w.SignaLinkRx = "2 o'clock";
            w.SignaLinkDelay = "9 o'clock";
            w.Cable = "6-pin mini-DIN data cable";
            w.DataPort = "DATA jack on the back";
            await ShotAsync(window, outFolder, "30-wizard-notes", log).ConfigureAwait(true);
            w.NextCommand.Execute(null);
            w.SetupName = "VHF packet";
            w.NextCommand.Execute(null);
            await ShotAsync(window, outFolder, "31-wizard-review", log).ConfigureAwait(true);
            await w.SaveCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "32-radios-saved", log).ConfigureAwait(true);
            restarted.DismissMessageCommand.Execute(null);

            // Switch setup: putting VHF packet in Radio A asks first.
            await restarted.ShowSwitchSetupAsync(none).ConfigureAwait(true);
            var sw = (SwitchSetupViewModel)restarted.Screen;
            sw.Rows.Single(r => r.Name == "VHF packet").PutInACommand.Execute(null);
            await ShotAsync(window, outFolder, "33-switch-ask", log).ConfigureAwait(true);
            sw.KeepCommand.Execute(null);

            // Delete always asks first.
            sw.Rows.Single(r => r.Name == "VHF packet").DeleteCommand.Execute(null);
            await ShotAsync(window, outFolder, "34-switch-delete-ask", log).ConfigureAwait(true);
            sw.KeepCommand.Execute(null);

            // Change opens the wizard with the answers filled in; look at the review, then Cancel.
            await sw.Rows.Single(r => r.Name == "VHF packet").ChangeCommand.RunAsync(none).ConfigureAwait(true);
            var change = (RadioWizardViewModel)restarted.Screen;
            for (var i = 0; i < 8; i++)
            {
                change.NextCommand.Execute(null);
            }

            await ShotAsync(window, outFolder, "35-change-review", log).ConfigureAwait(true);
            await change.CancelCommand.RunAsync(none).ConfigureAwait(true);

            // The radios and boxes added by the operator: rename or remove; removing one in use asks first.
            await ((SwitchSetupViewModel)restarted.Screen).AddedCommand.RunAsync(none).ConfigureAwait(true);
            var added = (AddedItemsViewModel)restarted.Screen;
            await ShotAsync(window, outFolder, "36-added-items", log).ConfigureAwait(true);
            added.Radios[0].RemoveCommand.Execute(null);
            await ShotAsync(window, outFolder, "37-added-remove-ask", log).ConfigureAwait(true);
            added.KeepCommand.Execute(null);

            // The Radio A box is unplugged during a shift: the card says what to check and the note shows at the top (D35).
            await restarted.ShowRadiosAsync(none).ConfigureAwait(true);
            usb.Listing = PracticeUsb.PlainCardIn("1-1.4");
            await restarted.CheckBoxesAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "38-radios-unplugged", log).ConfigureAwait(true);
            restarted.DismissBoxAlertCommand.Execute(null);

            // Set up sockets: the list, then one step of teaching Radio B.
            await restarted.ShowSocketsAsync(none).ConfigureAwait(true);
            var sockets = (SocketsViewModel)restarted.Screen;
            await ShotAsync(window, outFolder, "39-sockets", log).ConfigureAwait(true);
            sockets.TeachBCommand.Execute(null);
            await sockets.StepCommand.RunAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "40-sockets-plug", log).ConfigureAwait(true);
            sockets.CancelCommand.Execute(null);

            // A box like "VHF packet"'s is plugged into the Radio A socket: the offer (D35).
            await restarted.ShowRadiosAsync(none).ConfigureAwait(true);
            usb.Listing = both;
            await restarted.CheckBoxesAsync(none).ConfigureAwait(true);
            await ShotAsync(window, outFolder, "42-radios-offer", log).ConfigureAwait(true);
            restarted.BoxOffer?.NotNowCommand.Execute(null);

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
