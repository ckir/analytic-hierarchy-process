// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Computation;
using Ahp.Core.Models;

namespace Ahp.Core.Engine;

/// <summary>
/// Default pure .NET 11 implementation of <see cref="IAhpCalculator"/> supporting multi-level hierarchies,
/// Relative and Ratings modes, Distributive and Ideal synthesis, and AIJ/AIP group aggregation.
/// </summary>
public sealed class AhpCalculator : IAhpCalculator
{
    private const double TieTolerance = 1e-12;

    /// <inheritdoc />
    public AhpEvaluationResult Evaluate(AhpProject project)
    {
        ArgumentNullException.ThrowIfNull(project);

        var issues = new List<ValidationIssue>();

        if (project.Criteria.Count == 0)
        {
            issues.Add(new ValidationIssue("NO_CRITERIA", "The hierarchy contains no criteria.", ValidationSeverity.Error));
        }

        if (project.Alternatives.Count == 0)
        {
            issues.Add(new ValidationIssue("NO_ALTERNATIVES", "The project contains no alternatives.", ValidationSeverity.Error));
        }

        if (project.Evaluators.Count == 0)
        {
            issues.Add(new ValidationIssue("NO_EVALUATORS", "The project contains no evaluators.", ValidationSeverity.Error));
        }

        foreach (var evaluator in project.Evaluators)
        {
            if (!double.IsFinite(evaluator.Weight) || evaluator.Weight <= 0.0)
            {
                issues.Add(new ValidationIssue(
                    "INVALID_EVALUATOR_WEIGHT",
                    $"Evaluator '{evaluator.Name}' has a non-positive or non-finite weight ({evaluator.Weight}).",
                    ValidationSeverity.Error,
                    evaluator.Id));
            }
        }

        if (issues.Any(static i => i.Severity == ValidationSeverity.Error))
        {
            return new AhpEvaluationResult(
                project.EvaluationMode,
                project.PrioritizationMethod,
                project.SynthesisMode,
                project.GroupAggregationMethod,
                [],
                [],
                new Dictionary<MatrixKey, MatrixPriorityResult>(),
                [],
                1.0,
                0.0,
                true,
                issues);
        }

        var leaves = project.GetLeafCriteria();
        if (project.EvaluationMode == EvaluationMode.Ratings)
        {
            foreach (var leaf in leaves)
            {
                if (leaf.RatingIntensities.Count == 0)
                {
                    issues.Add(new ValidationIssue(
                        "MISSING_RATING_INTENSITIES",
                        $"Leaf criterion '{leaf.Name}' has no rating intensities defined for Ratings mode.",
                        ValidationSeverity.Warning,
                        leaf.Id));
                }
            }
        }

        var normalizedWeights = GroupMatrixAggregator.NormalizeWeights(
            project.Evaluators.Select(static e => e.Weight).ToArray());

        var individualResults = new List<EvaluatorEvaluationResult>(project.Evaluators.Count);
        for (var i = 0; i < project.Evaluators.Count; i++)
        {
            var eval = project.Evaluators[i];
            var evalSnapshot = EvaluateSingleProfile(project, eval, normalizedWeights[i], leaves, collectDiagnostics: false, issues);
            individualResults.Add(evalSnapshot);
        }

        if (project.Evaluators.Count == 1)
        {
            var single = individualResults[0];
            CollectMatrixIssues(single.MatrixResults, project.ConsistencyThreshold, issues);
            return new AhpEvaluationResult(
                project.EvaluationMode,
                project.PrioritizationMethod,
                project.SynthesisMode,
                project.GroupAggregationMethod,
                single.Criteria,
                single.RankedAlternatives,
                single.MatrixResults,
                individualResults,
                1.0,
                single.MaxConsistencyRatio,
                single.IsOverallConsistent,
                issues);
        }

        var consensus = ComputeGroupConsensus(project, individualResults, normalizedWeights);

        if (project.GroupAggregationMethod == GroupAggregationMethod.AggregationOfIndividualJudgments)
        {
            var aijResult = EvaluateGroupAij(project, normalizedWeights, leaves, individualResults, consensus, issues);
            return aijResult;
        }

        var useGeometric = project.GroupAggregationMethod == GroupAggregationMethod.AggregationOfIndividualPrioritiesGeometric;
        return EvaluateGroupAip(project, normalizedWeights, leaves, individualResults, consensus, useGeometric, issues);
    }

