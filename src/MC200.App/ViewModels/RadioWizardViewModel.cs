// SPDX-License-Identifier: AGPL-3.0-only
using System.Collections.ObjectModel;
using MC200.Engine.Devices;
using MC200.Engine.Radios;

namespace MC200.App.ViewModels;

/// <summary>The Radio Setup Wizard's questions, in the order asked (S2 plan, D34).</summary>
public enum RadioWizardStep
{
    Slot,
    Radio,
    Interface,

    /// <summary>"Plug the box into the Radio B socket now" (D35); left out for the DigiRig Zero inside the unit.</summary>
    PlugIn,
    Program,
    Speed,
    FrequencyControl,
    Notes,
    Name,
    Review,
}

/// <summary>
/// One large button in a list of choices. The tick shows the choice in words as well as color (Record H).
/// A choice that cannot be used yet stays in its place, gray, and says why.
/// </summary>
public sealed class WizardChoice(string title, string detail, object value, bool isAvailable = true) : ViewModelBase
{
    private bool _isSelected;

    public string Title { get; } = title;

    public string Detail { get; } = detail;

    public bool HasDetail => Detail.Length > 0;

    public object Value { get; } = value;

    public bool IsAvailable { get; } = isAvailable;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (Set(ref _isSelected, value))
            {
                Raise(nameof(Label));
            }
        }
    }

    public string Label => IsSelected ? "✓ " + Title : Title;
}

/// <summary>
/// Asks one question per screen, with Back, Cancel and Help in the same places as the deployment set-up, then saves the
/// radio setup and puts it in Radio A or Radio B. Saving never touches a radio and never transmits (S2).
/// </summary>
public sealed class RadioWizardViewModel : ViewModelBase
{
    /// <summary>The radio list's two ways to a radio that is not listed (D34).</summary>
    public const string SearchHamlib = "Other: search Hamlib's radio list";
    public const string TypeRadio = "Type it in";
    public const string AddedByYou = "(added by you)";
    public const string NewOtherBox = "Other";
    public const string NotYetTried = "Not yet tried on this tablet. The tablet tuning the radio is tried for real in a later step; until then, set the frequency on the radio.";
    public const string ChooseSlot = "Choose Radio A or Radio B.";
    public const string ChooseRadio = "Choose a radio, search Hamlib's list for one, or type one in.";
    public const string PickSearchResult = "Type part of the radio's name, then tap the radio in the list.";
    public const string ChooseBox = "Choose the interface box.";
    public const string Mk2Detail = "Needs Hamlib 4.7 or newer for the tablet to tune it.";
    public const int MaxSearchResults = 30;
    public const string PlugOrSkip = "Plug the box in, or tap \"Skip this check\".";
    public const string Checking = "Checking the socket…";

    private static readonly RadioWizardStep[] Steps = Enum.GetValues<RadioWizardStep>();
    private readonly ShellViewModel _shell;
    private readonly RadioLibrary _library;
    private readonly IHamlibRigSource _rigSource;
    private readonly Guid _id;
    private readonly RadioSetup? _editing;
    private RadioWizardStep _step;
    private bool _showHelp;
    private bool _triedNext;
    private string? _problem;
    private string _searchText = "";
    private string _typedMaker = "";
    private string _typedModel = "";
    private string _otherBoxName = "";
    private string _otherSoundCard = "";
    private string _signaLinkTx = "";
    private string _signaLinkRx = "";
    private string _signaLinkDelay = "";
    private string _cable = "";
    private string _dataPort = "";
    private string _otherNote = "";
    private string _setupName = "";
    private IReadOnlyList<HamlibRig>? _hamlibRigs;
    private string? _hamlibProblem;
    private bool _isReadingHamlib;
    private BoxSeen? _seen;
    private bool _plugSkipped;
    private bool _plugCannotCheck;
    private string _plugWords = Checking;

