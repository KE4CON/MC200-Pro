// SPDX-License-Identifier: AGPL-3.0-only
using System.Globalization;

namespace MC200.Engine.Devices;

/// <summary>What a USB function is to the tablet: a sound card (audio for the modem) or a serial port (radio control or keying).</summary>
public enum UsbFunction
{
    SoundCard,
    SerialPort,
}

/// <summary>
/// One sound card or serial port that Linux reports, with the USB device it belongs to. <see cref="Port"/> is that
/// device's name in Linux, "bus-path", for example "1-1.3" (bus 1, socket 1, then port 3 on a hub); it says where the
/// device is plugged in. Maker and product are the device's own words and may be missing.
/// </summary>
public sealed record UsbItem(
    UsbFunction Function,
    string Name,
    string Port,
    string VendorId,
    string ProductId,
    string? Maker,
    string? Product)
{
    /// <summary>How the device names itself, for the screen: maker and product, or the codes when it gives no words.</summary>
    public string Description => (Maker, Product) switch
    {
        (null, null) => $"USB device {VendorId}:{ProductId}",
        (null, var p) => p!,
        (var m, null) => m!,
        var (m, p) => p!.StartsWith(m!, StringComparison.OrdinalIgnoreCase) ? p : $"{m} {p}",
    };

    /// <summary>True when the device is in this port, directly or behind a hub inside the box ("1-1.3.2" is in "1-1.3").</summary>
    public bool IsIn(string port)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(port);
        return string.Equals(Port, port, StringComparison.Ordinal) || Port.StartsWith(port + ".", StringComparison.Ordinal);
    }
}

/// <summary>What is plugged in now. When it cannot be read, <see cref="Items"/> is empty and <see cref="Problem"/> says why in plain words.</summary>
public sealed record UsbListing(IReadOnlyList<UsbItem> Items, string? Problem = null)
{
    public static UsbListing NotOnThisComputer { get; } = new([], UsbDeviceList.NotLinux);
}

/// <summary>Where the program learns what is plugged in. Fakeable, so tests and the Mac and Windows need no real boxes (P7).</summary>
public interface IUsbDeviceSource
{
    Task<UsbListing> ReadAsync(CancellationToken cancellationToken);
}

/// <summary>
/// The few things read from Linux's device folders (/sys). Kept apart so the reading rules are tested with a pretend
/// folder tree on every computer, and the real reader stays tiny.
/// </summary>
public interface ISysfs
{
    /// <summary>The entries of a class folder (for example "sound" or "tty"): each name, and the real folder it points to.</summary>
    IReadOnlyList<(string Name, string RealPath)> ClassEntries(string className);

    /// <summary>A small text file, trimmed, or null when it is not there.</summary>
    string? ReadText(string path);
}

/// <summary>
/// Finds the USB sound cards and serial ports in Linux's device folders. Sources checked two ways on 2026-12-20:
/// the kernel's drivers/usb/core/sysfs.c prints idVendor and idProduct as "%04x" and manufacturer and product as text,
/// and Documentation/ABI/testing/sysfs-bus-usb lists the same files; drivers/usb/core/usb.c names each USB device
/// "%d-%s" (bus number, then the path of ports from the root, joined by dots, for example "1-1.3");
/// sound/core/init.c names sound cards "card%d" with an "id" file; drivers/usb/serial/usb-serial.c puts each
/// ttyUSB port under its USB interface. Rather than rely on which link points where, each sound card or port is
/// followed up its real folder until the folder of the USB device that holds it (the one with idVendor and
/// idProduct). Things not on USB (the Pi's own sound, HDMI) have no such folder and are left out.
/// Only reads; never opens a sound card or a port, so nothing can be sent to a radio (P8).
/// </summary>
public static class UsbDeviceList
{
    public const string NotLinux = "This computer is not the tablet, so the radio boxes are not looked for here.";

    /// <summary>Serial port names that USB boxes use (usb-serial drivers and modem-type devices).</summary>
    private static readonly string[] SerialPrefixes = ["ttyUSB", "ttyACM"];

    public static UsbListing Read(ISysfs sysfs)
    {
        ArgumentNullException.ThrowIfNull(sysfs);
        var items = new List<UsbItem>();
        foreach (var (name, path) in sysfs.ClassEntries("sound"))
        {
            if (IsCardName(name) && FindUsbDevice(sysfs, path) is { } device)
            {
                items.Add(Item(sysfs, UsbFunction.SoundCard, sysfs.ReadText(Combine(path, "id")) ?? name, device));
            }
        }

        foreach (var (name, path) in sysfs.ClassEntries("tty"))
        {
            if (SerialPrefixes.Any(p => name.StartsWith(p, StringComparison.Ordinal)) && FindUsbDevice(sysfs, path) is { } device)
            {
                items.Add(Item(sysfs, UsbFunction.SerialPort, name, device));
            }
        }

        return new UsbListing([.. items.OrderBy(i => i.Port, StringComparer.Ordinal).ThenBy(i => i.Function).ThenBy(i => i.Name, StringComparer.Ordinal)]);
    }

