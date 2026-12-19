// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Engine;
using Ahp.Core.Models;

namespace Ahp.Core.Sensitivity;

/// <summary>
/// Default analytical one-way sensitivity analyzer computing exact affine alternative score trajectories
/// and rank-reversal crossover points for any top-level or nested criterion.
/// </summary>
public sealed class SensitivityAnalyzer : ISensitivityAnalyzer
{
    private const double BoundaryEpsilon = 1e-9;
    private const double DenominatorEpsilon = 1e-12;

    /// <inheritdoc />
    public SensitivityAnalysisResult Analyze(
        AhpProject project,
        AhpEvaluationResult baselineResult,
        Guid targetCriterionId,
        int steps = 100)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(baselineResult);

        if (steps < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(steps), steps, "Sensitivity sweep requires at least 2 steps.");
        }

        var criteriaById = baselineResult.Criteria.ToDictionary(static c => c.CriterionId);
        if (!criteriaById.TryGetValue(targetCriterionId, out var target))
        {
            throw new KeyNotFoundException($"Criterion '{targetCriterionId}' was not found in the baseline evaluation result.");
        }

        var alternatives = project.Alternatives;
        var altIds = alternatives.Select(static a => a.Id).ToArray();
        var altCount = altIds.Length;

        if (altCount == 0)
        {
            return new SensitivityAnalysisResult(
                target.CriterionId,
                target.Name,
                target.LocalWeight,
                target.GlobalWeight,
                [],
                []);
        }

        var parentId = target.ParentId;
        var parentGlobalWeight = parentId.HasValue ? criteriaById[parentId.Value].GlobalWeight : 1.0;

        var siblings = baselineResult.Criteria
            .Where(c => c.ParentId == parentId && c.CriterionId != targetCriterionId)
            .ToList();

        var leafCriteria = project.GetLeafCriteria();
        var baselineLeafWeights = baselineResult.Criteria
            .Where(static c => c.IsLeaf)
            .ToDictionary(static c => c.CriterionId, static c => c.GlobalWeight);

        // Extract implied unscaled leaf contributions per alternative from the baseline result:
        // contribution[leaf, alt] = baselineLeafWeight[leaf] * normalizedLocalScore[leaf, alt]
        var altById = baselineResult.RankedAlternatives.ToDictionary(static a => a.AlternativeId);
        var leafUnitScores = new Dictionary<Guid, double[]>(leafCriteria.Count);
        foreach (var leaf in leafCriteria)
        {
            var leafW = baselineLeafWeights.GetValueOrDefault(leaf.Id);
            var unit = new double[altCount];
            for (var a = 0; a < altCount; a++)
            {
                if (leafW > DenominatorEpsilon)
                {
                    unit[a] = altById[altIds[a]].LeafContributions.GetValueOrDefault(leaf.Id) / leafW;
                }
            }

            leafUnitScores[leaf.Id] = unit;
        }

        var scoresAtZero = ComputeRawScores(0.0, target, siblings, parentGlobalWeight, project, criteriaById, leafCriteria, leafUnitScores, altCount);
        var scoresAtOne = ComputeRawScores(1.0, target, siblings, parentGlobalWeight, project, criteriaById, leafCriteria, leafUnitScores, altCount);

        var crossovers = FindRankReversals(altIds, scoresAtZero, scoresAtOne);

        var curvePoints = new List<SensitivityPoint>(steps + 1);
        for (var s = 0; s <= steps; s++)
        {
            var t = (double)s / steps;
            curvePoints.Add(EvaluateNormalizedPoint(t, altIds, scoresAtZero, scoresAtOne));
        }

        return new SensitivityAnalysisResult(
            target.CriterionId,
            target.Name,
            target.LocalWeight,
            target.GlobalWeight,
            curvePoints,
            crossovers);
    }

    private static double[] ComputeRawScores(
        double targetLocalWeight,
        CriterionResult target,
        List<CriterionResult> siblings,
        double parentGlobalWeight,
        AhpProject project,
        Dictionary<Guid, CriterionResult> criteriaById,
        IReadOnlyList<CriterionNode> leafCriteria,
        Dictionary<Guid, double[]> leafUnitScores,
        int altCount)
    {
        var leafWeights = new Dictionary<Guid, double>(leafCriteria.Count);
        foreach (var leaf in leafCriteria)
        {
            leafWeights[leaf.Id] = criteriaById[leaf.Id].GlobalWeight;
        }

        // Only recalculate if the target has siblings; otherwise its local weight is fixed at 1.0 under its parent.
        if (siblings.Count > 0)
        {
            var remainingBaseline = siblings.Sum(static s => s.LocalWeight);
            var targetNewGlobal = parentGlobalWeight * targetLocalWeight;
            ApplyBranchScale(project.Criteria, target.CriterionId, targetNewGlobal, target.GlobalWeight, leafWeights);

            var remainingNew = 1.0 - targetLocalWeight;
            foreach (var sibling in siblings)
            {
                var newLocal = remainingBaseline > DenominatorEpsilon
                    ? remainingNew * (sibling.LocalWeight / remainingBaseline)
                    : remainingNew / siblings.Count;

                var newGlobal = parentGlobalWeight * newLocal;
                ApplyBranchScale(project.Criteria, sibling.CriterionId, newGlobal, sibling.GlobalWeight, leafWeights);
            }
        }

        var scores = new double[altCount];
        foreach (var leaf in leafCriteria)
        {
            var w = leafWeights[leaf.Id];
            var unit = leafUnitScores[leaf.Id];
            for (var a = 0; a < altCount; a++)
            {
                scores[a] += w * unit[a];
            }
        }

        return scores;
    }

    private static void ApplyBranchScale(
        IReadOnlyList<CriterionNode> roots,
        Guid branchRootId,
        double newBranchGlobal,
        double baselineBranchGlobal,
        Dictionary<Guid, double> leafWeights)
    {
        var branchNode = FindNode(roots, branchRootId);
        if (branchNode is null)
        {
            return;
        }

        var branchLeaves = branchNode.GetLeaves().ToList();
        if (branchLeaves.Count == 0)
        {
            return;
        }

        if (baselineBranchGlobal > DenominatorEpsilon)
        {
            var scale = newBranchGlobal / baselineBranchGlobal;
            foreach (var leaf in branchLeaves)
            {
                leafWeights[leaf.Id] *= scale;
            }
        }
        else
        {
            var equalShare = newBranchGlobal / branchLeaves.Count;
            foreach (var leaf in branchLeaves)
            {
                leafWeights[leaf.Id] = equalShare;
            }
        }
    }

    private static CriterionNode? FindNode(IEnumerable<CriterionNode> nodes, Guid id)
    {
        foreach (var node in nodes)
        {
            if (node.Id == id)
            {
                return node;
            }

            var match = FindNode(node.Children, id);
            if (match is not null)
            {
                return match;
            }
        }

        return null;
    }

    private static SensitivityPoint EvaluateNormalizedPoint(
        double t,
        Guid[] altIds,
        double[] scoresAtZero,
        double[] scoresAtOne)
    {
        var raw = new double[altIds.Length];
        var sum = 0.0;
        for (var a = 0; a < altIds.Length; a++)
        {
            raw[a] = ((1.0 - t) * scoresAtZero[a]) + (t * scoresAtOne[a]);
            sum += raw[a];
        }

        var dict = new Dictionary<Guid, double>(altIds.Length);
        for (var a = 0; a < altIds.Length; a++)
        {
            dict[altIds[a]] = sum > DenominatorEpsilon ? raw[a] / sum : 0.0;
        }

        return new SensitivityPoint(t, dict);
    }

    private static List<RankReversalPoint> FindRankReversals(
        Guid[] altIds,
        double[] scoresAtZero,
        double[] scoresAtOne)
    {
        var crossovers = new List<RankReversalPoint>();
        var n = altIds.Length;

        for (var i = 0; i < n; i++)
        {
            var slopeI = scoresAtOne[i] - scoresAtZero[i];
            for (var j = i + 1; j < n; j++)
            {
                var slopeJ = scoresAtOne[j] - scoresAtZero[j];
                var denom = slopeI - slopeJ;
                if (Math.Abs(denom) <= DenominatorEpsilon)
                {
                    continue;
                }

                var tStar = (scoresAtZero[j] - scoresAtZero[i]) / denom;
                if (tStar <= BoundaryEpsilon || tStar >= 1.0 - BoundaryEpsilon)
                {
                    continue;
                }

                var sum = 0.0;
                for (var a = 0; a < n; a++)
                {
                    sum += ((1.0 - tStar) * scoresAtZero[a]) + (tStar * scoresAtOne[a]);
                }

                var sharedRaw = ((1.0 - tStar) * scoresAtZero[i]) + (tStar * scoresAtOne[i]);
                var sharedNormalized = sum > DenominatorEpsilon ? sharedRaw / sum : 0.0;

                crossovers.Add(new RankReversalPoint(tStar, altIds[i], altIds[j], sharedNormalized));
            }
        }

        crossovers.Sort(static (a, b) => a.CriterionWeight.CompareTo(b.CriterionWeight));
        return crossovers;
    }
}