    /// <summary>Opens the wizard for a new setup, or, with <paramref name="editing"/>, with a saved setup's answers filled in.</summary>
    public RadioWizardViewModel(ShellViewModel shell, RadioLibrary library, IHamlibRigSource rigSource, RadioSetup? editing = null)
    {
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(library);
        ArgumentNullException.ThrowIfNull(rigSource);
        _shell = shell;
        _library = library;
        _rigSource = rigSource;
        _editing = editing;
        _id = editing?.Id ?? Guid.NewGuid();

        SlotChoices = [SlotChoice(RadioSlot.A, "Radio A", "HF"), SlotChoice(RadioSlot.B, "Radio B", "VHF/UHF")];
        // Offer the free place (S2 plan): Radio A if it is empty, else Radio B if that is empty, else Radio A.
        var free = library.InSlot(RadioSlot.A) is null ? RadioSlot.A : library.InSlot(RadioSlot.B) is null ? RadioSlot.B : RadioSlot.A;
        SlotChoices[(int)free].IsSelected = true;

        RadioChoices =
        [
            // Titles only, so the search below fits on the 10-inch screen; the Help button explains each way.
            .. library.RadioList().Select(r => new WizardChoice(
                r.Source == RadioSource.Listed ? r.DisplayName : r.DisplayName + " " + AddedByYou, "", r)),
            new WizardChoice(SearchHamlib, "", SearchHamlib),
            new WizardChoice(TypeRadio, "", TypeRadio),
        ];

        InterfaceChoices =
        [
            .. library.InterfaceList().Select(b => new WizardChoice(
                b.Kind == InterfaceKind.Other ? b.DisplayName + " " + AddedByYou : b.DisplayName,
                BoxDetail(b),
                b)),
            new WizardChoice(NewOtherBox, "Not listed: you name it below.", new InterfaceChoice(InterfaceKind.Other)),
        ];

        KeyingChoices = [.. Enum.GetValues<KeyingMethod>().Select(k => new WizardChoice(RadioCatalog.KeyingName(k), "", k))];
        ProgramChoices = [new WizardChoice("Pat with Dire Wolf", "Winlink email over packet radio. Other programs come in later steps.", RadioProgram.PatWithDireWolf)];
        ProgramChoices[0].IsSelected = true;
        SpeedChoices =
        [
            new WizardChoice("1200 baud", "The usual packet speed. Works with almost every radio and station.", PacketSpeed.Baud1200),
            new WizardChoice("9600 baud", "Faster, but only when the radio, the box and the other station all support it.", PacketSpeed.Baud9600),
        ];
        SpeedChoices[0].IsSelected = true;
        TuningChoices =
        [
            new WizardChoice("I set the radio myself", "You turn the radio to the frequency by hand.", FrequencyControl.Manual),
            new WizardChoice("The tablet sets the radio (Hamlib)", "Over the radio's control cable.", FrequencyControl.Hamlib),
        ];
        TuningChoices[0].IsSelected = true;
        SearchResults = [];

        BackCommand = new RelayCommand(Back);
        // Cancel goes back where the wizard was opened from: the Radios page, or Switch setup when changing a setup.
        CancelCommand = new AsyncCommand(editing is null ? _shell.ShowRadiosAsync : _shell.ShowSwitchSetupAsync, null, p => Problem = p);
        NextCommand = new RelayCommand(Next);
        HelpCommand = new RelayCommand(() => ShowHelp = !ShowHelp);
        ChooseCommand = new RelayCommand(p => Choose(p as WizardChoice));
        SaveCommand = new AsyncCommand(SaveAsync, () => Step == RadioWizardStep.Review, p => Problem = p);
        SkipPlugCommand = new RelayCommand(() =>
        {
            _plugSkipped = true;
            Next();
        });
        if (editing is not null)
        {
            FillIn(editing);
        }
    }

    /// <summary>True when changing a saved setup rather than making a new one.</summary>
    public bool IsChanging => _editing is not null;

    public string SaveButtonText => IsChanging ? "Save changes" : "Save setup";

    public ObservableCollection<WizardChoice> SlotChoices { get; }

    public ObservableCollection<WizardChoice> RadioChoices { get; }

    public ObservableCollection<WizardChoice> InterfaceChoices { get; }

    public ObservableCollection<WizardChoice> KeyingChoices { get; }

    public ObservableCollection<WizardChoice> ProgramChoices { get; }

    public ObservableCollection<WizardChoice> SpeedChoices { get; }

    public ObservableCollection<WizardChoice> TuningChoices { get; }

    public ObservableCollection<WizardChoice> SearchResults { get; }

    public RelayCommand BackCommand { get; }

    public AsyncCommand CancelCommand { get; }

    public RelayCommand NextCommand { get; }

    public RelayCommand HelpCommand { get; }

    public RelayCommand ChooseCommand { get; }

    public AsyncCommand SaveCommand { get; }

    /// <summary>Goes on without checking the box, for when it is not at hand. It can be checked by changing the setup later.</summary>
    public RelayCommand SkipPlugCommand { get; }

    /// <summary>The look at the socket asked for when the plug-in step opens, so tests can wait for it.</summary>
    internal Task? PendingLook { get; private set; }

    /// <summary>The reading of Hamlib's list that is under way, so tests can wait for it.</summary>
    internal Task? PendingRead { get; private set; }

