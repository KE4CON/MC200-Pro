// SPDX-License-Identifier: AGPL-3.0-only
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.App.Views;
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App;

public sealed class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (Screenshots.Requested(desktop.Args) is { } outFolder)
            {
                // Developer-only: draw every screen from practice data into PNG files, then quit.
                Screenshots.Start(desktop, outFolder);
            }
            else
            {
                // Never next to the program (STACK-DOTNET.md); the home folder is the last resort.
                var folder = DataFolder.Deployments()
                             ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".mc200-pro", DataFolder.DeploymentsFolderName);
                ShellWindow? window = null;
                var links = new SystemLinkOpener(() => window);
                var radios = DataFolder.Radios()
                             ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".mc200-pro", DataFolder.RadiosFolderName);
                var shell = new ShellViewModel(new DeploymentStore(folder), new RadioLibraryStore(radios), new RigctlRigSource(), TimeProvider.System, new SimulatedDeviceStatus(), links,
                    new LinuxUsbDeviceSource(), OperatingSystem.IsLinux() ? new LinuxBeeper() : new SilentBeeper());
                window = new ShellWindow { DataContext = shell };
                desktop.MainWindow = window;
                _ = shell.InitializeAsync(CancellationToken.None);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
