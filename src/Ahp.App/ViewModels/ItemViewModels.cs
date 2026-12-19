// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Collections.ObjectModel;
using Ahp.Core.Models;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Ahp.App.ViewModels;

/// <summary>
/// Display row representing one criterion or sub-criterion node in the hierarchy tree or results table.
/// </summary>
/// <param name="Id">Unique criterion identifier.</param>
/// <param name="ParentId">Parent criterion ID, or <see langword="null"/> for top-level criteria.</param>
/// <param name="Name">Criterion display name.</param>
/// <param name="Description">Criterion description.</param>
/// <param name="Depth">Zero-based tree depth.</param>
/// <param name="IsLeaf"><see langword="true"/> if this criterion has no child sub-criteria.</param>
/// <param name="LocalWeightText">Formatted local weight text.</param>
/// <param name="GlobalWeightText">Formatted global weight text.</param>
/// <param name="ConsistencyText">Formatted CR text or dash.</param>
/// <param name="RatingIntensityCount">Number of rating intensities defined on this criterion.</param>
public sealed record CriterionRowViewModel(
    Guid Id,
    Guid? ParentId,
    string Name,
    string Description,
    int Depth,
    bool IsLeaf,
    string LocalWeightText,
    string GlobalWeightText,
    string ConsistencyText,
    int RatingIntensityCount)
{
    /// <summary>
    /// Gets the visual left-indentation margin reflecting <see cref="Depth"/> in the tree.
    /// </summary>
    public Thickness IndentMargin => new(Depth * 18, 0, 0, 0);
}

/// <summary>
/// Display row representing one candidate alternative in the Hierarchy view.
/// </summary>
/// <param name="Id">Unique alternative identifier.</param>
/// <param name="Name">Alternative display name.</param>
/// <param name="Description">Optional description.</param>
public sealed record AlternativeRowViewModel(Guid Id, string Name, string Description);

/// <summary>
/// Display row representing one rating intensity level in <see cref="EvaluationMode.Ratings"/> mode.
/// </summary>
/// <param name="Id">Unique intensity identifier.</param>
/// <param name="Name">Intensity display name.</param>
/// <param name="Description">Optional description.</param>
public sealed record IntensityRowViewModel(Guid Id, string Name, string Description);

/// <summary>
/// Display row summarizing one evaluator profile in the Evaluators view.
/// </summary>
/// <param name="Id">Unique evaluator identifier.</param>
/// <param name="Name">Evaluator display name.</param>
/// <param name="RoleOrNote">Evaluator role or note.</param>
/// <param name="Weight">Raw positive voting weight.</param>
/// <param name="NormalizedWeightText">Formatted normalized weight percentage.</param>
/// <param name="MaxCrText">Formatted highest Consistency Ratio.</param>
/// <param name="IsConsistent"><see langword="true"/> if all matrices for this evaluator are consistent.</param>
public sealed record EvaluatorRowViewModel(
    Guid Id,
    string Name,
    string RoleOrNote,
    double Weight,
    string NormalizedWeightText,
    string MaxCrText,
    bool IsConsistent);

/// <summary>
/// Display row summarizing one ranked alternative in the Results view.
/// </summary>
/// <param name="Rank">One-based competition rank.</param>
/// <param name="AlternativeId">Alternative identifier.</param>
/// <param name="Name">Alternative display name.</param>
/// <param name="GlobalScore">Numeric global score.</param>
/// <param name="GlobalScoreText">Formatted global score percentage.</param>
/// <param name="IdealizedScoreText">Formatted idealized score.</param>
public sealed record RankedAlternativeRowViewModel(
    int Rank,
    Guid AlternativeId,
    string Name,
    double GlobalScore,
    string GlobalScoreText,
    string IdealizedScoreText);

/// <summary>
/// Interactive pairwise comparison slider row spanning <c>-8</c> (left favored 9:1) through <c>0</c> (equal)
/// to <c>+8</c> (right favored 9:1).
/// </summary>
public sealed partial class PairwiseSliderRowViewModel : ObservableObject
{
    private readonly Action<int, int, double> _onValueChanged;
    private bool _suppressCallback;

