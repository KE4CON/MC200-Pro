// SPDX-License-Identifier: AGPL-3.0-only
using Avalonia;

namespace MC200.App;

internal static class Program
{
    // Avalonia must be set up before anything else touches the screen.
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    // Also used by the designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
