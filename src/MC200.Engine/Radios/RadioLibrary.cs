// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Deployments;

namespace MC200.Engine.Radios;

/// <summary>What happened when the operator asked for a change to the library.</summary>
public enum LibraryOutcome
{
    /// <summary>Done; save the new library.</summary>
    Done,

    /// <summary>The setup has errors; nothing changed.</summary>
    NotValid,

    /// <summary>The slot holds another setup: ask "Replace it?" and call again with replace (D18).</summary>
    SlotTaken,

    /// <summary>Saved setups use this entry: ask before removing, and call again with confirmed (D34).</summary>
    InUse,

    /// <summary>The fixed radios and boxes cannot be removed or renamed (D34).</summary>
    Fixed,

    /// <summary>No such setup or entry.</summary>
    NotFound,
}

/// <summary>The result of a library change. <see cref="Library"/> is unchanged unless the outcome is Done.</summary>
public sealed record LibraryChange(LibraryOutcome Outcome, RadioLibrary Library, CheckResult Check, IReadOnlyList<string> Affected)
{
    internal static LibraryChange Done(RadioLibrary library, CheckResult? check = null) =>
        new(LibraryOutcome.Done, library, check ?? CheckResult.Clean, []);

    internal static LibraryChange Refused(LibraryOutcome outcome, RadioLibrary library, IReadOnlyList<string>? affected = null, CheckResult? check = null) =>
        new(outcome, library, check ?? CheckResult.Clean, affected ?? []);
}

/// <summary>
/// Everything the Radio Setup Wizard keeps (D18, D34): saved setups, which setup is in Radio A and Radio B,
/// and the radios and boxes the operator added, which are remembered for next time. Immutable: each change
/// returns a new library for the store to save at once. Two radios can never share a slot, because a slot
/// holds one setup.
/// </summary>
public sealed record RadioLibrary
{
    /// <summary>File format version. Raise it only with a migration and a test.</summary>
    public const int CurrentSchemaVersion = 1;

    public static RadioLibrary Empty { get; } = new();

    public int SchemaVersion { get; init; } = CurrentSchemaVersion;
    public IReadOnlyList<RadioSetup> Setups { get; init; } = [];
    public Guid? SlotA { get; init; }
    public Guid? SlotB { get; init; }

    /// <summary>
    /// Radios added through the Hamlib search or typed by hand, in the order they were added. A radio that has since
    /// joined the fixed list (the FT-891, 2026-12-20) is left out here, so it is never listed twice; setups that use it
    /// keep their own copy (P4).
    /// </summary>
    public IReadOnlyList<RadioChoice> AddedRadios
    {
        get => _addedRadios;
        init => _addedRadios = [.. (value ?? []).Where(r => !RadioCatalog.FixedRadios.Any(f => f.IsSameRadioAs(r)))];
    }

    private readonly IReadOnlyList<RadioChoice> _addedRadios = [];

    /// <summary>Interface boxes added under Other, in the order they were added.</summary>
    public IReadOnlyList<InterfaceChoice> AddedInterfaces { get; init; } = [];

    /// <summary>
    /// The ports Linux gives the socket marked Radio A on this tablet's case (D35), learned once by plugging a box into
    /// it. Empty until taught. A socket can have more than one port name (USB 2 and USB 3 boxes show on different buses).
    /// </summary>
    public IReadOnlyList<string> SocketA { get; init; } = [];

    /// <summary>The ports of the socket marked Radio B; see <see cref="SocketA"/>.</summary>
    public IReadOnlyList<string> SocketB { get; init; } = [];

    public IReadOnlyList<string> SocketPorts(RadioSlot slot) => slot == RadioSlot.A ? SocketA : SocketB;

    /// <summary>
    /// Keeps the ports learned for a marked socket. Refused (NotValid, nothing changed) when a port is already the other
    /// socket's, because one socket can never be both Radio A and Radio B.
    /// </summary>
    public LibraryChange SetSocketPorts(RadioSlot slot, IReadOnlyList<string> ports)
    {
        ArgumentNullException.ThrowIfNull(ports);
        var other = SocketPorts(slot == RadioSlot.A ? RadioSlot.B : RadioSlot.A);
        if (ports.Any(p => other.Contains(p, StringComparer.Ordinal)))
        {
            return LibraryChange.Refused(LibraryOutcome.NotValid, this, check: new CheckResult([SocketUsedByOther], []));
        }

        var kept = ports.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct(StringComparer.Ordinal).ToList();
        return LibraryChange.Done(slot == RadioSlot.A ? this with { SocketA = kept } : this with { SocketB = kept });
    }

