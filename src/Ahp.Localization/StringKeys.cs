// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Localization;

/// <summary>
/// Strongly typed catalog of all localization resource keys defined in <c>Strings.resx</c> and its 14 satellite locales.
/// </summary>
public static class StringKeys
{
    // App & Navigation
    /// <summary>Application title.</summary>
    public const string AppTitle = "AppTitle";
    /// <summary>Application subtitle.</summary>
    public const string AppSubtitle = "AppSubtitle";
    /// <summary>Navigation label for hierarchy editor.</summary>
    public const string NavHierarchy = "NavHierarchy";
    /// <summary>Navigation label for evaluators and group settings.</summary>
    public const string NavEvaluators = "NavEvaluators";
    /// <summary>Navigation label for pairwise comparisons and ratings.</summary>
    public const string NavComparisons = "NavComparisons";
    /// <summary>Navigation label for results and synthesis.</summary>
    public const string NavResults = "NavResults";
    /// <summary>Navigation label for sensitivity analysis.</summary>
    public const string NavSensitivity = "NavSensitivity";

    // Toolbar & Actions
    /// <summary>Create new project action.</summary>
    public const string ActionNew = "ActionNew";
    /// <summary>Open project action.</summary>
    public const string ActionOpen = "ActionOpen";
    /// <summary>Save project action.</summary>
    public const string ActionSave = "ActionSave";
    /// <summary>Save project as action.</summary>
    public const string ActionSaveAs = "ActionSaveAs";
    /// <summary>Undo last edit action.</summary>
    public const string ActionUndo = "ActionUndo";
    /// <summary>Redo undone edit action.</summary>
    public const string ActionRedo = "ActionRedo";
    /// <summary>Export report action.</summary>
    public const string ActionExport = "ActionExport";
    /// <summary>Generic add item action.</summary>
    public const string ActionAdd = "ActionAdd";
    /// <summary>Generic remove item action.</summary>
    public const string ActionRemove = "ActionRemove";
    /// <summary>Reset matrix or values action.</summary>
    public const string ActionReset = "ActionReset";
    /// <summary>Import evaluator package action.</summary>
    public const string ActionImportEvaluator = "ActionImportEvaluator";
    /// <summary>Export evaluator package action.</summary>
    public const string ActionExportEvaluator = "ActionExportEvaluator";
    /// <summary>Apply action.</summary>
    public const string ActionApply = "ActionApply";
    /// <summary>Cancel action.</summary>
    public const string ActionCancel = "ActionCancel";
    /// <summary>Close action.</summary>
    public const string ActionClose = "ActionClose";

    // Theme & Language
    /// <summary>Theme selector label.</summary>
    public const string ThemeLabel = "ThemeLabel";
    /// <summary>System theme option.</summary>
    public const string ThemeSystem = "ThemeSystem";
    /// <summary>Light theme option.</summary>
    public const string ThemeLight = "ThemeLight";
    /// <summary>Dark theme option.</summary>
    public const string ThemeDark = "ThemeDark";
    /// <summary>UI language selector label.</summary>
    public const string LanguageLabel = "LanguageLabel";
    /// <summary>Export report language selector label.</summary>
    public const string ExportLanguageLabel = "ExportLanguageLabel";

    // AHP Modes & Methods
    /// <summary>Evaluation mode label.</summary>
    public const string ModeLabel = "ModeLabel";
    /// <summary>Relative pairwise mode name.</summary>
    public const string ModeRelative = "ModeRelative";
    /// <summary>Absolute Ratings mode name.</summary>
    public const string ModeRatings = "ModeRatings";
    /// <summary>Prioritization method label.</summary>
    public const string MethodLabel = "MethodLabel";
    /// <summary>Principal right eigenvector method name.</summary>
    public const string MethodEigenvector = "MethodEigenvector";
    /// <summary>Row Geometric Mean Method name.</summary>
    public const string MethodRgmm = "MethodRgmm";
    /// <summary>Synthesis mode label.</summary>
    public const string SynthesisLabel = "SynthesisLabel";
    /// <summary>Distributive synthesis mode name.</summary>
    public const string SynthesisDistributive = "SynthesisDistributive";
    /// <summary>Ideal synthesis mode name.</summary>
    public const string SynthesisIdeal = "SynthesisIdeal";
    /// <summary>Group aggregation method label.</summary>
    public const string GroupMethodLabel = "GroupMethodLabel";
    /// <summary>AIJ group aggregation name.</summary>
    public const string GroupMethodAij = "GroupMethodAij";
    /// <summary>AIP geometric group aggregation name.</summary>
    public const string GroupMethodAipGeometric = "GroupMethodAipGeometric";
    /// <summary>AIP arithmetic group aggregation name.</summary>
    public const string GroupMethodAipArithmetic = "GroupMethodAipArithmetic";
    /// <summary>Consistency Ratio threshold label.</summary>
    public const string ConsistencyThresholdLabel = "ConsistencyThresholdLabel";