    private static EvaluatorEvaluationResult EvaluateSingleProfile(
        AhpProject project,
        EvaluatorProfile evaluator,
        double normalizedEvaluatorWeight,
        IReadOnlyList<CriterionNode> leaves,
        bool collectDiagnostics,
        List<ValidationIssue> issues)
    {
        var matrixResults = new Dictionary<MatrixKey, MatrixPriorityResult>();
        var criteriaResults = new List<CriterionResult>();

        var rootIds = project.Criteria.Select(static c => c.Id).ToArray();
        var rootMatrix = GetOrIdentityMatrix(evaluator.CriteriaMatrices, Guid.Empty, rootIds);
        var rootSolved = PairwiseMatrixSolver.Solve(rootMatrix, project.PrioritizationMethod, project.ConsistencyThreshold);
        matrixResults[new MatrixKey(MatrixScope.Criteria, Guid.Empty)] = rootSolved;

        TraverseCriteria(
            project.Criteria,
            rootSolved,
            parentId: null,
            parentGlobalWeight: 1.0,
            depth: 0,
            project,
            criteriaMatrixProvider: (ownerId, ids) => GetOrIdentityMatrix(evaluator.CriteriaMatrices, ownerId, ids),
            altMatrixProvider: (leafId, ids) => GetOrIdentityMatrix(evaluator.AlternativeMatrices, leafId, ids),
            intensityMatrixProvider: (leafId, ids) => GetOrIdentityMatrix(evaluator.RatingIntensityMatrices, leafId, ids),
            matrixResults,
            criteriaResults);

        var leafLocalScores = ComputeLeafLocalAlternativeScores(
            project,
            leaves,
            matrixResults,
            (leaf, altIndex, idealizedIntensityWeights) =>
                LookupAssignedRatingScore(evaluator, leaf, project.Alternatives[altIndex].Id, idealizedIntensityWeights));

        var ranked = SynthesizeAlternatives(project.Alternatives, leaves, criteriaResults, leafLocalScores);
        var (maxCr, isConsistent) = SummarizeConsistency(matrixResults, project.ConsistencyThreshold);

        if (collectDiagnostics)
        {
            CollectMatrixIssues(matrixResults, project.ConsistencyThreshold, issues);
        }

        return new EvaluatorEvaluationResult(
            evaluator.Id,
            evaluator.Name,
            normalizedEvaluatorWeight,
            criteriaResults,
            ranked,
            matrixResults,
            maxCr,
            isConsistent);
    }

    private static AhpEvaluationResult EvaluateGroupAij(
        AhpProject project,
        double[] normalizedWeights,
        IReadOnlyList<CriterionNode> leaves,
        List<EvaluatorEvaluationResult> individualResults,
        double consensus,
        List<ValidationIssue> issues)
    {
        var matrixResults = new Dictionary<MatrixKey, MatrixPriorityResult>();
        var criteriaResults = new List<CriterionResult>();

        var rootIds = project.Criteria.Select(static c => c.Id).ToArray();
        var rootAggregated = AggregateCriteriaMatrix(project.Evaluators, normalizedWeights, Guid.Empty, rootIds);
        var rootSolved = PairwiseMatrixSolver.Solve(rootAggregated, project.PrioritizationMethod, project.ConsistencyThreshold);
        matrixResults[new MatrixKey(MatrixScope.Criteria, Guid.Empty)] = rootSolved;

        TraverseCriteria(
            project.Criteria,
            rootSolved,
            parentId: null,
            parentGlobalWeight: 1.0,
            depth: 0,
            project,
            criteriaMatrixProvider: (ownerId, ids) => AggregateCriteriaMatrix(project.Evaluators, normalizedWeights, ownerId, ids),
            altMatrixProvider: (leafId, ids) => AggregateAlternativeMatrix(project.Evaluators, normalizedWeights, leafId, ids),
            intensityMatrixProvider: (leafId, ids) => AggregateIntensityMatrix(project.Evaluators, normalizedWeights, leafId, ids),
            matrixResults,
            criteriaResults);

        var leafLocalScores = ComputeLeafLocalAlternativeScores(
            project,
            leaves,
            matrixResults,
            (leaf, altIndex, idealizedIntensityWeights) =>
                AggregateRatingScoreGeometric(project.Evaluators, normalizedWeights, leaf, project.Alternatives[altIndex].Id, idealizedIntensityWeights));

        var ranked = SynthesizeAlternatives(project.Alternatives, leaves, criteriaResults, leafLocalScores);
        var (maxCr, isConsistent) = SummarizeConsistency(matrixResults, project.ConsistencyThreshold);
        CollectMatrixIssues(matrixResults, project.ConsistencyThreshold, issues);

        return new AhpEvaluationResult(
            project.EvaluationMode,
            project.PrioritizationMethod,
            project.SynthesisMode,
            project.GroupAggregationMethod,
            criteriaResults,
            ranked,
            matrixResults,
            individualResults,
            consensus,
            maxCr,
            isConsistent,
            issues);
    }

