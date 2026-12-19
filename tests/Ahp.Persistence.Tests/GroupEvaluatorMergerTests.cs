// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;
using Xunit;

namespace Ahp.Persistence.Tests;

public sealed class GroupEvaluatorMergerTests
{
    [Fact]
    public void Merge_ValidPackage_AddsEvaluatorCleanly()
    {
        var project = CreateProject();
        var incoming = new EvaluatorProfile { Name = "Bob", Weight = 1.5 };
        var package = new EvaluatorPackage(
            project.Id,
            project.Title,
            project.ComputeStructureHash(),
            DateTimeOffset.UtcNow,
            incoming);

        var result = GroupEvaluatorMerger.Merge(project, package);

        Assert.True(result.Succeeded);
        Assert.False(result.ReplacedExisting);
        Assert.Equal(2, project.Evaluators.Count);
        Assert.Contains(project.Evaluators, e => e.Id == incoming.Id);
    }

    [Fact]
    public void Merge_StructureHashMismatch_RejectsMerge()
    {
        var project = CreateProject();
        var originalHash = project.ComputeStructureHash();

        // Drift the project hierarchy after exporting the package.
        project.Alternatives.Add(new Alternative { Name = "Gamma" });

        var package = new EvaluatorPackage(
            project.Id,
            project.Title,
            originalHash,
            DateTimeOffset.UtcNow,
            new EvaluatorProfile { Name = "Drifted" });

        var result = GroupEvaluatorMerger.Merge(project, package);

        Assert.False(result.Succeeded);
        Assert.Equal(PersistenceErrorCode.StructureHashMismatch, result.ErrorCode);
        Assert.Single(project.Evaluators);
    }

    [Fact]
    public void Merge_ProjectIdMismatch_RejectsMerge()
    {
        var project = CreateProject();
        var package = new EvaluatorPackage(
            Guid.NewGuid(),
            project.Title,
            project.ComputeStructureHash(),
            DateTimeOffset.UtcNow,
            new EvaluatorProfile { Name = "Other" });

        var result = GroupEvaluatorMerger.Merge(project, package);

        Assert.False(result.Succeeded);
        Assert.Equal(PersistenceErrorCode.ProjectIdMismatch, result.ErrorCode);
    }

    [Fact]
    public void Merge_DuplicateEvaluatorId_RespectsOverwriteFlag()
    {
        var project = CreateProject();
        var existingId = project.Evaluators[0].Id;
        var updated = new EvaluatorProfile { Id = existingId, Name = "Alice Updated", Weight = 3.0 };

        var package = new EvaluatorPackage(
            project.Id,
            project.Title,
            project.ComputeStructureHash(),
            DateTimeOffset.UtcNow,
            updated);

        var rejected = GroupEvaluatorMerger.Merge(project, package, overwriteExistingEvaluator: false);
        Assert.False(rejected.Succeeded);
        Assert.Equal(PersistenceErrorCode.DuplicateEvaluatorId, rejected.ErrorCode);

        var replaced = GroupEvaluatorMerger.Merge(project, package, overwriteExistingEvaluator: true);
        Assert.True(replaced.Succeeded);
        Assert.True(replaced.ReplacedExisting);
        Assert.Single(project.Evaluators);
        Assert.Equal("Alice Updated", project.Evaluators[0].Name);
        Assert.Equal(3.0, project.Evaluators[0].Weight);
    }

    private static AhpProject CreateProject() => new()
    {
        Title = "Group Study",
        Criteria = [new CriterionNode { Name = "Cost" }],
        Alternatives = [new Alternative { Name = "Alpha" }, new Alternative { Name = "Beta" }],
        Evaluators = [new EvaluatorProfile { Name = "Alice" }],
    };
}
