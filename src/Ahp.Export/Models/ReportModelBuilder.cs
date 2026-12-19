// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Computation;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Core.Sensitivity;
using Ahp.Localization;

namespace Ahp.Export.Models;

/// <summary>
/// Builds a localized, format-agnostic <see cref="AhpReportDocument"/> from an <see cref="AhpProject"/>
/// and its computed <see cref="AhpEvaluationResult"/>.
/// </summary>
public sealed class ReportModelBuilder
{
    private readonly ILocalizationService _localization;
    private readonly ISensitivityAnalyzer _sensitivityAnalyzer;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportModelBuilder"/> class with default services.
    /// </summary>
    public ReportModelBuilder()
        : this(new ResxLocalizationService(), new SensitivityAnalyzer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportModelBuilder"/> class using explicit dependencies.
    /// </summary>
    /// <param name="localization">Localization service supplying explicit-culture headings and labels.</param>
    /// <param name="sensitivityAnalyzer">Sensitivity analyzer used when sensitivity sweeps are not pre-supplied.</param>
    /// <exception cref="ArgumentNullException">Thrown when either argument is <see langword="null"/>.</exception>
    public ReportModelBuilder(ILocalizationService localization, ISensitivityAnalyzer sensitivityAnalyzer)
    {
        ArgumentNullException.ThrowIfNull(localization);
        ArgumentNullException.ThrowIfNull(sensitivityAnalyzer);

        _localization = localization;
        _sensitivityAnalyzer = sensitivityAnalyzer;
    }

    /// <summary>
    /// Constructs a complete <see cref="AhpReportDocument"/> localized for <see cref="ExportOptions.Culture"/>.
    /// </summary>
    /// <param name="project">Source editable AHP project.</param>
    /// <param name="result">Immutable evaluation result produced for <paramref name="project"/>.</param>
    /// <param name="options">Export options specifying the report language.</param>
    /// <param name="sensitivities">
    /// Optional pre-computed sensitivity analyses. When <see langword="null"/>, sweeps are generated automatically
    /// for all top-level criteria when at least two criteria and two alternatives exist.
    /// </param>
    /// <returns>A populated <see cref="AhpReportDocument"/> ready for any <see cref="IReportExporter"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="project"/>, <paramref name="result"/>, or <paramref name="options"/> is <see langword="null"/>.</exception>
    public AhpReportDocument Build(
        AhpProject project,
        AhpEvaluationResult result,
        ExportOptions options,
        IReadOnlyList<SensitivityAnalysisResult>? sensitivities = null)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(options);

        var culture = options.Culture;
        var alternatives = result.RankedAlternatives
            .Select(static a => new ReportAlternativeRow(
                a.Rank,
                a.AlternativeId,
                a.Name,
                a.GlobalScore,
                a.IdealizedScore,
                a.LeafContributions))
            .ToList();

        var criteria = result.Criteria
            .Select(static c =>
            {
                var matrixResult = c.IsLeaf ? c.LeafMatrixResult : c.SubCriteriaMatrixResult;
                return new ReportCriterionRow(
                    c.CriterionId,
                    c.Name,
                    c.ParentId,
                    c.Depth,
                    c.IsLeaf,
                    c.LocalWeight,
                    c.GlobalWeight,
                    matrixResult?.ConsistencyRatio,
                    matrixResult?.IsConsistent);
            })
            .ToList();

        var leafCriteria = criteria.Where(static c => c.IsLeaf).ToList();
        var itemNameMap = BuildItemNameMap(project);
        var matrices = BuildMatrixSections(project, result, itemNameMap, culture);

        var evaluators = result.IndividualEvaluators
            .Select(e =>
            {
                var profile = project.Evaluators.FirstOrDefault(p => p.Id == e.EvaluatorId);
                var scores = e.RankedAlternatives.ToDictionary(static a => a.AlternativeId, static a => a.GlobalScore);
                return new ReportEvaluatorRow(
                    e.EvaluatorId,
                    e.Name,
                    profile?.RoleOrNote ?? string.Empty,
                    e.NormalizedWeight,
                    e.MaxConsistencyRatio,
                    e.IsOverallConsistent,
                    scores);
            })
            .ToList();

        IReadOnlyList<SensitivityAnalysisResult> resolvedSensitivities;
        if (sensitivities is not null)
        {
            resolvedSensitivities = sensitivities;
        }
        else if (project.Criteria.Count >= 2 && result.RankedAlternatives.Count >= 2)
        {
            var generated = new List<SensitivityAnalysisResult>(project.Criteria.Count);
            foreach (var root in project.Criteria)
            {
                if (result.Criteria.Any(c => c.CriterionId == root.Id))
                {
                    generated.Add(_sensitivityAnalyzer.Analyze(project, result, root.Id, steps: 50));
                }
            }

            resolvedSensitivities = generated;
        }
        else
        {
            resolvedSensitivities = [];
        }

        return new AhpReportDocument(
            project.Title,
            project.Goal,
            project.Description,
            DateTimeOffset.UtcNow,
            culture,
            result.EvaluationMode,
            result.PrioritizationMethod,
            result.SynthesisMode,
            result.GroupAggregationMethod,
            project.ConsistencyThreshold,
            result.MaxConsistencyRatio,
            result.IsOverallConsistent,
            result.GroupConsensusIndex,
            alternatives,
            criteria,
            leafCriteria,
            matrices,
            evaluators,
            resolvedSensitivities,
            result.ValidationIssues,
            _localization.Get(StringKeys.ReportFooterNotice, culture));
    }