    private static AhpEvaluationResult EvaluateGroupAip(
        AhpProject project,
        double[] normalizedWeights,
        IReadOnlyList<CriterionNode> leaves,
        List<EvaluatorEvaluationResult> individualResults,
        double consensus,
        bool useGeometricMean,
        List<ValidationIssue> issues)
    {
        var altIds = project.Alternatives.Select(static a => a.Id).ToArray();
        var perEvaluatorAltVectors = new List<IReadOnlyList<double>>(individualResults.Count);

        foreach (var evalResult in individualResults)
        {
            var scoreMap = evalResult.RankedAlternatives.ToDictionary(static a => a.AlternativeId, static a => a.GlobalScore);
            var vec = new double[altIds.Length];
            for (var i = 0; i < altIds.Length; i++)
            {
                vec[i] = scoreMap[altIds[i]];
            }

            perEvaluatorAltVectors.Add(vec);
        }

        var aggregatedAltScores = GroupMatrixAggregator.AggregatePrioritiesAip(
            perEvaluatorAltVectors,
            normalizedWeights,
            useGeometricMean);

        var leafIds = leaves.Select(static l => l.Id).ToArray();
        var perEvaluatorLeafWeights = new List<IReadOnlyList<double>>(individualResults.Count);
        foreach (var evalResult in individualResults)
        {
            var critMap = evalResult.Criteria.ToDictionary(static c => c.CriterionId, static c => c.GlobalWeight);
            var vec = new double[leafIds.Length];
            for (var i = 0; i < leafIds.Length; i++)
            {
                vec[i] = critMap[leafIds[i]];
            }

            perEvaluatorLeafWeights.Add(vec);
        }

        var aggregatedLeafWeights = GroupMatrixAggregator.AggregatePrioritiesAip(
            perEvaluatorLeafWeights,
            normalizedWeights,
            useGeometricMean);

        var leafGlobalMap = new Dictionary<Guid, double>(leafIds.Length);
        for (var i = 0; i < leafIds.Length; i++)
        {
            leafGlobalMap[leafIds[i]] = aggregatedLeafWeights[i];
        }

        var criteriaResults = AggregateCriterionTreeForAip(project.Criteria, parentId: null, depth: 0, leafGlobalMap);

        var aggregatedContributions = new Dictionary<Guid, Dictionary<Guid, double>>(altIds.Length);
        for (var i = 0; i < altIds.Length; i++)
        {
            var contributions = new Dictionary<Guid, double>(leafIds.Length);
            for (var l = 0; l < leafIds.Length; l++)
            {
                var weightedContrib = 0.0;
                for (var k = 0; k < individualResults.Count; k++)
                {
                    var altMatch = individualResults[k].RankedAlternatives.First(a => a.AlternativeId == altIds[i]);
                    weightedContrib += normalizedWeights[k] * altMatch.LeafContributions[leafIds[l]];
                }

                contributions[leafIds[l]] = weightedContrib;
            }

            // Rescale contributions so they sum precisely to the aggregated global score.
            var contribSum = contributions.Values.Sum();
            if (contribSum > 0.0)
            {
                var scale = aggregatedAltScores[i] / contribSum;
                for (var l = 0; l < leafIds.Length; l++)
                {
                    contributions[leafIds[l]] *= scale;
                }
            }

            aggregatedContributions[altIds[i]] = contributions;
        }

        var ranked = BuildRankedAlternatives(project.Alternatives, aggregatedAltScores, aggregatedContributions);
        var maxCr = individualResults.Max(static r => r.MaxConsistencyRatio);
        var isConsistent = individualResults.All(static r => r.IsOverallConsistent);

        foreach (var evalResult in individualResults)
        {
            if (!evalResult.IsOverallConsistent)
            {
                issues.Add(new ValidationIssue(
                    "CONSISTENCY_RATIO_EXCEEDED",
                    $"Evaluator '{evalResult.Name}' has a matrix exceeding the consistency threshold ({project.ConsistencyThreshold:F2}).",
                    ValidationSeverity.Warning,
                    evalResult.EvaluatorId));
            }
        }

        return new AhpEvaluationResult(
            project.EvaluationMode,
            project.PrioritizationMethod,
            project.SynthesisMode,
            project.GroupAggregationMethod,
            criteriaResults,
            ranked,
            new Dictionary<MatrixKey, MatrixPriorityResult>(),
            individualResults,
            consensus,
            maxCr,
            isConsistent,
            issues);
    }

