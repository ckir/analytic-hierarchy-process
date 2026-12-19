// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Stores one evaluator's relative importance weight and all of their pairwise comparisons or absolute ratings.
/// </summary>
public sealed class EvaluatorProfile
{
    /// <summary>
    /// Gets or sets the unique stable identifier of this evaluator.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the display name of this evaluator.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional role, department, or explanatory note for this evaluator.
    /// </summary>
    public string RoleOrNote { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the strictly positive relative voting weight of this evaluator in group aggregation.
    /// </summary>
    public double Weight { get; set; } = 1.0;

    /// <summary>
    /// Gets or sets pairwise comparison matrices for criteria keyed by parent criterion ID
    /// (<see cref="Guid.Empty"/> for top-level criteria under the goal).
    /// </summary>
    public Dictionary<Guid, PairwiseMatrix> CriteriaMatrices { get; set; } = [];

    /// <summary>
    /// Gets or sets pairwise comparison matrices for alternatives keyed by leaf criterion ID
    /// (used in <see cref="EvaluationMode.Relative"/> mode).
    /// </summary>
    public Dictionary<Guid, PairwiseMatrix> AlternativeMatrices { get; set; } = [];

    /// <summary>
    /// Gets or sets pairwise comparison matrices for rating intensities keyed by leaf criterion ID
    /// (used in <see cref="EvaluationMode.Ratings"/> mode).
    /// </summary>
    public Dictionary<Guid, PairwiseMatrix> RatingIntensityMatrices { get; set; } = [];

    /// <summary>
    /// Gets or sets assigned rating intensity IDs per alternative under each leaf criterion
    /// (<c>leafCriterionId -&gt; (alternativeId -&gt; ratingIntensityId)</c>).
    /// </summary>
    public Dictionary<Guid, Dictionary<Guid, Guid>> AlternativeRatings { get; set; } = [];
}
