// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Devices;
using MC200.Engine.Radios;

namespace MC200.App.ViewModels;

/// <summary>One setup the operator can put in the place, as a button on the offer.</summary>
public sealed record OfferChoice(string Text, RelayCommand Command);

/// <summary>
/// The offer shown at the top of every screen when a box like a saved setup's box is plugged into a marked socket
/// (D35): "Put "VHF packet" in Radio B?" with Yes or Not now. It never switches on its own; Yes only changes which
/// setup is in the place, never transmits or sends anything to a radio.
/// </summary>
public sealed class BoxOfferViewModel : ViewModelBase
{
    internal BoxOfferViewModel(RadioSlot slot, BoxSeen seen, IReadOnlyList<RadioSetup> setups, Action<Guid> accept, Action notNow)
    {
        ArgumentNullException.ThrowIfNull(seen);
        ArgumentNullException.ThrowIfNull(setups);
        Slot = slot;
        var place = BoxFinder.PlaceName(slot);
        Words = setups.Count == 1
            ? $"A box was plugged into the {place} socket. It looks like the box of \"{setups[0].Name}\". Put \"{setups[0].Name}\" in {place}?"
            : $"A box was plugged into the {place} socket. It looks like the box of {setups.Count} setups. Which one should be in {place}?";
        Choices = [.. setups.Select(s => new OfferChoice(
            setups.Count == 1 ? "Yes" : $"Put \"{s.Name}\" in {place}",
            new RelayCommand(() => accept(s.Id))))];
        NotNowCommand = new RelayCommand(notNow);
    }

    public RadioSlot Slot { get; }

    public string Words { get; }

    public IReadOnlyList<OfferChoice> Choices { get; }

    public RelayCommand NotNowCommand { get; }
}
