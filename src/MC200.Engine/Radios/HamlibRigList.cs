// SPDX-License-Identifier: AGPL-3.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace MC200.Engine.Radios;

/// <summary>Hamlib's own rating of its support for a radio (Hamlib src/misc.c, rig_strstatus).</summary>
public enum HamlibStatus
{
    Unknown,
    Alpha,
    Untested,
    Beta,
    Stable,
    Buggy,
}

/// <summary>One radio in Hamlib's list: its model number, maker, model name and Hamlib's rating.</summary>
public sealed record HamlibRig(int Model, string Maker, string Name, HamlibStatus Status)
{
    /// <summary>The rating in plain words for the wizard (D34).</summary>
    public string StatusInWords => HamlibRigList.InWords(Status);

    /// <summary>As the wizard stores it once picked.</summary>
    public RadioChoice ToChoice() => new(RadioSource.Hamlib, Maker, Name, Model);
}

/// <summary>The result of reading Hamlib's list. When it cannot be read, Rigs is empty and Problem says why in plain words.</summary>
public sealed record HamlibListResult(IReadOnlyList<HamlibRig> Rigs, string? Problem = null);

/// <summary>Where the wizard gets Hamlib's radio list. Fakeable, so tests never need Hamlib installed (P7).</summary>
public interface IHamlibRigSource
{
    Task<HamlibListResult> ReadAsync(CancellationToken cancellationToken);
}

/// <summary>
/// Reads and searches Hamlib's radio list, as printed by "rigctl -l" (D34: read from the Hamlib installed on the
/// unit, never copied into the project). Format from Hamlib tests/rigctl_parse.c (list_models, print_model_list and
/// hash_add_model, the same in 4.5.4, 4.6.2 and 4.7.2): a header line, then for each radio
/// printf("%6d  %-23s%-24s%-16s%-12s%s\n", ...). hash_add_model stores the rating and the macro in each other's
/// fields, so the columns come out as the header says: number, maker, model, version, rating (12 wide), macro.
/// Confirmed against the real rigctl -l of Ubuntu's Hamlib 4.6.5 on 2026-12-21, for example
/// "  3073  Icom                   IC-7300                 20250517.14     Stable      RIG_MODEL_IC7300".
/// </summary>
public static class HamlibRigList
{
    /// <summary>Hamlib's own software "radios" (dummy, network, FLRig and so on) are below this; they are not radios.</summary>
    public const int FirstRealRadioModel = 1000;

    private const int MakerStart = 8;
    private const int MakerWidth = 23;
    private const int NameWidth = 24;

    public static string InWords(HamlibStatus status) => status switch
    {
        HamlibStatus.Stable => "Hamlib says: well tested",
        HamlibStatus.Beta => "Hamlib says: mostly works, still being tested",
        HamlibStatus.Alpha => "Hamlib says: early support, may not work",
        HamlibStatus.Untested => "Hamlib says: not tested",
        HamlibStatus.Buggy => "Hamlib says: known problems",
        _ => "Hamlib gives no rating",
    };

    /// <summary>Reads rigctl's list. Lines it does not recognise are skipped; software "radios" are left out.</summary>
    public static IReadOnlyList<HamlibRig> Parse(string? text)
    {
        var rigs = new List<HamlibRig>();
        if (string.IsNullOrEmpty(text))
        {
            return rigs;
        }

        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            if (line.Length < MakerStart + MakerWidth + 1
                || !int.TryParse(line.AsSpan(0, 6), NumberStyles.AllowLeadingWhite, CultureInfo.InvariantCulture, out var model)
                || line[6] != ' ' || line[7] != ' ')
            {
                continue;
            }

            if (model < FirstRealRadioModel)
            {
                continue;
            }

            var maker = line.Substring(MakerStart, MakerWidth).Trim();
            var nameStart = MakerStart + MakerWidth;
            var name = line.Substring(nameStart, Math.Min(NameWidth, line.Length - nameStart)).Trim();
            if (maker.Length == 0 || name.Length == 0)
            {
                continue;
            }

            rigs.Add(new HamlibRig(model, maker, name, StatusAfterModel(line)));
        }