    private static List<CriterionResult> AggregateCriterionTreeForAip(
        IReadOnlyList<CriterionNode> nodes,
        Guid? parentId,
        int depth,
        Dictionary<Guid, double> leafGlobalMap)
    {
        var results = new List<CriterionResult>();
        var nodeGlobalWeights = new double[nodes.Count];
        var sum = 0.0;

        for (var i = 0; i < nodes.Count; i++)
        {
            var g = nodes[i].GetLeaves().Sum(leaf => leafGlobalMap.GetValueOrDefault(leaf.Id));
            nodeGlobalWeights[i] = g;
            sum += g;
        }

        for (var i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            var globalWeight = nodeGlobalWeights[i];
            var localWeight = sum > 0.0 ? globalWeight / sum : 0.0;

            results.Add(new CriterionResult(
                node.Id,
                node.Name,
                parentId,
                depth,
                node.IsLeaf,
                localWeight,
                globalWeight,
                SubCriteriaMatrixResult: null,
                LeafMatrixResult: null));

            if (!node.IsLeaf)
            {
                results.AddRange(AggregateCriterionTreeForAip(node.Children, node.Id, depth + 1, leafGlobalMap));
            }
        }

        return results;
    }

    private static void TraverseCriteria(
        IReadOnlyList<CriterionNode> siblings,
        MatrixPriorityResult siblingMatrixResult,
        Guid? parentId,
        double parentGlobalWeight,
        int depth,
        AhpProject project,
        Func<Guid, Guid[], PairwiseMatrix> criteriaMatrixProvider,
        Func<Guid, Guid[], PairwiseMatrix> altMatrixProvider,
        Func<Guid, Guid[], PairwiseMatrix> intensityMatrixProvider,
        Dictionary<MatrixKey, MatrixPriorityResult> matrixResults,
        List<CriterionResult> criteriaResults)
    {
        var altIds = project.Alternatives.Select(static a => a.Id).ToArray();

        for (var i = 0; i < siblings.Count; i++)
        {
            var node = siblings[i];
            var localWeight = siblingMatrixResult.Weights[i];
            var globalWeight = parentGlobalWeight * localWeight;

            if (node.IsLeaf)
            {
                MatrixPriorityResult? leafResult = null;
                if (project.EvaluationMode == EvaluationMode.Relative)
                {
                    var altMatrix = altMatrixProvider(node.Id, altIds);
                    leafResult = PairwiseMatrixSolver.Solve(altMatrix, project.PrioritizationMethod, project.ConsistencyThreshold);
                    matrixResults[new MatrixKey(MatrixScope.Alternatives, node.Id)] = leafResult;
                }
                else if (node.RatingIntensities.Count > 0)
                {
                    var intensityIds = node.RatingIntensities.Select(static ri => ri.Id).ToArray();
                    var intensityMatrix = intensityMatrixProvider(node.Id, intensityIds);
                    leafResult = PairwiseMatrixSolver.Solve(intensityMatrix, project.PrioritizationMethod, project.ConsistencyThreshold);
                    matrixResults[new MatrixKey(MatrixScope.RatingIntensities, node.Id)] = leafResult;
                }

                criteriaResults.Add(new CriterionResult(
                    node.Id,
                    node.Name,
                    parentId,
                    depth,
                    true,
                    localWeight,
                    globalWeight,
                    SubCriteriaMatrixResult: null,
                    LeafMatrixResult: leafResult));
            }
            else
            {
                var childIds = node.Children.Select(static c => c.Id).ToArray();
                var childMatrix = criteriaMatrixProvider(node.Id, childIds);
                var childSolved = PairwiseMatrixSolver.Solve(childMatrix, project.PrioritizationMethod, project.ConsistencyThreshold);
                matrixResults[new MatrixKey(MatrixScope.Criteria, node.Id)] = childSolved;

                criteriaResults.Add(new CriterionResult(
                    node.Id,
                    node.Name,
                    parentId,
                    depth,
                    false,
                    localWeight,
                    globalWeight,
                    SubCriteriaMatrixResult: childSolved,
                    LeafMatrixResult: null));

                TraverseCriteria(
                    node.Children,
                    childSolved,
                    node.Id,
                    globalWeight,
                    depth + 1,
                    project,
                    criteriaMatrixProvider,
                    altMatrixProvider,
                    intensityMatrixProvider,
                    matrixResults,
                    criteriaResults);
            }
        }
    }

