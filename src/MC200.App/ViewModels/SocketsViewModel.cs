// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Devices;
using MC200.Engine.Radios;
using MC200.Engine.Storage;

namespace MC200.App.ViewModels;

/// <summary>Where the operator is in teaching one socket.</summary>
public enum SocketStep
{
    /// <summary>Choose Radio A or Radio B.</summary>
    Choose,

    /// <summary>Unplug the box from the socket, then tap "The socket is empty".</summary>
    Empty,

    /// <summary>Plug the box into the marked socket, wait, then tap "It is plugged in".</summary>
    Plug,
}

/// <summary>
/// Set up sockets (D35): teaches the tablet which USB socket is marked Radio A and which Radio B, by watching what
/// appears when the operator plugs one box in. Done once per tablet (and again for a box that uses the other kind of
/// USB). Only reads the device list; nothing is sent to a box or a radio.
/// </summary>
public sealed class SocketsViewModel : ViewModelBase
{
    public const string NotSet = "not set up yet";
    public const string IsSet = "set up";

    private readonly ShellViewModel _shell;
    private RadioLibrary _library;
    private SocketStep _step = SocketStep.Choose;
    private RadioSlot _slot = RadioSlot.A;
    private UsbListing _before = new([]);
    private string? _notice;

    public SocketsViewModel(ShellViewModel shell, RadioLibrary library)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        _shell = shell;
        _library = library;
        BackCommand = new AsyncCommand(shell.ShowRadiosAsync, null, p => Notice = p);
        TeachACommand = new RelayCommand(() => Begin(RadioSlot.A));
        TeachBCommand = new RelayCommand(() => Begin(RadioSlot.B));
        StepCommand = new AsyncCommand(ct => Step == SocketStep.Plug ? PluggedAsync(ct) : EmptyAsync(ct), () => IsTeaching, p => Notice = p);
        CancelCommand = new RelayCommand(() => Step = SocketStep.Choose);
        ClearACommand = new AsyncCommand(ct => ClearAsync(RadioSlot.A, ct), () => _library.SocketA.Count > 0, p => Notice = p);
        ClearBCommand = new AsyncCommand(ct => ClearAsync(RadioSlot.B, ct), () => _library.SocketB.Count > 0, p => Notice = p);
    }

    public AsyncCommand BackCommand { get; }

    public RelayCommand TeachACommand { get; }

    public RelayCommand TeachBCommand { get; }

    /// <summary>The one button of the current step: "The socket is empty", then "It is plugged in".</summary>
    public AsyncCommand StepCommand { get; }

    public RelayCommand CancelCommand { get; }

    public AsyncCommand ClearACommand { get; }

    public AsyncCommand ClearBCommand { get; }

    public string StatusA => "Radio A socket: " + (_library.SocketA.Count > 0 ? IsSet : NotSet);

    public string StatusB => "Radio B socket: " + (_library.SocketB.Count > 0 ? IsSet : NotSet);

    public SocketStep Step
    {
        get => _step;
        private set
        {
            if (Set(ref _step, value))
            {
                Raise(nameof(IsChoosing));
                Raise(nameof(IsTeaching));
                Raise(nameof(Instruction));
                Raise(nameof(ButtonText));
                StepCommand.Refresh();
            }
        }
    }

    public bool IsChoosing => Step == SocketStep.Choose;

    public bool IsTeaching => Step != SocketStep.Choose;

    /// <summary>The one thing to do now, in plain words.</summary>
    public string Instruction => Step switch
    {
        SocketStep.Empty => $"Unplug the radio's USB cable from the socket marked {Place}, if it is plugged in. Leave the other sockets as they are. Then tap \"The socket is empty\".",
        SocketStep.Plug => $"Now plug one radio's USB cable into the socket marked {Place}. Wait five seconds, then tap \"It is plugged in\".",
        _ => "",
    };

    public string ButtonText => Step == SocketStep.Plug ? "It is plugged in" : "The socket is empty";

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

    /// <summary>The task of the last step, so tests and pictures can wait for it.</summary>
    internal Task LastStep { get; private set; } = Task.CompletedTask;

    private string Place => BoxFinder.PlaceName(_slot);

    private void Begin(RadioSlot slot)
    {
        _slot = slot;
        Notice = null;
        Step = SocketStep.Empty;
    }

    private Task EmptyAsync(CancellationToken cancellationToken) => LastStep = EmptyCoreAsync(cancellationToken);

    private async Task EmptyCoreAsync(CancellationToken cancellationToken)
    {
        var listing = await _shell.Usb.ReadAsync(cancellationToken).ConfigureAwait(true);
        if (listing.Problem is { } problem)
        {
            Notice = problem;
            Step = SocketStep.Choose;
            return;
        }

        _before = listing;
        Notice = null;
        Step = SocketStep.Plug;
    }

    private Task PluggedAsync(CancellationToken cancellationToken) => LastStep = PluggedCoreAsync(cancellationToken);

    private async Task PluggedCoreAsync(CancellationToken cancellationToken)
    {
        var after = await _shell.Usb.ReadAsync(cancellationToken).ConfigureAwait(true);
        var lesson = BoxFinder.Teach(_before, after, _library.SocketPorts(_slot));
        if (!lesson.IsLearned)
        {
            // Stay on this step: the operator can plug it in properly and tap again.
            Notice = lesson.Problem;
            return;
        }

        await ChangeAsync(l => l.SetSocketPorts(_slot, lesson.Ports), $"The {Place} socket is set up. A radio plugged into it will show on the {Place} card.", cancellationToken)
            .ConfigureAwait(true);
        Step = SocketStep.Choose;
    }

    private Task ClearAsync(RadioSlot slot, CancellationToken cancellationToken) =>
        LastStep = ChangeAsync(l => l.SetSocketPorts(slot, []), $"The {BoxFinder.PlaceName(slot)} socket is no longer set up. Set it up again before using it.", cancellationToken);

    /// <summary>Reads the saved setups again, applies the change and saves it at once (P4).</summary>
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
                Notice = string.Join(" ", result.Check.Errors);
                return;
            }

            if (await _shell.Radios.SaveAsync(result.Library, cancellationToken).ConfigureAwait(true) is { } problem)
            {
                Notice = "Not saved: " + problem;
                return;
            }

            _library = result.Library;
            Raise(nameof(StatusA));
            Raise(nameof(StatusB));
            ClearACommand.Refresh();
            ClearBCommand.Refresh();
            Notice = done;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Notice = "Not saved: " + ex.Message; // last guard (P6)
        }
    }
}
