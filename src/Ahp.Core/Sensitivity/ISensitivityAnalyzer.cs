// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Engine;
using Ahp.Core.Models;

namespace Ahp.Core.Sensitivity;

/// <summary>
/// Performs one-way weight sensitivity analysis on any criterion node in an evaluated AHP hierarchy.
/// </summary>
public interface ISensitivityAnalyzer
{
    /// <summary>
    /// Sweeps the target criterion's local weight across <c>[0, 1]</c> while proportionally rescaling sibling weights,
    /// computing alternative score curves and exact analytical rank-reversal crossover points.
    /// </summary>
    /// <param name="project">Source AHP project definition.</param>
    /// <param name="baselineResult">Previously computed baseline evaluation result.</param>
    /// <param name="targetCriterionId">Identifier of the criterion node to sweep.</param>
    /// <param name="steps">Number of uniform intervals across <c>[0, 1]</c> (minimum 2).</param>
    /// <returns>A <see cref="SensitivityAnalysisResult"/> containing curve samples and exact crossover points.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="project"/> or <paramref name="baselineResult"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="steps"/> is less than 2.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when <paramref name="targetCriterionId"/> is not present in <paramref name="baselineResult"/>.</exception>
    SensitivityAnalysisResult Analyze(
        AhpProject project,
        AhpEvaluationResult baselineResult,
        Guid targetCriterionId,
        int steps = 100);
}
