// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Devices;
using MC200.Engine.Radios;

namespace MC200.Engine.Tests;

/// <summary>
/// A pretend /sys in memory. The folder shapes follow the kernel source (drivers/usb/core/usb.c names USB devices
/// "bus-path"; sound/core/init.c names cards "cardN" with an "id" file; usb-serial.c puts ttyUSB ports under the USB
/// interface). The long platform part of the path is only an example; the reader never depends on it.
/// </summary>
internal sealed class FakeSysfs : ISysfs
{
    private const string Host = "/sys/devices/platform/axi/1000120000.pcie/1f00200000.usb/xhci-hcd.0";

    private readonly Dictionary<string, string> _files = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<(string, string)>> _classes = new(StringComparer.Ordinal);

    /// <summary>A USB device at a port ("1-1.3"); returns its folder.</summary>
    public string Device(string port, string vendor, string product, string? maker = null, string? name = null)
    {
        var bus = port[..port.IndexOf('-', StringComparison.Ordinal)];
        var path = port.Split('-')[1].Split('.');
        var dir = $"{Host}/usb{bus}";
        for (var i = 1; i <= path.Length; i++)
        {
            dir += $"/{bus}-{string.Join('.', path.Take(i))}";
        }

        _files[dir + "/idVendor"] = vendor;
        _files[dir + "/idProduct"] = product;
        if (maker is not null)
        {
            _files[dir + "/manufacturer"] = maker;
        }

        if (name is not null)
        {
            _files[dir + "/product"] = name;
        }

        return dir;
    }

    public void SoundCard(string device, int number, string id)
    {
        var card = $"{device}/{LastPart(device)}:1.0/sound/card{number}";
        _files[card + "/id"] = id;
        Add("sound", $"card{number}", card);
        Add("sound", $"controlC{number}", $"{card}/controlC{number}");
        Add("sound", $"pcmC{number}D0c", $"{card}/pcmC{number}D0c");
    }

    public void SerialPort(string device, string name) =>
        Add("tty", name, $"{device}/{LastPart(device)}:1.0/{name}/tty/{name}");

    /// <summary>The Pi's own sound (HDMI) and its built-in serial lines: not on USB, so never listed.</summary>
    public void PiOwnDevices()
    {
        var hdmi = "/sys/devices/platform/soc/107c701400.hdmi/sound/card0";
        _files[hdmi + "/id"] = "vc4hdmi0";
        Add("sound", "card0", hdmi);
        Add("tty", "ttyAMA10", "/sys/devices/platform/soc/107d001000.serial/tty/ttyAMA10");
        Add("tty", "tty1", "/sys/devices/virtual/tty/tty1");
    }

    public IReadOnlyList<(string Name, string RealPath)> ClassEntries(string className) =>
        _classes.TryGetValue(className, out var entries) ? entries : [];

    public string? ReadText(string path) => _files.TryGetValue(path, out var text) ? text.Trim() : null;

    private void Add(string className, string name, string realPath)
    {
        if (!_classes.TryGetValue(className, out var list))
        {
            _classes[className] = list = [];
        }

        list.Add((name, realPath));
    }

    private static string LastPart(string path) => path[(path.LastIndexOf('/') + 1)..];
}

public class BoxFinderTests
{
    private static readonly RadioChoice Ic7300 = RadioCatalog.FixedRadios[1];

    private static RadioSetup Setup(InterfaceKind kind) => new()
    {
        Id = Guid.NewGuid(),
        Name = "HF Winlink",
        Radio = Ic7300,
        Interface = new InterfaceChoice(kind),
    };

    /// <summary>A box with a hub inside (an Icom: sound card and serial port behind one cable) in port 1-1.3.</summary>
    private static FakeSysfs WithIcomIn(string port)
    {
        var sys = new FakeSysfs();
        sys.PiOwnDevices();
        sys.Device(port, "05e3", "0608");
        sys.SoundCard(sys.Device(port + ".1", "08bb", "29b3", "Burr-Brown from TI", "USB Audio CODEC"), 2, "CODEC");
        sys.SerialPort(sys.Device(port + ".2", "10c4", "ea60", "Silicon Labs", "CP2102 USB to UART Bridge Controller"), "ttyUSB0");
        return sys;
    }

    [Fact]
    public void Only_USB_sound_cards_and_serial_ports_are_listed_with_the_port_they_are_in()
    {
        var listing = UsbDeviceList.Read(WithIcomIn("1-1.3"));
        Assert.Null(listing.Problem);
        Assert.Collection(
            listing.Items,
            card =>
            {
                Assert.Equal((UsbFunction.SoundCard, "CODEC", "1-1.3.1"), (card.Function, card.Name, card.Port));
                Assert.Equal(("08bb", "29b3"), (card.VendorId, card.ProductId));
                Assert.Equal("Burr-Brown from TI USB Audio CODEC", card.Description);
            },
            port => Assert.Equal((UsbFunction.SerialPort, "ttyUSB0", "1-1.3.2"), (port.Function, port.Name, port.Port)));
    }

