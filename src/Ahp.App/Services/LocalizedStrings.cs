// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using Ahp.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Ahp.App.Services;

/// <summary>
/// Observable localization bridge wrapping <see cref="ILocalizationService"/> so compiled Avalonia bindings
/// refresh instantaneously when the active UI language changes.
/// </summary>
public sealed class LocalizedStrings : ObservableObject
{
    private readonly ILocalizationService _service;
    private CultureInfo _currentCulture = CultureInfo.GetCultureInfo(SupportedCultures.DefaultCultureCode);

    /// <summary>
    /// Initializes a new instance of the <see cref="LocalizedStrings"/> class.
    /// </summary>
    /// <param name="service">Underlying explicit-culture localization service.</param>
    public LocalizedStrings(ILocalizationService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    /// <summary>
    /// Raised immediately after <see cref="CurrentCulture"/> changes.
    /// </summary>
    public event EventHandler<CultureInfo>? CultureChanged;

    /// <summary>
    /// Gets the active UI culture.
    /// </summary>
    public CultureInfo CurrentCulture => _currentCulture;

    /// <summary>
    /// Gets the active UI BCP-47 culture code.
    /// </summary>
    public string CurrentCultureCode => _currentCulture.Name;

    /// <summary>
    /// Switches the active UI language and notifies all bound controls to refresh immediately.
    /// </summary>
    /// <param name="cultureCode">Target BCP-47 culture code from <see cref="SupportedCultures.Codes"/>.</param>
    public void SetCulture(string cultureCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cultureCode);

        var next = CultureInfo.GetCultureInfo(cultureCode);
        if (string.Equals(_currentCulture.Name, next.Name, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _currentCulture = next;
        OnPropertyChanged(string.Empty);
        CultureChanged?.Invoke(this, next);
    }

    /// <summary>Gets a localized string for the specified resource key using the active UI culture.</summary>
    /// <param name="key">Resource key from <see cref="StringKeys"/>.</param>
    /// <returns>The localized string.</returns>
    public string Get(string key) => _service.Get(key, _currentCulture);

    /// <summary>Gets and formats a localized string template using the active UI culture.</summary>
    /// <param name="key">Resource key from <see cref="StringKeys"/>.</param>
    /// <param name="args">Format arguments.</param>
    /// <returns>The formatted localized string.</returns>
    public string Format(string key, params object[] args) => _service.Format(key, _currentCulture, args);

    /// <summary>Formats a floating-point value using the active UI culture.</summary>
    /// <param name="value">Numeric value.</param>
    /// <param name="decimals">Decimal places.</param>
    /// <returns>Formatted numeric string.</returns>
    public string FormatNumber(double value, int decimals = 4) => _service.FormatNumber(value, _currentCulture, decimals);

    /// <summary>Formats a fractional ratio as a percentage using the active UI culture.</summary>
    /// <param name="value">Ratio value (<c>1.0</c> = 100%).</param>
    /// <param name="decimals">Decimal places.</param>
    /// <returns>Formatted percentage string.</returns>
    public string FormatPercent(double value, int decimals = 2) => _service.FormatPercent(value, _currentCulture, decimals);

    /// <summary>Gets the localized verbal label for a Saaty intensity from 1 to 9.</summary>
    /// <param name="intensity">Integer intensity between 1 and 9.</param>
    /// <returns>Localized verbal label.</returns>
    public string GetSaatyScaleLabel(int intensity) => _service.GetSaatyScaleLabel(intensity, _currentCulture);

    /// <summary>Gets the localized application title.</summary>
    public string AppTitle => Get(StringKeys.AppTitle);
    /// <summary>Gets the localized application subtitle.</summary>
    public string AppSubtitle => Get(StringKeys.AppSubtitle);
    /// <summary>Gets the localized Hierarchy nav label.</summary>
    public string NavHierarchy => Get(StringKeys.NavHierarchy);
    /// <summary>Gets the localized Evaluators nav label.</summary>
    public string NavEvaluators => Get(StringKeys.NavEvaluators);
    /// <summary>Gets the localized Comparisons nav label.</summary>
    public string NavComparisons => Get(StringKeys.NavComparisons);
    /// <summary>Gets the localized Results nav label.</summary>
    public string NavResults => Get(StringKeys.NavResults);
    /// <summary>Gets the localized Sensitivity nav label.</summary>
    public string NavSensitivity => Get(StringKeys.NavSensitivity);

    /// <summary>Gets the localized New action label.</summary>
    public string ActionNew => Get(StringKeys.ActionNew);
    /// <summary>Gets the localized Open action label.</summary>
    public string ActionOpen => Get(StringKeys.ActionOpen);
    /// <summary>Gets the localized Save action label.</summary>
    public string ActionSave => Get(StringKeys.ActionSave);
    /// <summary>Gets the localized Undo action label.</summary>
    public string ActionUndo => Get(StringKeys.ActionUndo);
    /// <summary>Gets the localized Redo action label.</summary>
    public string ActionRedo => Get(StringKeys.ActionRedo);
    /// <summary>Gets the localized Export action label.</summary>
    public string ActionExport => Get(StringKeys.ActionExport);
    /// <summary>Gets the localized Add action label.</summary>
    public string ActionAdd => Get(StringKeys.ActionAdd);
    /// <summary>Gets the localized Remove action label.</summary>
    public string ActionRemove => Get(StringKeys.ActionRemove);
    /// <summary>Gets the localized Reset action label.</summary>
    public string ActionReset => Get(StringKeys.ActionReset);
    /// <summary>Gets the localized Import Evaluator action label.</summary>
    public string ActionImportEvaluator => Get(StringKeys.ActionImportEvaluator);
    /// <summary>Gets the localized Export Evaluator action label.</summary>
    public string ActionExportEvaluator => Get(StringKeys.ActionExportEvaluator);
    /// <summary>Gets the localized Apply action label.</summary>
    public string ActionApply => Get(StringKeys.ActionApply);

    /// <summary>Gets the localized Theme label.</summary>
    public string ThemeLabel => Get(StringKeys.ThemeLabel);
    /// <summary>Gets the localized Language label.</summary>
    public string LanguageLabel => Get(StringKeys.LanguageLabel);
    /// <summary>Gets the localized Export Language label.</summary>
    public string ExportLanguageLabel => Get(StringKeys.ExportLanguageLabel);

    /// <summary>Gets the localized Evaluation Mode label.</summary>
    public string ModeLabel => Get(StringKeys.ModeLabel);
    /// <summary>Gets the localized Prioritization Method label.</summary>
    public string MethodLabel => Get(StringKeys.MethodLabel);
    /// <summary>Gets the localized Synthesis Mode label.</summary>
    public string SynthesisLabel => Get(StringKeys.SynthesisLabel);
    /// <summary>Gets the localized Group Aggregation Method label.</summary>
    public string GroupMethodLabel => Get(StringKeys.GroupMethodLabel);
    /// <summary>Gets the localized Consistency Threshold label.</summary>
    public string ConsistencyThresholdLabel => Get(StringKeys.ConsistencyThresholdLabel);

    /// <summary>Gets the localized Project Title label.</summary>
    public string ProjectTitleLabel => Get(StringKeys.ProjectTitleLabel);
    /// <summary>Gets the localized Project Description label.</summary>
    public string ProjectDescriptionLabel => Get(StringKeys.ProjectDescriptionLabel);
    /// <summary>Gets the localized Goal label.</summary>
    public string GoalLabel => Get(StringKeys.GoalLabel);
    /// <summary>Gets the localized Criteria label.</summary>
    public string CriteriaLabel => Get(StringKeys.CriteriaLabel);
    /// <summary>Gets the localized Sub-Criteria label.</summary>
    public string SubCriteriaLabel => Get(StringKeys.SubCriteriaLabel);
    /// <summary>Gets the localized Alternatives label.</summary>
    public string AlternativesLabel => Get(StringKeys.AlternativesLabel);
    /// <summary>Gets the localized Intensities label.</summary>
    public string IntensitiesLabel => Get(StringKeys.IntensitiesLabel);
    /// <summary>Gets the localized Add Criterion button label.</summary>
    public string AddCriterion => Get(StringKeys.AddCriterion);
    /// <summary>Gets the localized Add Sub-Criterion button label.</summary>
    public string AddSubCriterion => Get(StringKeys.AddSubCriterion);
    /// <summary>Gets the localized Add Alternative button label.</summary>
    public string AddAlternative => Get(StringKeys.AddAlternative);
    /// <summary>Gets the localized Add Intensity button label.</summary>
    public string AddIntensity => Get(StringKeys.AddIntensity);

    /// <summary>Gets the localized Evaluators label.</summary>
    public string EvaluatorsLabel => Get(StringKeys.EvaluatorsLabel);
    /// <summary>Gets the localized Active Evaluator label.</summary>
    public string ActiveEvaluatorLabel => Get(StringKeys.ActiveEvaluatorLabel);
    /// <summary>Gets the localized Evaluator Name label.</summary>
    public string EvaluatorNameLabel => Get(StringKeys.EvaluatorNameLabel);
    /// <summary>Gets the localized Evaluator Role label.</summary>
    public string EvaluatorRoleLabel => Get(StringKeys.EvaluatorRoleLabel);
    /// <summary>Gets the localized Evaluator Weight label.</summary>
    public string EvaluatorWeightLabel => Get(StringKeys.EvaluatorWeightLabel);
    /// <summary>Gets the localized Group Consensus label.</summary>
    public string GroupConsensusLabel => Get(StringKeys.GroupConsensusLabel);
    /// <summary>Gets the localized Add Evaluator button label.</summary>
    public string AddEvaluator => Get(StringKeys.AddEvaluator);

    /// <summary>Gets the localized Slider View toggle label.</summary>
    public string ComparisonViewSlider => Get(StringKeys.ComparisonViewSlider);
    /// <summary>Gets the localized Matrix View toggle label.</summary>
    public string ComparisonViewMatrix => Get(StringKeys.ComparisonViewMatrix);
    /// <summary>Gets the localized Assign Rating prompt.</summary>
    public string AssignRatingPrompt => Get(StringKeys.AssignRatingPrompt);

    /// <summary>Gets the localized LambdaMax label.</summary>
    public string LambdaMaxLabel => Get(StringKeys.LambdaMaxLabel);
    /// <summary>Gets the localized Consistency Index label.</summary>
    public string ConsistencyIndexLabel => Get(StringKeys.ConsistencyIndexLabel);
    /// <summary>Gets the localized Random Index label.</summary>
    public string RandomIndexLabel => Get(StringKeys.RandomIndexLabel);
    /// <summary>Gets the localized Consistency Ratio label.</summary>
    public string ConsistencyRatioLabel => Get(StringKeys.ConsistencyRatioLabel);
    /// <summary>Gets the localized Consistent status label.</summary>
    public string StatusConsistent => Get(StringKeys.StatusConsistent);
    /// <summary>Gets the localized Inconsistent status label.</summary>
    public string StatusInconsistent => Get(StringKeys.StatusInconsistent);
    /// <summary>Gets the localized Inconsistency Advisor title.</summary>
    public string InconsistencyAdvisorTitle => Get(StringKeys.InconsistencyAdvisorTitle);

    /// <summary>Gets the localized Rank column header.</summary>
    public string RankColumn => Get(StringKeys.RankColumn);
    /// <summary>Gets the localized Alternative column header.</summary>
    public string AlternativeColumn => Get(StringKeys.AlternativeColumn);
    /// <summary>Gets the localized Global Score column header.</summary>
    public string GlobalScoreColumn => Get(StringKeys.GlobalScoreColumn);
    /// <summary>Gets the localized Idealized Score column header.</summary>
    public string IdealizedScoreColumn => Get(StringKeys.IdealizedScoreColumn);
    /// <summary>Gets the localized Local Weight column header.</summary>
    public string LocalWeightColumn => Get(StringKeys.LocalWeightColumn);
    /// <summary>Gets the localized Global Weight column header.</summary>
    public string GlobalWeightColumn => Get(StringKeys.GlobalWeightColumn);
    /// <summary>Gets the localized Criterion column header.</summary>
    public string CriterionColumn => Get(StringKeys.CriterionColumn);
    /// <summary>Gets the localized Criteria Contributions heading.</summary>
    public string CriteriaContributionsTitle => Get(StringKeys.CriteriaContributionsTitle);

    /// <summary>Gets the localized Sensitivity Target Criterion label.</summary>
    public string SensitivityTargetCriterionLabel => Get(StringKeys.SensitivityTargetCriterionLabel);
    /// <summary>Gets the localized Sensitivity Weight label.</summary>
    public string SensitivityWeightLabel => Get(StringKeys.SensitivityWeightLabel);
    /// <summary>Gets the localized Sensitivity Crossovers heading.</summary>
    public string SensitivityCrossoversTitle => Get(StringKeys.SensitivityCrossoversTitle);
    /// <summary>Gets the localized No Crossovers message.</summary>
    public string SensitivityNoCrossovers => Get(StringKeys.SensitivityNoCrossovers);
}
