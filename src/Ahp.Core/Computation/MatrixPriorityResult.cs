// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Computation;

/// <summary>
/// Immutable priority vector and consistency diagnostics computed from a single pairwise comparison matrix.
/// </summary>
/// <param name="ItemIds">Ordered item identifiers corresponding to each weight entry.</param>
/// <param name="Weights">Normalized priority weights summing to <c>1.0</c> (empty if matrix order is 0).</param>
/// <param name="IdealizedWeights">Weights divided by the maximum entry so the top item equals <c>1.0</c>.</param>
/// <param name="LambdaMax">Principal eigenvalue estimate (<c>λ_max</c>).</param>
/// <param name="ConsistencyIndex">Consistency Index: <c>(λ_max - n) / (n - 1)</c> for <c>n &gt; 2</c>; <c>0</c> otherwise.</param>
/// <param name="RandomIndex">Random Index (RI) used to normalize the Consistency Ratio.</param>
/// <param name="ConsistencyRatio">Consistency Ratio (<c>CI / RI</c>); <c>0</c> for <c>n &lt;= 2</c>.</param>
/// <param name="IsConsistent"><see langword="true"/> when <paramref name="ConsistencyRatio"/> is within the configured threshold.</param>
/// <param name="ExceedsRandomIndexTable">
/// <see langword="true"/> when matrix order exceeds <see cref="SaatyConstants.MaxRandomIndexOrder"/> and RI was clamped to order 15.
/// </param>
/// <param name="Iterations">Number of solver iterations performed (always <c>1</c> for RGMM or trivial orders).</param>
/// <param name="TopInconsistencies">Up to five off-diagonal pairs ranked by descending multiplicative inconsistency deviation.</param>
public sealed record MatrixPriorityResult(
    IReadOnlyList<Guid> ItemIds,
    IReadOnlyList<double> Weights,
    IReadOnlyList<double> IdealizedWeights,
    double LambdaMax,
    double ConsistencyIndex,
    double RandomIndex,
    double ConsistencyRatio,
    bool IsConsistent,
    bool ExceedsRandomIndexTable,
    int Iterations,
    IReadOnlyList<InconsistencySuggestion> TopInconsistencies);