    /// <summary>"card0", "card12": the cards themselves, not their parts (controlC0, pcmC0D0c and so on).</summary>
    private static bool IsCardName(string name) =>
        name.Length > 4 && name.StartsWith("card", StringComparison.Ordinal) && name[4..].All(char.IsAsciiDigit);

    /// <summary>Climbs from a sound card or port to the folder of the USB device holding it, if there is one.</summary>
    private static string? FindUsbDevice(ISysfs sysfs, string realPath)
    {
        for (var dir = Parent(realPath); dir is not null; dir = Parent(dir))
        {
            if (IsDeviceName(LastPart(dir)) && sysfs.ReadText(Combine(dir, "idVendor")) is not null
                && sysfs.ReadText(Combine(dir, "idProduct")) is not null)
            {
                return dir;
            }
        }

        return null;
    }

    /// <summary>"1-1.3" style names (bus, dash, dotted port path); not interfaces ("1-1.3:1.0") or root hubs ("usb1").</summary>
    internal static bool IsDeviceName(string name)
    {
        var dash = name.IndexOf('-', StringComparison.Ordinal);
        if (dash < 1 || dash == name.Length - 1 || !name[..dash].All(char.IsAsciiDigit))
        {
            return false;
        }

        return name[(dash + 1)..].Split('.').All(p => p.Length > 0 && p.All(char.IsAsciiDigit));
    }

    private static UsbItem Item(ISysfs sysfs, UsbFunction function, string name, string device) => new(
        function,
        name,
        LastPart(device),
        (sysfs.ReadText(Combine(device, "idVendor")) ?? "").ToLower(CultureInfo.InvariantCulture),
        (sysfs.ReadText(Combine(device, "idProduct")) ?? "").ToLower(CultureInfo.InvariantCulture),
        Blank(sysfs.ReadText(Combine(device, "manufacturer"))),
        Blank(sysfs.ReadText(Combine(device, "product"))));

    private static string? Blank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text;

    private static string Combine(string dir, string name) => dir.TrimEnd('/') + "/" + name;

    private static string LastPart(string path) => path.TrimEnd('/')[(path.TrimEnd('/').LastIndexOf('/') + 1)..];

    private static string? Parent(string path)
    {
        var trimmed = path.TrimEnd('/');
        var slash = trimmed.LastIndexOf('/');
        return slash <= 0 ? null : trimmed[..slash];
    }
}

/// <summary>The real reader of Linux's /sys. Anything it cannot read is treated as not there (P6).</summary>
public sealed class LinuxSysfs : ISysfs
{
    private readonly string _root;

    public LinuxSysfs(string root = "/sys")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _root = root.TrimEnd('/');
    }

    public IReadOnlyList<(string Name, string RealPath)> ClassEntries(string className)
    {
        var folder = Path.Combine(_root, "class", className);
        try
        {
            if (!Directory.Exists(folder))
            {
                return [];
            }

            return [.. new DirectoryInfo(folder).EnumerateFileSystemInfos().Select(e => (e.Name, RealPath(e)))];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public string? ReadText(string path)
    {
        try
        {
            return File.Exists(path) ? File.ReadAllText(path).Trim() : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static string RealPath(FileSystemInfo entry)
    {
        var target = entry.ResolveLinkTarget(returnFinalTarget: true);
        return (target ?? entry).FullName;
    }
}

/// <summary>Looks for the radio boxes on the tablet; on the Mac and Windows it says it is not the tablet (D35).</summary>
public sealed class LinuxUsbDeviceSource : IUsbDeviceSource
{
    private readonly ISysfs _sysfs;
    private readonly bool _isLinux;

    public LinuxUsbDeviceSource(ISysfs? sysfs = null, bool? isLinux = null)
    {
        _sysfs = sysfs ?? new LinuxSysfs();
        _isLinux = isLinux ?? OperatingSystem.IsLinux();
    }

    public Task<UsbListing> ReadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_isLinux)
        {
            return Task.FromResult(UsbListing.NotOnThisComputer);
        }

        try
        {
            return Task.FromResult(UsbDeviceList.Read(_sysfs));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Task.FromResult(new UsbListing([], "The list of plugged-in devices could not be read: " + ex.Message));
        }
    }
}