    public RadioWizardStep Step
    {
        get => _step;
        private set
        {
            if (Set(ref _step, value))
            {
                ShowHelp = false;
                Problem = null;
                _triedNext = false;
                RaiseAll();
                if (value == RadioWizardStep.PlugIn)
                {
                    // Look at once rather than waiting up to two seconds for the window's timer.
                    PendingLook = _shell.CheckBoxesAsync(CancellationToken.None);
                }
            }
        }
    }

    public bool ShowHelp
    {
        get => _showHelp;
        private set
        {
            if (Set(ref _showHelp, value))
            {
                Raise(nameof(HelpButtonText));
            }
        }
    }

    public string HelpButtonText => ShowHelp ? "Hide help" : "Help";

    /// <summary>The steps for the answers so far: the plug-in step is left out for a box inside the unit.</summary>
    private RadioWizardStep[] VisibleSteps =>
        ChosenInterface?.Kind == InterfaceKind.DigiRigZero ? [.. Steps.Where(s => s != RadioWizardStep.PlugIn)] : Steps;

    public string StepText => $"Step {Array.IndexOf(VisibleSteps, Step) + 1} of {VisibleSteps.Length}";

    public bool IsSlotStep => Step == RadioWizardStep.Slot;

    public bool IsRadioStep => Step == RadioWizardStep.Radio;

    public bool IsInterfaceStep => Step == RadioWizardStep.Interface;

    public bool IsPlugInStep => Step == RadioWizardStep.PlugIn;

    /// <summary>What the tablet sees in the socket now, in words, on the plug-in step.</summary>
    public string PlugWords
    {
        get => _plugWords;
        private set => Set(ref _plugWords, value);
    }

    public bool IsBoxFound => _seen is not null;

    public bool IsProgramStep => Step == RadioWizardStep.Program;

    public bool IsSpeedStep => Step == RadioWizardStep.Speed;

    public bool IsFrequencyStep => Step == RadioWizardStep.FrequencyControl;

    public bool IsNotesStep => Step == RadioWizardStep.Notes;

    public bool IsNameStep => Step == RadioWizardStep.Name;

    public bool IsReviewStep => Step == RadioWizardStep.Review;

    public bool ShowNext => Step != RadioWizardStep.Review;

    public string Question => Step switch
    {
        RadioWizardStep.Slot => "Which place is this setup for?",
        RadioWizardStep.Radio => "Which radio?",
        RadioWizardStep.Interface => "Which interface box connects the radio to the tablet?",
        RadioWizardStep.PlugIn => $"Plug the box into the {PlaceOrSocket} socket now",
        RadioWizardStep.Program => "What is this setup for?",
        RadioWizardStep.Speed => "Which packet speed?",
        RadioWizardStep.FrequencyControl => "Who sets the radio's frequency?",
        RadioWizardStep.Notes => "Notes for the next operator (optional)",
        RadioWizardStep.Name => "Name this setup",
        _ => IsChanging ? "Check everything, then save the changes" : "Check everything, then save",
    };

    public string HelpText => Step switch
    {
        RadioWizardStep.Slot => "Radio A is normally the HF radio and Radio B the VHF/UHF radio, as labeled on the panel. "
                                + "The free place is chosen for you. If you choose a place that already has a setup, saving puts this one there instead; the other setup stays saved.",
        RadioWizardStep.Radio => "Tap your radio. If it is not listed, tap \"" + SearchHamlib + "\" and type part of its name, for example 991 or TM-D710. "
                                 + "If Hamlib does not know it either, tap \"" + TypeRadio + "\"; such a radio is set by hand. A radio you add is remembered for next time. "
                                 + "The IC-7300MK2 needs Hamlib 4.7 or newer for the tablet to set it.",
        RadioWizardStep.Interface => "The box or cable between the radio and the tablet. \"Radio's own USB\" is the single USB cable of radios with a built-in sound card, such as the three Icoms. "
                                     + "If your box is not listed, tap Other and say how it keys the transmitter; it is remembered for next time.",
        RadioWizardStep.PlugIn => $"Plug the box's USB cable into the socket marked {PlaceOrSocket} on the case. The tablet looks every two seconds and says what it sees; it only looks and never sends anything to the radio. "
                                  + "What the box says about itself is saved with the setup, so the tablet can offer this setup when that box is plugged in later. "
                                  + "If the box is not at hand, tap \"Skip this check\"; you can check it later by changing the setup.",
        RadioWizardStep.Program => "Only Pat with Dire Wolf is offered for now. APRS, Winlink Express and others come in later steps.",
        RadioWizardStep.Speed => "Choose 1200 unless you know the radio, the box and the station you will connect to all do 9600.",
        RadioWizardStep.FrequencyControl => "\"I set the radio myself\" always works. The tablet can set radios that Hamlib knows, over the control cable. " + NotYetTried,
        RadioWizardStep.Notes => "Write what a second operator needs to match this setup. SignaLink knobs are written as clock positions, for example \"10 o'clock\". Every note can be left blank.",
        RadioWizardStep.Name => "A short name that says what the setup is for, for example \"HF Winlink\" or \"VHF packet\". It shows on the Radio A or Radio B card.",
        _ => "Tap Back to change an answer. Save keeps the setup on this unit and puts it in its place. Nothing is transmitted.",
    };

