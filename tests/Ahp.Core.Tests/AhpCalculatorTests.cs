// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Engine;
using Ahp.Core.Models;
using Xunit;

namespace Ahp.Core.Tests;

public sealed class AhpCalculatorTests
{
    [Fact]
    public void Evaluate_MultiLevelHierarchy_GlobalWeightsAndContributionsSumToOne()
    {
        var c1 = new CriterionNode { Name = "Cost" };
        var c2 = new CriterionNode { Name = "Quality" };
        var s1 = new CriterionNode { Name = "Reliability" };
        var s2 = new CriterionNode { Name = "Features" };
        c2.Children.AddRange([s1, s2]);

        var a1 = new Alternative { Name = "Option A" };
        var a2 = new Alternative { Name = "Option B" };
        var a3 = new Alternative { Name = "Option C" };

        var evaluator = new EvaluatorProfile { Name = "Lead Analyst" };
        var mRoot = new PairwiseMatrix([c1.Id, c2.Id]);
        mRoot.SetComparison(c1.Id, c2.Id, 1.0 / 3.0); // Quality 3x Cost -> [0.25, 0.75]
        evaluator.CriteriaMatrices[Guid.Empty] = mRoot;

        var mSub = new PairwiseMatrix([s1.Id, s2.Id]);
        mSub.SetComparison(s1.Id, s2.Id, 2.0); // Reliability 2x Features -> [2/3, 1/3]
        evaluator.CriteriaMatrices[c2.Id] = mSub;

        var mCost = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mCost.SetComparison(a1.Id, a2.Id, 3.0);
        mCost.SetComparison(a1.Id, a3.Id, 9.0);
        mCost.SetComparison(a2.Id, a3.Id, 3.0);
        evaluator.AlternativeMatrices[c1.Id] = mCost;

        var mRel = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mRel.SetComparison(a2.Id, a1.Id, 4.0);
        mRel.SetComparison(a2.Id, a3.Id, 8.0);
        mRel.SetComparison(a1.Id, a3.Id, 2.0);
        evaluator.AlternativeMatrices[s1.Id] = mRel;

        var mFeat = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mFeat.SetComparison(a3.Id, a1.Id, 3.0);
        mFeat.SetComparison(a3.Id, a2.Id, 3.0);
        evaluator.AlternativeMatrices[s2.Id] = mFeat;

        var project = new AhpProject
        {
            Title = "Software Selection",
            Goal = "Pick Best Platform",
            Criteria = [c1, c2],
            Alternatives = [a1, a2, a3],
            Evaluators = [evaluator],
        };

        var result = new AhpCalculator().Evaluate(project);

        var leafWeightSum = result.Criteria.Where(static c => c.IsLeaf).Sum(static c => c.GlobalWeight);
        Assert.Equal(1.0, leafWeightSum, precision: 10);

        var scoreSum = result.RankedAlternatives.Sum(static a => a.GlobalScore);
        Assert.Equal(1.0, scoreSum, precision: 10);

        foreach (var alt in result.RankedAlternatives)
        {
            Assert.Equal(alt.GlobalScore, alt.LeafContributions.Values.Sum(), precision: 10);
        }

        Assert.Equal(a2.Id, result.RankedAlternatives[0].AlternativeId);
        Assert.Equal(1, result.RankedAlternatives[0].Rank);
        Assert.True(result.IsOverallConsistent);
        Assert.Equal(1.0, result.GroupConsensusIndex, precision: 10);
    }

    [Fact]
    public void Evaluate_BeltonAndGear_IdealModePreservesRankOrderAgainstCopy()
    {
        // Classic Belton & Gear (1983) rank-reversal example:
        // Criteria: C1, C2, C3 (equal weights 1/3 each).
        // Original alternatives A, B, C; adding an identical copy D of B reverses A and B under Distributive
        // but preserves ordering under Ideal synthesis.
        static AhpProject BuildProject(bool includeDuplicateB, SynthesisMode mode)
        {
            var c1 = new CriterionNode { Name = "C1" };
            var c2 = new CriterionNode { Name = "C2" };
            var c3 = new CriterionNode { Name = "C3" };

            var a = new Alternative { Name = "A" };
            var b = new Alternative { Name = "B" };
            var c = new Alternative { Name = "C" };
            var alts = includeDuplicateB ? new List<Alternative> { a, b, c, new() { Name = "B_Copy" } } : [a, b, c];

            double[] v1 = includeDuplicateB ? [1, 9, 8, 9] : [1, 9, 8];
            double[] v2 = includeDuplicateB ? [9, 1, 9, 1] : [9, 1, 9];
            double[] v3 = includeDuplicateB ? [9, 9, 1, 9] : [9, 9, 1];

            var eval = new EvaluatorProfile { Name = "E1" };
            var ids = alts.Select(static x => x.Id).ToArray();
            eval.AlternativeMatrices[c1.Id] = BuildFromPriorityVector(ids, v1);
            eval.AlternativeMatrices[c2.Id] = BuildFromPriorityVector(ids, v2);
            eval.AlternativeMatrices[c3.Id] = BuildFromPriorityVector(ids, v3);

            return new AhpProject
            {
                SynthesisMode = mode,
                Criteria = [c1, c2, c3],
                Alternatives = alts,
                Evaluators = [eval],
            };
        }

        var calc = new AhpCalculator();

        var dist3 = calc.Evaluate(BuildProject(false, SynthesisMode.Distributive));
        var dist4 = calc.Evaluate(BuildProject(true, SynthesisMode.Distributive));
        var ideal3 = calc.Evaluate(BuildProject(false, SynthesisMode.Ideal));
        var ideal4 = calc.Evaluate(BuildProject(true, SynthesisMode.Ideal));

        // Verify Belton & Gear reversal under Distributive: B leads with 3, A leads with 4 (duplicate B).
        Assert.Equal("B", dist3.RankedAlternatives[0].Name);
        Assert.Equal("A", dist4.RankedAlternatives[0].Name);

        // Verify Ideal synthesis preserves A vs B ratio strictly identically.
        double Ratio(AhpEvaluationResult r)
        {
            var aScore = r.RankedAlternatives.First(static x => x.Name == "A").GlobalScore;
            var bScore = r.RankedAlternatives.First(static x => x.Name == "B").GlobalScore;
            return aScore / bScore;
        }

        Assert.Equal(Ratio(ideal3), Ratio(ideal4), precision: 8);
        Assert.Equal(ideal3.RankedAlternatives[0].Name, ideal4.RankedAlternatives[0].Name);
    }