    private static Dictionary<Guid, double[]> ComputeLeafLocalAlternativeScores(
        AhpProject project,
        IReadOnlyList<CriterionNode> leaves,
        Dictionary<MatrixKey, MatrixPriorityResult> matrixResults,
        Func<CriterionNode, int, Dictionary<Guid, double>, double> ratingScoreLookup)
    {
        var leafLocalScores = new Dictionary<Guid, double[]>(leaves.Count);
        var altCount = project.Alternatives.Count;

        foreach (var leaf in leaves)
        {
            var localScores = new double[altCount];
            if (project.EvaluationMode == EvaluationMode.Relative)
            {
                var leafResult = matrixResults[new MatrixKey(MatrixScope.Alternatives, leaf.Id)];
                var source = project.SynthesisMode == SynthesisMode.Ideal
                    ? leafResult.IdealizedWeights
                    : leafResult.Weights;

                for (var a = 0; a < altCount; a++)
                {
                    localScores[a] = source[a];
                }
            }
            else
            {
                var idealizedIntensityMap = new Dictionary<Guid, double>(leaf.RatingIntensities.Count);
                if (leaf.RatingIntensities.Count > 0 &&
                    matrixResults.TryGetValue(new MatrixKey(MatrixScope.RatingIntensities, leaf.Id), out var intensityResult))
                {
                    for (var r = 0; r < leaf.RatingIntensities.Count; r++)
                    {
                        idealizedIntensityMap[leaf.RatingIntensities[r].Id] = intensityResult.IdealizedWeights[r];
                    }
                }

                var sum = 0.0;
                for (var a = 0; a < altCount; a++)
                {
                    var score = ratingScoreLookup(leaf, a, idealizedIntensityMap);
                    localScores[a] = score;
                    sum += score;
                }

                if (project.SynthesisMode == SynthesisMode.Distributive && sum > 0.0)
                {
                    for (var a = 0; a < altCount; a++)
                    {
                        localScores[a] /= sum;
                    }
                }
            }

            leafLocalScores[leaf.Id] = localScores;
        }

        return leafLocalScores;
    }