    private List<ReportMatrixSection> BuildMatrixSections(
        AhpProject project,
        AhpEvaluationResult result,
        Dictionary<Guid, string> itemNameMap,
        System.Globalization.CultureInfo culture)
    {
        var sections = new List<ReportMatrixSection>();

        if (result.MatrixResults.Count > 0)
        {
            var normalizedWeights = project.Evaluators.Count > 0
                ? GroupMatrixAggregator.NormalizeWeights(project.Evaluators.Select(static e => e.Weight).ToArray())
                : [];

            foreach (var (key, solved) in result.MatrixResults)
            {
                var matrix = ReconstructEffectiveMatrix(project, key, solved.ItemIds, normalizedWeights);
                var values = ToArray2D(matrix);
                var labels = solved.ItemIds.Select(id => itemNameMap.GetValueOrDefault(id, id.ToString("D"))).ToList();
                var title = BuildMatrixTitle(key, project, itemNameMap, culture);
                sections.Add(new ReportMatrixSection(key, title, labels, values, solved));
            }

            return sections;
        }

        // In AIP mode, effective aggregated matrices do not exist; include each evaluator's root criteria matrix for transparency.
        var rootKey = new MatrixKey(MatrixScope.Criteria, Guid.Empty);
        foreach (var evalResult in result.IndividualEvaluators)
        {
            if (!evalResult.MatrixResults.TryGetValue(rootKey, out var solved))
            {
                continue;
            }

            var profile = project.Evaluators.FirstOrDefault(e => e.Id == evalResult.EvaluatorId);
            var matrix = profile is not null && profile.CriteriaMatrices.TryGetValue(Guid.Empty, out var stored)
                && stored.Order == solved.ItemIds.Count
                ? stored
                : PairwiseMatrix.CreateIdentity(solved.ItemIds);

            var values = ToArray2D(matrix);
            var labels = solved.ItemIds.Select(id => itemNameMap.GetValueOrDefault(id, id.ToString("D"))).ToList();
            var title = $"{_localization.Get(StringKeys.CriteriaLabel, culture)} — {evalResult.Name}";
            sections.Add(new ReportMatrixSection(rootKey, title, labels, values, solved));
        }

        return sections;
    }