    /// <summary>
    /// Initializes a new instance of the <see cref="PairwiseSliderRowViewModel"/> class.
    /// </summary>
    /// <param name="rowIndex">Matrix row index (left item).</param>
    /// <param name="colIndex">Matrix column index (right item).</param>
    /// <param name="leftName">Display name of the left item.</param>
    /// <param name="rightName">Display name of the right item.</param>
    /// <param name="sliderPosition">Initial slider position in <c>[-8, +8]</c>.</param>
    /// <param name="ratioText">Formatted ratio badge text.</param>
    /// <param name="verbalScaleText">Localized verbal Saaty scale label.</param>
    /// <param name="onValueChanged">Callback invoked with <c>(row, col, ratio)</c> when the user moves the slider.</param>
    public PairwiseSliderRowViewModel(
        int rowIndex,
        int colIndex,
        string leftName,
        string rightName,
        int sliderPosition,
        string ratioText,
        string verbalScaleText,
        Action<int, int, double> onValueChanged)
    {
        RowIndex = rowIndex;
        ColIndex = colIndex;
        LeftName = leftName;
        RightName = rightName;
        _suppressCallback = true;
        _sliderPosition = sliderPosition;
        _ratioText = ratioText;
        _verbalScaleText = verbalScaleText;
        _suppressCallback = false;
        _onValueChanged = onValueChanged;
    }

    /// <summary>Gets the matrix row index (left item).</summary>
    public int RowIndex { get; }

    /// <summary>Gets the matrix column index (right item).</summary>
    public int ColIndex { get; }

    /// <summary>Gets the left item display name.</summary>
    public string LeftName { get; }

    /// <summary>Gets the right item display name.</summary>
    public string RightName { get; }

    /// <summary>Backing field for slider position in <c>[-8, 8]</c>.</summary>
    [ObservableProperty]
    private int _sliderPosition;

    /// <summary>Backing field for formatted comparison ratio text.</summary>
    [ObservableProperty]
    private string _ratioText;

    /// <summary>Backing field for localized Saaty verbal scale description.</summary>
    [ObservableProperty]
    private string _verbalScaleText;

    /// <summary>
    /// Converts a slider position in <c>[-8, 8]</c> to a reciprocal pairwise ratio (<c>a[row, col]</c>).
    /// Negative values favor the left item (<c>2..9</c>); positive values favor the right item (<c>1/2..1/9</c>).
    /// </summary>
    /// <param name="position">Integer slider position from -8 to +8.</param>
    /// <returns>Positive pairwise ratio.</returns>
    public static double SliderPositionToRatio(int position)
    {
        var clamped = Math.Clamp(position, -8, 8);
        if (clamped == 0)
        {
            return 1.0;
        }

        return clamped < 0 ? 1.0 - clamped : 1.0 / (1.0 + clamped);
    }

    /// <summary>
    /// Converts a positive reciprocal ratio (<c>a[row, col]</c>) to the nearest integer slider position in <c>[-8, 8]</c>.
    /// </summary>
    /// <param name="ratio">Positive pairwise comparison ratio.</param>
    /// <returns>Nearest integer slider position in <c>[-8, 8]</c>.</returns>
    public static int RatioToSliderPosition(double ratio)
    {
        if (ratio >= 1.0)
        {
            return -Math.Clamp((int)Math.Round(ratio) - 1, 0, 8);
        }

        return Math.Clamp((int)Math.Round(1.0 / ratio) - 1, 0, 8);
    }

    partial void OnSliderPositionChanged(int value)
    {
        if (_suppressCallback)
        {
            return;
        }

        _onValueChanged(RowIndex, ColIndex, SliderPositionToRatio(value));
    }
}

/// <summary>
/// Single cell inside the editable <c>n × n</c> pairwise comparison matrix grid view.
/// </summary>
public sealed partial class MatrixCellViewModel : ObservableObject
{
    private readonly Action<int, int, string> _onCommit;
    private bool _suppressCommit;

    /// <summary>
    /// Initializes a new instance of the <see cref="MatrixCellViewModel"/> class.
    /// </summary>
    /// <param name="rowIndex">Matrix row index.</param>
    /// <param name="colIndex">Matrix column index.</param>
    /// <param name="isEditable"><see langword="true"/> for upper-triangle cells; <see langword="false"/> for diagonal/lower reciprocal cells.</param>
    /// <param name="text">Formatted initial cell value.</param>
    /// <param name="onCommit">Callback invoked when the user edits an upper-triangle cell.</param>
    public MatrixCellViewModel(int rowIndex, int colIndex, bool isEditable, string text, Action<int, int, string> onCommit)
    {
        RowIndex = rowIndex;
        ColIndex = colIndex;
        IsEditable = isEditable;
        _suppressCommit = true;
        _text = text;
        _suppressCommit = false;
        _onCommit = onCommit;
    }

