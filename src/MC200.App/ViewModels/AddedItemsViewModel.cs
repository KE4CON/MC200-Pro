// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.ViewModels;

/// <summary>One radio or box the operator added, with what uses it, and Rename and Remove.</summary>
public sealed record AddedRow(string Name, string Detail, string UsedBy, RelayCommand RenameCommand, RelayCommand RemoveCommand);

/// <summary>
/// The radios and interface boxes the operator added (D34): rename or remove each. The four listed radios and the four listed
/// boxes are not here, because they cannot be changed. Removing one that saved setups use is asked first; those setups
/// keep their own copy and keep working. Each change is saved at once. Nothing touches a radio or transmits.
/// </summary>
public sealed class AddedItemsViewModel : ViewModelBase
{
    public const string NotUsed = "Not used by a saved setup.";

    private readonly ShellViewModel _shell;
    private RadioLibrary _library;
    private IReadOnlyList<AddedRow> _radios = [];
    private IReadOnlyList<AddedRow> _boxes = [];
    private PendingAsk? _pending;
    private Func<RadioLibrary, string, LibraryChange>? _rename;
    private string _renameTitle = "";
    private string _newName = "";
    private bool _renameAllowsBlank;
    private string? _notice;

    public AddedItemsViewModel(ShellViewModel shell, RadioLibrary library)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        _shell = shell;
        _library = library;
        BackCommand = new AsyncCommand(shell.ShowSwitchSetupAsync, null, p => Notice = p);
        ConfirmCommand = new AsyncCommand(ConfirmAsync, () => _pending is not null, p => Notice = p);
        KeepCommand = new RelayCommand(() => Pending = null);
        SaveNameCommand = new AsyncCommand(SaveNameAsync, () => _rename is not null, p => Notice = p);
        CancelRenameCommand = new RelayCommand(() => SetRename(null, "", "", false));
        Build();
    }

    public IReadOnlyList<AddedRow> Radios
    {
        get => _radios;
        private set => Set(ref _radios, value);
    }

    public IReadOnlyList<AddedRow> Boxes
    {
        get => _boxes;
        private set => Set(ref _boxes, value);
    }

    public bool HasNone => Radios.Count == 0 && Boxes.Count == 0;

    public bool HasRadios => Radios.Count > 0;

    public bool HasBoxes => Boxes.Count > 0;

    public AsyncCommand BackCommand { get; }

    public AsyncCommand ConfirmCommand { get; }

    public RelayCommand KeepCommand { get; }

    public AsyncCommand SaveNameCommand { get; }

    public RelayCommand CancelRenameCommand { get; }

    public string? Question => _pending?.Question;

    public string ConfirmLabel => _pending?.ConfirmLabel ?? "";

    public bool IsAsking => _pending is not null;

    public bool IsRenaming => _rename is not null;

    /// <summary>Which entry is being renamed, and what a blank name does.</summary>
    public string RenameTitle
    {
        get => _renameTitle;
        private set => Set(ref _renameTitle, value);
    }

    public string NewName
    {
        get => _newName;
        set => Set(ref _newName, value);
    }

    public string? Notice
    {
        get => _notice;
        private set
        {
            if (Set(ref _notice, value))
            {
                Raise(nameof(HasNotice));
            }
        }
    }

    public bool HasNotice => Notice is not null;

    /// <summary>The task of the last button tapped, so tests and pictures can wait for its save.</summary>
    internal Task LastChange { get; private set; } = Task.CompletedTask;

    private PendingAsk? Pending
    {
        get => _pending;
        set
        {
            _pending = value;
            Raise(nameof(Question));
            Raise(nameof(ConfirmLabel));
            Raise(nameof(IsAsking));
            ConfirmCommand.Refresh();
        }
    }

    private static string UsedBy(IEnumerable<string> names) => names.ToList() switch
    {
        [] => NotUsed,
        var list => "Used by: " + string.Join(", ", list.Select(n => $"\"{n}\"")) + ".",
    };

    private void Build()
    {
        Radios = [.. _library.AddedRadios.Select(r => new AddedRow(
            r.DisplayName,
            r.Source == RadioSource.Typed ? "Typed in" : $"Found in Hamlib's list" + (r.Label is null ? "" : $" as {r.Maker} {r.Model}"),
            UsedBy(_library.Setups.Where(s => s.Radio.IsSameRadioAs(r)).Select(s => s.Name)),
            new RelayCommand(() => SetRename(
                (l, name) => l.RenameAddedRadio(r, name),
                $"New name for {r.DisplayName}. Leave it blank to use \"{r.Maker} {r.Model}\" again.",
                r.Label ?? "", true)),
            new RelayCommand(() => Remove(r.DisplayName, l => l.RemoveAddedRadio(r), l => l.RemoveAddedRadio(r, confirmed: true)))))];
        Boxes = [.. _library.AddedInterfaces.Select(b => new AddedRow(
            b.DisplayName,
            (b.Keying is { } k ? RadioCatalog.KeyingName(k) : "") + (b.SoundCard is { } card ? $"; sound card {card}" : ""),
            UsedBy(_library.Setups.Where(s => s.Interface.IsSameBoxAs(b)).Select(s => s.Name)),
            new RelayCommand(() => SetRename(
                (l, name) => l.RenameAddedInterface(b, name),
                $"New name for {b.DisplayName}.", b.OtherName ?? "", false)),
            new RelayCommand(() => Remove(b.DisplayName, l => l.RemoveAddedInterface(b), l => l.RemoveAddedInterface(b, confirmed: true)))))];
        Raise(nameof(HasNone));
        Raise(nameof(HasRadios));
        Raise(nameof(HasBoxes));
    }

    private void SetRename(Func<RadioLibrary, string, LibraryChange>? rename, string title, string current, bool allowsBlank)
    {
        Notice = null;
        Pending = null;
        _rename = rename;
        _renameAllowsBlank = allowsBlank;
        RenameTitle = title;
        NewName = current;
        Raise(nameof(IsRenaming));
        SaveNameCommand.Refresh();
    }

    /// <summary>Removes at once if nothing uses it; otherwise asks first, naming the setups (D34).</summary>
    private void Remove(string name, Func<RadioLibrary, LibraryChange> tryRemove, Func<RadioLibrary, LibraryChange> removeAnyway)
    {
        SetRename(null, "", "", false);
        var tried = tryRemove(_library);
        var done = $"\"{name}\" was removed from the list.";
        if (tried.Outcome == LibraryOutcome.InUse)
        {
            Pending = new PendingAsk(
                $"\"{name}\" is used by {string.Join(", ", tried.Affected.Select(n => $"\"{n}\""))}. Remove it from the list anyway? "
                + "Those setups keep it and keep working; it is only no longer offered for new setups.",
                "Remove", removeAnyway, done);
            return;
        }

        LastChange = ChangeAsync(tryRemove, done, CancellationToken.None);
    }

    private Task ConfirmAsync(CancellationToken cancellationToken)
    {
        if (_pending is not { } ask)
        {
            return Task.CompletedTask;
        }

        Pending = null;
        var task = ChangeAsync(ask.Change, ask.Done, cancellationToken);
        LastChange = task;
        return task;
    }

    private Task SaveNameAsync(CancellationToken cancellationToken)
    {
        if (_rename is not { } rename)
        {
            return Task.CompletedTask;
        }

        if (!_renameAllowsBlank && NewName.Trim().Length == 0)
        {
            Notice = RadioSetupRules.MissingBoxName;
            return Task.CompletedTask;
        }

        var name = NewName;
        SetRename(null, "", "", false);
        var task = ChangeAsync(l => rename(l, name), "The new name is saved, in the list and in every setup that uses it.", cancellationToken);
        LastChange = task;
        return task;
    }

    /// <summary>Reads the saved library again, applies the change, and saves it at once (P4).</summary>
    private async Task ChangeAsync(Func<RadioLibrary, LibraryChange> change, string done, CancellationToken cancellationToken)
    {
        try
        {
            var load = await _shell.Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
            if (load.Outcome == LoadOutcome.Unreadable)
            {
                Notice = load.Problem;
                return;
            }

            var result = change(load.Library);
            if (result.Outcome != LibraryOutcome.Done)
            {
                Notice = result.Outcome == LibraryOutcome.NotValid
                    ? "Not saved: " + string.Join(" ", result.Check.Errors)
                    : "Nothing changed: the list changed since this screen opened. Look again and tap once more.";
                _library = load.Library;
                Build();
                return;
            }

            if (await _shell.Radios.SaveAsync(result.Library, cancellationToken).ConfigureAwait(true) is { } problem)
            {
                Notice = "Not saved: " + problem;
                return;
            }

            _library = result.Library;
            Build();
            Notice = done;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Last guard so a failed save shows on the screen and never stops the program (P6).
            Notice = "Not saved: " + ex.Message;
        }
    }
}