    public const string SocketUsedByOther = "That socket is already set up as the other radio's socket. Plug the box into the socket marked for this radio.";

    /// <summary>The wizard's radio list: the fixed radios, then the radios added (each shown "(added by you)").</summary>
    public IReadOnlyList<RadioChoice> RadioList() => [.. RadioCatalog.FixedRadios, .. AddedRadios];

    /// <summary>The wizard's interface list: the fixed boxes, then the boxes added. Other comes last in the screen.</summary>
    public IReadOnlyList<InterfaceChoice> InterfaceList() =>
        [.. RadioCatalog.FixedInterfaces.Select(k => new InterfaceChoice(k)), .. AddedInterfaces];

    public RadioSetup? Find(Guid id) => Setups.FirstOrDefault(s => s.Id == id);

    public Guid? InSlot(RadioSlot slot) => slot == RadioSlot.A ? SlotA : SlotB;

    public RadioSlot? SlotOf(Guid id) => SlotA == id ? RadioSlot.A : SlotB == id ? RadioSlot.B : null;

    /// <summary>
    /// Adds or replaces a setup (matched by Id) after tidying and checking it. A radio picked from Hamlib or typed,
    /// and an Other box, are remembered in the lists if they are not there yet.
    /// </summary>
    public LibraryChange SaveSetup(RadioSetup setup)
    {
        ArgumentNullException.ThrowIfNull(setup);
        var tidy = RadioSetupRules.Tidy(setup);
        var check = RadioSetupRules.Check(tidy);
        if (!check.CanSave)
        {
            return LibraryChange.Refused(LibraryOutcome.NotValid, this, check: check);
        }

        var setups = Setups.Any(s => s.Id == tidy.Id)
            ? Setups.Select(s => s.Id == tidy.Id ? tidy : s).ToList()
            : [.. Setups, tidy];

        var radios = AddedRadios;
        if (tidy.Radio.Source != RadioSource.Listed
            && !RadioCatalog.FixedRadios.Any(r => r.IsSameRadioAs(tidy.Radio))
            && !AddedRadios.Any(r => r.IsSameRadioAs(tidy.Radio)))
        {
            radios = [.. AddedRadios, tidy.Radio];
        }

        var boxes = AddedInterfaces;
        if (tidy.Interface.Kind == InterfaceKind.Other && !AddedInterfaces.Any(b => b.IsSameBoxAs(tidy.Interface)))
        {
            boxes = [.. AddedInterfaces, tidy.Interface];
        }

        return LibraryChange.Done(this with { Setups = setups, AddedRadios = radios, AddedInterfaces = boxes }, check);
    }

    /// <summary>Deletes a setup and empties its slot. The remembered radio and box stay in the lists.</summary>
    public LibraryChange DeleteSetup(Guid id)
    {
        if (Find(id) is null)
        {
            return LibraryChange.Refused(LibraryOutcome.NotFound, this);
        }

        return LibraryChange.Done(this with
        {
            Setups = [.. Setups.Where(s => s.Id != id)],
            SlotA = SlotA == id ? null : SlotA,
            SlotB = SlotB == id ? null : SlotB,
        });
    }

    /// <summary>
    /// Puts a setup in Radio A or Radio B (D18). If the slot holds another setup, nothing changes until the
    /// operator agrees to replace it. A setup already in the other slot moves; it is never in both.
    /// </summary>
    public LibraryChange AssignSlot(Guid id, RadioSlot slot, bool replace = false)
    {
        if (Find(id) is null)
        {
            return LibraryChange.Refused(LibraryOutcome.NotFound, this);
        }

        if (InSlot(slot) is { } current && current != id && !replace)
        {
            return LibraryChange.Refused(LibraryOutcome.SlotTaken, this, [Find(current)?.Name ?? ""]);
        }

        var a = slot == RadioSlot.A ? id : SlotA == id ? null : SlotA;
        var b = slot == RadioSlot.B ? id : SlotB == id ? null : SlotB;
        return LibraryChange.Done(this with { SlotA = a, SlotB = b });
    }

    /// <summary>Empties a slot. The setup stays saved.</summary>
    public LibraryChange ClearSlot(RadioSlot slot) =>
        LibraryChange.Done(slot == RadioSlot.A ? this with { SlotA = null } : this with { SlotB = null });

