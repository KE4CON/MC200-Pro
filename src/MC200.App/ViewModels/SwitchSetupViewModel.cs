// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.ViewModels;

/// <summary>One saved setup on the Switch setup screen, with where it is now and what can be done with it.</summary>
public sealed record SetupRow(
    Guid Id,
    string Name,
    string Detail,
    string Where,
    RelayCommand PutInACommand,
    RelayCommand PutInBCommand,
    AsyncCommand ChangeCommand,
    RelayCommand DeleteCommand);

/// <summary>A change that waits for the operator's yes: the question, the word on the yes button, and the change itself.</summary>
internal sealed record PendingAsk(string Question, string ConfirmLabel, Func<RadioLibrary, LibraryChange> Change, string Done);

/// <summary>
/// Switch setup (D18, S2 plan): choose which saved setup is in Radio A and Radio B, change a setup in the wizard, or
/// delete it. Replacing a setup in a place and deleting a setup are asked first. Each change is saved at once.
/// Nothing touches a radio or transmits.
/// </summary>
public sealed class SwitchSetupViewModel : ViewModelBase
{
    private readonly ShellViewModel _shell;
    private RadioLibrary _library;
    private IReadOnlyList<SetupRow> _rows = [];
    private PendingAsk? _pending;
    private string? _notice;

    public SwitchSetupViewModel(ShellViewModel shell, RadioLibrary library)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        _shell = shell;
        _library = library;
        BackCommand = new AsyncCommand(shell.ShowRadiosAsync, null, p => Notice = p);
        AddedCommand = new AsyncCommand(shell.ShowAddedItemsAsync, null, p => Notice = p);
        ConfirmCommand = new AsyncCommand(ConfirmAsync, () => _pending is not null, p => Notice = p);
        KeepCommand = new RelayCommand(() => Pending = null);
        EmptyACommand = new AsyncCommand(ct => ChangeAsync(l => l.ClearSlot(RadioSlot.A), "Radio A is now empty.", ct), () => _library.SlotA is not null, p => Notice = p);
        EmptyBCommand = new AsyncCommand(ct => ChangeAsync(l => l.ClearSlot(RadioSlot.B), "Radio B is now empty.", ct), () => _library.SlotB is not null, p => Notice = p);
        Build();
    }

    public IReadOnlyList<SetupRow> Rows
    {
        get => _rows;
        private set => Set(ref _rows, value);
    }

    public AsyncCommand BackCommand { get; }

    /// <summary>To the list of radios and boxes the operator added (rename or remove them).</summary>
    public AsyncCommand AddedCommand { get; }

    /// <summary>The yes to the question shown: Replace or Delete.</summary>
    public AsyncCommand ConfirmCommand { get; }

    public RelayCommand KeepCommand { get; }

    public AsyncCommand EmptyACommand { get; }

    public AsyncCommand EmptyBCommand { get; }

    public string InA => Describe(_library.SlotA);

    public string InB => Describe(_library.SlotB);

    /// <summary>The question asked before a used place is changed or a setup is deleted.</summary>
    public string? Question => _pending?.Question;

    public string ConfirmLabel => _pending?.ConfirmLabel ?? "";

    public bool IsAsking => _pending is not null;

    /// <summary>What just changed, or why it could not be saved.</summary>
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

    private string Describe(Guid? id) => id is { } some && _library.Find(some) is { } setup ? setup.Name : "Empty";

    private void Build()
    {
        Rows = [.. _library.Setups.Select(s => new SetupRow(
            s.Id,
            s.Name,
            $"{s.Radio.DisplayName}, {s.Interface.DisplayName}",
            _library.SlotOf(s.Id) is { } slot ? "In " + RadioWizardViewModel.SlotName(slot) : "Not in a place",
            new RelayCommand(() => Put(s.Id, RadioSlot.A)),
            new RelayCommand(() => Put(s.Id, RadioSlot.B)),
            new AsyncCommand(ct => _shell.ShowChangeSetupAsync(s.Id, ct), null, p => Notice = p),
            new RelayCommand(() => AskDelete(s.Id))))];
        Raise(nameof(InA));
        Raise(nameof(InB));
        EmptyACommand.Refresh();
        EmptyBCommand.Refresh();
    }

    /// <summary>Puts a setup in a place, asking first if the place holds another one (D18).</summary>
    private void Put(Guid id, RadioSlot slot)
    {
        Notice = null;
        var incoming = _library.Find(id)?.Name;
        var done = $"\"{incoming}\" is now in {RadioWizardViewModel.SlotName(slot)}.";
        if (_library.AssignSlot(id, slot).Outcome == LibraryOutcome.SlotTaken
            && _library.InSlot(slot) is { } currentId && _library.Find(currentId) is { } current)
        {
            Pending = new PendingAsk(
                $"{RadioWizardViewModel.SlotName(slot)} has \"{current.Name}\". Put \"{incoming}\" there instead? \"{current.Name}\" stays saved.",
                "Replace", l => l.AssignSlot(id, slot, replace: true), done);
            return;
        }

        Pending = null;
        LastChange = RunAsync(ct => ChangeAsync(l => l.AssignSlot(id, slot), done, ct));
    }

    /// <summary>Deleting is permanent, so it is always asked first, saying what else changes.</summary>
    private void AskDelete(Guid id)
    {
        Notice = null;
        if (_library.Find(id) is not { } setup)
        {
            return;
        }

        var place = _library.SlotOf(id) is { } slot ? $" {RadioWizardViewModel.SlotName(slot)} will be empty." : "";
        Pending = new PendingAsk(
            $"Delete the setup \"{setup.Name}\" from this unit?{place} This cannot be undone. The radio and box stay in the lists.",
            "Delete", l => l.DeleteSetup(id), $"\"{setup.Name}\" was deleted.");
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

    /// <summary>Last guard so a failed save shows on the screen and never stops the program (P6).</summary>
    private async Task RunAsync(Func<CancellationToken, Task> work)
    {
        try
        {
            await work(CancellationToken.None).ConfigureAwait(true);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Notice = "Not saved: " + ex.Message;
        }
    }

    /// <summary>Reads the saved library again, applies the change, and saves it at once (P4).</summary>
    private async Task ChangeAsync(Func<RadioLibrary, LibraryChange> change, string done, CancellationToken cancellationToken)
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
            Notice = "Nothing changed: the saved setups changed since this screen opened. Look again and tap once more.";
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
}