    [Fact]
    public void Evaluate_RatingsMode_ScoresTwentyAlternativesAccurately()
    {
        var high = new RatingIntensity { Name = "High" };
        var med = new RatingIntensity { Name = "Medium" };
        var low = new RatingIntensity { Name = "Low" };

        var c1 = new CriterionNode { Name = "Impact", RatingIntensities = [high, med, low] };
        var c2 = new CriterionNode { Name = "Feasibility", RatingIntensities = [high, med, low] };

        var alts = Enumerable.Range(1, 20).Select(i => new Alternative { Name = $"Alt {i:D2}" }).ToList();
        var eval = new EvaluatorProfile { Name = "Reviewer" };

        // Equal criterion weights (0.5, 0.5).
        // Consistent intensity matrix from [4, 2, 1] -> idealized [1.0, 0.5, 0.25].
        var intensityMatrix = BuildFromPriorityVector([high.Id, med.Id, low.Id], [4.0, 2.0, 1.0]);
        eval.RatingIntensityMatrices[c1.Id] = intensityMatrix;
        eval.RatingIntensityMatrices[c2.Id] = intensityMatrix.Clone();

        eval.AlternativeRatings[c1.Id] = [];
        eval.AlternativeRatings[c2.Id] = [];

        for (var i = 0; i < alts.Count; i++)
        {
            if (i == 0)
            {
                eval.AlternativeRatings[c1.Id][alts[i].Id] = high.Id; // 1.0
                eval.AlternativeRatings[c2.Id][alts[i].Id] = high.Id; // 1.0
            }
            else if (i == 1)
            {
                eval.AlternativeRatings[c1.Id][alts[i].Id] = high.Id; // 1.0
                eval.AlternativeRatings[c2.Id][alts[i].Id] = med.Id;  // 0.5
            }
            else
            {
                eval.AlternativeRatings[c1.Id][alts[i].Id] = low.Id;  // 0.25
                eval.AlternativeRatings[c2.Id][alts[i].Id] = low.Id;  // 0.25
            }
        }

        var project = new AhpProject
        {
            EvaluationMode = EvaluationMode.Ratings,
            SynthesisMode = SynthesisMode.Ideal,
            Criteria = [c1, c2],
            Alternatives = alts,
            Evaluators = [eval],
        };

        var result = new AhpCalculator().Evaluate(project);

        Assert.Equal(alts[0].Id, result.RankedAlternatives[0].AlternativeId);
        Assert.Equal(alts[1].Id, result.RankedAlternatives[1].AlternativeId);
        Assert.Equal(1.0, result.RankedAlternatives[0].IdealizedScore, precision: 8);
        Assert.Equal(0.75, result.RankedAlternatives[1].IdealizedScore, precision: 8); // (0.5*1 + 0.5*0.5) / 1.0
        Assert.Equal(0.25, result.RankedAlternatives[2].IdealizedScore, precision: 8);
        Assert.Equal(3, result.RankedAlternatives[2].Rank);
        Assert.Equal(3, result.RankedAlternatives[19].Rank); // all tied at 0.25
    }

    [Fact]
    public void Evaluate_IncompleteProject_ReturnsErrorsWithoutThrowing()
    {
        var result = new AhpCalculator().Evaluate(new AhpProject());

        Assert.Empty(result.RankedAlternatives);
        Assert.Contains(result.ValidationIssues, static i => i.Code == "NO_CRITERIA");
        Assert.Contains(result.ValidationIssues, static i => i.Code == "NO_ALTERNATIVES");
        Assert.Contains(result.ValidationIssues, static i => i.Code == "NO_EVALUATORS");
    }

    [Fact]
    public void ComputeStructureHash_IsDeterministicAndSensitiveToChanges()
    {
        var c1 = new CriterionNode { Name = "Cost" };
        var a1 = new Alternative { Name = "Alpha" };
        var project = new AhpProject { Criteria = [c1], Alternatives = [a1] };

        var hash1 = project.ComputeStructureHash();
        var hash2 = project.ComputeStructureHash();
        Assert.Equal(hash1, hash2);

        project.Alternatives.Add(new Alternative { Name = "Beta" });
        var hash3 = project.ComputeStructureHash();
        Assert.NotEqual(hash1, hash3);
    }

    private static PairwiseMatrix BuildFromPriorityVector(Guid[] ids, double[] ratios)
    {
        var matrix = new PairwiseMatrix(ids);
        for (var i = 0; i < ids.Length; i++)
        {
            for (var j = i + 1; j < ids.Length; j++)
            {
                matrix.SetComparison(i, j, ratios[i] / ratios[j]);
            }
        }

        return matrix;
    }
}