    // Hierarchy
    /// <summary>Project title field label.</summary>
    public const string ProjectTitleLabel = "ProjectTitleLabel";
    /// <summary>Project description field label.</summary>
    public const string ProjectDescriptionLabel = "ProjectDescriptionLabel";
    /// <summary>Decision goal field label.</summary>
    public const string GoalLabel = "GoalLabel";
    /// <summary>Criteria section label.</summary>
    public const string CriteriaLabel = "CriteriaLabel";
    /// <summary>Sub-criteria section label.</summary>
    public const string SubCriteriaLabel = "SubCriteriaLabel";
    /// <summary>Alternatives section label.</summary>
    public const string AlternativesLabel = "AlternativesLabel";
    /// <summary>Rating intensities section label.</summary>
    public const string IntensitiesLabel = "IntensitiesLabel";
    /// <summary>Add criterion button label.</summary>
    public const string AddCriterion = "AddCriterion";
    /// <summary>Add sub-criterion button label.</summary>
    public const string AddSubCriterion = "AddSubCriterion";
    /// <summary>Add alternative button label.</summary>
    public const string AddAlternative = "AddAlternative";
    /// <summary>Add rating intensity button label.</summary>
    public const string AddIntensity = "AddIntensity";

    // Evaluators & Group
    /// <summary>Evaluators section label.</summary>
    public const string EvaluatorsLabel = "EvaluatorsLabel";
    /// <summary>Active evaluator selector label.</summary>
    public const string ActiveEvaluatorLabel = "ActiveEvaluatorLabel";
    /// <summary>Evaluator name field label.</summary>
    public const string EvaluatorNameLabel = "EvaluatorNameLabel";
    /// <summary>Evaluator role/note field label.</summary>
    public const string EvaluatorRoleLabel = "EvaluatorRoleLabel";
    /// <summary>Evaluator weight field label.</summary>
    public const string EvaluatorWeightLabel = "EvaluatorWeightLabel";
    /// <summary>Group consensus index label.</summary>
    public const string GroupConsensusLabel = "GroupConsensusLabel";
    /// <summary>Add evaluator button label.</summary>
    public const string AddEvaluator = "AddEvaluator";
    /// <summary>Evaluator import success message.</summary>
    public const string EvaluatorImportSuccess = "EvaluatorImportSuccess";
    /// <summary>Evaluator structure hash mismatch error message.</summary>
    public const string EvaluatorHashMismatch = "EvaluatorHashMismatch";

    // Comparisons & Saaty Scale
    /// <summary>Slider comparison view toggle label.</summary>
    public const string ComparisonViewSlider = "ComparisonViewSlider";
    /// <summary>Matrix comparison view toggle label.</summary>
    public const string ComparisonViewMatrix = "ComparisonViewMatrix";
    /// <summary>Saaty scale intensity 1.</summary>
    public const string SaatyScale1 = "SaatyScale1";
    /// <summary>Saaty scale intensity 2.</summary>
    public const string SaatyScale2 = "SaatyScale2";
    /// <summary>Saaty scale intensity 3.</summary>
    public const string SaatyScale3 = "SaatyScale3";
    /// <summary>Saaty scale intensity 4.</summary>
    public const string SaatyScale4 = "SaatyScale4";
    /// <summary>Saaty scale intensity 5.</summary>
    public const string SaatyScale5 = "SaatyScale5";
    /// <summary>Saaty scale intensity 6.</summary>
    public const string SaatyScale6 = "SaatyScale6";
    /// <summary>Saaty scale intensity 7.</summary>
    public const string SaatyScale7 = "SaatyScale7";
    /// <summary>Saaty scale intensity 8.</summary>
    public const string SaatyScale8 = "SaatyScale8";
    /// <summary>Saaty scale intensity 9.</summary>
    public const string SaatyScale9 = "SaatyScale9";
    /// <summary>Comparison prompt template taking {0} left item and {1} right item.</summary>
    public const string ComparisonPromptFormat = "ComparisonPromptFormat";
    /// <summary>Assign rating intensity prompt.</summary>
    public const string AssignRatingPrompt = "AssignRatingPrompt";

    // Consistency & Diagnostics
    /// <summary>Principal eigenvalue label.</summary>
    public const string LambdaMaxLabel = "LambdaMaxLabel";
    /// <summary>Consistency Index label.</summary>
    public const string ConsistencyIndexLabel = "ConsistencyIndexLabel";
    /// <summary>Random Index label.</summary>
    public const string RandomIndexLabel = "RandomIndexLabel";
    /// <summary>Consistency Ratio label.</summary>
    public const string ConsistencyRatioLabel = "ConsistencyRatioLabel";
    /// <summary>Consistent matrix status label.</summary>
    public const string StatusConsistent = "StatusConsistent";
    /// <summary>Inconsistent matrix status label.</summary>
    public const string StatusInconsistent = "StatusInconsistent";
    /// <summary>Inconsistency advisor panel title.</summary>
    public const string InconsistencyAdvisorTitle = "InconsistencyAdvisorTitle";
    /// <summary>Inconsistency suggestion template taking {0} row, {1} col, {2} current, {3} ideal, {4} deviation.</summary>
    public const string InconsistencySuggestionFormat = "InconsistencySuggestionFormat";
    /// <summary>Warning template when matrix order {0} exceeds RI table limit {1}.</summary>
    public const string WarningMatrixExceedsRiFormat = "WarningMatrixExceedsRiFormat";

