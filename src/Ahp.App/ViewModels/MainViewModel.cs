// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Collections.ObjectModel;
using System.Globalization;
using Ahp.App.Services;
using Ahp.Core;
using Ahp.Core.Computation;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Core.Sensitivity;
using Ahp.Export;
using Ahp.Export.Charts;
using Ahp.Localization;
using Ahp.Persistence;
using Ahp.Persistence.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkiaSharp;

namespace Ahp.App.ViewModels;

/// <summary>
/// Primary MVVM ViewModel coordinating the entire AHP workbench: hierarchy editing, group evaluators,
/// pairwise comparisons/ratings, results, interactive sensitivity analysis, undo/redo, live 15-language switching,
/// theme selection, persistence, and 6-format report exports.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly IAhpCalculator _calculator;
    private readonly ISensitivityAnalyzer _sensitivityAnalyzer;
    private readonly ILocalizationService _localizationService;
    private readonly IAhpProjectSerializer _serializer;
    private readonly AhpExportService _exportService;
    private readonly IWorkbenchDialogService _dialogService;
    private readonly UndoRedoManager _undoRedo = new();

    private AhpProject _project;
    private AhpEvaluationResult _evaluationResult;
    private SensitivityAnalysisResult? _activeSensitivity;
    private bool _isRefreshing;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class using default production services.
    /// </summary>
    public MainViewModel()
        : this(
            new AhpCalculator(),
            new SensitivityAnalyzer(),
            new ResxLocalizationService(),
            new JsonAhpProjectSerializer(),
            new AhpExportService(),
            new NullDialogService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class with explicit injectable services.
    /// </summary>
    /// <param name="calculator">AHP calculation engine.</param>
    /// <param name="sensitivityAnalyzer">Sensitivity analysis engine.</param>
    /// <param name="localizationService">Explicit-culture localization service.</param>
    /// <param name="serializer">Project and evaluator package serializer.</param>
    /// <param name="exportService">Multi-format report export service.</param>
    /// <param name="dialogService">WASM-ready file picker stream service.</param>
    public MainViewModel(
        IAhpCalculator calculator,
        ISensitivityAnalyzer sensitivityAnalyzer,
        ILocalizationService localizationService,
        IAhpProjectSerializer serializer,
        AhpExportService exportService,
        IWorkbenchDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        ArgumentNullException.ThrowIfNull(sensitivityAnalyzer);
        ArgumentNullException.ThrowIfNull(localizationService);
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentNullException.ThrowIfNull(exportService);
        ArgumentNullException.ThrowIfNull(dialogService);

        _calculator = calculator;
        _sensitivityAnalyzer = sensitivityAnalyzer;
        _localizationService = localizationService;
        _serializer = serializer;
        _exportService = exportService;
        _dialogService = dialogService;

        Loc = new LocalizedStrings(localizationService);
        Loc.CultureChanged += OnLanguageChanged;

        LanguageOptions = SupportedCultures.Codes
            .Select(static code => new LanguageOption(code, SupportedCultures.GetDisplayName(code)))
            .ToList();

        ThemeOptions =
        [
            new ChoiceOption<AppThemeMode>(AppThemeMode.System, Loc.Get(StringKeys.ThemeSystem)),
            new ChoiceOption<AppThemeMode>(AppThemeMode.Light, Loc.Get(StringKeys.ThemeLight)),
            new ChoiceOption<AppThemeMode>(AppThemeMode.Dark, Loc.Get(StringKeys.ThemeDark)),
        ];

        EvaluationModeOptions =
        [
            new ChoiceOption<EvaluationMode>(EvaluationMode.Relative, Loc.Get(StringKeys.ModeRelative)),
            new ChoiceOption<EvaluationMode>(EvaluationMode.Ratings, Loc.Get(StringKeys.ModeRatings)),
        ];

        PrioritizationMethodOptions =
        [
            new ChoiceOption<PrioritizationMethod>(PrioritizationMethod.PrincipalEigenvector, Loc.Get(StringKeys.MethodEigenvector)),
            new ChoiceOption<PrioritizationMethod>(PrioritizationMethod.RowGeometricMean, Loc.Get(StringKeys.MethodRgmm)),
        ];

        SynthesisModeOptions =
        [
            new ChoiceOption<SynthesisMode>(SynthesisMode.Distributive, Loc.Get(StringKeys.SynthesisDistributive)),
            new ChoiceOption<SynthesisMode>(SynthesisMode.Ideal, Loc.Get(StringKeys.SynthesisIdeal)),
        ];

        GroupAggregationOptions =
        [
            new ChoiceOption<GroupAggregationMethod>(GroupAggregationMethod.AggregationOfIndividualJudgments, Loc.Get(StringKeys.GroupMethodAij)),
            new ChoiceOption<GroupAggregationMethod>(GroupAggregationMethod.AggregationOfIndividualPrioritiesGeometric, Loc.Get(StringKeys.GroupMethodAipGeometric)),
            new ChoiceOption<GroupAggregationMethod>(GroupAggregationMethod.AggregationOfIndividualPrioritiesArithmetic, Loc.Get(StringKeys.GroupMethodAipArithmetic)),
        ];

        ExportFormatOptions =
        [
            new ChoiceOption<ExportFormat>(ExportFormat.Pdf, Loc.Get(StringKeys.ExportFormatPdf)),
            new ChoiceOption<ExportFormat>(ExportFormat.Excel, Loc.Get(StringKeys.ExportFormatExcel)),
            new ChoiceOption<ExportFormat>(ExportFormat.Json, Loc.Get(StringKeys.ExportFormatJson)),
            new ChoiceOption<ExportFormat>(ExportFormat.Csv, Loc.Get(StringKeys.ExportFormatCsv)),
            new ChoiceOption<ExportFormat>(ExportFormat.Markdown, Loc.Get(StringKeys.ExportFormatMarkdown)),
            new ChoiceOption<ExportFormat>(ExportFormat.Html, Loc.Get(StringKeys.ExportFormatHtml)),
        ];

        _selectedLanguage = LanguageOptions[0];
        _selectedExportLanguage = LanguageOptions[0];
        _selectedThemeOption = ThemeOptions[0];
        _selectedExportFormatOption = ExportFormatOptions[0];

        _project = SampleProjectFactory.CreateSampleProject();
        _evaluationResult = _calculator.Evaluate(_project);
        LoadProjectIntoViewState(markDirty: false);
    }

    /// <summary>Raised whenever chart visuals should be redrawn.</summary>
    public event EventHandler? ChartsInvalidated;

    /// <summary>Raised whenever the requested UI theme mode changes.</summary>
    public event EventHandler<AppThemeMode>? ThemeChanged;

    /// <summary>Gets the observable localization string bridge bound by views.</summary>
    public LocalizedStrings Loc { get; }

    /// <summary>Gets the active editable project instance.</summary>
    public AhpProject Project => _project;

    /// <summary>Gets the latest immutable evaluation snapshot.</summary>
    public AhpEvaluationResult EvaluationResult => _evaluationResult;

    /// <summary>Gets all 15 supported language options.</summary>
    public IReadOnlyList<LanguageOption> LanguageOptions { get; }

    /// <summary>Gets theme mode options.</summary>
    public IReadOnlyList<ChoiceOption<AppThemeMode>> ThemeOptions { get; }

    /// <summary>Gets evaluation mode options.</summary>
    public IReadOnlyList<ChoiceOption<EvaluationMode>> EvaluationModeOptions { get; }

    /// <summary>Gets prioritization method options.</summary>
    public IReadOnlyList<ChoiceOption<PrioritizationMethod>> PrioritizationMethodOptions { get; }

    /// <summary>Gets synthesis mode options.</summary>
    public IReadOnlyList<ChoiceOption<SynthesisMode>> SynthesisModeOptions { get; }

    /// <summary>Gets group aggregation method options.</summary>
    public IReadOnlyList<ChoiceOption<GroupAggregationMethod>> GroupAggregationOptions { get; }

    /// <summary>Gets report export format options.</summary>
    public IReadOnlyList<ChoiceOption<ExportFormat>> ExportFormatOptions { get; }

    /// <summary>Gets flattened criteria rows for the hierarchy and results tables.</summary>
    public ObservableCollection<CriterionRowViewModel> CriteriaRows { get; } = [];

    /// <summary>Gets alternative rows for the hierarchy editor.</summary>
    public ObservableCollection<AlternativeRowViewModel> AlternativeRows { get; } = [];

    /// <summary>Gets rating intensities for the currently selected leaf criterion.</summary>
    public ObservableCollection<IntensityRowViewModel> IntensityRows { get; } = [];

    /// <summary>Gets evaluator summary rows for the group panel and toolbar picker.</summary>
    public ObservableCollection<EvaluatorRowViewModel> EvaluatorRows { get; } = [];

    /// <summary>Gets ranked alternative rows for the Results view.</summary>
    public ObservableCollection<RankedAlternativeRowViewModel> RankedAlternativeRows { get; } = [];

    /// <summary>Gets selectable pairwise comparison matrix targets for the Comparisons view.</summary>
    public ObservableCollection<MatrixTargetOption> MatrixTargetOptions { get; } = [];

    /// <summary>Gets bidirectional Saaty 9–1–9 slider rows for the active matrix.</summary>
    public ObservableCollection<PairwiseSliderRowViewModel> SliderRows { get; } = [];

    /// <summary>Gets column headers for the active <c>n × n</c> matrix grid.</summary>
    public ObservableCollection<string> MatrixColumnHeaders { get; } = [];

    /// <summary>Gets rows for the active <c>n × n</c> matrix grid.</summary>
    public ObservableCollection<MatrixGridRowViewModel> MatrixGridRows { get; } = [];

    /// <summary>Gets top inconsistency advisor items for the active matrix.</summary>
    public ObservableCollection<InconsistencyItemViewModel> InconsistencyItems { get; } = [];

    /// <summary>Gets alternative rating assignment rows for the active leaf criterion in Ratings mode.</summary>
    public ObservableCollection<AlternativeRatingRowViewModel> RatingAssignmentRows { get; } = [];

    /// <summary>Gets selectable criteria for sensitivity sweeps.</summary>
    public ObservableCollection<CriterionRowViewModel> SensitivityCriterionOptions { get; } = [];

    /// <summary>Gets rank-reversal crossover summaries for the active sensitivity sweep.</summary>
    public ObservableCollection<SensitivityCrossoverItemViewModel> SensitivityCrossovers { get; } = [];

    /// <summary>Gets active validation warning/error banners.</summary>
    public ObservableCollection<ValidationBannerViewModel> ValidationBanners { get; } = [];

    /// <summary>Backing field for active workspace section.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHierarchyActive))]
    [NotifyPropertyChangedFor(nameof(IsEvaluatorsActive))]
    [NotifyPropertyChangedFor(nameof(IsComparisonsActive))]
    [NotifyPropertyChangedFor(nameof(IsResultsActive))]
    [NotifyPropertyChangedFor(nameof(IsSensitivityActive))]
    private WorkspaceSection _activeSection = WorkspaceSection.Hierarchy;

    /// <summary>Backing field for active UI language option.</summary>
    [ObservableProperty]
    private LanguageOption _selectedLanguage;

    /// <summary>Backing field for independent report export language option.</summary>
    [ObservableProperty]
    private LanguageOption _selectedExportLanguage;

    /// <summary>Backing field for active theme option.</summary>
    [ObservableProperty]
    private ChoiceOption<AppThemeMode> _selectedThemeOption;

    /// <summary>Backing field for active export format option.</summary>
    [ObservableProperty]
    private ChoiceOption<ExportFormat> _selectedExportFormatOption;

    /// <summary>Backing field for project title.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle))]
    private string _projectTitle = string.Empty;

    /// <summary>Backing field for project goal statement.</summary>
    [ObservableProperty]
    private string _projectGoal = string.Empty;

    /// <summary>Backing field for project description.</summary>
    [ObservableProperty]
    private string _projectDescription = string.Empty;

    /// <summary>Backing field for selected evaluation mode.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRatingsMode))]
    private ChoiceOption<EvaluationMode>? _selectedEvaluationModeOption;

    /// <summary>Backing field for selected prioritization method.</summary>
    [ObservableProperty]
    private ChoiceOption<PrioritizationMethod>? _selectedPrioritizationMethodOption;

    /// <summary>Backing field for selected synthesis mode.</summary>
    [ObservableProperty]
    private ChoiceOption<SynthesisMode>? _selectedSynthesisModeOption;

    /// <summary>Backing field for selected group aggregation method.</summary>
    [ObservableProperty]
    private ChoiceOption<GroupAggregationMethod>? _selectedGroupAggregationOption;

    /// <summary>Backing field for Consistency Ratio threshold.</summary>
    [ObservableProperty]
    private double _consistencyThreshold = SaatyConstants.DefaultConsistencyThreshold;

    /// <summary>Backing field for selected criterion row in Hierarchy view.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanShowIntensitiesEditor))]
    private CriterionRowViewModel? _selectedCriterion;

    /// <summary>Backing field for selected alternative row in Hierarchy view.</summary>
    [ObservableProperty]
    private AlternativeRowViewModel? _selectedAlternative;

    /// <summary>Backing field for selected rating intensity row.</summary>
    [ObservableProperty]
    private IntensityRowViewModel? _selectedIntensity;

    /// <summary>Backing field for selected evaluator row (also active evaluator for Comparisons).</summary>
    [ObservableProperty]
    private EvaluatorRowViewModel? _selectedEvaluator;

    /// <summary>Backing field for new/edited criterion name textbox.</summary>
    [ObservableProperty]
    private string _criterionNameInput = string.Empty;

    /// <summary>Backing field for new/edited alternative name textbox.</summary>
    [ObservableProperty]
    private string _alternativeNameInput = string.Empty;

    /// <summary>Backing field for new intensity name textbox.</summary>
    [ObservableProperty]
    private string _intensityNameInput = string.Empty;

    /// <summary>Backing field for evaluator name editor textbox.</summary>
    [ObservableProperty]
    private string _evaluatorNameInput = string.Empty;

    /// <summary>Backing field for evaluator role/note editor textbox.</summary>
    [ObservableProperty]
    private string _evaluatorRoleInput = string.Empty;

    /// <summary>Backing field for evaluator weight numeric input.</summary>
    [ObservableProperty]
    private double _evaluatorWeightInput = 1.0;

    /// <summary>Backing field for selected matrix target in Comparisons view.</summary>
    [ObservableProperty]
    private MatrixTargetOption? _selectedMatrixTarget;

    /// <summary>Backing field toggling slider vs matrix grid view in Comparisons.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMatrixViewActive))]
    private bool _isSliderViewActive = true;

    /// <summary>Backing field for active matrix eigenvalue label.</summary>
    [ObservableProperty]
    private string _activeMatrixLambdaMaxText = "—";

    /// <summary>Backing field for active matrix CI label.</summary>
    [ObservableProperty]
    private string _activeMatrixCiText = "—";

    /// <summary>Backing field for active matrix RI label.</summary>
    [ObservableProperty]
    private string _activeMatrixRiText = "—";

    /// <summary>Backing field for active matrix CR label.</summary>
    [ObservableProperty]
    private string _activeMatrixCrText = "—";

    /// <summary>Backing field indicating whether the active matrix is consistent.</summary>
    [ObservableProperty]
    private bool _isActiveMatrixConsistent = true;

    /// <summary>Backing field for localized active matrix consistency badge.</summary>
    [ObservableProperty]
    private string _activeMatrixStatusText = string.Empty;

    /// <summary>Backing field indicating whether the active matrix has inconsistency suggestions.</summary>
    [ObservableProperty]
    private bool _hasInconsistencySuggestions;

    /// <summary>Backing field indicating whether Ratings assignment grid applies to the selected matrix target.</summary>
    [ObservableProperty]
    private bool _showRatingAssignments;

    /// <summary>Backing field for selected target criterion in Sensitivity view.</summary>
    [ObservableProperty]
    private CriterionRowViewModel? _selectedSensitivityCriterion;

    /// <summary>Backing field for live sensitivity weight slider (<c>0..1</c>).</summary>
    [ObservableProperty]
    private double _sensitivitySliderWeight = 0.5;

    /// <summary>Backing field for formatted sensitivity slider weight percentage.</summary>
    [ObservableProperty]
    private string _sensitivitySliderWeightText = "50.00%";

    /// <summary>Backing field for formatted baseline criterion weight text.</summary>
    [ObservableProperty]
    private string _sensitivityBaselineWeightText = "—";

    /// <summary>Backing field indicating whether no rank reversals occur in the current sensitivity sweep.</summary>
    [ObservableProperty]
    private bool _hasNoSensitivityCrossovers = true;

    /// <summary>Backing field for unsaved-changes dirty flag.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle))]
    private bool _isDirty;

    /// <summary>Backing field for undo availability.</summary>
    [ObservableProperty]
    private bool _canUndo;

    /// <summary>Backing field for redo availability.</summary>
    [ObservableProperty]
    private bool _canRedo;

    /// <summary>Backing field for overall Consistency Ratio formatted string.</summary>
    [ObservableProperty]
    private string _overallConsistencyText = "—";

    /// <summary>Backing field indicating whether all effective matrices satisfy the consistency threshold.</summary>
    [ObservableProperty]
    private bool _isOverallConsistent = true;

    /// <summary>Backing field for localized overall consistency badge.</summary>
    [ObservableProperty]
    private string _overallConsistencyStatusText = string.Empty;

    /// <summary>Backing field for group consensus formatted string.</summary>
    [ObservableProperty]
    private string _groupConsensusText = "100%";

    /// <summary>Backing field for status bar text.</summary>
    [ObservableProperty]
    private string _statusMessage = string.Empty;

    /// <summary>Backing field indicating whether the status bar displays an error.</summary>
    [ObservableProperty]
    private bool _isStatusError;

    /// <summary>Gets a value indicating whether Hierarchy view is visible.</summary>
    public bool IsHierarchyActive => ActiveSection == WorkspaceSection.Hierarchy;

    /// <summary>Gets a value indicating whether Evaluators view is visible.</summary>
    public bool IsEvaluatorsActive => ActiveSection == WorkspaceSection.Evaluators;

    /// <summary>Gets a value indicating whether Comparisons view is visible.</summary>
    public bool IsComparisonsActive => ActiveSection == WorkspaceSection.Comparisons;

    /// <summary>Gets a value indicating whether Results view is visible.</summary>
    public bool IsResultsActive => ActiveSection == WorkspaceSection.Results;

    /// <summary>Gets a value indicating whether Sensitivity view is visible.</summary>
    public bool IsSensitivityActive => ActiveSection == WorkspaceSection.Sensitivity;

    /// <summary>Gets a value indicating whether matrix grid view is active in Comparisons.</summary>
    public bool IsMatrixViewActive => !IsSliderViewActive;

    /// <summary>Gets a value indicating whether Ratings mode is enabled.</summary>
    public bool IsRatingsMode => _project.EvaluationMode == EvaluationMode.Ratings;

    /// <summary>Gets a value indicating whether the rating intensities editor should be visible.</summary>
    public bool CanShowIntensitiesEditor => IsRatingsMode && SelectedCriterion?.IsLeaf == true;

    /// <summary>Gets the dynamically localized main window title reflecting project title and dirty state.</summary>
    public string WindowTitle
    {
        get
        {
            var marker = IsDirty ? " *" : string.Empty;
            return string.IsNullOrWhiteSpace(ProjectTitle)
                ? $"{Loc.AppTitle}{marker}"
                : $"{ProjectTitle}{marker} — {Loc.AppTitle}";
        }
    }

    /// <summary>Gets the currently selected theme mode value.</summary>
    public AppThemeMode SelectedThemeMode => SelectedThemeOption.Value;

    /// <summary>Gets the active SkiaSharp chart theme matching the selected UI theme.</summary>
    public ChartTheme ActiveChartTheme => SelectedThemeMode == AppThemeMode.Dark ? ChartTheme.Dark : ChartTheme.Light;

    /// <summary>Replaces the active dialog service after window initialization.</summary>
    /// <param name="dialogService">Platform-specific storage dialog implementation.</param>
    public void SetDialogService(IWorkbenchDialogService dialogService)
    {
        ArgumentNullException.ThrowIfNull(dialogService);
        _dialogServiceFieldShim(dialogService);
    }

    private IWorkbenchDialogService? _overrideDialogService;

    private IWorkbenchDialogService ActiveDialogService => _overrideDialogService ?? _dialogService;

    private void _dialogServiceFieldShim(IWorkbenchDialogService service) => _overrideDialogService = service;

    /// <summary>Navigates the workbench to the specified section.</summary>
    /// <param name="section">Destination workspace section.</param>
    [RelayCommand]
    public void Navigate(WorkspaceSection section)
    {
        ActiveSection = section;
        if (section is WorkspaceSection.Results or WorkspaceSection.Sensitivity)
        {
            ChartsInvalidated?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Switches the active UI language immediately without restarting.</summary>
    /// <param name="cultureCode">BCP-47 culture code.</param>
    public void SetLanguage(string cultureCode)
    {
        var match = LanguageOptions.FirstOrDefault(l => string.Equals(l.Code, cultureCode, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            SelectedLanguage = match;
        }
    }

    /// <summary>Switches the comparison view between guided sliders and matrix grid.</summary>
    /// <param name="useSliderView"><see langword="true"/> for sliders; <see langword="false"/> for matrix grid.</param>
    [RelayCommand]
    public void SetComparisonView(bool useSliderView) => IsSliderViewActive = useSliderView;

    /// <summary>Creates a fresh blank project.</summary>
    [RelayCommand]
    public void NewProject()
    {
        _undoRedo.Clear();
        _project = SampleProjectFactory.CreateBlankProject();
        LoadProjectIntoViewState(markDirty: false);
        SetStatus(Loc.ActionNew, isError: false);
    }

    /// <summary>Loads the built-in multi-level sample Cloud Platform Selection study.</summary>
    [RelayCommand]
    public void LoadSampleProject()
    {
        _undoRedo.Clear();
        _project = SampleProjectFactory.CreateSampleProject();
        LoadProjectIntoViewState(markDirty: false);
        SetStatus(ProjectTitle, isError: false);
    }

    /// <summary>Opens an <c>.ahp.json</c> project file through the storage provider.</summary>
    [RelayCommand]
    public async Task OpenProjectAsync()
    {
        try
        {
            await using var stream = await ActiveDialogService.OpenProjectFileAsync();
            if (stream is null)
            {
                return;
            }

            var loaded = await _serializer.DeserializeProjectAsync(stream);
            _undoRedo.Clear();
            _project = loaded;
            LoadProjectIntoViewState(markDirty: false);
            SetStatus(loaded.Title, isError: false);
        }
        catch (Exception ex) when (ex is PersistenceException or IOException or InvalidOperationException)
        {
            SetStatus($"{Loc.Get(StringKeys.ErrorFileLoadFailed)} {ex.Message}", isError: true);
        }
    }

    /// <summary>Saves the active project as an <c>.ahp.json</c> file through the storage provider.</summary>
    [RelayCommand]
    public async Task SaveProjectAsync()
    {
        try
        {
            var fileName = $"{SanitizeFileName(_project.Title)}{PersistenceConstants.ProjectFileExtension}";
            await using var stream = await ActiveDialogService.SaveProjectFileAsync(fileName);
            if (stream is null)
            {
                return;
            }

            if (stream.CanSeek)
            {
                stream.SetLength(0);
            }

            await _serializer.SerializeProjectAsync(_project, stream);
            IsDirty = false;
            SetStatus(fileName, isError: false);
        }
        catch (Exception ex) when (ex is PersistenceException or IOException or InvalidOperationException)
        {
            SetStatus($"{Loc.Get(StringKeys.ErrorFileSaveFailed)} {ex.Message}", isError: true);
        }
    }

    /// <summary>Exports the active analysis report in the selected format and independent report language.</summary>
    [RelayCommand]
    public async Task ExportReportAsync()
    {
        try
        {
            var format = SelectedExportFormatOption.Value;
            var exportCulture = CultureInfo.GetCultureInfo(SelectedExportLanguage.Code);
            var exporter = _exportService.GetExporter(format);
            var suggestedName = $"{SanitizeFileName(_project.Title)}-{exportCulture.Name}{exporter.FileExtension}";

            await using var stream = await ActiveDialogService.SaveExportFileAsync(
                suggestedName,
                exporter.FileExtension,
                SelectedExportFormatOption.Label);

            if (stream is null)
            {
                return;
            }

            if (stream.CanSeek)
            {
                stream.SetLength(0);
            }

            var options = new ExportOptions(format, exportCulture);
            await _exportService.ExportAsync(_project, _evaluationResult, stream, options);
            SetStatus(suggestedName, isError: false);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or NotSupportedException)
        {
            SetStatus($"{Loc.Get(StringKeys.ErrorExportFailed)} {ex.Message}", isError: true);
        }
    }

    /// <summary>Undoes the most recent edit snapshot.</summary>
    [RelayCommand]
    public void Undo()
    {
        var restored = _undoRedo.Undo(_project);
        if (restored is null)
        {
            return;
        }

        _project = restored;
        LoadProjectIntoViewState(markDirty: true);
        SetStatus(Loc.ActionUndo, isError: false);
    }

    /// <summary>Redoes the most recently undone edit snapshot.</summary>
    [RelayCommand]
    public void Redo()
    {
        var restored = _undoRedo.Redo(_project);
        if (restored is null)
        {
            return;
        }

        _project = restored;
        LoadProjectIntoViewState(markDirty: true);
        SetStatus(Loc.ActionRedo, isError: false);
    }

    /// <summary>Adds a new top-level criterion to the hierarchy.</summary>
    [RelayCommand]
    public void AddCriterion()
    {
        var name = string.IsNullOrWhiteSpace(CriterionNameInput)
            ? $"{Loc.CriteriaLabel} {_project.Criteria.Count + 1}"
            : CriterionNameInput.Trim();

        RecordEdit();
        var node = new CriterionNode
        {
            Name = name,
            RatingIntensities = SampleProjectFactory.CreateDefaultIntensities(),
        };

        _project.Criteria.Add(node);
        CriterionNameInput = string.Empty;
        RecomputeAndRefresh(selectCriterionId: node.Id);
    }

    /// <summary>Adds a new sub-criterion under the currently selected criterion.</summary>
    [RelayCommand]
    public void AddSubCriterion()
    {
        if (SelectedCriterion is null)
        {
            return;
        }

        var parent = FindCriterionNode(_project.Criteria, SelectedCriterion.Id);
        if (parent is null)
        {
            return;
        }

        var name = string.IsNullOrWhiteSpace(CriterionNameInput)
            ? $"{parent.Name} — {parent.Children.Count + 1}"
            : CriterionNameInput.Trim();

        RecordEdit();
        var child = new CriterionNode
        {
            Name = name,
            RatingIntensities = SampleProjectFactory.CreateDefaultIntensities(),
        };

        parent.Children.Add(child);
        CriterionNameInput = string.Empty;
        RecomputeAndRefresh(selectCriterionId: child.Id);
    }

    /// <summary>Renames the currently selected criterion using <see cref="CriterionNameInput"/>.</summary>
    [RelayCommand]
    public void RenameSelectedCriterion()
    {
        if (SelectedCriterion is null || string.IsNullOrWhiteSpace(CriterionNameInput))
        {
            return;
        }

        var node = FindCriterionNode(_project.Criteria, SelectedCriterion.Id);
        if (node is null)
        {
            return;
        }

        RecordEdit();
        node.Name = CriterionNameInput.Trim();
        RecomputeAndRefresh(selectCriterionId: node.Id);
    }

    /// <summary>Removes the currently selected criterion and its descendants.</summary>
    [RelayCommand]
    public void RemoveSelectedCriterion()
    {
        if (SelectedCriterion is null)
        {
            return;
        }

        RecordEdit();
        RemoveCriterionNode(_project.Criteria, SelectedCriterion.Id);
        RecomputeAndRefresh();
    }

    /// <summary>Adds a new candidate alternative.</summary>
    [RelayCommand]
    public void AddAlternative()
    {
        var name = string.IsNullOrWhiteSpace(AlternativeNameInput)
            ? $"{Loc.AlternativesLabel} {_project.Alternatives.Count + 1}"
            : AlternativeNameInput.Trim();

        RecordEdit();
        var alt = new Alternative { Name = name };
        _project.Alternatives.Add(alt);
        AlternativeNameInput = string.Empty;
        RecomputeAndRefresh(selectAlternativeId: alt.Id);
    }

    /// <summary>Renames the currently selected alternative using <see cref="AlternativeNameInput"/>.</summary>
    [RelayCommand]
    public void RenameSelectedAlternative()
    {
        if (SelectedAlternative is null || string.IsNullOrWhiteSpace(AlternativeNameInput))
        {
            return;
        }

        var alt = _project.Alternatives.FirstOrDefault(a => a.Id == SelectedAlternative.Id);
        if (alt is null)
        {
            return;
        }

        RecordEdit();
        alt.Name = AlternativeNameInput.Trim();
        RecomputeAndRefresh(selectAlternativeId: alt.Id);
    }

    /// <summary>Removes the currently selected alternative.</summary>
    [RelayCommand]
    public void RemoveSelectedAlternative()
    {
        if (SelectedAlternative is null)
        {
            return;
        }

        RecordEdit();
        _project.Alternatives.RemoveAll(a => a.Id == SelectedAlternative.Id);
        RecomputeAndRefresh();
    }

    /// <summary>Adds a rating intensity to the selected leaf criterion.</summary>
    [RelayCommand]
    public void AddIntensity()
    {
        if (SelectedCriterion is null)
        {
            return;
        }

        var leaf = FindCriterionNode(_project.Criteria, SelectedCriterion.Id);
        if (leaf is null || !leaf.IsLeaf)
        {
            return;
        }

        var name = string.IsNullOrWhiteSpace(IntensityNameInput)
            ? $"Level {leaf.RatingIntensities.Count + 1}"
            : IntensityNameInput.Trim();

        RecordEdit();
        leaf.RatingIntensities.Add(new RatingIntensity { Name = name });
        IntensityNameInput = string.Empty;
        RecomputeAndRefresh(selectCriterionId: leaf.Id);
    }

    /// <summary>Removes the selected rating intensity from the selected leaf criterion.</summary>
    [RelayCommand]
    public void RemoveSelectedIntensity()
    {
        if (SelectedCriterion is null || SelectedIntensity is null)
        {
            return;
        }

        var leaf = FindCriterionNode(_project.Criteria, SelectedCriterion.Id);
        if (leaf is null || !leaf.IsLeaf)
        {
            return;
        }

        RecordEdit();
        leaf.RatingIntensities.RemoveAll(r => r.Id == SelectedIntensity.Id);
        RecomputeAndRefresh(selectCriterionId: leaf.Id);
    }

    /// <summary>Adds a new evaluator profile to the project.</summary>
    [RelayCommand]
    public void AddEvaluator()
    {
        var name = string.IsNullOrWhiteSpace(EvaluatorNameInput)
            ? $"{Loc.EvaluatorsLabel} {_project.Evaluators.Count + 1}"
            : EvaluatorNameInput.Trim();

        var weight = double.IsFinite(EvaluatorWeightInput) && EvaluatorWeightInput > 0.0 ? EvaluatorWeightInput : 1.0;

        RecordEdit();
        var evaluator = new EvaluatorProfile
        {
            Name = name,
            RoleOrNote = EvaluatorRoleInput.Trim(),
            Weight = weight,
        };

        _project.Evaluators.Add(evaluator);
        RecomputeAndRefresh(selectEvaluatorId: evaluator.Id);
    }

    /// <summary>Updates the selected evaluator's name, role, and weight.</summary>
    [RelayCommand]
    public void UpdateSelectedEvaluator()
    {
        if (SelectedEvaluator is null)
        {
            return;
        }

        var evaluator = _project.Evaluators.FirstOrDefault(e => e.Id == SelectedEvaluator.Id);
        if (evaluator is null)
        {
            return;
        }

        if (!double.IsFinite(EvaluatorWeightInput) || EvaluatorWeightInput <= 0.0)
        {
            SetStatus(Loc.Get(StringKeys.ValidationInvalidWeight), isError: true);
            return;
        }

        RecordEdit();
        evaluator.Name = string.IsNullOrWhiteSpace(EvaluatorNameInput) ? evaluator.Name : EvaluatorNameInput.Trim();
        evaluator.RoleOrNote = EvaluatorRoleInput.Trim();
        evaluator.Weight = EvaluatorWeightInput;
        RecomputeAndRefresh(selectEvaluatorId: evaluator.Id);
    }

    /// <summary>Removes the selected evaluator (keeps at least one evaluator profile).</summary>
    [RelayCommand]
    public void RemoveSelectedEvaluator()
    {
        if (SelectedEvaluator is null || _project.Evaluators.Count <= 1)
        {
            return;
        }

        RecordEdit();
        _project.Evaluators.RemoveAll(e => e.Id == SelectedEvaluator.Id);
        RecomputeAndRefresh();
    }

    /// <summary>Exports the selected evaluator's judgments as a portable <c>.ahp-eval.json</c> package.</summary>
    [RelayCommand]
    public async Task ExportEvaluatorPackageAsync()
    {
        var evaluator = GetActiveEvaluatorProfile();
        if (evaluator is null)
        {
            return;
        }

        try
        {
            var suggestedName = $"{SanitizeFileName(evaluator.Name)}{PersistenceConstants.EvaluatorFileExtension}";
            await using var stream = await ActiveDialogService.SaveEvaluatorPackageAsync(suggestedName);
            if (stream is null)
            {
                return;
            }

            if (stream.CanSeek)
            {
                stream.SetLength(0);
            }

            await _serializer.SerializeEvaluatorPackageAsync(_project, evaluator, stream);
            SetStatus(suggestedName, isError: false);
        }
        catch (Exception ex) when (ex is PersistenceException or IOException or InvalidOperationException)
        {
            SetStatus($"{Loc.Get(StringKeys.ErrorExportFailed)} {ex.Message}", isError: true);
        }
    }

    /// <summary>Imports and merges a portable <c>.ahp-eval.json</c> evaluator package after verifying structure hash.</summary>
    [RelayCommand]
    public async Task ImportEvaluatorPackageAsync()
    {
        try
        {
            await using var stream = await ActiveDialogService.OpenEvaluatorPackageAsync();
            if (stream is null)
            {
                return;
            }

            var package = await _serializer.DeserializeEvaluatorPackageAsync(stream);
            var preview = ProjectCloner.Clone(_project);
            var mergeResult = GroupEvaluatorMerger.Merge(preview, package, overwriteExistingEvaluator: true);
            if (!mergeResult.Succeeded)
            {
                var msg = mergeResult.ErrorCode == PersistenceErrorCode.StructureHashMismatch
                    ? Loc.Get(StringKeys.EvaluatorHashMismatch)
                    : mergeResult.Message;
                SetStatus(msg, isError: true);
                return;
            }

            RecordEdit();
            _project = preview;
            RecomputeAndRefresh(selectEvaluatorId: package.Evaluator.Id);
            SetStatus(Loc.Get(StringKeys.EvaluatorImportSuccess), isError: false);
        }
        catch (Exception ex) when (ex is PersistenceException or IOException or InvalidOperationException)
        {
            SetStatus($"{Loc.Get(StringKeys.ErrorFileLoadFailed)} {ex.Message}", isError: true);
        }
    }

    /// <summary>Resets the currently displayed pairwise comparison matrix back to equal (1.0) judgments.</summary>
    [RelayCommand]
    public void ResetCurrentMatrix()
    {
        var evaluator = GetActiveEvaluatorProfile();
        if (evaluator is null || SelectedMatrixTarget is null)
        {
            return;
        }

        var itemIds = GetItemIdsForMatrix(SelectedMatrixTarget.Key);
        RecordEdit();
        StoreEvaluatorMatrix(evaluator, SelectedMatrixTarget.Key, PairwiseMatrix.CreateIdentity(itemIds));
        RecomputeAndRefresh(selectEvaluatorId: evaluator.Id, selectMatrixKey: SelectedMatrixTarget.Key);
    }

    /// <summary>Applies the ideal consistent ratio suggested by the Inconsistency Advisor.</summary>
    /// <param name="suggestion">Selected advisor item.</param>
    [RelayCommand]
    public void ApplyInconsistencySuggestion(InconsistencyItemViewModel? suggestion)
    {
        if (suggestion is null)
        {
            return;
        }

        SetActiveMatrixComparison(suggestion.RowIndex, suggestion.ColumnIndex, suggestion.IdealValue);
    }

    /// <summary>Renders the horizontal Priority Bar Chart for the Results view.</summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="bounds">Logical chart bounds.</param>
    public void RenderPriorityBarChart(SKCanvas canvas, SKRect bounds)
    {
        var items = _evaluationResult.RankedAlternatives
            .Select(static a => (a.Name, a.GlobalScore))
            .ToList();

        AhpChartRenderer.DrawPriorityBarChart(
            canvas,
            bounds,
            items,
            Loc.CurrentCulture,
            ActiveChartTheme,
            Loc.GlobalScoreColumn);
    }

    /// <summary>Renders the Stacked Criteria Contribution Chart for the Results view.</summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="bounds">Logical chart bounds.</param>
    public void RenderStackedContributionChart(SKCanvas canvas, SKRect bounds)
    {
        var leaves = _evaluationResult.Criteria.Where(static c => c.IsLeaf).ToList();
        var altNames = _evaluationResult.RankedAlternatives.Select(static a => a.Name).ToList();
        var leafNames = leaves.Select(static l => l.Name).ToList();
        var matrix = _evaluationResult.RankedAlternatives
            .Select(a => (IReadOnlyList<double>)leaves
                .Select(l => a.LeafContributions.GetValueOrDefault(l.CriterionId))
                .ToList())
            .ToList();

        AhpChartRenderer.DrawStackedContributionChart(
            canvas,
            bounds,
            altNames,
            leafNames,
            matrix,
            Loc.CurrentCulture,
            ActiveChartTheme,
            Loc.CriteriaContributionsTitle);
    }

    /// <summary>Renders the live interactive Sensitivity Curve Chart.</summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="bounds">Logical chart bounds.</param>
    public void RenderSensitivityChart(SKCanvas canvas, SKRect bounds)
    {
        if (_activeSensitivity is null)
        {
            return;
        }

        var altNames = _project.Alternatives.ToDictionary(static a => a.Id, static a => a.Name);
        AhpChartRenderer.DrawSensitivityChart(
            canvas,
            bounds,
            _activeSensitivity,
            altNames,
            Loc.CurrentCulture,
            ActiveChartTheme,
            $"{Loc.SensitivityTargetCriterionLabel}: {_activeSensitivity.TargetCriterionName}",
            SensitivitySliderWeight);
    }

    partial void OnSelectedLanguageChanged(LanguageOption value)
    {
        if (value is not null)
        {
            Loc.SetCulture(value.Code);
        }
    }

    partial void OnSelectedThemeOptionChanged(ChoiceOption<AppThemeMode> value)
    {
        if (value is not null)
        {
            ThemeChanged?.Invoke(this, value.Value);
            ChartsInvalidated?.Invoke(this, EventArgs.Empty);
        }
    }

    partial void OnProjectTitleChanged(string value)
    {
        if (_isRefreshing)
        {
            return;
        }

        RecordEdit();
        _project.Title = value;
    }

    partial void OnProjectGoalChanged(string value)
    {
        if (_isRefreshing)
        {
            return;
        }

        RecordEdit();
        _project.Goal = value;
    }

    partial void OnProjectDescriptionChanged(string value)
    {
        if (_isRefreshing)
        {
            return;
        }

        RecordEdit();
        _project.Description = value;
    }

    partial void OnSelectedEvaluationModeOptionChanged(ChoiceOption<EvaluationMode>? value)
    {
        if (_isRefreshing || value is null || _project.EvaluationMode == value.Value)
        {
            return;
        }

        RecordEdit();
        _project.EvaluationMode = value.Value;
        RecomputeAndRefresh();
    }

    partial void OnSelectedPrioritizationMethodOptionChanged(ChoiceOption<PrioritizationMethod>? value)
    {
        if (_isRefreshing || value is null || _project.PrioritizationMethod == value.Value)
        {
            return;
        }

        RecordEdit();
        _project.PrioritizationMethod = value.Value;
        RecomputeAndRefresh();
    }

    partial void OnSelectedSynthesisModeOptionChanged(ChoiceOption<SynthesisMode>? value)
    {
        if (_isRefreshing || value is null || _project.SynthesisMode == value.Value)
        {
            return;
        }

        RecordEdit();
        _project.SynthesisMode = value.Value;
        RecomputeAndRefresh();
    }

    partial void OnSelectedGroupAggregationOptionChanged(ChoiceOption<GroupAggregationMethod>? value)
    {
        if (_isRefreshing || value is null || _project.GroupAggregationMethod == value.Value)
        {
            return;
        }

        RecordEdit();
        _project.GroupAggregationMethod = value.Value;
        RecomputeAndRefresh();
    }

    partial void OnConsistencyThresholdChanged(double value)
    {
        if (_isRefreshing || !double.IsFinite(value) || value < 0.0)
        {
            return;
        }

        RecordEdit();
        _project.ConsistencyThreshold = value;
        RecomputeAndRefresh();
    }

    partial void OnSelectedCriterionChanged(CriterionRowViewModel? value)
    {
        if (_isRefreshing)
        {
            return;
        }

        CriterionNameInput = value?.Name ?? string.Empty;
        RefreshIntensityRows();
    }

    partial void OnSelectedAlternativeChanged(AlternativeRowViewModel? value)
    {
        if (_isRefreshing)
        {
            return;
        }

        AlternativeNameInput = value?.Name ?? string.Empty;
    }

    partial void OnSelectedEvaluatorChanged(EvaluatorRowViewModel? value)
    {
        if (_isRefreshing)
        {
            return;
        }

        if (value is not null)
        {
            EvaluatorNameInput = value.Name;
            EvaluatorRoleInput = value.RoleOrNote;
            EvaluatorWeightInput = value.Weight;
        }

        RefreshActiveMatrixView();
    }

    partial void OnSelectedMatrixTargetChanged(MatrixTargetOption? value)
    {
        if (_isRefreshing)
        {
            return;
        }

        RefreshActiveMatrixView();
    }

    partial void OnSelectedSensitivityCriterionChanged(CriterionRowViewModel? value)
    {
        if (_isRefreshing)
        {
            return;
        }

        RefreshSensitivityView(resetSliderToBaseline: true);
    }

    partial void OnSensitivitySliderWeightChanged(double value)
    {
        SensitivitySliderWeightText = Loc.FormatPercent(Math.Clamp(value, 0.0, 1.0));
        ChartsInvalidated?.Invoke(this, EventArgs.Empty);
    }

    private void OnLanguageChanged(object? sender, CultureInfo culture)
    {
        UpdateChoiceLabels();
        OnPropertyChanged(nameof(WindowTitle));
        RefreshAllDerivedCollections(preserveSelections: true);
    }

    private void UpdateChoiceLabels()
    {
        ThemeOptions[0].Label = Loc.Get(StringKeys.ThemeSystem);
        ThemeOptions[1].Label = Loc.Get(StringKeys.ThemeLight);
        ThemeOptions[2].Label = Loc.Get(StringKeys.ThemeDark);

        EvaluationModeOptions[0].Label = Loc.Get(StringKeys.ModeRelative);
        EvaluationModeOptions[1].Label = Loc.Get(StringKeys.ModeRatings);

        PrioritizationMethodOptions[0].Label = Loc.Get(StringKeys.MethodEigenvector);
        PrioritizationMethodOptions[1].Label = Loc.Get(StringKeys.MethodRgmm);

        SynthesisModeOptions[0].Label = Loc.Get(StringKeys.SynthesisDistributive);
        SynthesisModeOptions[1].Label = Loc.Get(StringKeys.SynthesisIdeal);

        GroupAggregationOptions[0].Label = Loc.Get(StringKeys.GroupMethodAij);
        GroupAggregationOptions[1].Label = Loc.Get(StringKeys.GroupMethodAipGeometric);
        GroupAggregationOptions[2].Label = Loc.Get(StringKeys.GroupMethodAipArithmetic);

        ExportFormatOptions[0].Label = Loc.Get(StringKeys.ExportFormatPdf);
        ExportFormatOptions[1].Label = Loc.Get(StringKeys.ExportFormatExcel);
        ExportFormatOptions[2].Label = Loc.Get(StringKeys.ExportFormatJson);
        ExportFormatOptions[3].Label = Loc.Get(StringKeys.ExportFormatCsv);
        ExportFormatOptions[4].Label = Loc.Get(StringKeys.ExportFormatMarkdown);
        ExportFormatOptions[5].Label = Loc.Get(StringKeys.ExportFormatHtml);
    }

    private void LoadProjectIntoViewState(bool markDirty)
    {
        _isRefreshing = true;
        try
        {
            ProjectTitle = _project.Title;
            ProjectGoal = _project.Goal;
            ProjectDescription = _project.Description;
            SelectedEvaluationModeOption = EvaluationModeOptions.First(o => o.Value == _project.EvaluationMode);
            SelectedPrioritizationMethodOption = PrioritizationMethodOptions.First(o => o.Value == _project.PrioritizationMethod);
            SelectedSynthesisModeOption = SynthesisModeOptions.First(o => o.Value == _project.SynthesisMode);
            SelectedGroupAggregationOption = GroupAggregationOptions.First(o => o.Value == _project.GroupAggregationMethod);
            ConsistencyThreshold = _project.ConsistencyThreshold;
            IsDirty = markDirty;
        }
        finally
        {
            _isRefreshing = false;
        }

        _evaluationResult = _calculator.Evaluate(_project);
        SyncUndoRedoFlags();
        RefreshAllDerivedCollections(preserveSelections: false);
    }

    private void RecomputeAndRefresh(
        Guid? selectCriterionId = null,
        Guid? selectAlternativeId = null,
        Guid? selectEvaluatorId = null,
        MatrixKey? selectMatrixKey = null)
    {
        _evaluationResult = _calculator.Evaluate(_project);
        SyncUndoRedoFlags();
        RefreshAllDerivedCollections(
            preserveSelections: true,
            selectCriterionId,
            selectAlternativeId,
            selectEvaluatorId,
            selectMatrixKey);
    }

    private void RefreshAllDerivedCollections(
        bool preserveSelections,
        Guid? selectCriterionId = null,
        Guid? selectAlternativeId = null,
        Guid? selectEvaluatorId = null,
        MatrixKey? selectMatrixKey = null)
    {
        var keepCritId = selectCriterionId ?? (preserveSelections ? SelectedCriterion?.Id : null);
        var keepAltId = selectAlternativeId ?? (preserveSelections ? SelectedAlternative?.Id : null);
        var keepEvalId = selectEvaluatorId ?? (preserveSelections ? SelectedEvaluator?.Id : null);
        var keepMatrixKey = selectMatrixKey ?? (preserveSelections ? SelectedMatrixTarget?.Key : null);
        var keepSensCritId = preserveSelections ? SelectedSensitivityCriterion?.Id : null;

        _isRefreshing = true;
        try
        {
            OnPropertyChanged(nameof(IsRatingsMode));
            OnPropertyChanged(nameof(CanShowIntensitiesEditor));

            // Summary metrics
            OverallConsistencyText = Loc.FormatNumber(_evaluationResult.MaxConsistencyRatio);
            IsOverallConsistent = _evaluationResult.IsOverallConsistent;
            OverallConsistencyStatusText = _evaluationResult.IsOverallConsistent
                ? Loc.StatusConsistent
                : Loc.StatusInconsistent;
            GroupConsensusText = Loc.FormatPercent(_evaluationResult.GroupConsensusIndex, 1);

            // Validation banners
            ValidationBanners.Clear();
            foreach (var issue in _evaluationResult.ValidationIssues)
            {
                ValidationBanners.Add(new ValidationBannerViewModel(issue.Message, issue.Severity == ValidationSeverity.Error));
            }

            // Criteria rows
            CriteriaRows.Clear();
            var critResultMap = _evaluationResult.Criteria.ToDictionary(static c => c.CriterionId);
            PopulateCriteriaRows(_project.Criteria, parentId: null, depth: 0, critResultMap);
            SelectedCriterion = keepCritId.HasValue
                ? CriteriaRows.FirstOrDefault(c => c.Id == keepCritId.Value) ?? CriteriaRows.FirstOrDefault()
                : CriteriaRows.FirstOrDefault();

            // Alternative rows
            AlternativeRows.Clear();
            foreach (var alt in _project.Alternatives)
            {
                AlternativeRows.Add(new AlternativeRowViewModel(alt.Id, alt.Name, alt.Description));
            }

            SelectedAlternative = keepAltId.HasValue
                ? AlternativeRows.FirstOrDefault(a => a.Id == keepAltId.Value) ?? AlternativeRows.FirstOrDefault()
                : AlternativeRows.FirstOrDefault();

            // Evaluator rows
            EvaluatorRows.Clear();
            foreach (var evalProfile in _project.Evaluators)
            {
                var evalResult = _evaluationResult.IndividualEvaluators.FirstOrDefault(r => r.EvaluatorId == evalProfile.Id);
                EvaluatorRows.Add(new EvaluatorRowViewModel(
                    evalProfile.Id,
                    evalProfile.Name,
                    evalProfile.RoleOrNote,
                    evalProfile.Weight,
                    evalResult is not null ? Loc.FormatPercent(evalResult.NormalizedWeight, 1) : "—",
                    evalResult is not null ? Loc.FormatNumber(evalResult.MaxConsistencyRatio) : "—",
                    evalResult?.IsOverallConsistent ?? true));
            }

            SelectedEvaluator = keepEvalId.HasValue
                ? EvaluatorRows.FirstOrDefault(e => e.Id == keepEvalId.Value) ?? EvaluatorRows.FirstOrDefault()
                : EvaluatorRows.FirstOrDefault();

            if (SelectedEvaluator is not null)
            {
                EvaluatorNameInput = SelectedEvaluator.Name;
                EvaluatorRoleInput = SelectedEvaluator.RoleOrNote;
                EvaluatorWeightInput = SelectedEvaluator.Weight;
            }

            // Ranked alternatives
            RankedAlternativeRows.Clear();
            foreach (var alt in _evaluationResult.RankedAlternatives)
            {
                RankedAlternativeRows.Add(new RankedAlternativeRowViewModel(
                    alt.Rank,
                    alt.AlternativeId,
                    alt.Name,
                    alt.GlobalScore,
                    Loc.FormatPercent(alt.GlobalScore),
                    Loc.FormatNumber(alt.IdealizedScore)));
            }

            // Matrix target options
            MatrixTargetOptions.Clear();
            if (_project.Criteria.Count > 0)
            {
                MatrixTargetOptions.Add(new MatrixTargetOption(
                    new MatrixKey(MatrixScope.Criteria, Guid.Empty),
                    $"{Loc.CriteriaLabel}: {_project.Goal}"));
            }

            foreach (var root in _project.Criteria)
            {
                foreach (var node in root.GetSelfAndDescendants())
                {
                    if (!node.IsLeaf)
                    {
                        MatrixTargetOptions.Add(new MatrixTargetOption(
                            new MatrixKey(MatrixScope.Criteria, node.Id),
                            $"{Loc.SubCriteriaLabel}: {node.Name}"));
                    }
                    else if (_project.EvaluationMode == EvaluationMode.Relative)
                    {
                        MatrixTargetOptions.Add(new MatrixTargetOption(
                            new MatrixKey(MatrixScope.Alternatives, node.Id),
                            $"{Loc.AlternativesLabel}: {node.Name}"));
                    }
                    else
                    {
                        MatrixTargetOptions.Add(new MatrixTargetOption(
                            new MatrixKey(MatrixScope.RatingIntensities, node.Id),
                            $"{Loc.IntensitiesLabel}: {node.Name}"));
                    }
                }
            }

            SelectedMatrixTarget = keepMatrixKey.HasValue
                ? MatrixTargetOptions.FirstOrDefault(m => m.Key == keepMatrixKey.Value) ?? MatrixTargetOptions.FirstOrDefault()
                : MatrixTargetOptions.FirstOrDefault();

            // Sensitivity criterion options
            SensitivityCriterionOptions.Clear();
            foreach (var row in CriteriaRows)
            {
                SensitivityCriterionOptions.Add(row);
            }

            SelectedSensitivityCriterion = keepSensCritId.HasValue
                ? SensitivityCriterionOptions.FirstOrDefault(c => c.Id == keepSensCritId.Value) ?? SensitivityCriterionOptions.FirstOrDefault()
                : SensitivityCriterionOptions.FirstOrDefault();
        }
        finally
        {
            _isRefreshing = false;
        }

        RefreshIntensityRows();
        RefreshActiveMatrixView();
        RefreshSensitivityView(resetSliderToBaseline: !preserveSelections);
        ChartsInvalidated?.Invoke(this, EventArgs.Empty);
    }

    private void PopulateCriteriaRows(
        IEnumerable<CriterionNode> nodes,
        Guid? parentId,
        int depth,
        Dictionary<Guid, CriterionResult> critResultMap)
    {
        foreach (var node in nodes)
        {
            critResultMap.TryGetValue(node.Id, out var res);
            var matrixRes = node.IsLeaf ? res?.LeafMatrixResult : res?.SubCriteriaMatrixResult;
            CriteriaRows.Add(new CriterionRowViewModel(
                node.Id,
                parentId,
                node.Name,
                node.Description,
                depth,
                node.IsLeaf,
                res is not null ? Loc.FormatPercent(res.LocalWeight, 1) : "—",
                res is not null ? Loc.FormatPercent(res.GlobalWeight, 1) : "—",
                matrixRes is not null ? Loc.FormatNumber(matrixRes.ConsistencyRatio) : "—",
                node.RatingIntensities.Count));

            if (!node.IsLeaf)
            {
                PopulateCriteriaRows(node.Children, node.Id, depth + 1, critResultMap);
            }
        }
    }

    private void RefreshIntensityRows()
    {
        IntensityRows.Clear();
        OnPropertyChanged(nameof(CanShowIntensitiesEditor));
        if (SelectedCriterion is null)
        {
            return;
        }

        var node = FindCriterionNode(_project.Criteria, SelectedCriterion.Id);
        if (node is null)
        {
            return;
        }

        foreach (var intensity in node.RatingIntensities)
        {
            IntensityRows.Add(new IntensityRowViewModel(intensity.Id, intensity.Name, intensity.Description));
        }

        SelectedIntensity = IntensityRows.FirstOrDefault();
    }

    private void RefreshActiveMatrixView()
    {
        SliderRows.Clear();
        MatrixColumnHeaders.Clear();
        MatrixGridRows.Clear();
        InconsistencyItems.Clear();
        RatingAssignmentRows.Clear();
        ShowRatingAssignments = false;

        var evaluator = GetActiveEvaluatorProfile();
        var target = SelectedMatrixTarget;
        if (evaluator is null || target is null)
        {
            ActiveMatrixLambdaMaxText = "—";
            ActiveMatrixCiText = "—";
            ActiveMatrixRiText = "—";
            ActiveMatrixCrText = "—";
            ActiveMatrixStatusText = string.Empty;
            IsActiveMatrixConsistent = true;
            HasInconsistencySuggestions = false;
            return;
        }

        var itemIds = GetItemIdsForMatrix(target.Key);
        var itemLabels = GetItemLabelsForMatrix(target.Key);
        var matrix = GetOrCreateEvaluatorMatrix(evaluator, target.Key, itemIds);
        var solved = PairwiseMatrixSolver.Solve(matrix, _project.PrioritizationMethod, _project.ConsistencyThreshold);

        ActiveMatrixLambdaMaxText = Loc.FormatNumber(solved.LambdaMax);
        ActiveMatrixCiText = Loc.FormatNumber(solved.ConsistencyIndex);
        ActiveMatrixRiText = Loc.FormatNumber(solved.RandomIndex, 2);
        ActiveMatrixCrText = Loc.FormatNumber(solved.ConsistencyRatio);
        IsActiveMatrixConsistent = solved.IsConsistent;
        ActiveMatrixStatusText = solved.IsConsistent ? Loc.StatusConsistent : Loc.StatusInconsistent;

        foreach (var suggestion in solved.TopInconsistencies)
        {
            var desc = Loc.Format(
                StringKeys.InconsistencySuggestionFormat,
                itemLabels[suggestion.RowIndex],
                itemLabels[suggestion.ColumnIndex],
                Loc.FormatNumber(suggestion.CurrentValue, 2),
                Loc.FormatNumber(suggestion.IdealConsistentValue, 2),
                Loc.FormatNumber(suggestion.DeviationRatio, 2));
            InconsistencyItems.Add(new InconsistencyItemViewModel(
                suggestion.RowIndex,
                suggestion.ColumnIndex,
                desc,
                suggestion.IdealConsistentValue));
        }

        HasInconsistencySuggestions = InconsistencyItems.Count > 0;

        // Sliders
        for (var i = 0; i < matrix.Order; i++)
        {
            for (var j = i + 1; j < matrix.Order; j++)
            {
                var ratio = matrix[i, j];
                var sliderPos = PairwiseSliderRowViewModel.RatioToSliderPosition(ratio);
                var intensity = Math.Clamp(Math.Abs(sliderPos) + 1, 1, 9);
                var ratioLabel = ratio >= 1.0
                    ? $"{Loc.FormatNumber(ratio, 1)} : 1"
                    : $"1 : {Loc.FormatNumber(1.0 / ratio, 1)}";
                var verbal = Loc.GetSaatyScaleLabel(intensity);

                SliderRows.Add(new PairwiseSliderRowViewModel(
                    i,
                    j,
                    itemLabels[i],
                    itemLabels[j],
                    sliderPos,
                    ratioLabel,
                    verbal,
                    SetActiveMatrixComparison));
            }
        }

        // Matrix grid
        foreach (var label in itemLabels)
        {
            MatrixColumnHeaders.Add(label);
        }

        for (var r = 0; r < matrix.Order; r++)
        {
            var cells = new List<MatrixCellViewModel>(matrix.Order);
            for (var c = 0; c < matrix.Order; c++)
            {
                var formatted = FormatRatioCompact(matrix[r, c]);
                cells.Add(new MatrixCellViewModel(r, c, isEditable: c > r, formatted, CommitMatrixCellText));
            }

            MatrixGridRows.Add(new MatrixGridRowViewModel(
                itemLabels[r],
                cells,
                Loc.FormatPercent(solved.Weights[r], 1)));
        }

        // Ratings assignment table (in Ratings mode for a leaf criterion's RatingIntensities matrix)
        if (_project.EvaluationMode == EvaluationMode.Ratings && target.Key.Scope == MatrixScope.RatingIntensities)
        {
            var leaf = FindCriterionNode(_project.Criteria, target.Key.OwnerId);
            if (leaf is not null && leaf.RatingIntensities.Count > 0)
            {
                ShowRatingAssignments = true;
                var available = new ObservableCollection<IntensityRowViewModel>(
                    leaf.RatingIntensities.Select(static ri => new IntensityRowViewModel(ri.Id, ri.Name, ri.Description)));

                evaluator.AlternativeRatings.TryGetValue(leaf.Id, out var existingMap);
                foreach (var alt in _project.Alternatives)
                {
                    IntensityRowViewModel? selected = null;
                    if (existingMap is not null && existingMap.TryGetValue(alt.Id, out var intensityId))
                    {
                        selected = available.FirstOrDefault(i => i.Id == intensityId);
                    }

                    RatingAssignmentRows.Add(new AlternativeRatingRowViewModel(
                        alt.Id,
                        alt.Name,
                        available,
                        selected,
                        (altId, chosenIntensityId) => AssignAlternativeRating(leaf.Id, altId, chosenIntensityId)));
                }
            }
        }
    }

    private void RefreshSensitivityView(bool resetSliderToBaseline)
    {
        SensitivityCrossovers.Clear();
        _activeSensitivity = null;

        if (SelectedSensitivityCriterion is null || _project.Alternatives.Count < 2 ||
            !_evaluationResult.Criteria.Any(c => c.CriterionId == SelectedSensitivityCriterion.Id))
        {
            SensitivityBaselineWeightText = "—";
            HasNoSensitivityCrossovers = true;
            ChartsInvalidated?.Invoke(this, EventArgs.Empty);
            return;
        }

        _activeSensitivity = _sensitivityAnalyzer.Analyze(_project, _evaluationResult, SelectedSensitivityCriterion.Id, steps: 60);
        SensitivityBaselineWeightText = Loc.FormatPercent(_activeSensitivity.BaselineLocalWeight);

        if (resetSliderToBaseline)
        {
            SensitivitySliderWeight = _activeSensitivity.BaselineLocalWeight;
        }

        var altNames = _project.Alternatives.ToDictionary(static a => a.Id, static a => a.Name);
        foreach (var rev in _activeSensitivity.RankReversalPoints)
        {
            var text = Loc.Format(
                StringKeys.SensitivityCrossoverFormat,
                altNames.GetValueOrDefault(rev.AlternativeAId, rev.AlternativeAId.ToString("D")),
                altNames.GetValueOrDefault(rev.AlternativeBId, rev.AlternativeBId.ToString("D")),
                Loc.FormatPercent(rev.CriterionWeight),
                Loc.FormatPercent(rev.SharedScore));
            SensitivityCrossovers.Add(new SensitivityCrossoverItemViewModel(text));
        }

        HasNoSensitivityCrossovers = SensitivityCrossovers.Count == 0;
        ChartsInvalidated?.Invoke(this, EventArgs.Empty);
    }

    private void SetActiveMatrixComparison(int row, int col, double ratio)
    {
        var evaluator = GetActiveEvaluatorProfile();
        var target = SelectedMatrixTarget;
        if (evaluator is null || target is null)
        {
            return;
        }

        var itemIds = GetItemIdsForMatrix(target.Key);
        var updated = GetOrCreateEvaluatorMatrix(evaluator, target.Key, itemIds).Clone();
        RecordEdit();
        updated.SetComparison(row, col, ratio);
        StoreEvaluatorMatrix(evaluator, target.Key, updated);
        RecomputeAndRefresh(selectEvaluatorId: evaluator.Id, selectMatrixKey: target.Key);
    }

    private void CommitMatrixCellText(int row, int col, string rawText)
    {
        if (TryParsePositiveRatio(rawText, out var ratio))
        {
            SetActiveMatrixComparison(row, col, ratio);
        }
        else
        {
            RefreshActiveMatrixView();
        }
    }

    private void AssignAlternativeRating(Guid leafCriterionId, Guid alternativeId, Guid? intensityId)
    {
        var evaluator = GetActiveEvaluatorProfile();
        if (evaluator is null)
        {
            return;
        }

        RecordEdit();
        if (!evaluator.AlternativeRatings.TryGetValue(leafCriterionId, out var map))
        {
            map = [];
            evaluator.AlternativeRatings[leafCriterionId] = map;
        }

        if (intensityId.HasValue)
        {
            map[alternativeId] = intensityId.Value;
        }
        else
        {
            map.Remove(alternativeId);
        }

        RecomputeAndRefresh(selectEvaluatorId: evaluator.Id, selectMatrixKey: SelectedMatrixTarget?.Key);
    }

    private EvaluatorProfile? GetActiveEvaluatorProfile()
    {
        if (SelectedEvaluator is not null)
        {
            var match = _project.Evaluators.FirstOrDefault(e => e.Id == SelectedEvaluator.Id);
            if (match is not null)
            {
                return match;
            }
        }

        return _project.Evaluators.FirstOrDefault();
    }

    private Guid[] GetItemIdsForMatrix(MatrixKey key)
    {
        if (key.Scope == MatrixScope.Criteria)
        {
            if (key.OwnerId == Guid.Empty)
            {
                return _project.Criteria.Select(static c => c.Id).ToArray();
            }

            var parent = FindCriterionNode(_project.Criteria, key.OwnerId);
            return parent is not null ? parent.Children.Select(static c => c.Id).ToArray() : [];
        }

        if (key.Scope == MatrixScope.RatingIntensities)
        {
            var leaf = FindCriterionNode(_project.Criteria, key.OwnerId);
            return leaf is not null ? leaf.RatingIntensities.Select(static r => r.Id).ToArray() : [];
        }

        return _project.Alternatives.Select(static a => a.Id).ToArray();
    }

    private string[] GetItemLabelsForMatrix(MatrixKey key)
    {
        if (key.Scope == MatrixScope.Criteria)
        {
            if (key.OwnerId == Guid.Empty)
            {
                return _project.Criteria.Select(static c => c.Name).ToArray();
            }

            var parent = FindCriterionNode(_project.Criteria, key.OwnerId);
            return parent is not null ? parent.Children.Select(static c => c.Name).ToArray() : [];
        }

        if (key.Scope == MatrixScope.RatingIntensities)
        {
            var leaf = FindCriterionNode(_project.Criteria, key.OwnerId);
            return leaf is not null ? leaf.RatingIntensities.Select(static r => r.Name).ToArray() : [];
        }

        return _project.Alternatives.Select(static a => a.Name).ToArray();
    }

    private static PairwiseMatrix GetOrCreateEvaluatorMatrix(EvaluatorProfile evaluator, MatrixKey key, Guid[] expectedIds)
    {
        var dict = GetMatrixDictionary(evaluator, key.Scope);
        if (dict.TryGetValue(key.OwnerId, out var existing) &&
            existing.Order == expectedIds.Length &&
            expectedIds.SequenceEqual(existing.ItemIds))
        {
            return existing;
        }

        return PairwiseMatrix.CreateIdentity(expectedIds);
    }

    private static void StoreEvaluatorMatrix(EvaluatorProfile evaluator, MatrixKey key, PairwiseMatrix matrix)
    {
        var dict = GetMatrixDictionary(evaluator, key.Scope);
        dict[key.OwnerId] = matrix;
    }

    private static Dictionary<Guid, PairwiseMatrix> GetMatrixDictionary(EvaluatorProfile evaluator, MatrixScope scope) =>
        scope switch
        {
            MatrixScope.Criteria => evaluator.CriteriaMatrices,
            MatrixScope.Alternatives => evaluator.AlternativeMatrices,
            MatrixScope.RatingIntensities => evaluator.RatingIntensityMatrices,
            _ => evaluator.CriteriaMatrices,
        };

    private static CriterionNode? FindCriterionNode(IEnumerable<CriterionNode> nodes, Guid id)
    {
        foreach (var node in nodes)
        {
            if (node.Id == id)
            {
                return node;
            }

            var found = FindCriterionNode(node.Children, id);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private static bool RemoveCriterionNode(List<CriterionNode> nodes, Guid id)
    {
        var removed = nodes.RemoveAll(n => n.Id == id);
        if (removed > 0)
        {
            return true;
        }

        foreach (var node in nodes)
        {
            if (RemoveCriterionNode(node.Children, id))
            {
                return true;
            }
        }

        return false;
    }

    private void RecordEdit()
    {
        _undoRedo.RecordState(_project);
        IsDirty = true;
        SyncUndoRedoFlags();
    }

    private void SyncUndoRedoFlags()
    {
        CanUndo = _undoRedo.CanUndo;
        CanRedo = _undoRedo.CanRedo;
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        IsStatusError = isError;
    }

    private static string FormatRatioCompact(double value)
    {
        if (Math.Abs(value - 1.0) < 1e-6)
        {
            return "1";
        }

        if (value > 1.0)
        {
            var rounded = Math.Round(value);
            return Math.Abs(value - rounded) < 1e-4
                ? rounded.ToString("0", CultureInfo.InvariantCulture)
                : value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        var inv = 1.0 / value;
        var invRounded = Math.Round(inv);
        return Math.Abs(inv - invRounded) < 1e-4
            ? $"1/{invRounded.ToString("0", CultureInfo.InvariantCulture)}"
            : value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static bool TryParsePositiveRatio(string input, out double ratio)
    {
        ratio = 1.0;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var trimmed = input.Trim();
        var slashIndex = trimmed.IndexOf('/');
        if (slashIndex > 0 && slashIndex < trimmed.Length - 1)
        {
            if (double.TryParse(trimmed[..slashIndex].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var num) &&
                double.TryParse(trimmed[(slashIndex + 1)..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var den) &&
                num > 0.0 && den > 0.0 && double.IsFinite(num / den))
            {
                ratio = num / den;
                return true;
            }

            return false;
        }

        if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) &&
            double.IsFinite(parsed) && parsed > 0.0)
        {
            ratio = parsed;
            return true;
        }

        return false;
    }

    private static string SanitizeFileName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "ahp-study";
        }

        var invalid = Path.GetInvalidFileNameChars();
        var chars = name.Trim().Select(c => invalid.Contains(c) ? '_' : c).ToArray();
        var cleaned = new string(chars).Replace(' ', '-');
        return string.IsNullOrWhiteSpace(cleaned) ? "ahp-study" : cleaned;
    }

    private sealed class NullDialogService : IWorkbenchDialogService
    {
        public Task<Stream?> OpenProjectFileAsync(CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);
        public Task<Stream?> SaveProjectFileAsync(string suggestedFileName, CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);
        public Task<Stream?> OpenEvaluatorPackageAsync(CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);
        public Task<Stream?> SaveEvaluatorPackageAsync(string suggestedFileName, CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);
        public Task<Stream?> SaveExportFileAsync(string suggestedFileName, string extension, string formatName, CancellationToken cancellationToken = default) => Task.FromResult<Stream?>(null);
    }
}
