// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Selects how alternatives are scored under each leaf criterion.
/// </summary>
public enum EvaluationMode
{
    /// <summary>
    /// Alternatives are compared pairwise directly under each leaf criterion.
    /// </summary>
    Relative,

    /// <summary>
    /// Absolute measurement mode: rating intensities are pairwise-compared once per leaf criterion,
    /// and alternatives are assigned one intensity per leaf criterion.
    /// </summary>
    Ratings,
}

/// <summary>
/// Selects the mathematical method used to derive priority weights from a reciprocal pairwise comparison matrix.
/// </summary>
public enum PrioritizationMethod
{
    /// <summary>
    /// Thomas Saaty's canonical principal right eigenvector method solved via power iteration.
    /// </summary>
    PrincipalEigenvector,

    /// <summary>
    /// Row Geometric Mean Method (RGMM), also known as the logarithmic least squares method.
    /// </summary>
    RowGeometricMean,
}

/// <summary>
/// Selects how local alternative priorities are scaled prior to weighted synthesis across leaf criteria.
/// </summary>
public enum SynthesisMode
{
    /// <summary>
    /// Distributive synthesis: local alternative priorities under each leaf criterion sum to 1.0.
    /// </summary>
    Distributive,

    /// <summary>
    /// Ideal synthesis: local alternative priorities under each leaf criterion are divided by the highest score
    /// for that criterion to preserve existing rank ordering against irrelevant alternatives.
    /// </summary>
    Ideal,
}

/// <summary>
/// Selects how judgments or priorities from multiple evaluators are aggregated in group decision-making mode.
/// </summary>
public enum GroupAggregationMethod
{
    /// <summary>
    /// Aggregation of Individual Judgments (AIJ): computes the weighted geometric mean of each pairwise matrix cell
    /// before deriving priorities and synthesizing.
    /// </summary>
    AggregationOfIndividualJudgments,

    /// <summary>
    /// Aggregation of Individual Priorities (AIP) using the weighted geometric mean of each evaluator's synthesized scores.
    /// </summary>
    AggregationOfIndividualPrioritiesGeometric,

    /// <summary>
    /// Aggregation of Individual Priorities (AIP) using the weighted arithmetic mean of each evaluator's synthesized scores.
    /// </summary>
    AggregationOfIndividualPrioritiesArithmetic,
}

/// <summary>
/// Identifies the semantic scope of a pairwise comparison matrix within an AHP hierarchy.
/// </summary>
public enum MatrixScope
{
    /// <summary>
    /// Compares sibling criteria under a parent criterion (or top-level criteria under the goal when owner ID is <see cref="Guid.Empty"/>).
    /// </summary>
    Criteria,

    /// <summary>
    /// Compares alternatives directly under a leaf criterion in <see cref="EvaluationMode.Relative"/> mode.
    /// </summary>
    Alternatives,

    /// <summary>
    /// Compares ordered rating intensity levels under a leaf criterion in <see cref="EvaluationMode.Ratings"/> mode.
    /// </summary>
    RatingIntensities,
}

/// <summary>
/// Severity classification for non-fatal validation findings returned during hierarchy evaluation.
/// </summary>
public enum ValidationSeverity
{
    /// <summary>
    /// Informational warning; evaluation completes with reasonable defaults or notes.
    /// </summary>
    Warning,

    /// <summary>
    /// Structural error that prevents complete synthesis until resolved.
    /// </summary>
    Error,
}
