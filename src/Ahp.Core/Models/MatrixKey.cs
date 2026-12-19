// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Composite identifier uniquely distinguishing a pairwise comparison matrix by its semantic scope and owning node ID.
/// </summary>
/// <param name="Scope">Semantic role of the matrix within the AHP hierarchy.</param>
/// <param name="OwnerId">
/// Owning node identifier. Use <see cref="Guid.Empty"/> for the top-level criteria matrix under the goal;
/// otherwise the parent or leaf <see cref="CriterionNode.Id"/>.
/// </param>
public readonly record struct MatrixKey(MatrixScope Scope, Guid OwnerId);
