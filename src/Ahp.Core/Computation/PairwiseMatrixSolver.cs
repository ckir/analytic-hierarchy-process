// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Core.Computation;

/// <summary>
/// Solves positive reciprocal pairwise comparison matrices using Thomas Saaty's principal right eigenvector
/// or the Row Geometric Mean Method (RGMM), and computes full consistency diagnostics.
/// </summary>
public static class PairwiseMatrixSolver
{
    private const double MinDeviationThreshold = 1.0001;
    private const int MaxSuggestions = 5;

    /// <summary>
    /// Computes normalized weights, idealized weights, <c>λ_max</c>, CI, RI, CR, and top inconsistency suggestions.
    /// </summary>
    /// <param name="matrix">Positive reciprocal pairwise comparison matrix to solve.</param>
    /// <param name="method">Prioritization method to apply.</param>
    /// <param name="consistencyThreshold">Maximum acceptable Consistency Ratio (defaults to <c>0.10</c>).</param>
    /// <param name="tolerance">Convergence tolerance for power iteration.</param>
    /// <param name="maxIterations">Maximum power-iteration steps allowed.</param>
    /// <returns>An immutable <see cref="MatrixPriorityResult"/> describing weights and consistency diagnostics.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="matrix"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="consistencyThreshold"/> is negative/non-finite, <paramref name="tolerance"/> is non-positive/non-finite,
    /// or <paramref name="maxIterations"/> is less than 1.
    /// </exception>
    public static MatrixPriorityResult Solve(
        PairwiseMatrix matrix,
        PrioritizationMethod method = PrioritizationMethod.PrincipalEigenvector,
        double consistencyThreshold = SaatyConstants.DefaultConsistencyThreshold,
        double tolerance = 1e-10,
        int maxIterations = 1000)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (!double.IsFinite(consistencyThreshold) || consistencyThreshold < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(consistencyThreshold), consistencyThreshold, "Consistency threshold must be finite and non-negative.");
        }

        if (!double.IsFinite(tolerance) || tolerance <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "Convergence tolerance must be finite and strictly positive.");
        }

        if (maxIterations < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxIterations), maxIterations, "Maximum iterations must be at least 1.");
        }

        var n = matrix.Order;
        if (n == 0)
        {
            return new MatrixPriorityResult([], [], [], 0.0, 0.0, 0.0, 0.0, true, false, 0, []);
        }

        if (n == 1)
        {
            return new MatrixPriorityResult(
                [matrix.ItemIds[0]],
                [1.0],
                [1.0],
                1.0,
                0.0,
                0.0,
                0.0,
                true,
                false,
                1,
                []);
        }

        double[] weights;
        int iterations;

        switch (method)
        {
            case PrioritizationMethod.PrincipalEigenvector:
                (weights, iterations) = SolvePrincipalEigenvector(matrix, tolerance, maxIterations);
                break;
            case PrioritizationMethod.RowGeometricMean:
                weights = SolveRowGeometricMean(matrix);
                iterations = 1;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported prioritization method.");
        }

        var lambdaMax = ComputeLambdaMax(matrix, weights);
        var consistencyIndex = n <= 2 ? 0.0 : Math.Max(0.0, (lambdaMax - n) / (n - 1));

        var exceedsRi = n > SaatyConstants.MaxRandomIndexOrder;
        double randomIndex;
        double consistencyRatio;
        if (n <= 2)
        {
            randomIndex = 0.0;
            consistencyRatio = 0.0;
        }
        else
        {
            var riOrder = exceedsRi ? SaatyConstants.MaxRandomIndexOrder : n;
            randomIndex = SaatyConstants.GetRandomIndex(riOrder);
            consistencyRatio = randomIndex > 0.0 ? consistencyIndex / randomIndex : 0.0;
        }

        var isConsistent = consistencyRatio <= consistencyThreshold;
        var idealized = ComputeIdealizedWeights(weights);
        var suggestions = ComputeTopInconsistencies(matrix, weights);

        return new MatrixPriorityResult(
            matrix.ItemIds.ToArray(),
            weights,
            idealized,
            lambdaMax,
            consistencyIndex,
            randomIndex,
            consistencyRatio,
            isConsistent,
            exceedsRi,
            iterations,
            suggestions);
    }

    private static (double[] Weights, int Iterations) SolvePrincipalEigenvector(
        PairwiseMatrix matrix,
        double tolerance,
        int maxIterations)
    {
        var n = matrix.Order;
        var w = new double[n];
        var next = new double[n];
        var initial = 1.0 / n;
        for (var i = 0; i < n; i++)
        {
            w[i] = initial;
        }

        var iterations = 0;
        for (var iter = 1; iter <= maxIterations; iter++)
        {
            iterations = iter;
            var sum = 0.0;
            for (var i = 0; i < n; i++)
            {
                var rowSum = 0.0;
                for (var j = 0; j < n; j++)
                {
                    rowSum += matrix[i, j] * w[j];
                }

                next[i] = rowSum;
                sum += rowSum;
            }

            var maxDiff = 0.0;
            for (var i = 0; i < n; i++)
            {
                var normalized = sum > 0.0 ? next[i] / sum : initial;
                var diff = Math.Abs(normalized - w[i]);
                if (diff > maxDiff)
                {
                    maxDiff = diff;
                }

                w[i] = normalized;
            }

            if (maxDiff < tolerance)
            {
                break;
            }
        }

        return (w, iterations);
    }

    private static double[] SolveRowGeometricMean(PairwiseMatrix matrix)
    {
        var n = matrix.Order;
        var geoMeans = new double[n];
        var sum = 0.0;

        for (var i = 0; i < n; i++)
        {
            var logSum = 0.0;
            for (var j = 0; j < n; j++)
            {
                logSum += Math.Log(matrix[i, j]);
            }

            var geoMean = Math.Exp(logSum / n);
            geoMeans[i] = geoMean;
            sum += geoMean;
        }

        if (sum > 0.0)
        {
            for (var i = 0; i < n; i++)
            {
                geoMeans[i] /= sum;
            }
        }

        return geoMeans;
    }

    private static double ComputeLambdaMax(PairwiseMatrix matrix, double[] weights)
    {
        var n = matrix.Order;
        var ratioSum = 0.0;

        for (var i = 0; i < n; i++)
        {
            var aw = 0.0;
            for (var j = 0; j < n; j++)
            {
                aw += matrix[i, j] * weights[j];
            }

            ratioSum += weights[i] > 0.0 ? aw / weights[i] : 0.0;
        }

        return ratioSum / n;
    }

    private static double[] ComputeIdealizedWeights(double[] weights)
    {
        var max = 0.0;
        for (var i = 0; i < weights.Length; i++)
        {
            if (weights[i] > max)
            {
                max = weights[i];
            }
        }

        var idealized = new double[weights.Length];
        if (max <= 0.0)
        {
            return idealized;
        }

        for (var i = 0; i < weights.Length; i++)
        {
            idealized[i] = weights[i] / max;
        }

        return idealized;
    }

    private static List<InconsistencySuggestion> ComputeTopInconsistencies(PairwiseMatrix matrix, double[] weights)
    {
        var n = matrix.Order;
        var suggestions = new List<InconsistencySuggestion>();

        for (var i = 0; i < n; i++)
        {
            for (var j = i + 1; j < n; j++)
            {
                if (weights[j] <= 0.0 || weights[i] <= 0.0)
                {
                    continue;
                }

                var current = matrix[i, j];
                var ideal = weights[i] / weights[j];
                var deviationRatio = Math.Max(current / ideal, ideal / current);

                if (deviationRatio > MinDeviationThreshold)
                {
                    suggestions.Add(new InconsistencySuggestion(
                        i,
                        j,
                        matrix.ItemIds[i],
                        matrix.ItemIds[j],
                        current,
                        ideal,
                        deviationRatio));
                }
            }
        }

        suggestions.Sort(static (a, b) => b.DeviationRatio.CompareTo(a.DeviationRatio));
        if (suggestions.Count > MaxSuggestions)
        {
            suggestions.RemoveRange(MaxSuggestions, suggestions.Count - MaxSuggestions);
        }

        return suggestions;
    }
}
