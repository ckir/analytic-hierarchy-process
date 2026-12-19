// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.App.Services;

/// <summary>
/// Creates blank starter projects and a realistic pre-populated multi-level sample AHP decision study.
/// </summary>
public static class SampleProjectFactory
{
    /// <summary>
    /// Creates a minimal editable project containing two criteria, two alternatives, and one evaluator.
    /// </summary>
    /// <returns>A fresh blank <see cref="AhpProject"/>.</returns>
    public static AhpProject CreateBlankProject()
    {
        var c1 = new CriterionNode { Name = "Criterion 1", RatingIntensities = CreateDefaultIntensities() };
        var c2 = new CriterionNode { Name = "Criterion 2", RatingIntensities = CreateDefaultIntensities() };
        var a1 = new Alternative { Name = "Alternative A" };
        var a2 = new Alternative { Name = "Alternative B" };

        return new AhpProject
        {
            Title = "New AHP Study",
            Goal = "Choose the best option",
            Criteria = [c1, c2],
            Alternatives = [a1, a2],
            Evaluators = [new EvaluatorProfile { Name = "Evaluator 1", Weight = 1.0 }],
        };
    }

    /// <summary>
    /// Creates a rich, pre-populated multi-level, multi-evaluator sample AHP study demonstrating
    /// criteria hierarchy, sub-criteria, Ratings intensities, group aggregation, and sensitivity crossovers.
    /// </summary>
    /// <returns>A ready-to-evaluate sample <see cref="AhpProject"/>.</returns>
    public static AhpProject CreateSampleProject()
    {
        var cost = new CriterionNode
        {
            Name = "Cost",
            Description = "Total 3-year ownership and licensing cost.",
            RatingIntensities = CreateDefaultIntensities(),
        };

        var reliability = new CriterionNode
        {
            Name = "Reliability",
            Description = "SLA uptime, disaster recovery, and operational resilience.",
            RatingIntensities = CreateDefaultIntensities(),
        };

        var features = new CriterionNode
        {
            Name = "Features",
            Description = "Developer tooling, ecosystem maturity, and extensibility.",
            RatingIntensities = CreateDefaultIntensities(),
        };

        var quality = new CriterionNode
        {
            Name = "Quality",
            Description = "Overall technical quality and platform capability.",
            Children = [reliability, features],
        };

        var alpha = new Alternative { Name = "Cloud Alpha", Description = "Cost-optimized managed platform." };
        var beta = new Alternative { Name = "Cloud Beta", Description = "High-reliability enterprise suite." };
        var gamma = new Alternative { Name = "Cloud Gamma", Description = "Feature-rich developer platform." };

        var eval1 = new EvaluatorProfile { Name = "Lead Architect", RoleOrNote = "Technical Lead", Weight = 2.0 };
        var mRoot1 = new PairwiseMatrix([cost.Id, quality.Id]);
        mRoot1.SetComparison(cost.Id, quality.Id, 2.0);
        eval1.CriteriaMatrices[Guid.Empty] = mRoot1;

        var mSub1 = new PairwiseMatrix([reliability.Id, features.Id]);
        mSub1.SetComparison(reliability.Id, features.Id, 3.0);
        eval1.CriteriaMatrices[quality.Id] = mSub1;

        var mCost1 = new PairwiseMatrix([alpha.Id, beta.Id, gamma.Id]);
        mCost1.SetComparison(alpha.Id, beta.Id, 4.0);
        mCost1.SetComparison(alpha.Id, gamma.Id, 6.0);
        mCost1.SetComparison(beta.Id, gamma.Id, 2.0);
        eval1.AlternativeMatrices[cost.Id] = mCost1;

        var mRel1 = new PairwiseMatrix([alpha.Id, beta.Id, gamma.Id]);
        mRel1.SetComparison(beta.Id, alpha.Id, 5.0);
        mRel1.SetComparison(beta.Id, gamma.Id, 3.0);
        mRel1.SetComparison(gamma.Id, alpha.Id, 2.0);
        eval1.AlternativeMatrices[reliability.Id] = mRel1;

        var mFeat1 = new PairwiseMatrix([alpha.Id, beta.Id, gamma.Id]);
        mFeat1.SetComparison(gamma.Id, alpha.Id, 4.0);
        mFeat1.SetComparison(gamma.Id, beta.Id, 2.0);
        mFeat1.SetComparison(beta.Id, alpha.Id, 2.0);
        eval1.AlternativeMatrices[features.Id] = mFeat1;

        SeedDefaultRatings(eval1, [cost, reliability, features], alpha, beta, gamma);

        var eval2 = new EvaluatorProfile { Name = "Finance Director", RoleOrNote = "Budget Review", Weight = 1.0 };
        var mRoot2 = new PairwiseMatrix([cost.Id, quality.Id]);
        mRoot2.SetComparison(quality.Id, cost.Id, 2.0);
        eval2.CriteriaMatrices[Guid.Empty] = mRoot2;
        eval2.CriteriaMatrices[quality.Id] = mSub1.Clone();
        eval2.AlternativeMatrices[cost.Id] = mCost1.Clone();
        eval2.AlternativeMatrices[reliability.Id] = mRel1.Clone();
        eval2.AlternativeMatrices[features.Id] = mFeat1.Clone();

        SeedDefaultRatings(eval2, [cost, reliability, features], alpha, beta, gamma);

        return new AhpProject
        {
            Title = "Cloud Platform Selection",
            Description = "Sample multi-level, multi-evaluator AHP decision study.",
            Goal = "Select the optimal cloud platform",
            Criteria = [cost, quality],
            Alternatives = [alpha, beta, gamma],
            Evaluators = [eval1, eval2],
        };
    }

    /// <summary>
    /// Creates standard ordered rating intensity levels (<c>Excellent</c>, <c>Good</c>, <c>Fair</c>, <c>Poor</c>).
    /// </summary>
    /// <returns>A list of four default <see cref="RatingIntensity"/> levels.</returns>
    public static List<RatingIntensity> CreateDefaultIntensities() =>
    [
        new RatingIntensity { Name = "Excellent" },
        new RatingIntensity { Name = "Good" },
        new RatingIntensity { Name = "Fair" },
        new RatingIntensity { Name = "Poor" },
    ];

    private static void SeedDefaultRatings(
        EvaluatorProfile evaluator,
        IEnumerable<CriterionNode> leaves,
        Alternative alpha,
        Alternative beta,
        Alternative gamma)
    {
        foreach (var leaf in leaves)
        {
            if (leaf.RatingIntensities.Count < 4)
            {
                continue;
            }

            var ids = leaf.RatingIntensities.Select(static i => i.Id).ToArray();
            var m = new PairwiseMatrix(ids);
            m.SetComparison(0, 1, 2.0);
            m.SetComparison(0, 2, 4.0);
            m.SetComparison(0, 3, 8.0);
            m.SetComparison(1, 2, 2.0);
            m.SetComparison(1, 3, 4.0);
            m.SetComparison(2, 3, 2.0);
            evaluator.RatingIntensityMatrices[leaf.Id] = m;

            evaluator.AlternativeRatings[leaf.Id] = leaf.Name switch
            {
                "Cost" => new() { [alpha.Id] = ids[0], [beta.Id] = ids[2], [gamma.Id] = ids[3] },
                "Reliability" => new() { [alpha.Id] = ids[2], [beta.Id] = ids[0], [gamma.Id] = ids[1] },
                _ => new() { [alpha.Id] = ids[2], [beta.Id] = ids[1], [gamma.Id] = ids[0] },
            };
        }
    }
}
