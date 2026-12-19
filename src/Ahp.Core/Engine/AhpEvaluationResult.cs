// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Computation;
using Ahp.Core.Models;

namespace Ahp.Core.Engine;

/// <summary>
/// Describes a validation warning or error detected while evaluating an <see cref="AhpProject"/>.
/// </summary>
/// <param name="Code">Stable machine-readable issue code for localization or UI mapping.</param>
/// <param name="Message">Fallback human-readable diagnostic message in English.</param>
/// <param name="Severity">Issue severity (<see cref="ValidationSeverity.Warning"/> or <see cref="ValidationSeverity.Error"/>).</param>
/// <param name="TargetId">Optional identifier of the affected criterion, evaluator, or alternative.</param>
public sealed record ValidationIssue(
    string Code,
    string Message,
    ValidationSeverity Severity,
    Guid? TargetId = null);

/// <summary>
/// Computed local/global priority weights and matrix diagnostics for a single criterion node in the hierarchy.
/// </summary>
/// <param name="CriterionId">Identifier of the criterion node.</param>
/// <param name="Name">Display name of the criterion node.</param>
/// <param name="ParentId">Parent criterion ID, or <see langword="null"/> for top-level criteria beneath the goal.</param>
/// <param name="Depth">Zero-based depth in the criteria tree (<c>0</c> for top-level criteria).</param>
/// <param name="IsLeaf"><see langword="true"/> if this criterion has no child sub-criteria.</param>
/// <param name="LocalWeight">Weight relative to sibling criteria sharing the same parent.</param>
/// <param name="GlobalWeight">Effective weight relative to the overall decision goal (leaf weights sum to <c>1.0</c>).</param>
/// <param name="SubCriteriaMatrixResult">Solved matrix for child sub-criteria, or <see langword="null"/> for leaf criteria.</param>
/// <param name="LeafMatrixResult">
/// Solved alternative matrix (in <see cref="EvaluationMode.Relative"/> mode) or rating intensity matrix
/// (in <see cref="EvaluationMode.Ratings"/> mode) for leaf criteria; <see langword="null"/> for branch criteria.
/// </param>
public sealed record CriterionResult(
    Guid CriterionId,
    string Name,
    Guid? ParentId,
    int Depth,
    bool IsLeaf,
    double LocalWeight,
    double GlobalWeight,
    MatrixPriorityResult? SubCriteriaMatrixResult,
    MatrixPriorityResult? LeafMatrixResult);

/// <summary>
/// Synthesized score, rank, and per-criterion contribution breakdown for a single candidate alternative.
/// </summary>
/// <param name="AlternativeId">Identifier of the alternative.</param>
/// <param name="Name">Display name of the alternative.</param>
/// <param name="Rank">One-based competition rank (<c>1, 1, 3</c> for ties within floating-point tolerance).</param>
/// <param name="GlobalScore">Normalized overall score summing to <c>1.0</c> across all alternatives (or <c>0.0</c> if total is zero).</param>
/// <param name="IdealizedScore">Score normalized so the top-ranked alternative equals <c>1.0</c>.</param>
/// <param name="LeafContributions">Contribution of each leaf criterion to <paramref name="GlobalScore"/> (values sum to <paramref name="GlobalScore"/>).</param>
public sealed record AlternativeResult(
    Guid AlternativeId,
    string Name,
    int Rank,
    double GlobalScore,
    double IdealizedScore,
    IReadOnlyDictionary<Guid, double> LeafContributions);

/// <summary>
/// Complete evaluation snapshot for an individual evaluator within a group AHP study.
/// </summary>
/// <param name="EvaluatorId">Identifier of the evaluator profile.</param>
/// <param name="Name">Display name of the evaluator.</param>
/// <param name="NormalizedWeight">Normalized voting weight of this evaluator (summing to <c>1.0</c> across the group).</param>
/// <param name="Criteria">Flattened pre-order list of criterion results for this evaluator.</param>
/// <param name="RankedAlternatives">Alternatives ordered by rank for this evaluator.</param>
/// <param name="MatrixResults">All solved pairwise comparison matrices keyed by <see cref="MatrixKey"/>.</param>
/// <param name="MaxConsistencyRatio">Highest Consistency Ratio across all solved matrices for this evaluator.</param>
/// <param name="IsOverallConsistent"><see langword="true"/> if every solved matrix satisfies the consistency threshold.</param>
public sealed record EvaluatorEvaluationResult(
    Guid EvaluatorId,
    string Name,
    double NormalizedWeight,
    IReadOnlyList<CriterionResult> Criteria,
    IReadOnlyList<AlternativeResult> RankedAlternatives,
    IReadOnlyDictionary<MatrixKey, MatrixPriorityResult> MatrixResults,
    double MaxConsistencyRatio,
    bool IsOverallConsistent);

/// <summary>
/// Immutable top-level synthesis result produced by evaluating an <see cref="AhpProject"/>.
/// </summary>
/// <param name="EvaluationMode">Evaluation mode used for this run.</param>
/// <param name="PrioritizationMethod">Prioritization solver used for pairwise matrices.</param>
/// <param name="SynthesisMode">Synthesis scaling mode applied across leaf criteria.</param>
/// <param name="GroupAggregationMethod">Group aggregation strategy applied when multiple evaluators are present.</param>
/// <param name="Criteria">Flattened pre-order list of effective criterion weights and diagnostics.</param>
/// <param name="RankedAlternatives">Candidate alternatives sorted by descending synthesized score and rank.</param>
/// <param name="MatrixResults">Solved effective pairwise comparison matrices keyed by <see cref="MatrixKey"/>.</param>
/// <param name="IndividualEvaluators">Per-evaluator evaluation snapshots (populated for every valid evaluator).</param>
/// <param name="GroupConsensusIndex">Shannon-entropy consensus index in <c>[0, 1]</c> (<c>1.0</c> for single-evaluator projects).</param>
/// <param name="MaxConsistencyRatio">Maximum Consistency Ratio observed across effective solved matrices.</param>
/// <param name="IsOverallConsistent"><see langword="true"/> when all effective matrices satisfy the configured threshold.</param>
/// <param name="ValidationIssues">Warnings and errors encountered during validation or computation.</param>
public sealed record AhpEvaluationResult(
    EvaluationMode EvaluationMode,
    PrioritizationMethod PrioritizationMethod,
    SynthesisMode SynthesisMode,
    GroupAggregationMethod GroupAggregationMethod,
    IReadOnlyList<CriterionResult> Criteria,
    IReadOnlyList<AlternativeResult> RankedAlternatives,
    IReadOnlyDictionary<MatrixKey, MatrixPriorityResult> MatrixResults,
    IReadOnlyList<EvaluatorEvaluationResult> IndividualEvaluators,
    double GroupConsensusIndex,
    double MaxConsistencyRatio,
    bool IsOverallConsistent,
    IReadOnlyList<ValidationIssue> ValidationIssues);
