// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Core.Engine;

/// <summary>
/// Evaluates an <see cref="AhpProject"/> and produces an immutable synthesized <see cref="AhpEvaluationResult"/>.
/// </summary>
public interface IAhpCalculator
{
    /// <summary>
    /// Computes criteria weights, consistency diagnostics, group aggregation, and ranked alternative scores.
    /// </summary>
    /// <param name="project">Editable AHP project definition to evaluate.</param>
    /// <returns>An immutable <see cref="AhpEvaluationResult"/> snapshot.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="project"/> is <see langword="null"/>.</exception>
    AhpEvaluationResult Evaluate(AhpProject project);
}
