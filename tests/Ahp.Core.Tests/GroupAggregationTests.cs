// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Computation;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using Xunit;

namespace Ahp.Core.Tests;

public sealed class GroupAggregationTests
{
    [Fact]
    public void AggregateJudgmentsAij_ComputesWeightedGeometricMeanAndPreservesReciprocity()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
        var m1 = new PairwiseMatrix(ids);
        m1.SetComparison(0, 1, 2.0);
        var m2 = new PairwiseMatrix(ids);
        m2.SetComparison(0, 1, 8.0);

        var weights = GroupMatrixAggregator.NormalizeWeights([1.0, 1.0]);
        var aggregated = GroupMatrixAggregator.AggregateJudgmentsAij([m1, m2], weights);

        Assert.Equal(4.0, aggregated[0, 1], precision: 10); // sqrt(2 * 8)
        Assert.Equal(0.25, aggregated[1, 0], precision: 10);
    }

    [Fact]
    public void AggregatePrioritiesAip_GeometricAndArithmeticMatchExactFormulas()
    {
        IReadOnlyList<double>[] vectors =
        [
            [0.8, 0.2],
            [0.4, 0.6],
            [0.2, 0.8],
        ];
        var weights = GroupMatrixAggregator.NormalizeWeights([2.0, 1.0, 1.0]); // [0.5, 0.25, 0.25]

        var arith = GroupMatrixAggregator.AggregatePrioritiesAip(vectors, weights, useGeometricMean: false);
        Assert.Equal(0.55, arith[0], precision: 10); // 0.5*0.8 + 0.25*0.4 + 0.25*0.2
        Assert.Equal(0.45, arith[1], precision: 10);

        var geom = GroupMatrixAggregator.AggregatePrioritiesAip(vectors, weights, useGeometricMean: true);
        var raw0 = Math.Pow(0.8, 0.5) * Math.Pow(0.4, 0.25) * Math.Pow(0.2, 0.25);
        var raw1 = Math.Pow(0.2, 0.5) * Math.Pow(0.6, 0.25) * Math.Pow(0.8, 0.25);
        Assert.Equal(raw0 / (raw0 + raw1), geom[0], precision: 10);
        Assert.Equal(raw1 / (raw0 + raw1), geom[1], precision: 10);
    }

    [Fact]
    public void ComputeConsensusIndex_CoversFullAgreementDisagreementAndPartial()
    {
        var equalWeights = new[] { 0.5, 0.5 };

        var identical = GroupMatrixAggregator.ComputeConsensusIndex([[0.7, 0.3], [0.7, 0.3]], equalWeights);
        Assert.Equal(1.0, identical, precision: 10);

        var orthogonal = GroupMatrixAggregator.ComputeConsensusIndex([[1.0, 0.0], [0.0, 1.0]], equalWeights);
        Assert.Equal(0.0, orthogonal, precision: 10);

        var partial = GroupMatrixAggregator.ComputeConsensusIndex([[0.7, 0.3], [0.5, 0.5]], equalWeights);
        Assert.InRange(partial, 0.01, 0.99);
    }

    [Theory]
    [InlineData(GroupAggregationMethod.AggregationOfIndividualJudgments)]
    [InlineData(GroupAggregationMethod.AggregationOfIndividualPrioritiesGeometric)]
    [InlineData(GroupAggregationMethod.AggregationOfIndividualPrioritiesArithmetic)]
    public void Evaluate_MultiEvaluatorModes_ProduceValidNormalizedGroupResults(GroupAggregationMethod method)
    {
        var c1 = new CriterionNode { Name = "Cost" };
        var c2 = new CriterionNode { Name = "Value" };
        var a1 = new Alternative { Name = "A1" };
        var a2 = new Alternative { Name = "A2" };

        var e1 = new EvaluatorProfile { Name = "Alice", Weight = 2.0 };
        var e1Alt = new PairwiseMatrix([a1.Id, a2.Id]);
        e1Alt.SetComparison(a1.Id, a2.Id, 5.0);
        e1.AlternativeMatrices[c1.Id] = e1Alt;
        e1.AlternativeMatrices[c2.Id] = e1Alt.Clone();

        var e2 = new EvaluatorProfile { Name = "Bob", Weight = 1.0 };
        var e2Alt = new PairwiseMatrix([a1.Id, a2.Id]);
        e2Alt.SetComparison(a2.Id, a1.Id, 3.0);
        e2.AlternativeMatrices[c1.Id] = e2Alt;
        e2.AlternativeMatrices[c2.Id] = e2Alt.Clone();

        var project = new AhpProject
        {
            GroupAggregationMethod = method,
            Criteria = [c1, c2],
            Alternatives = [a1, a2],
            Evaluators = [e1, e2],
        };

        var result = new AhpCalculator().Evaluate(project);

        Assert.Equal(2, result.IndividualEvaluators.Count);
        Assert.Equal(1.0, result.RankedAlternatives.Sum(static a => a.GlobalScore), precision: 10);
        Assert.Equal(a1.Id, result.RankedAlternatives[0].AlternativeId);
        Assert.InRange(result.GroupConsensusIndex, 0.0, 1.0);

        foreach (var alt in result.RankedAlternatives)
        {
            Assert.Equal(alt.GlobalScore, alt.LeafContributions.Values.Sum(), precision: 10);
        }
    }

    [Fact]
    public void Evaluate_MultiEvaluatorRatingsAij_AggregatesAssignedIntensities()
    {
        var high = new RatingIntensity { Name = "High" };
        var low = new RatingIntensity { Name = "Low" };
        var c1 = new CriterionNode { Name = "Score", RatingIntensities = [high, low] };
        var a1 = new Alternative { Name = "A1" };
        var a2 = new Alternative { Name = "A2" };

        var mIntensity = new PairwiseMatrix([high.Id, low.Id]);
        mIntensity.SetComparison(high.Id, low.Id, 4.0); // idealized [1.0, 0.25]

        var e1 = new EvaluatorProfile
        {
            Name = "E1",
            RatingIntensityMatrices = { [c1.Id] = mIntensity },
            AlternativeRatings = { [c1.Id] = new() { [a1.Id] = high.Id, [a2.Id] = low.Id } },
        };

        var e2 = new EvaluatorProfile
        {
            Name = "E2",
            RatingIntensityMatrices = { [c1.Id] = mIntensity.Clone() },
            AlternativeRatings = { [c1.Id] = new() { [a1.Id] = high.Id, [a2.Id] = high.Id } },
        };

        var project = new AhpProject
        {
            EvaluationMode = EvaluationMode.Ratings,
            SynthesisMode = SynthesisMode.Ideal,
            GroupAggregationMethod = GroupAggregationMethod.AggregationOfIndividualJudgments,
            Criteria = [c1],
            Alternatives = [a1, a2],
            Evaluators = [e1, e2],
        };

        var result = new AhpCalculator().Evaluate(project);

        // A1 geometric mean = sqrt(1 * 1) = 1.0; A2 = sqrt(0.25 * 1) = 0.5 -> normalized [2/3, 1/3]
        Assert.Equal(a1.Id, result.RankedAlternatives[0].AlternativeId);
        Assert.Equal(2.0 / 3.0, result.RankedAlternatives[0].GlobalScore, precision: 8);
        Assert.Equal(1.0 / 3.0, result.RankedAlternatives[1].GlobalScore, precision: 8);
    }
}