    // ----- Answers -----

    public RadioSlot? ChosenSlot => SlotChoices.FirstOrDefault(c => c.IsSelected)?.Value as RadioSlot?;

    /// <summary>The setup now in the chosen place, if it is a different one: saving replaces it there.</summary>
    public RadioSetup? WouldReplace => ChosenSlot is { } slot && _library.InSlot(slot) is { } id && id != _id ? _library.Find(id) : null;

    public bool IsSearchChosen => SelectedValue(RadioChoices) is SearchHamlib;

    public bool IsTypeChosen => SelectedValue(RadioChoices) is TypeRadio;

    public bool IsNewOtherBoxChosen => SelectedValue(InterfaceChoices) is InterfaceChoice { Kind: InterfaceKind.Other, OtherName: null };

    public bool IsSignaLinkChosen => ChosenInterface?.Kind == InterfaceKind.SignaLinkUsb;

    /// <summary>The radio the answers so far point to, or null if none yet.</summary>
    public RadioChoice? ChosenRadio => SelectedValue(RadioChoices) switch
    {
        RadioChoice listed => listed,
        SearchHamlib => SelectedValue(SearchResults) is HamlibRig rig ? rig.ToChoice() : null,
        TypeRadio => new RadioChoice(RadioSource.Typed, TypedMaker, TypedModel),
        _ => null,
    };