    [Fact]
    public void A_device_with_no_words_is_described_by_its_codes()
    {
        var sys = new FakeSysfs();
        sys.SoundCard(sys.Device("3-1", "0D8C", "0012"), 1, "Device");
        var card = Assert.Single(UsbDeviceList.Read(sys).Items);
        Assert.Equal("USB device 0d8c:0012", card.Description);
    }

    [Theory]
    [InlineData("1-1", true)]
    [InlineData("3-1.4.2", true)]
    [InlineData("1-1.3:1.0", false)]
    [InlineData("usb1", false)]
    [InlineData("xhci-hcd.0", false)]
    [InlineData("1-", false)]
    [InlineData("1-1..2", false)]
    public void Only_bus_dash_port_names_are_USB_devices(string name, bool isDevice) =>
        Assert.Equal(isDevice, UsbDeviceList.IsDeviceName(name));

    [Fact]
    public void Found_when_a_sound_card_is_in_the_marked_socket_even_behind_a_hub_in_the_box()
    {
        var check = BoxFinder.Check(RadioSlot.A, Setup(InterfaceKind.RadioOwnUsb), UsbDeviceList.Read(WithIcomIn("1-1.3")), ["1-1.3"], ["1-1.4"]);
        Assert.Equal(BoxOutcome.Found, check.Outcome);
        Assert.Equal("Detected: a sound card is in the Radio A socket (Burr-Brown from TI USB Audio CODEC, with a serial port).", check.Words);
        Assert.Empty(check.WhatToCheck);
        Assert.Equal(2, check.InSocket.Count);
    }

    [Fact]
    public void In_the_other_radios_socket_says_so_and_what_to_do()
    {
        var check = BoxFinder.Check(RadioSlot.A, Setup(InterfaceKind.SignaLinkUsb), UsbDeviceList.Read(WithIcomIn("1-1.4")), ["1-1.3"], ["1-1.4"]);
        Assert.Equal(BoxOutcome.InAnotherSocket, check.Outcome);
        Assert.Equal("Detected: nothing in the Radio A socket. A sound card is plugged into the Radio B socket.", check.Words);
        Assert.Equal("If that is the SignaLink USB for Radio A, move it to the socket marked Radio A.", check.WhatToCheck[0]);
    }

    [Fact]
    public void Missing_lists_plain_checks_and_a_radio_own_usb_asks_if_the_radio_is_on()
    {
        var sys = new FakeSysfs();
        sys.PiOwnDevices();
        var listing = UsbDeviceList.Read(sys);
        Assert.Empty(listing.Items); // the Pi's own HDMI sound and serial lines are not radio boxes

        var icom = BoxFinder.Check(RadioSlot.A, Setup(InterfaceKind.RadioOwnUsb), listing, ["1-1.3"], []);
        Assert.Equal(BoxOutcome.Missing, icom.Outcome);
        Assert.Equal("Detected: Radio's own USB not found in the Radio A socket.", icom.Words);
        Assert.Contains("Is the Icom IC-7300 switched on?", icom.WhatToCheck);

        var signaLink = BoxFinder.Check(RadioSlot.B, Setup(InterfaceKind.SignaLinkUsb), listing, ["1-2"], []);
        Assert.Contains("Is the cable from the SignaLink USB to the radio plugged in?", signaLink.WhatToCheck);
        Assert.Equal("Is the USB cable plugged into the socket marked Radio B?", signaLink.WhatToCheck[0]);
    }

    [Fact]
    public void No_setup_built_in_box_untaught_socket_and_not_the_tablet_each_say_so()
    {
        var listing = UsbDeviceList.Read(WithIcomIn("1-1.3"));
        Assert.Equal(BoxOutcome.NoSetup, BoxFinder.Check(RadioSlot.A, null, listing, ["1-1.3"], []).Outcome);
        Assert.Equal(BoxOutcome.BuiltIn, BoxFinder.Check(RadioSlot.A, Setup(InterfaceKind.DigiRigZero), listing, ["1-1.3"], []).Outcome);
        var untaught = BoxFinder.Check(RadioSlot.B, Setup(InterfaceKind.SignaLinkUsb), listing, [], []);
        Assert.Equal(BoxOutcome.SocketNotTaught, untaught.Outcome);
        Assert.Equal(BoxFinder.NotTaughtWords("Radio B"), untaught.Words);
        var mac = BoxFinder.Check(RadioSlot.A, Setup(InterfaceKind.SignaLinkUsb), UsbListing.NotOnThisComputer, ["1-1.3"], []);
        Assert.Equal(BoxOutcome.NotChecked, mac.Outcome);
        Assert.Contains(UsbDeviceList.NotLinux, mac.Words, StringComparison.Ordinal);
    }

