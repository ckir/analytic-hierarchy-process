// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Xunit;

namespace Ahp.Core.Tests;

public sealed class SaatyConstantsTests
{
    [Theory]
    [InlineData(1, 0.00)]
    [InlineData(2, 0.00)]
    [InlineData(3, 0.58)]
    [InlineData(15, 1.59)]
    public void GetRandomIndex_ReturnsExpectedCanonicalValue(int order, double expected)
    {
        var actual = SaatyConstants.GetRandomIndex(order);
        Assert.Equal(expected, actual, precision: 6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    public void GetRandomIndex_OutOfRange_ThrowsArgumentOutOfRangeException(int order)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SaatyConstants.GetRandomIndex(order));
    }
}
