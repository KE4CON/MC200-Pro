// SPDX-License-Identifier: AGPL-3.0-only
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using MC200.Engine.Deployments;

namespace MC200.Engine.Storage;

/// <summary>The result of a save. Nothing is written when <see cref="Check"/> has errors.</summary>
public sealed record SaveResult(bool Saved, CheckResult Check, string? Problem = null);

/// <summary>What was found when looking for a deployment to resume.</summary>
public enum LoadOutcome
{
    /// <summary>No deployment on this unit: offer Start.</summary>
    Nothing,

    /// <summary>The last save was read.</summary>
    Loaded,

    /// <summary>The last save could not be read, so the backup copy was used. The unreadable file is kept.</summary>
    LoadedFromBackup,

    /// <summary>Neither the last save nor its backup could be read. Both files are left as they are.</summary>
    Unreadable,
}

public sealed record LoadResult(LoadOutcome Outcome, Deployment? Deployment = null, string? Problem = null);

/// <summary>
/// Keeps the current deployment as a readable JSON file in one folder (D32, P4).
/// Every save writes a new file, keeps the previous save as the backup copy, then swaps the new file in,
/// so a power cut at any moment leaves either the old or the new save readable.
/// Failures are returned, never thrown, except cancellation (P6).
/// </summary>
public sealed class DeploymentStore
{
    public const string CurrentFileName = "current-deployment.json";
    public const string BackupFileName = "current-deployment.backup.json";
    public const string EndedFolderName = "ended";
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

    public DeploymentStore(string folder, TimeProvider? clock = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Folder = Path.GetFullPath(folder);
        _clock = clock ?? TimeProvider.System;
    }

    public string Folder { get; }

    public string CurrentPath => Path.Combine(Folder, CurrentFileName);

    public string BackupPath => Path.Combine(Folder, BackupFileName);

    public string EndedFolder => Path.Combine(Folder, EndedFolderName);

    /// <summary>Checks and saves. Errors block the save; warnings are returned but never block (P4).</summary>
    public async Task<SaveResult> SaveAsync(Deployment deployment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deployment);
        var check = DeploymentRules.Check(deployment);
        if (!check.CanSave)
        {
            return new SaveResult(false, check);
        }

        try
        {
            Directory.CreateDirectory(Folder);
            var newPath = CurrentPath + NewFileSuffix;
            await WriteDurablyAsync(newPath, deployment, cancellationToken).ConfigureAwait(false);

            // Read the new file back before trusting it (P11).
            if (await TryReadAsync(newPath, cancellationToken).ConfigureAwait(false) is not { } readBack || readBack.Id != deployment.Id)
            {
                return new SaveResult(false, check, "The new save could not be read back; the previous save is unchanged.");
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
                    // The previous save becomes the backup copy and the new file takes its place.
                    File.Replace(newPath, CurrentPath, BackupPath, ignoreMetadataErrors: true);
                }
            }
            else
            {
                File.Move(newPath, CurrentPath);
            }

            return new SaveResult(true, check);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new SaveResult(false, check, "The deployment could not be saved: " + ex.Message);
        }
    }

    /// <summary>Finds the deployment to resume. Uses the backup copy if the last save cannot be read.</summary>
    public async Task<LoadResult> LoadCurrentAsync(CancellationToken cancellationToken)
    {
        try
        {
            var hasCurrent = File.Exists(CurrentPath);
            var hasBackup = File.Exists(BackupPath);
            if (!hasCurrent && !hasBackup)
            {
                return new LoadResult(LoadOutcome.Nothing);
            }

            if (hasCurrent && await TryReadAsync(CurrentPath, cancellationToken).ConfigureAwait(false) is { } current)
            {
                return new LoadResult(LoadOutcome.Loaded, current);
            }

            if (hasBackup && await TryReadAsync(BackupPath, cancellationToken).ConfigureAwait(false) is { } backup)
            {
                // Put the backup back in place; the unreadable file is kept, never deleted.
                if (hasCurrent)
                {
                    SetAside(CurrentPath);
                }

                File.Copy(BackupPath, CurrentPath);
                return new LoadResult(
                    LoadOutcome.LoadedFromBackup,
                    backup,
                    "The last save could not be read, so the backup copy was used. The newest change may be missing.");
            }

            return new LoadResult(
                LoadOutcome.Unreadable,
                Problem: "The saved deployment could not be read. The files were kept in " + Folder + ".");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new LoadResult(LoadOutcome.Unreadable, Problem: "The saved deployment could not be opened: " + ex.Message);
        }
    }

    /// <summary>
    /// End deployment (save and close, D32): saves the ended record, then files it and its backup in the
    /// ended folder so Resume no longer finds it. Running it again after a power cut finishes the job.
    /// </summary>
    public async Task<SaveResult> EndAsync(Deployment deployment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deployment);
        var ended = deployment.End(_clock.GetUtcNow());
        var saved = await SaveAsync(ended, cancellationToken).ConfigureAwait(false);
        if (!saved.Saved)
        {
            return saved;
        }

        try
        {
            Directory.CreateDirectory(EndedFolder);
            var stem = ended.ShiftStart.ToUniversalTime().ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture)
                       + "-" + ended.Id.ToString("N")[..8];
            if (File.Exists(BackupPath))
            {
                File.Move(BackupPath, UniquePath(Path.Combine(EndedFolder, stem + ".backup.json")));
            }

            File.Move(CurrentPath, UniquePath(Path.Combine(EndedFolder, stem + ".json")));
            return saved;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new SaveResult(false, saved.Check, "The deployment was saved but could not be filed as ended: " + ex.Message);
        }
    }

    /// <summary>Reads a saved deployment, or null if the file is damaged or from a newer program version.</summary>
    internal static async Task<Deployment?> TryReadAsync(string path, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            var deployment = await JsonSerializer.DeserializeAsync<Deployment>(stream, Json, cancellationToken).ConfigureAwait(false);
            return deployment is { SchemaVersion: > 0 and <= Deployment.CurrentSchemaVersion } ? deployment : null;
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

    private static async Task WriteDurablyAsync(string path, Deployment deployment, CancellationToken cancellationToken)
    {
        // WriteThrough and Flush(true) push the bytes to the card before the swap, for power cuts.
        await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 4096,
            FileOptions.WriteThrough | FileOptions.Asynchronous);
        await JsonSerializer.SerializeAsync(stream, deployment, Json, cancellationToken).ConfigureAwait(false);
        stream.Flush(flushToDisk: true);
    }

    private void SetAside(string path)
    {
        var stamp = _clock.GetUtcNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        File.Move(path, UniquePath(path + UnreadableTag + stamp));
    }

    private static string UniquePath(string path)
    {
        if (!File.Exists(path))
        {
            return path;
        }

        var folder = Path.GetDirectoryName(path) ?? "";
        var name = Path.GetFileNameWithoutExtension(path);
        var extension = Path.GetExtension(path);
        for (var n = 2; ; n++)
        {
            var candidate = Path.Combine(folder, $"{name}-{n}{extension}");
            if (!File.Exists(candidate))
            {
                return candidate;
            }
        }
    }
}
