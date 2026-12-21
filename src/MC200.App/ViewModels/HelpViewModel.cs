// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.App.ViewModels;

/// <summary>The Help tile: the same three entries as the Help ▾ button, as large buttons.</summary>
public sealed class HelpViewModel(ShellViewModel shell) : ViewModelBase
{
    public AsyncCommand OpenManualCommand { get; } = shell.OpenManualCommand;

    public AsyncCommand OpenWhatsNewCommand { get; } = shell.OpenWhatsNewCommand;

    public RelayCommand OpenAboutCommand { get; } = shell.OpenAboutCommand;
}
