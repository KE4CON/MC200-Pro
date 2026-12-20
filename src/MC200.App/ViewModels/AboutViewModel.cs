// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.App.ViewModels;

/// <summary>About: name, version, copyright, licence, and where this unit keeps its records.</summary>
public sealed class AboutViewModel(ShellViewModel shell, ViewModelBase returnTo) : ViewModelBase
{
    public RelayCommand BackCommand { get; } = new(() => shell.Return(returnTo));

    public static string NameAndVersion => AppInfo.NameAndVersion(typeof(AppInfo).Assembly);

    public static string Copyright => AppInfo.Copyright;

    public static string LicenseNotice => AppInfo.LicenseNotice;

    /// <summary>Helps someone recovering a unit find the saved deployments.</summary>
    public string DataFolder => "Deployments are saved in: " + shell.Store.Folder;
}
