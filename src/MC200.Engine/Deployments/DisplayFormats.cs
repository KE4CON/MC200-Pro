// SPDX-License-Identifier: AGPL-3.0-only
using System.Globalization;

namespace MC200.Engine.Deployments;

/// <summary>How times are shown: 24-hour local time, as on ICS forms (D32).</summary>
public static class DisplayFormats
{
    /// <summary>Log line time, for example 18:42.</summary>
    public const string LogTime = "HH:mm";

    /// <summary>Date and time, for example 19 Dec 2026 18:42.</summary>
    public const string DateTime = "dd MMM yyyy HH:mm";

    public static string Time(DateTimeOffset value) =>
        value.ToLocalTime().ToString(LogTime, CultureInfo.InvariantCulture);

    public static string DateAndTime(DateTimeOffset value) =>
        value.ToLocalTime().ToString(DateTime, CultureInfo.InvariantCulture);
}
