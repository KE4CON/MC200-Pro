// SPDX-License-Identifier: AGPL-3.0-only
using MC200.App.Capture;
using MC200.App.ViewModels;
using MC200.Engine.Devices;
using MC200.Engine.Storage;

namespace MC200.App.Tests;

/// <summary>
/// The Help ▾ menu (DOCUMENTATION.md, "Help menu"; QA.md, "Help menu test"): User Manual (online), What's new and
/// About, in that order, wired to their commands, with the published addresses. These tests fail the build if it
/// is removed or the address changes by accident.
/// </summary>
public class HelpMenuTests
{
    private static string RepoFile(params string[] parts)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "MC200.slnx")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return Path.Combine([dir.FullName, .. parts]);
    }

    [Fact]
    public void Taskbar_has_help_with_the_three_entries_in_order_and_wired()
    {
        var xaml = File.ReadAllText(RepoFile("src", "MC200.App", "Views", "ShellWindow.axaml"));
        Assert.Contains("x:Name=\"HelpButton\" Content=\"Help ▾\"", xaml, StringComparison.Ordinal);
        var manual = xaml.IndexOf("Header=\"User Manual (online)\" Command=\"{Binding OpenManualCommand}\"", StringComparison.Ordinal);
        var news = xaml.IndexOf("Header=\"What's new\" Command=\"{Binding OpenWhatsNewCommand}\"", StringComparison.Ordinal);
        var about = xaml.IndexOf("Header=\"About MC-200 Command Center\" Command=\"{Binding OpenAboutCommand}\"", StringComparison.Ordinal);
        Assert.True(manual > 0 && news > manual && about > news, "Help ▾ must list User Manual (online), What's new, About, in that order");
    }

    [Fact]
    public void Addresses_are_the_published_web_manual()
    {
        Assert.Equal("https://ke4con.github.io/MC200-Pro/", AppInfo.ManualUrl);
        Assert.Equal(AppInfo.ManualUrl + "#cl-1", AppInfo.WhatsNewUrl);
        var reader = File.ReadAllText(RepoFile("docs", "build_reader.py"));
        Assert.Contains("\"id\": \"cl-1\"", reader, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Each_entry_opens_its_address()
    {
        var links = new RecordingLinks(works: true);
        var shell = Shell(links);
        await shell.OpenManualCommand.RunAsync(CancellationToken.None);
        await shell.OpenWhatsNewCommand.RunAsync(CancellationToken.None);
        Assert.Equal([AppInfo.ManualUrl, AppInfo.WhatsNewUrl], links.Opened);
        Assert.False(shell.HasMessage);
    }

    [Fact]
    public async Task No_browser_or_no_internet_says_so_and_nothing_else_stops()
    {
        var shell = Shell(new RecordingLinks(works: false));
        await shell.OpenManualCommand.RunAsync(CancellationToken.None);
        Assert.True(shell.HasMessage);
        Assert.Contains("internet", shell.Message, StringComparison.Ordinal);
        Assert.Contains(AppInfo.ManualUrl, shell.Message, StringComparison.Ordinal);
        Assert.IsType<HomeViewModel>(shell.Screen);
        shell.DismissMessageCommand.Execute(null);
        Assert.False(shell.HasMessage);
    }

    [Fact]
    public void About_shows_name_version_copyright_licence_and_returns_where_it_was()
    {
        var shell = Shell(new RecordingLinks(works: true));
        var start = shell.Screen;
        shell.OpenAboutCommand.Execute(null);
        var about = Assert.IsType<AboutViewModel>(shell.Screen);
        Assert.Equal("About", shell.ScreenName);
        Assert.StartsWith("MC-200 Command Center 0.", AboutViewModel.NameAndVersion, StringComparison.Ordinal);
        Assert.DoesNotContain("+", AboutViewModel.NameAndVersion, StringComparison.Ordinal);
        Assert.Contains("KE4CON", AboutViewModel.Copyright, StringComparison.Ordinal);
        Assert.Contains("GNU Affero General Public License, version 3 only", AboutViewModel.LicenseNotice, StringComparison.Ordinal);
        Assert.Contains(AppInfo.SourceUrl, AboutViewModel.LicenseNotice, StringComparison.Ordinal);
        Assert.Contains(shell.Store.Folder, about.DataFolder, StringComparison.Ordinal);
        about.BackCommand.Execute(null);
        Assert.Same(start, shell.Screen);
    }

    private static ShellViewModel Shell(ILinkOpener links)
    {
        var folder = Path.Combine(Path.GetTempPath(), "mc200-help-tests", Guid.NewGuid().ToString("N"));
        return new(new DeploymentStore(folder), new RadioLibraryStore(Path.Combine(folder, "radios")), new PracticeRigs(),
            TimeProvider.System, new SimulatedDeviceStatus(), links);
    }

    private sealed class RecordingLinks(bool works) : ILinkOpener
    {
        public List<string> Opened { get; } = [];

        public Task<bool> OpenAsync(Uri address)
        {
            Opened.Add(address.ToString());
            return Task.FromResult(works);
        }
    }
}
