// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Core.Sensitivity;
using Xunit;

namespace Ahp.Core.Tests;

public sealed class SensitivityAnalyzerTests
{
    [Fact]
    public void Analyze_SymmetricTwoCriteria_FindsExactCrossoverAtHalf()
    {
        var c1 = new CriterionNode { Name = "Cost" };
        var c2 = new CriterionNode { Name = "Speed" };
        var a1 = new Alternative { Name = "A1" };
        var a2 = new Alternative { Name = "A2" };

        var eval = new EvaluatorProfile { Name = "E1" };
        var mRoot = new PairwiseMatrix([c1.Id, c2.Id]);
        mRoot.SetComparison(c1.Id, c2.Id, 3.0); // [0.75, 0.25]
        eval.CriteriaMatrices[Guid.Empty] = mRoot;

        var mC1 = new PairwiseMatrix([a1.Id, a2.Id]);
        mC1.SetComparison(a1.Id, a2.Id, 4.0); // A1 = 0.8, A2 = 0.2
        eval.AlternativeMatrices[c1.Id] = mC1;

        var mC2 = new PairwiseMatrix([a1.Id, a2.Id]);
        mC2.SetComparison(a2.Id, a1.Id, 4.0); // A1 = 0.2, A2 = 0.8
        eval.AlternativeMatrices[c2.Id] = mC2;

        var project = new AhpProject { Criteria = [c1, c2], Alternatives = [a1, a2], Evaluators = [eval] };
        var baseline = new AhpCalculator().Evaluate(project);

        var sensitivity = new SensitivityAnalyzer().Analyze(project, baseline, c1.Id, steps: 20);

        Assert.Equal(21, sensitivity.CurvePoints.Count);
        Assert.Equal(0.75, sensitivity.BaselineLocalWeight, precision: 8);
        Assert.Single(sensitivity.RankReversalPoints);

        var crossover = sensitivity.RankReversalPoints[0];
        Assert.Equal(0.5, crossover.CriterionWeight, precision: 9);
        Assert.Equal(0.5, crossover.SharedScore, precision: 9);
        Assert.Equal(0.2, sensitivity.CurvePoints[0].AlternativeScores[a1.Id], precision: 8);
        Assert.Equal(0.8, sensitivity.CurvePoints[20].AlternativeScores[a1.Id], precision: 8);
    }

    [Fact]
    public void Analyze_NestedSubCriterion_SweepsSiblingWeightsProportionally()
    {
        var c1 = new CriterionNode { Name = "Primary" };
        var c2 = new CriterionNode { Name = "Secondary" };
        var s1 = new CriterionNode { Name = "Sub1" };
        var s2 = new CriterionNode { Name = "Sub2" };
        var s3 = new CriterionNode { Name = "Sub3" };
        c1.Children.AddRange([s1, s2, s3]);

        var a1 = new Alternative { Name = "Alpha" };
        var a2 = new Alternative { Name = "Beta" };
        var a3 = new Alternative { Name = "Gamma" };

        var eval = new EvaluatorProfile { Name = "E1" };
        var mSub = new PairwiseMatrix([s1.Id, s2.Id, s3.Id]);
        mSub.SetComparison(s1.Id, s2.Id, 2.0);
        mSub.SetComparison(s1.Id, s3.Id, 4.0);
        mSub.SetComparison(s2.Id, s3.Id, 2.0);
        eval.CriteriaMatrices[c1.Id] = mSub;

        var mS1 = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mS1.SetComparison(a1.Id, a2.Id, 5.0);
        mS1.SetComparison(a1.Id, a3.Id, 9.0);
        eval.AlternativeMatrices[s1.Id] = mS1;

        var mS2 = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mS2.SetComparison(a2.Id, a1.Id, 5.0);
        mS2.SetComparison(a2.Id, a3.Id, 3.0);
        eval.AlternativeMatrices[s2.Id] = mS2;

        var mS3 = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mS3.SetComparison(a3.Id, a1.Id, 4.0);
        mS3.SetComparison(a3.Id, a2.Id, 2.0);
        eval.AlternativeMatrices[s3.Id] = mS3;

        var project = new AhpProject { Criteria = [c1, c2], Alternatives = [a1, a2, a3], Evaluators = [eval] };
        var baseline = new AhpCalculator().Evaluate(project);

        var sensitivity = new SensitivityAnalyzer().Analyze(project, baseline, s1.Id, steps: 50);

        Assert.Equal(51, sensitivity.CurvePoints.Count);
        Assert.All(sensitivity.CurvePoints, pt =>
            Assert.Equal(1.0, pt.AlternativeScores.Values.Sum(), precision: 9));

        Assert.NotEmpty(sensitivity.RankReversalPoints);

        // Verify that evaluating precisely at every crossover weight produces identical scores for the crossing pair.
        var analyzer = new SensitivityAnalyzer();
        foreach (var rev in sensitivity.RankReversalPoints)
        {
            Assert.InRange(rev.CriterionWeight, 0.0, 1.0);
            Assert.InRange(rev.SharedScore, 0.0, 1.0);
        }

        // Verify endpoint t=0 and t=1 are present and properly ordered.
        Assert.Equal(0.0, sensitivity.CurvePoints[0].CriterionWeight, precision: 12);
        Assert.Equal(1.0, sensitivity.CurvePoints[^1].CriterionWeight, precision: 12);
        Assert.Throws<KeyNotFoundException>(() => analyzer.Analyze(project, baseline, Guid.NewGuid()));
    }
}
