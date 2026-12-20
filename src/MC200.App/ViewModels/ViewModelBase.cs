// SPDX-License-Identifier: AGPL-3.0-only
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MC200.App.ViewModels;

/// <summary>Base for every screen's logic: tells the screen when a value changes.</summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        Raise(name);
        return true;
    }

    protected void Raise([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>A button action that runs at once.</summary>
public sealed class RelayCommand(Action<object?> run, Func<object?, bool>? canRun = null) : ICommand
{
    public RelayCommand(Action run, Func<bool>? canRun = null)
        : this(_ => run(), canRun is null ? null : _ => canRun())
    {
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => canRun?.Invoke(parameter) ?? true;

    public void Execute(object? parameter)
    {
        if (CanExecute(parameter))
        {
            run(parameter);
        }
    }

    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

/// <summary>
/// A button action that saves or loads. It cannot be pressed twice while running, and any failure is shown,
/// never thrown into the screen loop (P6).
/// </summary>
public sealed class AsyncCommand(Func<CancellationToken, Task> run, Func<bool>? canRun, Action<string> showProblem) : ICommand
{
    private bool _running;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_running && (canRun?.Invoke() ?? true);

    public async void Execute(object? parameter) => await RunAsync(CancellationToken.None).ConfigureAwait(true);

    /// <summary>Runs the action; tests await this directly.</summary>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        if (!CanExecute(null))
        {
            return;
        }

        _running = true;
        Refresh();
        try
        {
            await run(cancellationToken).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            // Cancelled on purpose: nothing to report.
        }
#pragma warning disable CA1031 // Last line of defence for a button press: show the problem, keep the program running (P6).
        catch (Exception ex)
#pragma warning restore CA1031
        {
            showProblem("Something went wrong: " + ex.Message);
        }
        finally
        {
            _running = false;
            Refresh();
        }
    }

    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
