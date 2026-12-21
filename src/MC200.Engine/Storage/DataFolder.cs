// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Storage;

/// <summary>
/// Where deployments are kept: the per-user app-data folder (STACK-DOTNET.md, "Files and folders"):
/// Windows %APPDATA%\MC200-Pro\deployments, macOS ~/Library/Application Support/MC200-Pro/deployments,
/// Linux and Pi OS ~/.config/MC200-Pro/deployments. Radio setups sit beside them in "radios" (D34).
/// </summary>
public static class DataFolder
{
    public const string AppFolderName = "MC200-Pro";
    public const string DeploymentsFolderName = "deployments";
    public const string RadiosFolderName = "radios";

    /// <summary>Returns the folder, or null if this computer has no app-data folder for the user.</summary>
    public static string? Deployments() => Under(DeploymentsFolderName);

    /// <summary>Where the radio setups are kept, or null if this computer has no app-data folder for the user.</summary>
    public static string? Radios() => Under(RadiosFolderName);

    private static string? Under(string name)
    {
        // Create: without it .NET returns "" on macOS and Linux when the folder does not exist yet.
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create);
        return string.IsNullOrEmpty(appData) ? null : Path.Combine(appData, AppFolderName, name);
    }
}