    private static PairwiseMatrix ReconstructEffectiveMatrix(
        AhpProject project,
        MatrixKey key,
        IReadOnlyList<Guid> itemIds,
        double[] normalizedWeights)
    {
        if (project.Evaluators.Count == 0)
        {
            return PairwiseMatrix.CreateIdentity(itemIds);
        }

        if (project.Evaluators.Count == 1)
        {
            return GetEvaluatorMatrixOrIdentity(project.Evaluators[0], key, itemIds);
        }

        var matrices = project.Evaluators
            .Select(e => GetEvaluatorMatrixOrIdentity(e, key, itemIds))
            .ToArray();

        return GroupMatrixAggregator.AggregateJudgmentsAij(matrices, normalizedWeights);
    }

    private static PairwiseMatrix GetEvaluatorMatrixOrIdentity(
        EvaluatorProfile evaluator,
        MatrixKey key,
        IReadOnlyList<Guid> expectedIds)
    {
        var source = key.Scope switch
        {
            MatrixScope.Criteria => evaluator.CriteriaMatrices,
            MatrixScope.Alternatives => evaluator.AlternativeMatrices,
            MatrixScope.RatingIntensities => evaluator.RatingIntensityMatrices,
            _ => evaluator.CriteriaMatrices,
        };

        if (source.TryGetValue(key.OwnerId, out var matrix) &&
            matrix.Order == expectedIds.Count &&
            ItemsMatch(matrix.ItemIds, expectedIds))
        {
            return matrix;
        }

        return PairwiseMatrix.CreateIdentity(expectedIds);
    }

    private static bool ItemsMatch(IReadOnlyList<Guid> left, IReadOnlyList<Guid> right)
    {
        for (var i = 0; i < left.Count; i++)
        {
            if (left[i] != right[i])
            {
                return false;
            }
        }

        return true;
    }

    private string BuildMatrixTitle(
        MatrixKey key,
        AhpProject project,
        Dictionary<Guid, string> itemNameMap,
        System.Globalization.CultureInfo culture)
    {
        if (key.Scope == MatrixScope.Criteria)
        {
            if (key.OwnerId == Guid.Empty)
            {
                var goalLabel = string.IsNullOrWhiteSpace(project.Goal)
                    ? _localization.Get(StringKeys.GoalLabel, culture)
                    : project.Goal;
                return $"{_localization.Get(StringKeys.CriteriaLabel, culture)}: {goalLabel}";
            }

            return $"{_localization.Get(StringKeys.SubCriteriaLabel, culture)}: {itemNameMap.GetValueOrDefault(key.OwnerId, key.OwnerId.ToString("D"))}";
        }

        if (key.Scope == MatrixScope.RatingIntensities)
        {
            return $"{_localization.Get(StringKeys.IntensitiesLabel, culture)}: {itemNameMap.GetValueOrDefault(key.OwnerId, key.OwnerId.ToString("D"))}";
        }

        return $"{_localization.Get(StringKeys.AlternativesLabel, culture)}: {itemNameMap.GetValueOrDefault(key.OwnerId, key.OwnerId.ToString("D"))}";
    }

    private static Dictionary<Guid, string> BuildItemNameMap(AhpProject project)
    {
        var map = new Dictionary<Guid, string>();
        foreach (var root in project.Criteria)
        {
            foreach (var node in root.GetSelfAndDescendants())
            {
                map[node.Id] = node.Name;
                foreach (var intensity in node.RatingIntensities)
                {
                    map[intensity.Id] = intensity.Name;
                }
            }
        }

        foreach (var alternative in project.Alternatives)
        {
            map[alternative.Id] = alternative.Name;
        }

        return map;
    }

    private static double[,] ToArray2D(PairwiseMatrix matrix)
    {
        var n = matrix.Order;
        var arr = new double[n, n];
        for (var i = 0; i < n; i++)
        {
            for (var j = 0; j < n; j++)
            {
                arr[i, j] = matrix[i, j];
            }
        }

        return arr;
    }
}