    private static List<AlternativeResult> SynthesizeAlternatives(
        IReadOnlyList<Alternative> alternatives,
        IReadOnlyList<CriterionNode> leaves,
        IReadOnlyList<CriterionResult> criteriaResults,
        Dictionary<Guid, double[]> leafLocalScores)
    {
        var altCount = alternatives.Count;
        var globalWeightByLeaf = criteriaResults
            .Where(static c => c.IsLeaf)
            .ToDictionary(static c => c.CriterionId, static c => c.GlobalWeight);

        var rawScores = new double[altCount];
        var totalRaw = 0.0;

        for (var a = 0; a < altCount; a++)
        {
            var score = 0.0;
            foreach (var leaf in leaves)
            {
                score += globalWeightByLeaf[leaf.Id] * leafLocalScores[leaf.Id][a];
            }

            rawScores[a] = score;
            totalRaw += score;
        }

        var normalizedScores = new double[altCount];
        var contributionsByAlt = new Dictionary<Guid, Dictionary<Guid, double>>(altCount);

        for (var a = 0; a < altCount; a++)
        {
            normalizedScores[a] = totalRaw > 0.0 ? rawScores[a] / totalRaw : 0.0;
            var contribs = new Dictionary<Guid, double>(leaves.Count);
            foreach (var leaf in leaves)
            {
                var rawContrib = globalWeightByLeaf[leaf.Id] * leafLocalScores[leaf.Id][a];
                contribs[leaf.Id] = totalRaw > 0.0 ? rawContrib / totalRaw : 0.0;
            }

            contributionsByAlt[alternatives[a].Id] = contribs;
        }

        return BuildRankedAlternatives(alternatives, normalizedScores, contributionsByAlt);
    }

