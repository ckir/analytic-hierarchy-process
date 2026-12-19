// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Computation;

/// <summary>
/// Describes a single off-diagonal pairwise comparison contributing most strongly to matrix inconsistency.
/// </summary>
/// <param name="RowIndex">Zero-based row index in the pairwise matrix.</param>
/// <param name="ColumnIndex">Zero-based column index in the pairwise matrix.</param>
/// <param name="RowItemId">Identifier of the row item.</param>
/// <param name="ColumnItemId">Identifier of the column item.</param>
/// <param name="CurrentValue">Current judgment ratio <c>a[i, j]</c> entered in the matrix.</param>
/// <param name="IdealConsistentValue">Consistent ratio implied by the derived priority vector (<c>w[i] / w[j]</c>).</param>
/// <param name="DeviationRatio">
/// Multiplicative discrepancy factor <c>max(a[i,j] / (w[i]/w[j]), (w[i]/w[j]) / a[i,j])</c>;
/// values close to <c>1.0</c> indicate perfect consistency.
/// </param>
public sealed record InconsistencySuggestion(
    int RowIndex,
    int ColumnIndex,
    Guid RowItemId,
    Guid ColumnItemId,
    double CurrentValue,
    double IdealConsistentValue,
    double DeviationRatio);
