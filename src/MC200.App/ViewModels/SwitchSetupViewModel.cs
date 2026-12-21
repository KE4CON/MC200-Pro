// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.ViewModels;

/// <summary>One saved setup on the Switch setup screen, with where it is now and buttons to put it in a place.</summary>
public sealed record SetupRow(
    Guid Id,
    string Name,
    string Detail,
    string Where,
    RelayCommand PutInACommand,
    RelayCommand PutInBCommand);

/// <summary>
/// Switch setup (D18, S2 plan): choose which saved setup is in Radio A and Radio B. A place that holds another setup
/// changes only when the operator says Replace. Each change is saved at once. Nothing touches a radio or transmits.
/// </summary>
public sealed class SwitchSetupViewModel : ViewModelBase
{
    private readonly ShellViewModel _shell;
    private RadioLibrary _library;
    private IReadOnlyList<SetupRow> _rows = [];
    private (Guid Id, RadioSlot Slot)? _pending;
    private string? _notice;

    public SwitchSetupViewModel(ShellViewModel shell, RadioLibrary library)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        _shell = shell;
        _library = library;
        BackCommand = new AsyncCommand(shell.ShowRadiosAsync, null, p => Notice = p);
        ReplaceCommand = new AsyncCommand(ReplaceAsync, () => _pending is not null, p => Notice = p);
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

    public AsyncCommand ReplaceCommand { get; }

    public RelayCommand KeepCommand { get; }

    public AsyncCommand EmptyACommand { get; }

    public AsyncCommand EmptyBCommand { get; }

    public string InA => Describe(_library.SlotA);

    public string InB => Describe(_library.SlotB);

    /// <summary>The question asked before a place that holds another setup is changed.</summary>
    public string? Question => _pending is { } p && _library.Find(p.Id) is { } incoming && _library.InSlot(p.Slot) is { } id && _library.Find(id) is { } current
        ? $"{RadioWizardViewModel.SlotName(p.Slot)} has \"{current.Name}\". Put \"{incoming.Name}\" there instead? \"{current.Name}\" stays saved."
        : null;

    public bool IsAsking => Question is not null;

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

    private (Guid Id, RadioSlot Slot)? Pending
    {
        get => _pending;
        set
        {
            _pending = value;
            Raise(nameof(Question));
            Raise(nameof(IsAsking));
            ReplaceCommand.Refresh();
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
            new RelayCommand(() => Put(s.Id, RadioSlot.B))))];
        Raise(nameof(InA));
        Raise(nameof(InB));
        EmptyACommand.Refresh();
        EmptyBCommand.Refresh();
    }

    /// <summary>Puts a setup in a place, asking first if the place holds another one.</summary>
    private void Put(Guid id, RadioSlot slot)
    {
        Notice = null;
        var tried = _library.AssignSlot(id, slot);
        if (tried.Outcome == LibraryOutcome.SlotTaken)
        {
            Pending = (id, slot);
            return;
        }

        Pending = null;
        _ = RunAsync(ct => ChangeAsync(l => l.AssignSlot(id, slot), Placed(id, slot), ct));
    }

    private Task ReplaceAsync(CancellationToken cancellationToken)
    {
        if (_pending is not { } p)
        {
            return Task.CompletedTask;
        }

        Pending = null;
        return ChangeAsync(l => l.AssignSlot(p.Id, p.Slot, replace: true), Placed(p.Id, p.Slot), cancellationToken);
    }

    private string Placed(Guid id, RadioSlot slot) => $"\"{_library.Find(id)?.Name}\" is now in {RadioWizardViewModel.SlotName(slot)}.";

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

    /// <summary>The task of the last button tapped, so tests can wait for its save.</summary>
    internal Task LastChange { get; private set; } = Task.CompletedTask;

    /// <summary>Reads the saved library again, applies the change, and saves it at once (P4).</summary>
    private async Task ChangeAsync(Func<RadioLibrary, LibraryChange> change, string done, CancellationToken cancellationToken)
    {
        var task = ChangeCoreAsync(change, done, cancellationToken);
        LastChange = task;
        await task.ConfigureAwait(true);
    }

    private async Task ChangeCoreAsync(Func<RadioLibrary, LibraryChange> change, string done, CancellationToken cancellationToken)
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