    /// <summary>The box the answers so far point to, or null if none yet.</summary>
    public InterfaceChoice? ChosenInterface => SelectedValue(InterfaceChoices) switch
    {
        InterfaceChoice { Kind: InterfaceKind.Other, OtherName: null } => new InterfaceChoice(
            InterfaceKind.Other, OtherBoxName, OtherSoundCard, SelectedValue(KeyingChoices) as KeyingMethod?),
        InterfaceChoice box => box,
        _ => null,
    };

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (Set(ref _searchText, value))
            {
                RefreshSearch();
            }
        }
    }

    public string TypedMaker
    {
        get => _typedMaker;
        set => SetAnswer(ref _typedMaker, value);
    }

    public string TypedModel
    {
        get => _typedModel;
        set => SetAnswer(ref _typedModel, value);
    }

    public string OtherBoxName
    {
        get => _otherBoxName;
        set => SetAnswer(ref _otherBoxName, value);
    }

    public string OtherSoundCard
    {
        get => _otherSoundCard;
        set => SetAnswer(ref _otherSoundCard, value);
    }

    public string SignaLinkTx
    {
        get => _signaLinkTx;
        set => SetAnswer(ref _signaLinkTx, value);
    }

    public string SignaLinkRx
    {
        get => _signaLinkRx;
        set => SetAnswer(ref _signaLinkRx, value);
    }

    public string SignaLinkDelay
    {
        get => _signaLinkDelay;
        set => SetAnswer(ref _signaLinkDelay, value);
    }

    public string Cable
    {
        get => _cable;
        set => SetAnswer(ref _cable, value);
    }

    public string DataPort
    {
        get => _dataPort;
        set => SetAnswer(ref _dataPort, value);
    }

    public string OtherNote
    {
        get => _otherNote;
        set => SetAnswer(ref _otherNote, value);
    }

    public string SetupName
    {
        get => _setupName;
        set => SetAnswer(ref _setupName, value);
    }

    // ----- Hamlib search -----

    public bool IsReadingHamlib
    {
        get => _isReadingHamlib;
        private set => Set(ref _isReadingHamlib, value);
    }

    /// <summary>Why Hamlib's list could not be read, in words (for example, Hamlib not installed).</summary>
    public string? HamlibProblem
    {
        get => _hamlibProblem;
        private set
        {
            if (Set(ref _hamlibProblem, value))
            {
                Raise(nameof(HasHamlibProblem));
            }
        }
    }

    public bool HasHamlibProblem => HamlibProblem is not null;

    public string SearchSummary
    {
        get
        {
            if (IsReadingHamlib)
            {
                return "Reading Hamlib's radio list…";
            }

            if (_hamlibRigs is null || SearchText.Trim().Length == 0)
            {
                return "";
            }

            var found = HamlibRigList.Search(_hamlibRigs, SearchText).Count;
            return found switch
            {
                0 => "No radio in Hamlib's list matches. Try fewer letters, or go back to the list and tap \"" + TypeRadio + "\".",
                1 => "1 radio found.",
                > MaxSearchResults => $"{found} radios found; the first {MaxSearchResults} are shown. Type more of the name.",
                _ => $"{found} radios found.",
            };
        }
    }

    // ----- Checks -----

    /// <summary>What would be saved, from the answers so far.</summary>
    public RadioSetup Draft => new()
    {
        Id = _id,
        Name = SetupName,
        Radio = ChosenRadio ?? new RadioChoice(RadioSource.Typed, "", ""),
        Interface = ChosenInterface ?? new InterfaceChoice(InterfaceKind.SignaLinkUsb),
        Program = SelectedValue(ProgramChoices) as RadioProgram? ?? RadioProgram.PatWithDireWolf,
        Speed = SelectedValue(SpeedChoices) as PacketSpeed? ?? PacketSpeed.Baud1200,
        FrequencyControl = SelectedValue(TuningChoices) as FrequencyControl? ?? FrequencyControl.Manual,
        Notes = new SetupNotes(SignaLinkTx, SignaLinkRx, SignaLinkDelay, Cable, DataPort, OtherNote),
        Seen = ChosenInterface?.Kind == InterfaceKind.DigiRigZero ? null : _seen,
    };

    /// <summary>Why Next is not available on this step, in words; null when it is.</summary>
    public string? Blocker
    {
        get
        {
            var errors = RadioSetupRules.Check(RadioSetupRules.Tidy(Draft)).Errors;
            return Step switch
            {
                RadioWizardStep.Slot => ChosenSlot is null ? ChooseSlot : null,
                RadioWizardStep.Radio => SelectedValue(RadioChoices) is null ? ChooseRadio
                    : IsSearchChosen && ChosenRadio is null ? PickSearchResult
                    : errors.FirstOrDefault(e => e is RadioSetupRules.MissingRadio or RadioSetupRules.RadioTooLong),
                RadioWizardStep.Interface => SelectedValue(InterfaceChoices) is null ? ChooseBox
                    : errors.FirstOrDefault(e => e is RadioSetupRules.MissingBoxName or RadioSetupRules.BoxNameTooLong or RadioSetupRules.MissingKeying),
                RadioWizardStep.PlugIn => _seen is null && !_plugCannotCheck && !_plugSkipped ? PlugOrSkip : null,
                RadioWizardStep.FrequencyControl => errors.FirstOrDefault(e => e == RadioSetupRules.CannotTune),
                RadioWizardStep.Notes => errors.FirstOrDefault(e => e == RadioSetupRules.NoteTooLong),
                RadioWizardStep.Name => errors.FirstOrDefault(e => e is RadioSetupRules.MissingName or RadioSetupRules.NameTooLong),
                _ => null,
            };
        }
    }

    public bool HasBlocker => _triedNext && Blocker is not null;

    public bool CanGoNext => Step != RadioWizardStep.Review && Blocker is null;

    /// <summary>Things worth knowing that never block saving (P4).</summary>
    public string? Warning => Step switch
    {
        RadioWizardStep.Slot or RadioWizardStep.Review when WouldReplace is { } other =>
            $"{SlotName(ChosenSlot!.Value)} now has the setup \"{other.Name}\". Saving puts this setup there instead; \"{other.Name}\" stays saved and can be put back with Switch setup.",
        RadioWizardStep.Speed when Draft.Speed == PacketSpeed.Baud9600 => RadioSetupRules.FastSpeed,
        RadioWizardStep.FrequencyControl when Draft.FrequencyControl == FrequencyControl.Hamlib =>
            Draft.Radio.HamlibModel == RadioCatalog.HamlibIc7300Mk2 ? NotYetTried + " " + Mk2Detail : NotYetTried,
        _ => null,
    };

    public bool HasWarning => Warning is not null;

    /// <summary>A save that failed, shown on the screen.</summary>
    public string? Problem
    {
        get => _problem;
        private set
        {
            if (Set(ref _problem, value))
            {
                Raise(nameof(HasProblem));
            }
        }
    }

    public bool HasProblem => Problem is not null;

    /// <summary>Review lines: label and answer.</summary>
    public IReadOnlyList<ReviewLine> Review
    {
        get
        {
            var d = RadioSetupRules.Tidy(Draft);
            var lines = new List<ReviewLine>
            {
                new("Name", d.Name),
                new("Place", ChosenSlot is { } slot ? SlotName(slot) + (WouldReplace is { } other ? $" (instead of \"{other.Name}\")" : "") : ""),
                new("Radio", d.Radio.DisplayName + (d.Radio.Source == RadioSource.Typed ? " (typed in)" : "")),
                new("Interface box", d.Interface.DisplayName),
                new("Box checked", d.Interface.Kind == InterfaceKind.DigiRigZero ? "Inside the unit"
                    : d.Seen is { } seen ? "Yes: " + seen.Description + (seen.HasSerialPort ? ", with a serial port" : "")
                    : _plugSkipped ? "Skipped" : "Not checked"),
            };
            if (d.Interface.Kind == InterfaceKind.Other)
            {
                lines.Add(new("Sound card", d.Interface.SoundCard ?? "(blank)"));
                lines.Add(new("Keys the transmitter", d.Interface.Keying is { } k ? RadioCatalog.KeyingName(k) : ""));
            }

            lines.Add(new("Program", "Pat with Dire Wolf"));
            lines.Add(new("Speed", d.Speed == PacketSpeed.Baud9600 ? "9600 baud" : "1200 baud"));
            lines.Add(new("Frequency", d.FrequencyControl == FrequencyControl.Hamlib ? "The tablet sets the radio (not yet tried)" : "I set the radio myself"));
            var n = d.Notes;
            if (d.Interface.Kind == InterfaceKind.SignaLinkUsb)
            {
                lines.Add(new("SignaLink knobs", $"TX {n.SignaLinkTx ?? "-"}, RX {n.SignaLinkRx ?? "-"}, Delay {n.SignaLinkDelay ?? "-"}"));
            }

            lines.Add(new("Cable", n.Cable ?? "(blank)"));
            lines.Add(new("Radio data port", n.DataPort ?? "(blank)"));
            lines.Add(new("Anything else", n.Other ?? "(blank)"));
            return lines;
        }
    }

    /// <summary>
    /// Fills in a saved setup's answers. A radio or box that is no longer in the lists (removed after the setup was saved)
    /// is offered again just for this setup, so changing one answer never loses another (P4).
    /// </summary>
    private void FillIn(RadioSetup setup)
    {
        if (_library.SlotOf(setup.Id) is { } slot)
        {
            foreach (var c in SlotChoices)
            {
                c.IsSelected = (RadioSlot)c.Value == slot;
            }
        }

        var radio = RadioChoices.FirstOrDefault(c => c.Value is RadioChoice r && r.IsSameRadioAs(setup.Radio));
        if (radio is null)
        {
            radio = new WizardChoice(setup.Radio.DisplayName, "", setup.Radio);
            RadioChoices.Insert(RadioChoices.Count - 2, radio);
        }

        radio.IsSelected = true;
        var box = InterfaceChoices.FirstOrDefault(c => c.Value is InterfaceChoice b && !(b.Kind == InterfaceKind.Other && b.OtherName is null) && b.IsSameBoxAs(setup.Interface));
        if (box is null)
        {
            box = new WizardChoice(setup.Interface.DisplayName, BoxDetail(setup.Interface), setup.Interface);
            InterfaceChoices.Insert(InterfaceChoices.Count - 1, box);
        }

        box.IsSelected = true;
        SelectValue(ProgramChoices, setup.Program);
        SelectValue(SpeedChoices, setup.Speed);
        RadioChanged();
        SelectValue(TuningChoices, setup.FrequencyControl);
        _signaLinkTx = setup.Notes.SignaLinkTx ?? "";
        _signaLinkRx = setup.Notes.SignaLinkRx ?? "";
        _signaLinkDelay = setup.Notes.SignaLinkDelay ?? "";
        _cable = setup.Notes.Cable ?? "";
        _dataPort = setup.Notes.DataPort ?? "";
        _otherNote = setup.Notes.Other ?? "";
        _setupName = setup.Name;
        _seen = setup.Seen;
        if (_seen is not null)
        {
            _plugWords = "Checked before: " + _seen.Description + ". Plug it in to check again, or tap Next.";
        }
    }

    private string PlaceOrSocket => ChosenSlot is { } slot ? SlotName(slot) : "marked";

    /// <summary>
    /// Called by the shell with each look at the USB sockets (every 2 seconds) while the plug-in step is open (D35).
    /// Remembers what the box in this place's socket says about itself. Reads only.
    /// </summary>
    internal void Look(UsbListing listing, IReadOnlyList<string> socketPorts, IReadOnlyList<string> otherSocketPorts)
    {
        ArgumentNullException.ThrowIfNull(listing);
        if (Step != RadioWizardStep.PlugIn || ChosenSlot is not { } slot)
        {
            return;
        }

        var place = SlotName(slot);
        _plugCannotCheck = false;
        if (listing.Problem is { } problem)
        {
            _plugCannotCheck = true;
            PlugWords = "Not checked: " + problem + " Tap Next.";
        }
        else if (socketPorts.Count == 0)
        {
            _plugCannotCheck = true;
            PlugWords = $"The {place} socket has not been set up on this tablet, so the box cannot be checked. Tap Next, and set the sockets up later on the Radios page (Set up sockets).";
        }
        else if (BoxFinder.SeenIn(listing, socketPorts) is { } seen)
        {
            _seen = seen;
            PlugWords = $"Found: a sound card is in the {place} socket ({seen.Description}{(seen.HasSerialPort ? ", with a serial port" : "")}). Tap Next.";
        }
        else if (BoxFinder.SeenIn(listing, otherSocketPorts) is not null)
        {
            PlugWords = $"A sound card is in the {SlotName(slot == RadioSlot.A ? RadioSlot.B : RadioSlot.A)} socket, not the {place} socket. Move it to the socket marked {place}.";
        }
        else
        {
            PlugWords = $"Not seen yet. Plug the box's USB cable into the socket marked {place}. If it is plugged in, check the radio is on and the cable is pushed in at both ends.";
        }

        Raise(nameof(IsBoxFound));
        Raise(nameof(Review));
        RaiseChecks();
    }

    private static void SelectValue(IEnumerable<WizardChoice> choices, object value)
    {
        foreach (var c in choices)
        {
            c.IsSelected = c.IsAvailable && Equals(c.Value, value);
        }
    }

    internal static string SlotName(RadioSlot slot) => slot == RadioSlot.A ? "Radio A" : "Radio B";

    private static WizardChoice SlotChoice(RadioSlot slot, string title, string band) =>
        new(title, $"Normally {band}.", slot);

    private static string BoxDetail(InterfaceChoice box) => box.Kind switch
    {
        InterfaceKind.SignaLinkUsb => "Box with TX, RX and Delay knobs.",
        InterfaceKind.DigiRigMobile => "Small box: sound card and control.",
        InterfaceKind.DigiRigZero => "Inside the unit, after its test.",
        InterfaceKind.RadioOwnUsb => "Built-in sound card, one USB cable.",
        _ => box.Keying is { } k ? RadioCatalog.KeyingName(k) + "." : "",
    };

    private static object? SelectedValue(IEnumerable<WizardChoice> choices) => choices.FirstOrDefault(c => c.IsSelected)?.Value;

    private void SetAnswer(ref string field, string value, [System.Runtime.CompilerServices.CallerMemberName] string? name = null)
    {
        if (Set(ref field, value, name))
        {
            Problem = null;
            RaiseChecks();
        }
    }

    private void Back()
    {
        var steps = VisibleSteps;
        var at = Array.IndexOf(steps, Step);
        if (at == 0)
        {
            CancelCommand.Execute(null);
        }
        else
        {
            Step = steps[at - 1];
        }
    }

    private void Next()
    {
        _triedNext = true;
        if (!CanGoNext)
        {
            RaiseChecks();
            return;
        }

        _triedNext = false;
        var steps = VisibleSteps;
        Step = steps[Array.IndexOf(steps, Step) + 1];
    }

    private void Choose(WizardChoice? choice)
    {
        if (choice is null || !choice.IsAvailable)
        {
            return;
        }

        var list = new[] { SlotChoices, RadioChoices, InterfaceChoices, KeyingChoices, ProgramChoices, SpeedChoices, TuningChoices, SearchResults }
            .First(l => l.Contains(choice));
        foreach (var c in list)
        {
            c.IsSelected = ReferenceEquals(c, choice);
        }

        if (ReferenceEquals(list, InterfaceChoices) || ReferenceEquals(list, SlotChoices))
        {
            // Another box, or another socket: check it again.
            _seen = null;
            _plugSkipped = false;
            _plugWords = Checking;
        }

        if (ReferenceEquals(list, RadioChoices))
        {
            RadioChanged();
            if (IsSearchChosen && _hamlibRigs is null && !IsReadingHamlib)
            {
                PendingRead = ReadHamlibListAsync(CancellationToken.None);
            }
        }

        Problem = null;
        RaiseAll();
    }

    /// <summary>A radio Hamlib does not know cannot be set by the tablet, so that choice goes gray and the answer goes back to by hand.</summary>
    private void RadioChanged()
    {
        var canTune = ChosenRadio?.CanBeTunedByHamlib != false;
        var hamlib = TuningChoices[1];
        if (hamlib.IsAvailable != canTune)
        {
            TuningChoices[1] = new WizardChoice(hamlib.Title,
                canTune ? "Over the radio's control cable." : "Not for this radio: Hamlib does not know it.",
                FrequencyControl.Hamlib, canTune);
            if (!canTune || !TuningChoices.Any(c => c.IsSelected))
            {
                TuningChoices[0].IsSelected = true;
            }
        }
    }

    private async Task ReadHamlibListAsync(CancellationToken cancellationToken)
    {
        IsReadingHamlib = true;
        Raise(nameof(SearchSummary));
        try
        {
            var result = await _rigSource.ReadAsync(cancellationToken).ConfigureAwait(true);
            _hamlibRigs = result.Rigs;
            HamlibProblem = result.Problem;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The reader says what went wrong in words; this is a last guard so the screen never stops (P6).
            _hamlibRigs = [];
            HamlibProblem = "Hamlib's radio list could not be read: " + ex.Message;
        }
        finally
        {
            IsReadingHamlib = false;
        }

        RefreshSearch();
    }

    private void RefreshSearch()
    {
        var picked = SelectedValue(SearchResults) as HamlibRig;
        SearchResults.Clear();
        if (_hamlibRigs is not null)
        {
            foreach (var rig in HamlibRigList.Search(_hamlibRigs, SearchText).Take(MaxSearchResults))
            {
                SearchResults.Add(new WizardChoice(rig.Maker + " " + rig.Name, rig.StatusInWords, rig) { IsSelected = rig == picked });
            }
        }

        RadioChanged();
        Raise(nameof(SearchSummary));
        RaiseChecks();
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        if (ChosenSlot is not { } slot)
        {
            Problem = ChooseSlot;
            return;
        }

        // Read the library again so a change made since the wizard opened is kept, never overwritten by an older copy (P4).
        var load = await _shell.Radios.LoadAsync(cancellationToken).ConfigureAwait(true);
        if (load.Outcome == Engine.Storage.LoadOutcome.Unreadable)
        {
            Problem = load.Problem;
            return;
        }

        var saved = load.Library.SaveSetup(Draft);
        if (saved.Outcome != LibraryOutcome.Done)
        {
            Problem = string.Join(" ", saved.Check.Errors);
            return;
        }

        // The operator agreed to replace on the place step, where the warning names the setup that moves out.
        var placed = saved.Library.AssignSlot(_id, slot, replace: true);
        if (await _shell.Radios.SaveAsync(placed.Library, cancellationToken).ConfigureAwait(true) is { } problem)
        {
            Problem = problem;
            return;
        }

        var name = placed.Library.Find(_id)?.Name ?? SetupName;
        if (IsChanging)
        {
            await _shell.ShowSwitchSetupAsync(cancellationToken).ConfigureAwait(true);
            _shell.Tell($"Saved the changes to \"{name}\", now in {SlotName(slot)}. Nothing was transmitted.");
        }
        else
        {
            await _shell.ShowRadiosAsync(cancellationToken).ConfigureAwait(true);
            _shell.Tell($"Saved \"{name}\" in {SlotName(slot)}. Nothing was transmitted.");
        }
    }

    private void RaiseChecks()
    {
        Raise(nameof(Blocker));
        Raise(nameof(HasBlocker));
        Raise(nameof(Warning));
        Raise(nameof(HasWarning));
        Raise(nameof(CanGoNext));
        NextCommand.Refresh();
    }

    private void RaiseAll()
    {
        foreach (var name in new[]
                 {
                     nameof(StepText), nameof(IsSlotStep), nameof(IsRadioStep), nameof(IsInterfaceStep), nameof(IsProgramStep),
                     nameof(IsSpeedStep), nameof(IsFrequencyStep), nameof(IsPlugInStep), nameof(PlugWords), nameof(IsBoxFound), nameof(IsNotesStep), nameof(IsNameStep), nameof(IsReviewStep),
                     nameof(ShowNext), nameof(Question), nameof(HelpText), nameof(Review), nameof(IsSearchChosen), nameof(IsTypeChosen),
                     nameof(IsNewOtherBoxChosen), nameof(IsSignaLinkChosen), nameof(WouldReplace), nameof(SearchSummary),
                 })
        {
            Raise(name);
        }

        RaiseChecks();
        SaveCommand.Refresh();
    }
}
