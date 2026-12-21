// SPDX-License-Identifier: AGPL-3.0-only
using System.Text.Json;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.Engine.Tests;

public class RadioStoreTests
{
    private static RadioLibrary Library()
    {
        var hf = new RadioSetup
        {
            Id = Guid.NewGuid(),
            Name = "HF Winlink",
            Radio = new RadioChoice(RadioSource.Hamlib, "Yaesu", "FT-991", 1035),
            Interface = new InterfaceChoice(InterfaceKind.Other, "RA-1", "USB Audio CODEC", KeyingMethod.RadioControlCable),
            FrequencyControl = FrequencyControl.Hamlib,
            Notes = new SetupNotes(Cable: "Cable 3", DataPort: "DATA jack", Other: "USB audio 50%"),
        };
        var vhf = new RadioSetup
        {
            Id = Guid.NewGuid(),
            Name = "VHF packet",
            Radio = new RadioChoice(RadioSource.Typed, "Acme", "Field 100"),
            Interface = new InterfaceChoice(InterfaceKind.SignaLinkUsb),
            Notes = new SetupNotes("10 o'clock", "12 o'clock", "9 o'clock"),
        };
        var library = RadioLibrary.Empty.SaveSetup(hf).Library.SaveSetup(vhf).Library;
        return library.AssignSlot(hf.Id, RadioSlot.A).Library.AssignSlot(vhf.Id, RadioSlot.B).Library;
    }

    private static void SameLibrary(RadioLibrary expected, RadioLibrary actual) =>
        Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(actual));

    [Fact]
    public async Task Nothing_saved_gives_an_empty_library()
    {
        using var folder = new TempFolder();
        var load = await new RadioLibraryStore(folder.Path).LoadAsync(CancellationToken.None);
        Assert.Equal(LoadOutcome.Nothing, load.Outcome);
        Assert.Same(RadioLibrary.Empty, load.Library);
    }

    /// <summary>S2 pass test (Work Plan A): the setup survives a restart, slots, notes and remembered lists included.</summary>
    [Fact]
    public async Task Setups_and_remembered_lists_survive_a_restart()
    {
        using var folder = new TempFolder();
        var library = Library();
        Assert.Null(await new RadioLibraryStore(folder.Path).SaveAsync(library, CancellationToken.None));

        var load = await new RadioLibraryStore(folder.Path).LoadAsync(CancellationToken.None);
        Assert.Equal(LoadOutcome.Loaded, load.Outcome);
        SameLibrary(library, load.Library);
        Assert.Equal(["Yaesu FT-991", "Acme Field 100"], load.Library.AddedRadios.Select(r => r.DisplayName));
        Assert.Equal("RA-1", Assert.Single(load.Library.AddedInterfaces).OtherName);
        Assert.Equal([RadioLibraryStore.CurrentFileName], folder.Files());
    }

    [Fact]
    public async Task Each_save_keeps_the_previous_one_as_backup()
    {
        using var folder = new TempFolder();
        var store = new RadioLibraryStore(folder.Path);
        var first = Library();
        await store.SaveAsync(first, CancellationToken.None);
        await store.SaveAsync(first.ClearSlot(RadioSlot.B).Library, CancellationToken.None);
        Assert.Equal([RadioLibraryStore.BackupFileName, RadioLibraryStore.CurrentFileName], folder.Files());
    }

    [Fact]
    public async Task A_damaged_save_falls_back_to_the_backup_and_is_kept()
    {
        using var folder = new TempFolder();
        var store = new RadioLibraryStore(folder.Path, new FakeClock(new DateTimeOffset(2026, 12, 20, 18, 0, 0, TimeSpan.Zero)));
        var first = Library();
        await store.SaveAsync(first, CancellationToken.None);
        await store.SaveAsync(first.ClearSlot(RadioSlot.B).Library, CancellationToken.None);
        await File.WriteAllTextAsync(store.CurrentPath, "{ half a fi");

        var load = await store.LoadAsync(CancellationToken.None);
        Assert.Equal(LoadOutcome.LoadedFromBackup, load.Outcome);
        SameLibrary(first, load.Library);
        Assert.NotNull(load.Problem);
        Assert.Contains(folder.Files(), f => f.StartsWith(RadioLibraryStore.CurrentFileName + ".unreadable-", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Both_files_damaged_reports_the_folder_and_deletes_nothing()
    {
        using var folder = new TempFolder();
        var store = new RadioLibraryStore(folder.Path);
        await File.WriteAllTextAsync(store.CurrentPath, "not json");
        await File.WriteAllTextAsync(store.BackupPath, "not json either");

        var load = await store.LoadAsync(CancellationToken.None);
        Assert.Equal(LoadOutcome.Unreadable, load.Outcome);
        Assert.Contains(store.Folder, load.Problem, StringComparison.Ordinal);
        Assert.Equal(2, folder.Files().Length);
    }

    [Fact]
    public async Task A_file_from_a_newer_program_is_not_trusted()
    {
        using var folder = new TempFolder();
        var store = new RadioLibraryStore(folder.Path);
        await File.WriteAllTextAsync(store.CurrentPath, "{ \"schemaVersion\": 99 }");
        Assert.Equal(LoadOutcome.Unreadable, (await store.LoadAsync(CancellationToken.None)).Outcome);
    }

    [Fact]
    public async Task The_saved_file_is_readable_text_with_words_not_numbers()
    {
        using var folder = new TempFolder();
        var store = new RadioLibraryStore(folder.Path);
        await store.SaveAsync(Library(), CancellationToken.None);
        var text = await File.ReadAllTextAsync(store.CurrentPath);
        Assert.Contains("\"kind\": \"SignaLinkUsb\"", text, StringComparison.Ordinal);
        Assert.Contains("\"frequencyControl\": \"Hamlib\"", text, StringComparison.Ordinal);
        Assert.Contains("\"signaLinkTx\": \"10 o\\u0027clock\"", text, StringComparison.Ordinal);
    }
}
