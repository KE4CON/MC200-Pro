// SPDX-License-Identifier: AGPL-3.0-only
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using MC200.Engine.Radios;

namespace MC200.Engine.Storage;

/// <summary>What was found when reading the radio setups.</summary>
public sealed record LibraryLoad(LoadOutcome Outcome, RadioLibrary Library, string? Problem = null);

/// <summary>
/// Keeps the radio setups and remembered lists as one readable JSON file (D34, P4), the same way the
/// deployment is kept: write a new file, read it back, keep the previous save as the backup, then swap.
/// A power cut at any moment leaves the old or the new save readable. Failures are returned, never thrown,
/// except cancellation (P6). Loading never transmits or touches a radio.
/// </summary>
public sealed class RadioLibraryStore
{
    public const string CurrentFileName = "radio-setups.json";
    public const string BackupFileName = "radio-setups.backup.json";
    private const string NewFileSuffix = ".new";
    private const string UnreadableTag = ".unreadable-";

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
    };

    private readonly TimeProvider _clock;

    public RadioLibraryStore(string folder, TimeProvider? clock = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Folder = Path.GetFullPath(folder);
        _clock = clock ?? TimeProvider.System;
    }

    public string Folder { get; }

    public string CurrentPath => Path.Combine(Folder, CurrentFileName);

    public string BackupPath => Path.Combine(Folder, BackupFileName);

    /// <summary>Saves the library. Returns a problem in words if it could not be saved; the previous save is then unchanged.</summary>
    public async Task<string?> SaveAsync(RadioLibrary library, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(library);
        try
        {
            Directory.CreateDirectory(Folder);
            var newPath = CurrentPath + NewFileSuffix;
            await using (var stream = new FileStream(newPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096,
                             FileOptions.WriteThrough | FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(stream, library, Json, cancellationToken).ConfigureAwait(false);
                stream.Flush(flushToDisk: true);
            }

            // Read the new file back before trusting it (P11).
            if (await TryReadAsync(newPath, cancellationToken).ConfigureAwait(false) is not { } readBack
                || readBack.Setups.Count != library.Setups.Count)
            {
                return "The radio setups could not be read back after saving; the previous save is unchanged.";
            }

            if (File.Exists(CurrentPath))
            {
                if (await TryReadAsync(CurrentPath, cancellationToken).ConfigureAwait(false) is null)
                {
                    // Never let an unreadable file become the backup: keep it aside, keep the good backup.
                    SetAside(CurrentPath);
                    File.Move(newPath, CurrentPath);
                }
                else
                {
                    File.Replace(newPath, CurrentPath, BackupPath, ignoreMetadataErrors: true);
                }
            }
            else
            {
                File.Move(newPath, CurrentPath);
            }

            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "The radio setups could not be saved: " + ex.Message;
        }
    }

    /// <summary>Reads the library; an empty one if nothing is saved yet. Uses the backup if the last save cannot be read.</summary>
    public async Task<LibraryLoad> LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var hasCurrent = File.Exists(CurrentPath);
            var hasBackup = File.Exists(BackupPath);
            if (!hasCurrent && !hasBackup)
            {
                return new LibraryLoad(LoadOutcome.Nothing, RadioLibrary.Empty);
            }

            if (hasCurrent && await TryReadAsync(CurrentPath, cancellationToken).ConfigureAwait(false) is { } current)
            {
                return new LibraryLoad(LoadOutcome.Loaded, current);
            }

            if (hasBackup && await TryReadAsync(BackupPath, cancellationToken).ConfigureAwait(false) is { } backup)
            {
                if (hasCurrent)
                {
                    SetAside(CurrentPath);
                }

                File.Copy(BackupPath, CurrentPath);
                return new LibraryLoad(LoadOutcome.LoadedFromBackup, backup,
                    "The last save of the radio setups could not be read, so the backup copy was used. The newest change may be missing.");
            }

            return new LibraryLoad(LoadOutcome.Unreadable, RadioLibrary.Empty,
                "The saved radio setups could not be read. The files were kept in " + Folder + ".");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new LibraryLoad(LoadOutcome.Unreadable, RadioLibrary.Empty, "The saved radio setups could not be opened: " + ex.Message);
        }
    }

    /// <summary>Reads a saved library, or null if the file is damaged or from a newer program version.</summary>
    internal static async Task<RadioLibrary?> TryReadAsync(string path, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            var library = await JsonSerializer.DeserializeAsync<RadioLibrary>(stream, Json, cancellationToken).ConfigureAwait(false);
            return library is { SchemaVersion: > 0 and <= RadioLibrary.CurrentSchemaVersion } ? library : null;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private void SetAside(string path)
    {
        var stamp = _clock.GetUtcNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var target = path + UnreadableTag + stamp;
        for (var n = 2; File.Exists(target); n++)
        {
            target = path + UnreadableTag + stamp + "-" + n.ToString(CultureInfo.InvariantCulture);
        }

        File.Move(path, target);
    }
}