    /// <summary>Gets the matrix row index.</summary>
    public int RowIndex { get; }

    /// <summary>Gets the matrix column index.</summary>
    public int ColIndex { get; }

    /// <summary>Gets a value indicating whether this cell can be edited directly.</summary>
    public bool IsEditable { get; }

    /// <summary>Gets a value indicating whether this cell is read-only (diagonal or lower reciprocal).</summary>
    public bool IsReadOnly => !IsEditable;

    /// <summary>Backing field for cell text representation.</summary>
    [ObservableProperty]
    private string _text;

    /// <summary>
    /// Commits the current text value to the backing matrix callback.
    /// </summary>
    public void Commit()
    {
        if (IsEditable && !_suppressCommit)
        {
            _onCommit(RowIndex, ColIndex, Text);
        }
    }
}

/// <summary>
/// Row model for the <c>n × n</c> pairwise comparison matrix grid view.
/// </summary>
/// <param name="Header">Row item label.</param>
/// <param name="Cells">Ordered cells across columns.</param>
/// <param name="WeightText">Derived priority weight formatted as a percentage.</param>
public sealed record MatrixGridRowViewModel(
    string Header,
    IReadOnlyList<MatrixCellViewModel> Cells,
    string WeightText);

/// <summary>
/// Actionable inconsistency advisor item allowing one-click application of the implied consistent ratio.
/// </summary>
/// <param name="RowIndex">Matrix row index.</param>
/// <param name="ColumnIndex">Matrix column index.</param>
/// <param name="Description">Localized diagnostic message.</param>
/// <param name="IdealValue">Ideal consistent ratio <c>w[i] / w[j]</c>.</param>
public sealed record InconsistencyItemViewModel(
    int RowIndex,
    int ColumnIndex,
    string Description,
    double IdealValue);

/// <summary>
/// Row model assigning one rating intensity to an alternative in <see cref="EvaluationMode.Ratings"/> mode.
/// </summary>
public sealed partial class AlternativeRatingRowViewModel : ObservableObject
{
    private readonly Action<Guid, Guid?> _onSelectionChanged;
    private bool _suppressCallback;

    /// <summary>
    /// Initializes a new instance of the <see cref="AlternativeRatingRowViewModel"/> class.
    /// </summary>
    /// <param name="alternativeId">Alternative identifier.</param>
    /// <param name="alternativeName">Alternative display name.</param>
    /// <param name="availableIntensities">Ordered rating intensities defined for the selected leaf criterion.</param>
    /// <param name="selectedIntensity">Currently assigned intensity, or <see langword="null"/>.</param>
    /// <param name="onSelectionChanged">Callback invoked when the selected intensity changes.</param>
    public AlternativeRatingRowViewModel(
        Guid alternativeId,
        string alternativeName,
        ObservableCollection<IntensityRowViewModel> availableIntensities,
        IntensityRowViewModel? selectedIntensity,
        Action<Guid, Guid?> onSelectionChanged)
    {
        AlternativeId = alternativeId;
        AlternativeName = alternativeName;
        AvailableIntensities = availableIntensities;
        _suppressCallback = true;
        _selectedIntensity = selectedIntensity;
        _suppressCallback = false;
        _onSelectionChanged = onSelectionChanged;
    }

    /// <summary>Gets the alternative identifier.</summary>
    public Guid AlternativeId { get; }

    /// <summary>Gets the alternative display name.</summary>
    public string AlternativeName { get; }

    /// <summary>Gets the ordered intensity options for the active leaf criterion.</summary>
    public ObservableCollection<IntensityRowViewModel> AvailableIntensities { get; }

    /// <summary>Backing field for the assigned intensity.</summary>
    [ObservableProperty]
    private IntensityRowViewModel? _selectedIntensity;

    partial void OnSelectedIntensityChanged(IntensityRowViewModel? value)
    {
        if (_suppressCallback)
        {
            return;
        }

        _onSelectionChanged(AlternativeId, value?.Id);
    }
}

/// <summary>
/// Display row summarizing one analytical rank-reversal crossover point.
/// </summary>
/// <param name="Summary">Localized crossover description text.</param>
public sealed record SensitivityCrossoverItemViewModel(string Summary);

/// <summary>
/// Display row representing a non-fatal validation warning or error banner.
/// </summary>
/// <param name="Message">Diagnostic text.</param>
/// <param name="IsError"><see langword="true"/> for errors; <see langword="false"/> for warnings.</param>
public sealed record ValidationBannerViewModel(string Message, bool IsError);
