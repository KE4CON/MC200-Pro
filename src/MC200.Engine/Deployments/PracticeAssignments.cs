// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Deployments;

/// <summary>The practice assignment list (D32). Custom lets the operator type one that is not listed.</summary>
public static class PracticeAssignments
{
    /// <summary>The last choice on the list: the operator types the assignment.</summary>
    public const string CustomChoice = "Custom";

    /// <summary>The listed assignments, in the order shown (Jim, 2026-12-19).</summary>
    public static IReadOnlyList<string> Listed { get; } =
    [
        "Net control",
        "EOC radio room",
        "Shelter",
        "Hospital",
        "Field team",
        "Relay",
    ];

    /// <summary>Everything the picker shows: the list, then Custom.</summary>
    public static IReadOnlyList<string> Choices { get; } = [.. Listed, CustomChoice];
}
