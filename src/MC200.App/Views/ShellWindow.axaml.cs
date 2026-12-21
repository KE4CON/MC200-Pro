// SPDX-License-Identifier: AGPL-3.0-only
using Avalonia.Controls;
using Avalonia.Threading;
using MC200.App.ViewModels;

namespace MC200.App.Views;

public sealed partial class ShellWindow : Window
{
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(15) };

    /// <summary>How often the USB sockets are looked at for the radio boxes (D35). Reading the list is quick and only reads.</summary>
    private readonly DispatcherTimer _sockets = new() { Interval = TimeSpan.FromSeconds(2) };

    public ShellWindow()
    {
        InitializeComponent();
        _clock.Tick += (_, _) => (DataContext as ShellViewModel)?.Tick();
        _sockets.Tick += (_, _) => _ = (DataContext as ShellViewModel)?.CheckBoxesAsync(CancellationToken.None);
        Opened += (_, _) =>
        {
            _clock.Start();
            _sockets.Start();
        };
        Closed += (_, _) =>
        {
            _clock.Stop();
            _sockets.Stop();
        };
    }
}
