// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Persistence;

/// <summary>
/// Safely merges portable <see cref="EvaluatorPackage"/> files into a target <see cref="AhpProject"/>
/// after verifying project identity and hierarchy structure-hash compatibility.
/// </summary>
public static class GroupEvaluatorMerger
{
    /// <summary>
    /// Validates and merges <paramref name="package"/> into <paramref name="targetProject"/>.
    /// </summary>
    /// <param name="targetProject">Project receiving the evaluator's judgments.</param>
    /// <param name="package">Deserialized evaluator package to import.</param>
    /// <param name="overwriteExistingEvaluator">
    /// When <see langword="true"/>, replaces an existing evaluator with the same ID;
    /// otherwise rejects duplicate IDs.
    /// </param>
    /// <returns>An <see cref="EvaluatorMergeResult"/> describing success or the mismatch error.</returns>
    /// <exception cref="ArgumentNullException">Thrown when either argument is <see langword="null"/>.</exception>
    public static EvaluatorMergeResult Merge(
        AhpProject targetProject,
        EvaluatorPackage package,
        bool overwriteExistingEvaluator = false)
    {
        ArgumentNullException.ThrowIfNull(targetProject);
        ArgumentNullException.ThrowIfNull(package);

        if (package.ProjectId != targetProject.Id)
        {
            return new EvaluatorMergeResult(
                false,
                PersistenceErrorCode.ProjectIdMismatch,
                $"Evaluator package belongs to project '{package.ProjectId}', not '{targetProject.Id}'.",
                false);
        }

        var expectedHash = targetProject.ComputeStructureHash();
        if (!string.Equals(package.StructureHash, expectedHash, StringComparison.OrdinalIgnoreCase))
        {
            return new EvaluatorMergeResult(
                false,
                PersistenceErrorCode.StructureHashMismatch,
                "Evaluator package hierarchy structure hash does not match the current project.",
                false);
        }

        var cloned = CloneEvaluator(package.Evaluator);
        var existingIndex = targetProject.Evaluators.FindIndex(e => e.Id == cloned.Id);

        if (existingIndex >= 0)
        {
            if (!overwriteExistingEvaluator)
            {
                return new EvaluatorMergeResult(
                    false,
                    PersistenceErrorCode.DuplicateEvaluatorId,
                    $"Evaluator '{cloned.Name}' ({cloned.Id}) already exists in the project.",
                    false);
            }

            targetProject.Evaluators[existingIndex] = cloned;
            return new EvaluatorMergeResult(
                true,
                null,
                $"Replaced existing evaluator '{cloned.Name}'.",
                true);
        }

        targetProject.Evaluators.Add(cloned);
        return new EvaluatorMergeResult(
            true,
            null,
            $"Imported evaluator '{cloned.Name}'.",
            false);
    }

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
