// SPDX-License-Identifier: AGPL-3.0-only
namespace MC200.Engine.Devices;

/// <summary>The three separate states of a device (Work Plan A, S2), plus not connected.</summary>
public enum DeviceState
{
    NotConnected,
    Detected,
    Configured,
    Tested,
}

/// <summary>One status tile: which device, its state, and whether the state is pretend (S1).</summary>
public sealed record DeviceStatus(string Name, DeviceState State, bool IsSimulated);

/// <summary>Where the shift screen gets device states. Real radios and GPS arrive in S2 behind this (P7).</summary>
public interface IDeviceStatusSource
{
    IReadOnlyList<DeviceStatus> Current { get; }
}

/// <summary>S1's pretend devices: nothing is connected and every tile says it is simulated.</summary>
public sealed class SimulatedDeviceStatus : IDeviceStatusSource
{
    /// <summary>Fixed tile order (D18): Radio A, Radio B, the built-in MeshCore, then GPS.</summary>
    public static IReadOnlyList<string> DeviceNames { get; } = ["Radio A", "Radio B", "MeshCore", "GPS"];

    public IReadOnlyList<DeviceStatus> Current { get; } =
        [.. DeviceNames.Select(name => new DeviceStatus(name, DeviceState.NotConnected, IsSimulated: true))];
}
