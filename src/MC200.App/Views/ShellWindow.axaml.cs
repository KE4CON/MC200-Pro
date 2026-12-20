// SPDX-License-Identifier: AGPL-3.0-only
using Avalonia.Controls;
using Avalonia.Threading;
using MC200.App.ViewModels;

namespace MC200.App.Views;

public sealed partial class ShellWindow : Window
{
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(15) };

    public ShellWindow()
    {
        InitializeComponent();
        _clock.Tick += (_, _) => (DataContext as ShellViewModel)?.Tick();
        Opened += (_, _) => _clock.Start();
        Closed += (_, _) => _clock.Stop();
    }
}
