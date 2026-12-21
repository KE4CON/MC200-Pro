// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;

namespace MC200.App.Capture;

/// <summary>
/// A short, fixed stand-in for Hamlib's radio list, for pictures and tests, so they never depend on the Hamlib installed
/// on the computer. Model numbers, names and ratings as Hamlib gives them (checked for PR #56 against Hamlib's source
/// and Ubuntu's rigctl -l). Reading it never touches a radio.
/// </summary>
public sealed class PracticeRigs(string? problem = null) : IHamlibRigSource
{
    public static IReadOnlyList<HamlibRig> List { get; } =
    [
        new(1035, "Yaesu", "FT-991", HamlibStatus.Stable),
        new(2034, "Kenwood", "TM-D710(G)", HamlibStatus.Stable),
        new(3073, "Icom", "IC-7300", HamlibStatus.Stable),
        new(3085, "Icom", "IC-705", HamlibStatus.Stable),
    ];

    /// <summary>How many times the list was read, so tests can see it is read only when needed.</summary>
    public int Reads { get; private set; }

    public Task<HamlibListResult> ReadAsync(CancellationToken cancellationToken)
    {
        Reads++;
        return Task.FromResult(problem is null ? new HamlibListResult(List) : new HamlibListResult([], problem));
    }
}
