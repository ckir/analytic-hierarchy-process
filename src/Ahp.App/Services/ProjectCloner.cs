// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.App.Services;

/// <summary>
/// Fast in-memory deep cloner for <see cref="AhpProject"/> snapshots used by undo/redo history management.
/// </summary>
public static class ProjectCloner
{
    /// <summary>
    /// Creates an independent deep copy of <paramref name="source"/> including all nested criteria,
    /// rating intensities, alternatives, evaluators, matrices, and rating assignments.
    /// </summary>
    /// <param name="source">Source project to clone.</param>
    /// <returns>An isolated deep copy of <paramref name="source"/>.</returns>
    public static AhpProject Clone(AhpProject source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new AhpProject
        {
            Id = source.Id,
            Title = source.Title,
            Description = source.Description,
            Goal = source.Goal,
            EvaluationMode = source.EvaluationMode,
            PrioritizationMethod = source.PrioritizationMethod,
            SynthesisMode = source.SynthesisMode,
            GroupAggregationMethod = source.GroupAggregationMethod,
            ConsistencyThreshold = source.ConsistencyThreshold,
            Criteria = source.Criteria.Select(CloneCriterion).ToList(),
            Alternatives = source.Alternatives.Select(static a => new Alternative
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
            }).ToList(),
            Evaluators = source.Evaluators.Select(CloneEvaluator).ToList(),
        };
    }

    private static CriterionNode CloneCriterion(CriterionNode node) => new()
    {
        Id = node.Id,
        Name = node.Name,
        Description = node.Description,
        Children = node.Children.Select(CloneCriterion).ToList(),
        RatingIntensities = node.RatingIntensities.Select(static r => new RatingIntensity
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description,
        }).ToList(),
    };

    private static EvaluatorProfile CloneEvaluator(EvaluatorProfile source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        RoleOrNote = source.RoleOrNote,
        Weight = source.Weight,
        CriteriaMatrices = source.CriteriaMatrices.ToDictionary(static kv => kv.Key, static kv => kv.Value.Clone()),
        AlternativeMatrices = source.AlternativeMatrices.ToDictionary(static kv => kv.Key, static kv => kv.Value.Clone()),
        RatingIntensityMatrices = source.RatingIntensityMatrices.ToDictionary(static kv => kv.Key, static kv => kv.Value.Clone()),
        AlternativeRatings = source.AlternativeRatings.ToDictionary(
            static kv => kv.Key,
            static kv => new Dictionary<Guid, Guid>(kv.Value)),
    };
}
