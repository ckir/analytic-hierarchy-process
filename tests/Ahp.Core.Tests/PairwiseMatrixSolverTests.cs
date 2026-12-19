// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Computation;
using Ahp.Core.Models;
using Xunit;

namespace Ahp.Core.Tests;

public sealed class PairwiseMatrixSolverTests
{
    [Fact]
    public void Solve_ConsistentThreeByThree_MatchesExactSaatyWeights()
    {
        var ids = CreateIds(3);
        var matrix = PairwiseMatrix.FromValues(ids, new double[,]
        {
            { 1.0, 3.0, 9.0 },
            { 1.0 / 3.0, 1.0, 3.0 },
            { 1.0 / 9.0, 1.0 / 3.0, 1.0 },
        });

        var result = PairwiseMatrixSolver.Solve(matrix, PrioritizationMethod.PrincipalEigenvector);

        Assert.Equal(9.0 / 13.0, result.Weights[0], precision: 8);
        Assert.Equal(3.0 / 13.0, result.Weights[1], precision: 8);
        Assert.Equal(1.0 / 13.0, result.Weights[2], precision: 8);
        Assert.Equal(1.0, result.IdealizedWeights[0], precision: 8);
        Assert.Equal(3.0, result.LambdaMax, precision: 8);
        Assert.Equal(0.0, result.ConsistencyIndex, precision: 8);
        Assert.Equal(0.0, result.ConsistencyRatio, precision: 8);
        Assert.True(result.IsConsistent);
        Assert.Empty(result.TopInconsistencies);
    }

    [Fact]
    public void Solve_SaatyThreeByThreeAndFourByFour_SatisfiesEigenvectorEquation()
    {
        var ids3 = CreateIds(3);
        var matrix3 = PairwiseMatrix.FromValues(ids3, new double[,]
        {
            { 1.0, 1.0 / 3.0, 1.0 / 2.0 },
            { 3.0, 1.0, 3.0 },
            { 2.0, 1.0 / 3.0, 1.0 },
        });

        var res3 = PairwiseMatrixSolver.Solve(matrix3, PrioritizationMethod.PrincipalEigenvector);
        AssertEigenvectorEquation(matrix3, res3, 1e-6);
        Assert.Equal((res3.LambdaMax - 3.0) / 2.0, res3.ConsistencyIndex, precision: 8);
        Assert.Equal(res3.ConsistencyIndex / 0.58, res3.ConsistencyRatio, precision: 8);
        Assert.True(res3.IsConsistent);

        var ids4 = CreateIds(4);
        var matrix4 = PairwiseMatrix.FromValues(ids4, new double[,]
        {
            { 1.0, 5.0, 3.0, 7.0 },
            { 1.0 / 5.0, 1.0, 1.0 / 3.0, 5.0 },
            { 1.0 / 3.0, 3.0, 1.0, 6.0 },
            { 1.0 / 7.0, 1.0 / 5.0, 1.0 / 6.0, 1.0 },
        });

        var res4 = PairwiseMatrixSolver.Solve(matrix4, PrioritizationMethod.PrincipalEigenvector);
        AssertEigenvectorEquation(matrix4, res4, 1e-6);
        Assert.Equal(0.90, res4.RandomIndex, precision: 8);
        Assert.Equal((res4.LambdaMax - 4.0) / 3.0 / 0.90, res4.ConsistencyRatio, precision: 8);
        Assert.Equal(1.0, res4.Weights.Sum(), precision: 10);
    }

    [Fact]
    public void Solve_ThreeByThree_RgmmMatchesPrincipalEigenvectorExactly()
    {
        var ids = CreateIds(3);
        var matrix = PairwiseMatrix.FromValues(ids, new double[,]
        {
            { 1.0, 4.0, 7.0 },
            { 1.0 / 4.0, 1.0, 5.0 },
            { 1.0 / 7.0, 1.0 / 5.0, 1.0 },
        });

        var eigen = PairwiseMatrixSolver.Solve(matrix, PrioritizationMethod.PrincipalEigenvector);
        var rgmm = PairwiseMatrixSolver.Solve(matrix, PrioritizationMethod.RowGeometricMean);

        for (var i = 0; i < 3; i++)
        {
            Assert.Equal(eigen.Weights[i], rgmm.Weights[i], precision: 9);
        }
    }