    /// <summary>
    /// Removes a radio the operator added. If saved setups use it, nothing changes until the operator confirms;
    /// those setups keep working with their own copy of the radio. The fixed radios cannot be removed.
    /// </summary>
    public LibraryChange RemoveAddedRadio(RadioChoice radio, bool confirmed = false)
    {
        ArgumentNullException.ThrowIfNull(radio);
        if (RadioCatalog.FixedRadios.Any(r => r.IsSameRadioAs(radio)))
        {
            return LibraryChange.Refused(LibraryOutcome.Fixed, this);
        }

        if (!AddedRadios.Any(r => r.IsSameRadioAs(radio)))
        {
            return LibraryChange.Refused(LibraryOutcome.NotFound, this);
        }

        var users = Setups.Where(s => s.Radio.IsSameRadioAs(radio)).Select(s => s.Name).ToList();
        if (users.Count > 0 && !confirmed)
        {
            return LibraryChange.Refused(LibraryOutcome.InUse, this, users);
        }

        return LibraryChange.Done(this with { AddedRadios = [.. AddedRadios.Where(r => !r.IsSameRadioAs(radio))] });
    }

    /// <summary>Gives an added radio a new name, in the list and in every setup that uses it. Empty restores maker and model.</summary>
    public LibraryChange RenameAddedRadio(RadioChoice radio, string? newName)
    {
        ArgumentNullException.ThrowIfNull(radio);
        if (RadioCatalog.FixedRadios.Any(r => r.IsSameRadioAs(radio)))
        {
            return LibraryChange.Refused(LibraryOutcome.Fixed, this);
        }

        if (!AddedRadios.Any(r => r.IsSameRadioAs(radio)))
        {
            return LibraryChange.Refused(LibraryOutcome.NotFound, this);
        }

        var label = TextRules.TidyOptional(newName);
        if (label is { Length: > RadioSetupRules.MaxTypedLength })
        {
            return LibraryChange.Refused(LibraryOutcome.NotValid, this, check: new CheckResult([RadioSetupRules.RadioTooLong], []));
        }

        return LibraryChange.Done(this with
        {
            AddedRadios = [.. AddedRadios.Select(r => r.IsSameRadioAs(radio) ? r with { Label = label } : r)],
            Setups = [.. Setups.Select(s => s.Radio.IsSameRadioAs(radio) ? s with { Radio = s.Radio with { Label = label } } : s)],
        });
    }

    /// <summary>Removes a box added under Other; asks first if saved setups use it, as for radios.</summary>
    public LibraryChange RemoveAddedInterface(InterfaceChoice box, bool confirmed = false)
    {
        ArgumentNullException.ThrowIfNull(box);
        if (box.Kind != InterfaceKind.Other)
        {
            return LibraryChange.Refused(LibraryOutcome.Fixed, this);
        }

        if (!AddedInterfaces.Any(b => b.IsSameBoxAs(box)))
        {
            return LibraryChange.Refused(LibraryOutcome.NotFound, this);
        }

        var users = Setups.Where(s => s.Interface.IsSameBoxAs(box)).Select(s => s.Name).ToList();
        if (users.Count > 0 && !confirmed)
        {
            return LibraryChange.Refused(LibraryOutcome.InUse, this, users);
        }

        return LibraryChange.Done(this with { AddedInterfaces = [.. AddedInterfaces.Where(b => !b.IsSameBoxAs(box))] });
    }

    /// <summary>Renames a box added under Other, in the list and in every setup that uses it.</summary>
    public LibraryChange RenameAddedInterface(InterfaceChoice box, string? newName)
    {
        ArgumentNullException.ThrowIfNull(box);
        if (box.Kind != InterfaceKind.Other)
        {
            return LibraryChange.Refused(LibraryOutcome.Fixed, this);
        }

        if (!AddedInterfaces.Any(b => b.IsSameBoxAs(box)))
        {
            return LibraryChange.Refused(LibraryOutcome.NotFound, this);
        }

        var name = TextRules.TidyOptional(newName);
        if (name is null)
        {
            return LibraryChange.Refused(LibraryOutcome.NotValid, this, check: new CheckResult([RadioSetupRules.MissingBoxName], []));
        }

        if (name.Length > RadioSetupRules.MaxTypedLength)
        {
            return LibraryChange.Refused(LibraryOutcome.NotValid, this, check: new CheckResult([RadioSetupRules.BoxNameTooLong], []));
        }

        return LibraryChange.Done(this with
        {
            AddedInterfaces = [.. AddedInterfaces.Select(b => b.IsSameBoxAs(box) ? b with { OtherName = name } : b)],
            Setups = [.. Setups.Select(s => s.Interface.IsSameBoxAs(box) ? s with { Interface = s.Interface with { OtherName = name } } : s)],
        });
    }
}
