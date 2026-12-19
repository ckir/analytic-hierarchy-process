// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;
using Xunit;

namespace Ahp.Core.Tests;

public sealed class PairwiseMatrixTests
{
    [Fact]
    public void SetComparison_EnforcesReciprocityAndGuidLookup()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        var matrix = new PairwiseMatrix(ids);

        matrix.SetComparison(0, 1, 5.0);
        matrix.SetComparison(ids[1], ids[2], 3.0);

        Assert.Equal(5.0, matrix[0, 1], precision: 12);
        Assert.Equal(1.0 / 5.0, matrix[1, 0], precision: 12);
        Assert.Equal(3.0, matrix.GetComparison(ids[1], ids[2]), precision: 12);
        Assert.Equal(1.0 / 3.0, matrix.GetComparison(ids[2], ids[1]), precision: 12);
        Assert.Equal(1.0, matrix[0, 0], precision: 12);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-2.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void SetComparison_NonPositiveOrNonFinite_Throws(double value)
    {
        var matrix = new PairwiseMatrix([Guid.NewGuid(), Guid.NewGuid()]);
        Assert.Throws<ArgumentOutOfRangeException>(() => matrix.SetComparison(0, 1, value));
    }

    [Fact]
    public void SetComparison_NonUnitDiagonal_Throws()
    {
        var matrix = new PairwiseMatrix([Guid.NewGuid(), Guid.NewGuid()]);
        Assert.Throws<ArgumentOutOfRangeException>(() => matrix.SetComparison(0, 0, 2.0));
    }

    [Fact]
    public void FromValues_ValidatesReciprocityAndShape()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        var nonReciprocal = new double[,]
        {
            { 1.0, 3.0, 5.0 },
            { 1.0 / 3.0, 1.0, 2.0 },
            { 1.0 / 4.0, 0.5, 1.0 }, // violates 5 * (1/4) != 1
        };

        Assert.Throws<ArgumentException>(() => PairwiseMatrix.FromValues(ids, nonReciprocal));

        var wrongShape = new double[,] { { 1.0, 2.0 }, { 0.5, 1.0 } };
        Assert.Throws<ArgumentException>(() => PairwiseMatrix.FromValues(ids, wrongShape));
    }

    [Fact]
    public void Clone_ProducesIndependentCopy()
    {
        var matrix = new PairwiseMatrix([Guid.NewGuid(), Guid.NewGuid()]);
        matrix.SetComparison(0, 1, 4.0);

        var copy = matrix.Clone();
        copy.SetComparison(0, 1, 9.0);

        Assert.Equal(4.0, matrix[0, 1], precision: 12);
        Assert.Equal(9.0, copy[0, 1], precision: 12);
    }

    [Fact]
    public void Constructor_DuplicateIds_Throws()
    {
        var id = Guid.NewGuid();
        Assert.Throws<ArgumentException>(() => new PairwiseMatrix([id, id]));
    }
}
