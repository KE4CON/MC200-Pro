// SPDX-License-Identifier: AGPL-3.0-only
using Avalonia.Controls;

namespace MC200.App;

/// <summary>Opens a web address in the computer's browser. Faked in tests (P7).</summary>
public interface ILinkOpener
{
    /// <summary>True if the browser was asked to open it; false if this computer could not.</summary>
    Task<bool> OpenAsync(Uri address);
}

/// <summary>The real opener: asks the operating system, through Avalonia, to open the address.</summary>
public sealed class SystemLinkOpener(Func<TopLevel?> window) : ILinkOpener
{
    public async Task<bool> OpenAsync(Uri address)
    {
        var top = window();
        return top is not null && await top.Launcher.LaunchUriAsync(address).ConfigureAwait(true);
    }
}
