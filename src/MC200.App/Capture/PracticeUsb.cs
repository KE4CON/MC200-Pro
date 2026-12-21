// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Devices;

namespace MC200.App.Capture;

/// <summary>
/// A pretend list of plugged-in devices for pictures and tests, so they never depend on the computer they run on.
/// The listing can be changed to act out plugging and unplugging. The words in it are examples only, not what any
/// real box reports (that is read on the tablet in S2c-3).
/// </summary>
public sealed class PracticeUsb(UsbListing? listing = null) : IUsbDeviceSource
{
    /// <summary>An example box with a hub inside, in port 1-1.3: a sound card and a serial port.</summary>
    public static UsbListing BoxIn(string port) => new(
    [
        new UsbItem(UsbFunction.SoundCard, "CODEC", port + ".1", "08bb", "29b3", "Burr-Brown from TI", "USB Audio CODEC"),
        new UsbItem(UsbFunction.SerialPort, "ttyUSB0", port + ".2", "10c4", "ea60", "Silicon Labs", "CP2102 USB to UART Bridge Controller"),
    ]);

    /// <summary>A plain sound card with no maker's name, in a port: what the pictures show, so no real box is implied.</summary>
    public static UsbListing PlainCardIn(string port) => new(
    [
        new UsbItem(UsbFunction.SoundCard, "Device", port, "0000", "0000", null, "USB Audio Device"),
    ]);

    public static UsbListing Nothing { get; } = new([]);

    public UsbListing Listing { get; set; } = listing ?? Nothing;

    public int Reads { get; private set; }

    public Task<UsbListing> ReadAsync(CancellationToken cancellationToken)
    {
        Reads++;
        return Task.FromResult(Listing);
    }
}
