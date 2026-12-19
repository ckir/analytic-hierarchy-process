// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Sensitivity;

/// <summary>
/// Represents an exact analytical weight at which two alternatives exchange rank order during a sensitivity sweep.
/// </summary>
/// <param name="CriterionWeight">Target criterion's local weight (<c>t* ∈ (0, 1)</c>) where both alternatives tie.</param>
/// <param name="AlternativeAId">Identifier of the first crossing alternative.</param>
/// <param name="AlternativeBId">Identifier of the second crossing alternative.</param>
/// <param name="SharedScore">Normalized score shared by both alternatives at <paramref name="CriterionWeight"/>.</param>
public sealed record RankReversalPoint(
    double CriterionWeight,
    Guid AlternativeAId,
    Guid AlternativeBId,
    double SharedScore);

/// <summary>
/// Represents normalized alternative scores evaluated at a single swept local criterion weight.
/// </summary>
/// <param name="CriterionWeight">Target criterion's swept local weight in <c>[0, 1]</c>.</param>
/// <param name="AlternativeScores">Normalized alternative scores summing to <c>1.0</c> keyed by alternative ID.</param>
public sealed record SensitivityPoint(
    double CriterionWeight,
    IReadOnlyDictionary<Guid, double> AlternativeScores);

/// <summary>
/// Complete one-way weight sensitivity sweep result for a chosen criterion node.
/// </summary>
/// <param name="TargetCriterionId">Identifier of the swept criterion node.</param>
/// <param name="TargetCriterionName">Display name of the swept criterion node.</param>
/// <param name="BaselineLocalWeight">Original local weight of the target criterion relative to its siblings.</param>
/// <param name="BaselineGlobalWeight">Original global weight of the target criterion relative to the decision goal.</param>
/// <param name="CurvePoints">Ordered sample points spanning <c>[0, 1]</c> showing how normalized alternative scores vary.</param>
/// <param name="RankReversalPoints">All exact interior rank-reversal crossover points sorted by ascending criterion weight.</param>
public sealed record SensitivityAnalysisResult(
    Guid TargetCriterionId,
    string TargetCriterionName,
    double BaselineLocalWeight,
    double BaselineGlobalWeight,
    IReadOnlyList<SensitivityPoint> CurvePoints,
    IReadOnlyList<RankReversalPoint> RankReversalPoints);