    [Fact]
    public void Solve_PerturbedConsistentMatrix_AdvisorFlagsExactCell()
    {
        var ids = CreateIds(4);
        // Perfectly consistent 4x4 generated from ratios [8, 4, 2, 1], then invert entry (0, 2).
        var matrix = PairwiseMatrix.FromValues(ids, new double[,]
        {
            { 1.0, 2.0, 4.0, 8.0 },
            { 0.5, 1.0, 2.0, 4.0 },
            { 0.25, 0.5, 1.0, 2.0 },
            { 0.125, 0.25, 0.5, 1.0 },
        });

        matrix.SetComparison(0, 2, 1.0 / 9.0);

        var result = PairwiseMatrixSolver.Solve(matrix, PrioritizationMethod.PrincipalEigenvector);

        Assert.False(result.IsConsistent);
        Assert.True(result.ConsistencyRatio > 0.10);
        Assert.NotEmpty(result.TopInconsistencies);
        Assert.Equal(0, result.TopInconsistencies[0].RowIndex);
        Assert.Equal(2, result.TopInconsistencies[0].ColumnIndex);
        Assert.Equal(ids[0], result.TopInconsistencies[0].RowItemId);
        Assert.Equal(ids[2], result.TopInconsistencies[0].ColumnItemId);
    }

    [Fact]
    public void Solve_BoundaryOrders_ZeroOneTwoFifteenAndSixteen()
    {
        var r0 = PairwiseMatrixSolver.Solve(new PairwiseMatrix([]));
        Assert.Empty(r0.Weights);
        Assert.True(r0.IsConsistent);

        var r1 = PairwiseMatrixSolver.Solve(new PairwiseMatrix(CreateIds(1)));
        Assert.Equal([1.0], r1.Weights);
        Assert.Equal(1.0, r1.LambdaMax, precision: 12);
        Assert.Equal(0.0, r1.ConsistencyRatio, precision: 12);
        Assert.True(r1.IsConsistent);

        var m2 = new PairwiseMatrix(CreateIds(2));
        m2.SetComparison(0, 1, 7.0);
        var r2 = PairwiseMatrixSolver.Solve(m2);
        Assert.Equal(7.0 / 8.0, r2.Weights[0], precision: 8);
        Assert.Equal(1.0 / 8.0, r2.Weights[1], precision: 8);
        Assert.Equal(0.0, r2.ConsistencyRatio, precision: 12);
        Assert.True(r2.IsConsistent);

        var r15 = PairwiseMatrixSolver.Solve(new PairwiseMatrix(CreateIds(15)));
        Assert.Equal(1.59, r15.RandomIndex, precision: 8);
        Assert.False(r15.ExceedsRandomIndexTable);
        Assert.Equal(0.0, r15.ConsistencyRatio, precision: 10);

        var r16 = PairwiseMatrixSolver.Solve(new PairwiseMatrix(CreateIds(16)));
        Assert.Equal(1.59, r16.RandomIndex, precision: 8);
        Assert.True(r16.ExceedsRandomIndexTable);
    }

    private static Guid[] CreateIds(int count) =>
        Enumerable.Range(0, count).Select(_ => Guid.NewGuid()).ToArray();

    private static void AssertEigenvectorEquation(PairwiseMatrix matrix, MatrixPriorityResult result, double tolerance)
    {
        var n = matrix.Order;
        for (var i = 0; i < n; i++)
        {
            var aw = 0.0;
            for (var j = 0; j < n; j++)
            {
                aw += matrix[i, j] * result.Weights[j];
            }

            var lambdaW = result.LambdaMax * result.Weights[i];
            Assert.True(Math.Abs(aw - lambdaW) <= tolerance, $"Row {i}: Aw={aw} != lambda*w={lambdaW}");
        }
    }
}