    private static List<AlternativeResult> BuildRankedAlternatives(
        IReadOnlyList<Alternative> alternatives,
        double[] globalScores,
        Dictionary<Guid, Dictionary<Guid, double>> contributionsByAlt)
    {
        var maxScore = globalScores.Length > 0 ? globalScores.Max() : 0.0;

        var ordered = Enumerable.Range(0, alternatives.Count)
            .Select(i => (Alternative: alternatives[i], Score: globalScores[i]))
            .OrderByDescending(static x => x.Score)
            .ThenBy(static x => x.Alternative.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var results = new List<AlternativeResult>(ordered.Count);
        var currentRank = 0;
        for (var i = 0; i < ordered.Count; i++)
        {
            if (i == 0 || Math.Abs(ordered[i].Score - ordered[i - 1].Score) > TieTolerance)
            {
                currentRank = i + 1;
            }

            var alt = ordered[i].Alternative;
            var score = ordered[i].Score;
            var idealized = maxScore > 0.0 ? score / maxScore : 0.0;

            results.Add(new AlternativeResult(
                alt.Id,
                alt.Name,
                currentRank,
                score,
                idealized,
                contributionsByAlt[alt.Id]));
        }

        return results;
    }

    private static double LookupAssignedRatingScore(
        EvaluatorProfile evaluator,
        CriterionNode leaf,
        Guid alternativeId,
        Dictionary<Guid, double> idealizedIntensityWeights)
    {
        if (evaluator.AlternativeRatings.TryGetValue(leaf.Id, out var ratingMap) &&
            ratingMap.TryGetValue(alternativeId, out var intensityId) &&
            idealizedIntensityWeights.TryGetValue(intensityId, out var score))
        {
            return score;
        }

        return 0.0;
    }

    private static double AggregateRatingScoreGeometric(
        IReadOnlyList<EvaluatorProfile> evaluators,
        double[] normalizedWeights,
        CriterionNode leaf,
        Guid alternativeId,
        Dictionary<Guid, double> idealizedIntensityWeights)
    {
        var logSum = 0.0;
        for (var k = 0; k < evaluators.Count; k++)
        {
            var score = LookupAssignedRatingScore(evaluators[k], leaf, alternativeId, idealizedIntensityWeights);
            if (score <= 0.0)
            {
                return 0.0;
            }

            logSum += normalizedWeights[k] * Math.Log(score);
        }

        return Math.Exp(logSum);
    }

    private static PairwiseMatrix AggregateCriteriaMatrix(
        IReadOnlyList<EvaluatorProfile> evaluators,
        double[] normalizedWeights,
        Guid ownerId,
        Guid[] itemIds)
    {
        var matrices = evaluators.Select(e => GetOrIdentityMatrix(e.CriteriaMatrices, ownerId, itemIds)).ToArray();
        return GroupMatrixAggregator.AggregateJudgmentsAij(matrices, normalizedWeights);
    }

    private static PairwiseMatrix AggregateAlternativeMatrix(
        IReadOnlyList<EvaluatorProfile> evaluators,
        double[] normalizedWeights,
        Guid leafId,
        Guid[] itemIds)
    {
        var matrices = evaluators.Select(e => GetOrIdentityMatrix(e.AlternativeMatrices, leafId, itemIds)).ToArray();
        return GroupMatrixAggregator.AggregateJudgmentsAij(matrices, normalizedWeights);
    }

    private static PairwiseMatrix AggregateIntensityMatrix(
        IReadOnlyList<EvaluatorProfile> evaluators,
        double[] normalizedWeights,
        Guid leafId,
        Guid[] itemIds)
    {
        var matrices = evaluators.Select(e => GetOrIdentityMatrix(e.RatingIntensityMatrices, leafId, itemIds)).ToArray();
        return GroupMatrixAggregator.AggregateJudgmentsAij(matrices, normalizedWeights);
    }

    private static PairwiseMatrix GetOrIdentityMatrix(
        Dictionary<Guid, PairwiseMatrix> source,
        Guid key,
        Guid[] expectedItemIds)
    {
        if (source.TryGetValue(key, out var matrix) &&
            matrix.Order == expectedItemIds.Length &&
            ItemsMatch(matrix.ItemIds, expectedItemIds))
        {
            return matrix;
        }

        return PairwiseMatrix.CreateIdentity(expectedItemIds);
    }

    private static bool ItemsMatch(IReadOnlyList<Guid> actual, Guid[] expected)
    {
        for (var i = 0; i < expected.Length; i++)
        {
            if (actual[i] != expected[i])
            {
                return false;
            }
        }

        return true;
    }

    private static double ComputeGroupConsensus(
        AhpProject project,
        List<EvaluatorEvaluationResult> individualResults,
        double[] normalizedWeights)
    {
        var altIds = project.Alternatives.Select(static a => a.Id).ToArray();
        var vectors = new List<IReadOnlyList<double>>(individualResults.Count);

        foreach (var evalResult in individualResults)
        {
            var map = evalResult.RankedAlternatives.ToDictionary(static a => a.AlternativeId, static a => a.GlobalScore);
            var vec = new double[altIds.Length];
            for (var i = 0; i < altIds.Length; i++)
            {
                vec[i] = map[altIds[i]];
            }

            vectors.Add(vec);
        }

        return GroupMatrixAggregator.ComputeConsensusIndex(vectors, normalizedWeights);
    }

    private static (double MaxConsistencyRatio, bool IsConsistent) SummarizeConsistency(
        IReadOnlyDictionary<MatrixKey, MatrixPriorityResult> matrixResults,
        double threshold)
    {
        var maxCr = 0.0;
        var isConsistent = true;
        foreach (var result in matrixResults.Values)
        {
            if (result.ConsistencyRatio > maxCr)
            {
                maxCr = result.ConsistencyRatio;
            }

            if (result.ConsistencyRatio > threshold)
            {
                isConsistent = false;
            }
        }

        return (maxCr, isConsistent);
    }

    private static void CollectMatrixIssues(
        IReadOnlyDictionary<MatrixKey, MatrixPriorityResult> matrixResults,
        double threshold,
        List<ValidationIssue> issues)
    {
        foreach (var (key, result) in matrixResults)
        {
            if (result.ExceedsRandomIndexTable)
            {
                issues.Add(new ValidationIssue(
                    "MATRIX_ORDER_EXCEEDS_RI",
                    $"Matrix ({key.Scope}, {key.OwnerId}) has order {result.ItemIds.Count}, exceeding Saaty's RI table ({SaatyConstants.MaxRandomIndexOrder}).",
                    ValidationSeverity.Warning,
                    key.OwnerId == Guid.Empty ? null : key.OwnerId));
            }

            if (result.ConsistencyRatio > threshold)
            {
                issues.Add(new ValidationIssue(
                    "CONSISTENCY_RATIO_EXCEEDED",
                    $"Matrix ({key.Scope}, {key.OwnerId}) has CR = {result.ConsistencyRatio:F4}, exceeding threshold {threshold:F2}.",
                    ValidationSeverity.Warning,
                    key.OwnerId == Guid.Empty ? null : key.OwnerId));
            }
        }
    }
}
