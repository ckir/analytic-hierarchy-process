// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core;

/// <summary>
/// Canonical constants and reference tables for Thomas Saaty's Analytic Hierarchy Process (AHP).
/// </summary>
public static class SaatyConstants
{
    /// <summary>
    /// Minimum intensity on Saaty's fundamental pairwise comparison scale (equal importance).
    /// </summary>
    public const double MinScale = 1.0;

    /// <summary>
    /// Maximum intensity on Saaty's fundamental pairwise comparison scale (extreme importance).
    /// </summary>
    public const double MaxScale = 9.0;

    /// <summary>
    /// Default acceptable upper bound for the Consistency Ratio (CR).
    /// </summary>
    public const double DefaultConsistencyThreshold = 0.10;

    /// <summary>
    /// Maximum matrix order supported by the built-in Random Index (RI) reference table.
    /// </summary>
    public const int MaxRandomIndexOrder = 15;

    /// <summary>
    /// Saaty's Random Index (RI) values indexed by matrix order (index 0 unused; orders 1 through 15).
    /// </summary>
    private static readonly double[] RandomIndexTable =
    [
        0.00, // unused (n = 0)
        0.00, // n = 1
        0.00, // n = 2
        0.58, // n = 3
        0.90, // n = 4
        1.12, // n = 5
        1.24, // n = 6
        1.32, // n = 7
        1.41, // n = 8
        1.45, // n = 9
        1.49, // n = 10
        1.51, // n = 11
        1.48, // n = 12
        1.56, // n = 13
        1.57, // n = 14
        1.59, // n = 15
    ];

    /// <summary>
    /// Returns Saaty's canonical Random Index (RI) for a reciprocal pairwise comparison matrix of the given order.
    /// </summary>
    /// <param name="order">Matrix dimension (<c>n</c>), between 1 and <see cref="MaxRandomIndexOrder"/> inclusive.</param>
    /// <returns>The Random Index value; <c>0.0</c> for orders 1 and 2.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="order"/> is less than 1 or greater than <see cref="MaxRandomIndexOrder"/>.
    /// </exception>
    /// <remarks>
    /// Values follow Thomas L. Saaty's standard empirical table generated from randomly populated reciprocal matrices.
    /// </remarks>
    public static double GetRandomIndex(int order)
    {
        if (order is < 1 or > MaxRandomIndexOrder)
        {
            throw new ArgumentOutOfRangeException(
                nameof(order),
                order,
                $"Matrix order must be between 1 and {MaxRandomIndexOrder}.");
        }

        return RandomIndexTable[order];
    }
}
