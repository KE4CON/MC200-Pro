// SPDX-License-Identifier: AGPL-3.0-only
using System.Diagnostics;

namespace MC200.App;

/// <summary>One short beep, for a radio box unplugged during a shift (D35). Faked in tests (P7).</summary>
public interface IBeeper
{
    /// <summary>Starts the beep and returns at once; never throws (P6). False when this computer could not beep.</summary>
    bool Beep();
}

/// <summary>No sound: the Mac and Windows during development, and the picture maker.</summary>
public sealed class SilentBeeper : IBeeper
{
    public bool Beep() => false;
}

/// <summary>
/// Plays a short tone on Linux through the sound system's own player: pw-play (PipeWire, which Raspberry Pi OS
/// uses for sound) and, if that is missing, aplay (ALSA). Which one the unit has, and which speaker it plays on,
/// is checked on the tablet (D35, Unverified). Never touches a radio's sound card on purpose: it plays on the
/// default output only.
/// </summary>
public sealed class LinuxBeeper : IBeeper
{
    private static readonly string[] Players = ["pw-play", "aplay"];
    private readonly Lazy<string?> _file = new(WriteTone);

    public bool Beep()
    {
        if (!OperatingSystem.IsLinux() || _file.Value is not { } file)
        {
            return false;
        }

        foreach (var player in Players)
        {
            try
            {
                var start = new ProcessStartInfo(player) { UseShellExecute = false, CreateNoWindow = true };
                if (player == "aplay")
                {
                    start.ArgumentList.Add("-q");
                }

                start.ArgumentList.Add(file);
                using var process = Process.Start(start);
                if (process is not null)
                {
                    return true;
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Not installed: try the next player.
            }
        }

        return false;
    }

    /// <summary>A quarter-second 880 Hz tone, written once to a temporary file.</summary>
    private static string? WriteTone()
    {
        try
        {
            var path = Path.Combine(Path.GetTempPath(), "mc200-beep.wav");
            File.WriteAllBytes(path, Tone.Wave(880, 0.25));
            return path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}

/// <summary>Builds a short tone as a WAV file: 16-bit mono PCM, 22 050 samples a second, with soft ends so it does not click.</summary>
internal static class Tone
{
    public const int Rate = 22050;

    public static byte[] Wave(double hertz, double seconds)
    {
        var samples = (int)(Rate * seconds);
        using var stream = new MemoryStream();
        using (var w = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
        {
            w.Write("RIFF"u8);
            w.Write(36 + (samples * 2));
            w.Write("WAVEfmt "u8);
            w.Write(16);
            w.Write((short)1);
            w.Write((short)1);
            w.Write(Rate);
            w.Write(Rate * 2);
            w.Write((short)2);
            w.Write((short)16);
            w.Write("data"u8);
            w.Write(samples * 2);
            var ramp = Rate / 100;
            for (var i = 0; i < samples; i++)
            {
                var edge = Math.Min(1.0, Math.Min(i, samples - 1 - i) / (double)ramp);
                w.Write((short)(Math.Sin(2 * Math.PI * hertz * i / Rate) * 12000 * edge));
            }
        }

        return stream.ToArray();
    }
}