    [Fact]
    public void A_socket_is_taught_from_the_box_that_appears_and_its_hub_is_the_socket()
    {
        var before = UsbDeviceList.Read(new FakeSysfs());
        var lesson = BoxFinder.Teach(before, UsbDeviceList.Read(WithIcomIn("1-1.3")), []);
        Assert.True(lesson.IsLearned);
        Assert.Equal(["1-1.3"], lesson.Ports);

        // The same socket under another bus (a USB 3 box) is added, not swapped.
        var usb3 = new FakeSysfs();
        usb3.SoundCard(usb3.Device("2-1", "0d8c", "0012"), 1, "Device");
        var again = BoxFinder.Teach(before, UsbDeviceList.Read(usb3), lesson.Ports);
        Assert.Equal(["1-1.3", "2-1"], again.Ports);
    }

    [Fact]
    public void Teaching_refuses_when_nothing_new_or_more_than_one_box_appears()
    {
        var empty = UsbDeviceList.Read(new FakeSysfs());
        Assert.Equal(BoxFinder.NothingNew, BoxFinder.Teach(empty, empty, ["1-1.3"]).Problem);

        var two = new FakeSysfs();
        two.SoundCard(two.Device("1-1", "08bb", "29b3"), 1, "CODEC");
        two.SoundCard(two.Device("1-2", "08bb", "29b3"), 2, "CODEC_1");
        var refused = BoxFinder.Teach(empty, UsbDeviceList.Read(two), ["1-1.3"]);
        Assert.Equal(BoxFinder.TooMany, refused.Problem);
        Assert.Equal(["1-1.3"], refused.Ports); // nothing learned, nothing lost

        Assert.Equal("1-1.3", BoxFinder.SharedPort(["1-1.3.1", "1-1.3.2"]));
        Assert.Null(BoxFinder.SharedPort(["1-1", "2-1"]));
    }

    [Fact]
    public void A_socket_can_never_be_both_Radio_A_and_Radio_B_and_the_ports_survive_saving()
    {
        var library = RadioLibrary.Empty.SetSocketPorts(RadioSlot.A, ["1-1.3", "2-1"]).Library;
        var clash = library.SetSocketPorts(RadioSlot.B, ["2-1"]);
        Assert.Equal(LibraryOutcome.NotValid, clash.Outcome);
        Assert.Equal([RadioLibrary.SocketUsedByOther], clash.Check.Errors);
        Assert.Empty(clash.Library.SocketB);
        library = library.SetSocketPorts(RadioSlot.B, ["1-1.4"]).Library;
        Assert.Equal(["1-1.4"], library.SocketPorts(RadioSlot.B));

        var json = System.Text.Json.JsonSerializer.Serialize(library);
        var back = System.Text.Json.JsonSerializer.Deserialize<RadioLibrary>(json)!;
        Assert.Equal(["1-1.3", "2-1"], back.SocketA);
        Assert.Equal(["1-1.4"], back.SocketB);

        // A save from before S2c has no sockets: it still reads, with both sockets not yet taught.
        var old = System.Text.Json.JsonSerializer.Deserialize<RadioLibrary>("{\"SchemaVersion\":1}")!;
        Assert.Empty(old.SocketA);
        Assert.Empty(old.SocketB);
    }

    [Fact]
    public async Task The_real_reader_reads_this_computer_without_failing()
    {
        // On the Linux test computer this reads the real /sys (real links, whatever is plugged in, usually nothing
        // on USB); on the Mac and Windows it says it is not the tablet. Either way it must answer, never throw (P6).
        var listing = await new LinuxUsbDeviceSource().ReadAsync(CancellationToken.None);
        if (OperatingSystem.IsLinux())
        {
            Assert.Null(listing.Problem);
            Assert.All(listing.Items, i => Assert.True(UsbDeviceList.IsDeviceName(i.Port)));
        }
        else
        {
            Assert.Equal(UsbDeviceList.NotLinux, listing.Problem);
        }
    }

    [Fact]
    public async Task A_missing_sys_folder_gives_an_empty_list()
    {
        using var folder = new TempFolder();
        var listing = await new LinuxUsbDeviceSource(new LinuxSysfs(folder.Path), isLinux: true).ReadAsync(CancellationToken.None);
        Assert.Null(listing.Problem);
        Assert.Empty(listing.Items);
    }
}
