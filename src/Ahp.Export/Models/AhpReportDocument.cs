// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using Ahp.Core.Computation;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Core.Sensitivity;

namespace Ahp.Export.Models;

/// <summary>
/// Format-agnostic report row summarizing one evaluated alternative's rank, scores, and leaf contributions.
/// </summary>
/// <param name="Rank">One-based competition rank.</param>
/// <param name="AlternativeId">Unique alternative identifier.</param>
/// <param name="Name">Display name of the alternative.</param>
/// <param name="GlobalScore">Normalized overall score summing to <c>1.0</c>.</param>
/// <param name="IdealizedScore">Score normalized so the top-ranked alternative equals <c>1.0</c>.</param>
/// <param name="LeafContributions">Per-leaf criterion score contributions summing to <paramref name="GlobalScore"/>.</param>
public sealed record ReportAlternativeRow(
    int Rank,
    Guid AlternativeId,
    string Name,
    double GlobalScore,
    double IdealizedScore,
    IReadOnlyDictionary<Guid, double> LeafContributions);

/// <summary>
/// Format-agnostic report row summarizing a criterion or sub-criterion node in the hierarchy.
/// </summary>
/// <param name="CriterionId">Unique criterion identifier.</param>
/// <param name="Name">Display name of the criterion.</param>
/// <param name="ParentId">Parent criterion ID, or <see langword="null"/> for top-level criteria.</param>
/// <param name="Depth">Zero-based tree depth.</param>
/// <param name="IsLeaf"><see langword="true"/> if this criterion has no child sub-criteria.</param>
/// <param name="LocalWeight">Weight relative to sibling criteria.</param>
/// <param name="GlobalWeight">Weight relative to the top-level decision goal.</param>
/// <param name="ConsistencyRatio">Associated matrix Consistency Ratio, when applicable.</param>
/// <param name="IsConsistent">Associated matrix consistency status, when applicable.</param>
public sealed record ReportCriterionRow(
    Guid CriterionId,
    string Name,
    Guid? ParentId,
    int Depth,
    bool IsLeaf,
    double LocalWeight,
    double GlobalWeight,
    double? ConsistencyRatio,
    bool? IsConsistent);

/// <summary>
/// Format-agnostic report section representing one pairwise comparison matrix and its solved diagnostics.
/// </summary>
/// <param name="Key">Composite matrix scope/owner identifier.</param>
/// <param name="Title">Localized human-readable title describing the matrix.</param>
/// <param name="ItemLabels">Ordered display labels matching matrix rows and columns.</param>
/// <param name="Values">Two-dimensional array of reciprocal pairwise comparison ratios.</param>
/// <param name="Result">Solved weights, eigenvalues, CR diagnostics, and inconsistency advisor suggestions.</param>
public sealed record ReportMatrixSection(
    MatrixKey Key,
    string Title,
    IReadOnlyList<string> ItemLabels,
    double[,] Values,
    MatrixPriorityResult Result);

/// <summary>
/// Format-agnostic report row summarizing an individual evaluator's profile and scores in group mode.
/// </summary>
/// <param name="EvaluatorId">Unique evaluator identifier.</param>
/// <param name="Name">Evaluator display name.</param>
/// <param name="RoleOrNote">Optional evaluator role or note.</param>
/// <param name="NormalizedWeight">Normalized group voting weight summing to <c>1.0</c>.</param>
/// <param name="MaxConsistencyRatio">Highest Consistency Ratio across the evaluator's matrices.</param>
/// <param name="IsOverallConsistent"><see langword="true"/> if all evaluator matrices satisfy the threshold.</param>
/// <param name="AlternativeScores">Individual evaluator's global scores keyed by alternative ID.</param>
public sealed record ReportEvaluatorRow(
    Guid EvaluatorId,
    string Name,
    string RoleOrNote,
    double NormalizedWeight,
    double MaxConsistencyRatio,
    bool IsOverallConsistent,
    IReadOnlyDictionary<Guid, double> AlternativeScores);

/// <summary>
/// Unified, format-agnostic report document consumed by all six <see cref="IReportExporter"/> implementations.
/// </summary>
/// <param name="Title">Project title.</param>
/// <param name="Goal">Top-level decision goal statement.</param>
/// <param name="Description">Optional project description.</param>
/// <param name="GeneratedAtUtc">UTC timestamp when this report snapshot was constructed.</param>
/// <param name="Culture">Explicit culture used for all localized headings, labels, and formatted numbers.</param>
/// <param name="EvaluationMode">Evaluation mode used by the project.</param>
/// <param name="PrioritizationMethod">Prioritization method used for pairwise matrices.</param>
/// <param name="SynthesisMode">Synthesis scaling mode applied across leaf criteria.</param>
/// <param name="GroupAggregationMethod">Group aggregation strategy used when multiple evaluators are present.</param>
/// <param name="ConsistencyThreshold">Configured Consistency Ratio threshold.</param>
/// <param name="MaxConsistencyRatio">Maximum Consistency Ratio observed across effective matrices.</param>
/// <param name="IsOverallConsistent"><see langword="true"/> if all effective matrices satisfy the threshold.</param>
/// <param name="GroupConsensusIndex">Shannon-entropy group consensus score in <c>[0, 1]</c>.</param>
/// <param name="Alternatives">Ranked alternative rows ordered from best to worst.</param>
/// <param name="Criteria">Flattened pre-order hierarchy criterion rows.</param>
/// <param name="LeafCriteria">Ordered leaf criterion rows corresponding to contribution columns.</param>
/// <param name="Matrices">Solved pairwise comparison matrices with labels and diagnostics.</param>
/// <param name="Evaluators">Individual evaluator summary rows.</param>
/// <param name="SensitivityAnalyses">One-way sensitivity sweep results included in the report.</param>
/// <param name="ValidationIssues">Validation warnings or errors attached to the evaluation.</param>
/// <param name="FooterNotice">Localized legal/attribution footer text.</param>
public sealed record AhpReportDocument(
    string Title,
    string Goal,
    string Description,
    DateTimeOffset GeneratedAtUtc,
    CultureInfo Culture,
    EvaluationMode EvaluationMode,
    PrioritizationMethod PrioritizationMethod,
    SynthesisMode SynthesisMode,
    GroupAggregationMethod GroupAggregationMethod,
    double ConsistencyThreshold,
    double MaxConsistencyRatio,
    bool IsOverallConsistent,
    double GroupConsensusIndex,
    IReadOnlyList<ReportAlternativeRow> Alternatives,
    IReadOnlyList<ReportCriterionRow> Criteria,
    IReadOnlyList<ReportCriterionRow> LeafCriteria,
    IReadOnlyList<ReportMatrixSection> Matrices,
    IReadOnlyList<ReportEvaluatorRow> Evaluators,
    IReadOnlyList<SensitivityAnalysisResult> SensitivityAnalyses,
    IReadOnlyList<ValidationIssue> ValidationIssues,
    string FooterNotice);