        return rigs;
    }

    /// <summary>
    /// The rating is a word of its own after the model column (before the macro). Look for it as a whole word, so a
    /// version number or a macro such as RIG_MODEL_... is never mistaken for it, whichever order the columns are in.
    /// </summary>
    private static HamlibStatus StatusAfterModel(string line)
    {
        var after = MakerStart + MakerWidth + NameWidth;
        if (line.Length <= after)
        {
            return HamlibStatus.Unknown;
        }

        foreach (var word in line[after..].Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var status in RatedStatuses)
            {
                if (string.Equals(word, status.ToString(), StringComparison.Ordinal))
                {
                    return status;
                }
            }
        }

        return HamlibStatus.Unknown;
    }

    private static readonly HamlibStatus[] RatedStatuses =
        [HamlibStatus.Stable, HamlibStatus.Beta, HamlibStatus.Alpha, HamlibStatus.Untested, HamlibStatus.Buggy];

    /// <summary>
    /// Finds radios whose maker and model contain what was typed, ignoring case, spaces and dashes,
    /// so "991", "ft991", "FT-991" and "yaesu ft 991" all find the Yaesu FT-991. Best matches first: model name starts
    /// with the text, then the rest in Hamlib's order.
    /// </summary>
    public static IReadOnlyList<HamlibRig> Search(IReadOnlyList<HamlibRig> rigs, string? typed)
    {
        ArgumentNullException.ThrowIfNull(rigs);
        var key = Squash(typed);
        if (key.Length == 0)
        {
            return [];
        }

        return [.. rigs
            .Where(r => Squash(r.Maker + r.Name).Contains(key, StringComparison.Ordinal) || Squash(r.Name).Contains(key, StringComparison.Ordinal))
            .OrderBy(r => Squash(r.Name).StartsWith(key, StringComparison.Ordinal) || Squash(r.Maker + r.Name).StartsWith(key, StringComparison.Ordinal) ? 0 : 1)];
    }

    private static string Squash(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return "";
        }

        var squashed = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (char.IsLetterOrDigit(c))
            {
                squashed.Append(char.ToUpperInvariant(c));
            }
        }

        return squashed.ToString();
    }
}

/// <summary>
/// Runs "rigctl -l" from the Hamlib installed on the unit. Reading the list only: it never opens a radio or a
/// serial port, and never transmits. A missing or slow rigctl gives a plain-words problem, never an exception (P6).
/// </summary>
public sealed class RigctlRigSource : IHamlibRigSource
{
    public const string NotInstalled =
        "Hamlib is not installed on this unit, so only the listed radios and radios typed by hand can be chosen.";

    private readonly string _program;
    private readonly TimeSpan _timeout;

    public RigctlRigSource(string program = "rigctl", TimeSpan? timeout = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(program);
        _program = program;
        _timeout = timeout ?? TimeSpan.FromSeconds(15);
    }

    public async Task<HamlibListResult> ReadAsync(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);
        var start = new ProcessStartInfo(_program, "-l")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
        };

        Process? process;
        try
        {
            process = Process.Start(start);
        }
        catch (Win32Exception)
        {
            return new HamlibListResult([], NotInstalled);
        }

        if (process is null)
        {
            return new HamlibListResult([], NotInstalled);
        }

        using (process)
        {
            try
            {
                var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
                var errors = process.StandardError.ReadToEndAsync(timeout.Token);
                await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
                var rigs = HamlibRigList.Parse(await output.ConfigureAwait(false));
                _ = await errors.ConfigureAwait(false);
                return rigs.Count > 0
                    ? new HamlibListResult(rigs)
                    : new HamlibListResult([], "Hamlib's radio list came back empty. Only the listed radios and radios typed by hand can be chosen.");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                TryStop(process);
                return new HamlibListResult([], "Hamlib took too long to list its radios. Only the listed radios and radios typed by hand can be chosen.");
            }
            catch (OperationCanceledException)
            {
                TryStop(process);
                throw;
            }
        }
    }

    private static void TryStop(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
            // Already gone.
        }
        catch (Win32Exception)
        {
            // Could not stop it; it holds no radio, so leaving it is harmless.
        }
    }
}
