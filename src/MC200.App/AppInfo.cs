// SPDX-License-Identifier: AGPL-3.0-only
using System.Reflection;

namespace MC200.App;

/// <summary>
/// Names and addresses shown in Help and About, in one place (DOCUMENTATION.md, "Help menu").
/// A test fails the build if the manual addresses change by accident.
/// </summary>
public static class AppInfo
{
    public const string ProgramName = "MC-200 Command Center";

    /// <summary>The web manual (GitHub Pages for KE4CON/MC200-Pro).</summary>
    public const string ManualUrl = "https://ke4con.github.io/MC200-Pro/";

    /// <summary>The Change Log section of the same page; build_reader.py gives it the anchor cl-1.</summary>
    public const string WhatsNewUrl = ManualUrl + "#cl-1";

    public const string SourceUrl = "https://github.com/KE4CON/MC200-Pro";

    public const string Copyright = "Copyright © 2026 KE4CON";

    public const string LicenseNotice =
        "This program is free software: you can redistribute it and/or modify it under the terms of the "
        + "GNU Affero General Public License, version 3 only, as published by the Free Software Foundation. "
        + "It comes with ABSOLUTELY NO WARRANTY. The source code is at " + SourceUrl + ".";

    /// <summary>For example "MC-200 Command Center 0.1.0".</summary>
    public static string NameAndVersion(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                      ?? assembly.GetName().Version?.ToString()
                      ?? "unknown";

        // Drop the "+commit" the build adds after the version number.
        var plus = version.IndexOf('+', StringComparison.Ordinal);
        return ProgramName + " " + (plus > 0 ? version[..plus] : version);
    }
}