    // Results & Sensitivity
    /// <summary>Rank column header.</summary>
    public const string RankColumn = "RankColumn";
    /// <summary>Alternative column header.</summary>
    public const string AlternativeColumn = "AlternativeColumn";
    /// <summary>Global score column header.</summary>
    public const string GlobalScoreColumn = "GlobalScoreColumn";
    /// <summary>Idealized score column header.</summary>
    public const string IdealizedScoreColumn = "IdealizedScoreColumn";
    /// <summary>Local weight column header.</summary>
    public const string LocalWeightColumn = "LocalWeightColumn";
    /// <summary>Global weight column header.</summary>
    public const string GlobalWeightColumn = "GlobalWeightColumn";
    /// <summary>Criterion column header.</summary>
    public const string CriterionColumn = "CriterionColumn";
    /// <summary>Stacked contributions chart title.</summary>
    public const string CriteriaContributionsTitle = "CriteriaContributionsTitle";
    /// <summary>Sensitivity target criterion selector label.</summary>
    public const string SensitivityTargetCriterionLabel = "SensitivityTargetCriterionLabel";
    /// <summary>Sensitivity swept weight label.</summary>
    public const string SensitivityWeightLabel = "SensitivityWeightLabel";
    /// <summary>Sensitivity crossover table title.</summary>
    public const string SensitivityCrossoversTitle = "SensitivityCrossoversTitle";
    /// <summary>Message shown when no rank reversals occur.</summary>
    public const string SensitivityNoCrossovers = "SensitivityNoCrossovers";
    /// <summary>Crossover template taking {0} alt A, {1} alt B, {2} weight, {3} score.</summary>
    public const string SensitivityCrossoverFormat = "SensitivityCrossoverFormat";

    // Exports & Reports
    /// <summary>PDF export format label.</summary>
    public const string ExportFormatPdf = "ExportFormatPdf";
    /// <summary>JSON export format label.</summary>
    public const string ExportFormatJson = "ExportFormatJson";
    /// <summary>CSV export format label.</summary>
    public const string ExportFormatCsv = "ExportFormatCsv";
    /// <summary>Excel export format label.</summary>
    public const string ExportFormatExcel = "ExportFormatExcel";
    /// <summary>Markdown export format label.</summary>
    public const string ExportFormatMarkdown = "ExportFormatMarkdown";
    /// <summary>HTML export format label.</summary>
    public const string ExportFormatHtml = "ExportFormatHtml";
    /// <summary>Report generation timestamp template taking {0}.</summary>
    public const string ReportGeneratedOnFormat = "ReportGeneratedOnFormat";
    /// <summary>Report executive summary heading.</summary>
    public const string ReportSectionSummary = "ReportSectionSummary";
    /// <summary>Report hierarchy heading.</summary>
    public const string ReportSectionHierarchy = "ReportSectionHierarchy";
    /// <summary>Report matrices heading.</summary>
    public const string ReportSectionMatrices = "ReportSectionMatrices";
    /// <summary>Report group evaluators heading.</summary>
    public const string ReportSectionGroup = "ReportSectionGroup";
    /// <summary>Report sensitivity analysis heading.</summary>
    public const string ReportSectionSensitivity = "ReportSectionSensitivity";
    /// <summary>Report diagnostics heading.</summary>
    public const string ReportSectionDiagnostics = "ReportSectionDiagnostics";
    /// <summary>Report legal/attribution footer notice.</summary>
    public const string ReportFooterNotice = "ReportFooterNotice";

    // Validation & File Prompts
    /// <summary>Validation message for missing criteria.</summary>
    public const string ValidationNoCriteria = "ValidationNoCriteria";
    /// <summary>Validation message for missing alternatives.</summary>
    public const string ValidationNoAlternatives = "ValidationNoAlternatives";
    /// <summary>Validation message for missing evaluators.</summary>
    public const string ValidationNoEvaluators = "ValidationNoEvaluators";
    /// <summary>Validation message for invalid evaluator weight.</summary>
    public const string ValidationInvalidWeight = "ValidationInvalidWeight";
    /// <summary>Validation message for missing rating intensities.</summary>
    public const string ValidationMissingIntensities = "ValidationMissingIntensities";
    /// <summary>Unsaved changes dialog title.</summary>
    public const string UnsavedChangesTitle = "UnsavedChangesTitle";
    /// <summary>Unsaved changes dialog message.</summary>
    public const string UnsavedChangesPrompt = "UnsavedChangesPrompt";
    /// <summary>File load error message.</summary>
    public const string ErrorFileLoadFailed = "ErrorFileLoadFailed";
    /// <summary>File save error message.</summary>
    public const string ErrorFileSaveFailed = "ErrorFileSaveFailed";
    /// <summary>Export error message.</summary>
    public const string ErrorExportFailed = "ErrorExportFailed";
}
