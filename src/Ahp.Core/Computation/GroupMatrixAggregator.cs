// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Core.Computation;

/// <summary>
/// Provides weighted group aggregation methods (AIJ and AIP) and Shannon-entropy consensus metrics
/// for multi-evaluator AHP decision studies.
/// </summary>
public static class GroupMatrixAggregator
{
    /// <summary>
    /// Validates and normalizes strictly positive evaluator weights so they sum to <c>1.0</c>.
    /// </summary>
    /// <param name="weights">Raw evaluator weights.</param>
    /// <returns>Normalized weights summing to <c>1.0</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="weights"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="weights"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when any weight is non-finite or non-positive.</exception>
    public static double[] NormalizeWeights(IReadOnlyList<double> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);

        if (weights.Count == 0)
        {
            throw new ArgumentException("At least one evaluator weight is required.", nameof(weights));
        }

        var sum = 0.0;
        for (var i = 0; i < weights.Count; i++)
        {
            var w = weights[i];
            if (!double.IsFinite(w) || w <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(weights), w, "Evaluator weights must be finite and strictly positive.");
            }

            sum += w;
        }

        var normalized = new double[weights.Count];
        for (var i = 0; i < weights.Count; i++)
        {
            normalized[i] = weights[i] / sum;
        }

        return normalized;
    }

    /// <summary>
    /// Aggregates multiple reciprocal pairwise comparison matrices into one group matrix using the
    /// weighted geometric mean (Aggregation of Individual Judgments, AIJ).
    /// </summary>
    /// <param name="matrices">Evaluator pairwise matrices with identical ordered item IDs.</param>
    /// <param name="normalizedWeights">Evaluator weights corresponding to <paramref name="matrices"/> (summing to <c>1.0</c>).</param>
    /// <returns>The aggregated positive reciprocal <see cref="PairwiseMatrix"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when either argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when lists are empty, counts differ, or any matrix has mismatched item identifiers.
    /// </exception>
    public static PairwiseMatrix AggregateJudgmentsAij(
        IReadOnlyList<PairwiseMatrix> matrices,
        IReadOnlyList<double> normalizedWeights)
    {
        ArgumentNullException.ThrowIfNull(matrices);
        ArgumentNullException.ThrowIfNull(normalizedWeights);

        if (matrices.Count == 0)
        {
            throw new ArgumentException("At least one matrix is required for AIJ aggregation.", nameof(matrices));
        }

        if (matrices.Count != normalizedWeights.Count)
        {
            throw new ArgumentException("Matrix count must match evaluator weight count.", nameof(normalizedWeights));
        }

        var itemIds = matrices[0].ItemIds;
        var n = itemIds.Count;
        for (var k = 1; k < matrices.Count; k++)
        {
            if (matrices[k].Order != n)
            {
                throw new ArgumentException("All matrices must have identical order for AIJ aggregation.", nameof(matrices));
            }

            for (var i = 0; i < n; i++)
            {
                if (matrices[k].ItemIds[i] != itemIds[i])
                {
                    throw new ArgumentException("All matrices must share identical ordered item IDs for AIJ aggregation.", nameof(matrices));
                }
            }
        }

        var weights = NormalizeWeights(normalizedWeights);
        var aggregated = new PairwiseMatrix(itemIds);

        for (var i = 0; i < n; i++)
        {
            for (var j = i + 1; j < n; j++)
            {
                var logSum = 0.0;
                for (var k = 0; k < matrices.Count; k++)
                {
                    logSum += weights[k] * Math.Log(matrices[k][i, j]);
                }

                aggregated.SetComparison(i, j, Math.Exp(logSum));
            }
        }

        return aggregated;
    }

    /// <summary>
    /// Aggregates individual evaluators' priority vectors using weighted geometric or arithmetic mean
    /// (Aggregation of Individual Priorities, AIP) and normalizes the result to sum to <c>1.0</c>.
    /// </summary>
    /// <param name="individualPriorities">Priority vectors for each evaluator (all sharing identical length).</param>
    /// <param name="normalizedWeights">Evaluator weights corresponding to <paramref name="individualPriorities"/>.</param>
    /// <param name="useGeometricMean">
    /// <see langword="true"/> to compute the weighted geometric mean; <see langword="false"/> for the weighted arithmetic mean.
    /// </param>
    /// <returns>The normalized aggregated priority vector.</returns>
    /// <exception cref="ArgumentNullException">Thrown when either list is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when inputs are empty or have inconsistent dimensions.</exception>
    public static double[] AggregatePrioritiesAip(
        IReadOnlyList<IReadOnlyList<double>> individualPriorities,
        IReadOnlyList<double> normalizedWeights,
        bool useGeometricMean)
    {
        ArgumentNullException.ThrowIfNull(individualPriorities);
        ArgumentNullException.ThrowIfNull(normalizedWeights);

        if (individualPriorities.Count == 0)
        {
            throw new ArgumentException("At least one priority vector is required for AIP aggregation.", nameof(individualPriorities));
        }

        if (individualPriorities.Count != normalizedWeights.Count)
        {
            throw new ArgumentException("Priority vector count must match evaluator weight count.", nameof(normalizedWeights));
        }

        var itemCount = individualPriorities[0].Count;
        for (var k = 1; k < individualPriorities.Count; k++)
        {
            if (individualPriorities[k].Count != itemCount)
            {
                throw new ArgumentException("All priority vectors must have identical length.", nameof(individualPriorities));
            }
        }

        if (itemCount == 0)
        {
            return [];
        }

        var weights = NormalizeWeights(normalizedWeights);
        var result = new double[itemCount];
        var sum = 0.0;

        for (var i = 0; i < itemCount; i++)
        {
            if (useGeometricMean)
            {
                var hasZero = false;
                var logSum = 0.0;
                for (var k = 0; k < individualPriorities.Count; k++)
                {
                    if (weights[k] <= 0.0)
                    {
                        continue;
                    }

                    var value = individualPriorities[k][i];
                    if (value <= 0.0)
                    {
                        hasZero = true;
                        break;
                    }

                    logSum += weights[k] * Math.Log(value);
                }

                result[i] = hasZero ? 0.0 : Math.Exp(logSum);
            }
            else
            {
                var weightedSum = 0.0;
                for (var k = 0; k < individualPriorities.Count; k++)
                {
                    weightedSum += weights[k] * individualPriorities[k][i];
                }

                result[i] = weightedSum;
            }

            sum += result[i];
        }

        if (sum > 0.0)
        {
            for (var i = 0; i < itemCount; i++)
            {
                result[i] /= sum;
            }
        }

        return result;
    }

    /// <summary>
    /// Computes the Shannon-entropy AHP consensus index (<c>S* ∈ [0, 1]</c>) across individual evaluators'
    /// priority vectors (Goepel 2013 / Jost 2006 alpha-beta-gamma decomposition).
    /// </summary>
    /// <param name="individualPriorities">Normalized priority vectors for each evaluator.</param>
    /// <param name="normalizedWeights">Evaluator weights corresponding to <paramref name="individualPriorities"/>.</param>
    /// <returns>
    /// A consensus score in <c>[0, 1]</c>, where <c>1.0</c> indicates complete agreement and <c>0.0</c>
    /// indicates maximal disagreement among evaluators.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when either argument is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when vector counts or lengths do not match.</exception>
    public static double ComputeConsensusIndex(
        IReadOnlyList<IReadOnlyList<double>> individualPriorities,
        IReadOnlyList<double> normalizedWeights)
    {
        ArgumentNullException.ThrowIfNull(individualPriorities);
        ArgumentNullException.ThrowIfNull(normalizedWeights);

        if (individualPriorities.Count <= 1)
        {
            return 1.0;
        }

        if (individualPriorities.Count != normalizedWeights.Count)
        {
            throw new ArgumentException("Priority vector count must match evaluator weight count.", nameof(normalizedWeights));
        }

        var itemCount = individualPriorities[0].Count;
        if (itemCount <= 1)
        {
            return 1.0;
        }

        for (var k = 1; k < individualPriorities.Count; k++)
        {
            if (individualPriorities[k].Count != itemCount)
            {
                throw new ArgumentException("All priority vectors must have identical length.", nameof(individualPriorities));
            }
        }

        var weights = NormalizeWeights(normalizedWeights);
        var pooled = new double[itemCount];
        var hAlpha = 0.0;

        for (var k = 0; k < individualPriorities.Count; k++)
        {
            var normalizedVector = NormalizeNonNegative(individualPriorities[k]);
            hAlpha += weights[k] * ComputeShannonEntropy(normalizedVector);
            for (var i = 0; i < itemCount; i++)
            {
                pooled[i] += weights[k] * normalizedVector[i];
            }
        }

        var hGamma = ComputeShannonEntropy(pooled);
        var hBeta = Math.Max(0.0, hGamma - hAlpha);
        var dBeta = Math.Exp(hBeta);

        var maxEntropy = 0.0;
        for (var k = 0; k < weights.Length; k++)
        {
            if (weights[k] > 0.0)
            {
                maxEntropy -= weights[k] * Math.Log(weights[k]);
            }
        }

        var dMax = Math.Exp(maxEntropy);
        if (dMax <= 1.0 + 1e-12)
        {
            return 1.0;
        }

        var consensus = 1.0 - ((dBeta - 1.0) / (dMax - 1.0));
        return Math.Clamp(consensus, 0.0, 1.0);
    }

    private static double[] NormalizeNonNegative(IReadOnlyList<double> vector)
    {
        var sum = 0.0;
        var result = new double[vector.Count];
        for (var i = 0; i < vector.Count; i++)
        {
            var v = Math.Max(0.0, vector[i]);
            result[i] = v;
            sum += v;
        }

        if (sum > 0.0)
        {
            for (var i = 0; i < result.Length; i++)
            {
                result[i] /= sum;
            }
        }

        return result;
    }

    private static double ComputeShannonEntropy(IReadOnlyList<double> probabilities)
    {
        var entropy = 0.0;
        for (var i = 0; i < probabilities.Count; i++)
        {
            var p = probabilities[i];
            if (p > 0.0)
            {
                entropy -= p * Math.Log(p);
            }
        }

        return entropy;
    }
}
