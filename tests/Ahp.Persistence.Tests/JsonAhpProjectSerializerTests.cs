// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Text;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Persistence.Serialization;
using Xunit;

namespace Ahp.Persistence.Tests;

public sealed class JsonAhpProjectSerializerTests
{
    [Fact]
    public async Task RoundTrip_MultiLevelRelativeProject_PreservesExactEvaluationResults()
    {
        var project = CreateSampleRelativeProject();
        var serializer = new JsonAhpProjectSerializer();
        var calculator = new AhpCalculator();

        using var stream = new MemoryStream();
        await serializer.SerializeProjectAsync(project, stream, TestContext.Current.CancellationToken);
        stream.Position = 0;

        var loaded = await serializer.DeserializeProjectAsync(stream, TestContext.Current.CancellationToken);

        var expected = calculator.Evaluate(project);
        var actual = calculator.Evaluate(loaded);

        Assert.Equal(project.Id, loaded.Id);
        Assert.Equal(project.Title, loaded.Title);
        Assert.Equal(project.ComputeStructureHash(), loaded.ComputeStructureHash());
        Assert.Equal(expected.RankedAlternatives.Count, actual.RankedAlternatives.Count);

        for (var i = 0; i < expected.RankedAlternatives.Count; i++)
        {
            Assert.Equal(expected.RankedAlternatives[i].AlternativeId, actual.RankedAlternatives[i].AlternativeId);
            Assert.Equal(expected.RankedAlternatives[i].Rank, actual.RankedAlternatives[i].Rank);
            Assert.Equal(expected.RankedAlternatives[i].GlobalScore, actual.RankedAlternatives[i].GlobalScore, precision: 12);
        }
    }

    [Fact]
    public async Task RoundTrip_RatingsGroupProject_PreservesRatingsAndScores()
    {
        var high = new RatingIntensity { Name = "High" };
        var low = new RatingIntensity { Name = "Low" };
        var c1 = new CriterionNode { Name = "Quality", RatingIntensities = [high, low] };
        var a1 = new Alternative { Name = "Vendor A" };
        var a2 = new Alternative { Name = "Vendor B" };

        var mIntensity = new PairwiseMatrix([high.Id, low.Id]);
        mIntensity.SetComparison(high.Id, low.Id, 5.0);

        var e1 = new EvaluatorProfile
        {
            Name = "Alice",
            Weight = 2.0,
            RatingIntensityMatrices = { [c1.Id] = mIntensity },
            AlternativeRatings = { [c1.Id] = new() { [a1.Id] = high.Id, [a2.Id] = low.Id } },
        };

        var e2 = new EvaluatorProfile
        {
            Name = "Bob",
            Weight = 1.0,
            RatingIntensityMatrices = { [c1.Id] = mIntensity.Clone() },
            AlternativeRatings = { [c1.Id] = new() { [a1.Id] = high.Id, [a2.Id] = high.Id } },
        };

        var project = new AhpProject
        {
            Title = "Vendor Evaluation",
            EvaluationMode = EvaluationMode.Ratings,
            SynthesisMode = SynthesisMode.Ideal,
            Criteria = [c1],
            Alternatives = [a1, a2],
            Evaluators = [e1, e2],
        };

        var serializer = new JsonAhpProjectSerializer();
        using var stream = new MemoryStream();
        await serializer.SerializeProjectAsync(project, stream, TestContext.Current.CancellationToken);
        stream.Position = 0;

        var loaded = await serializer.DeserializeProjectAsync(stream, TestContext.Current.CancellationToken);
        var calc = new AhpCalculator();
        var expected = calc.Evaluate(project);
        var actual = calc.Evaluate(loaded);

        Assert.Equal(expected.RankedAlternatives[0].GlobalScore, actual.RankedAlternatives[0].GlobalScore, precision: 12);
        Assert.Equal(expected.GroupConsensusIndex, actual.GroupConsensusIndex, precision: 12);
    }

    [Fact]
    public async Task RoundTrip_EvaluatorPackage_PreservesProjectIdAndStructureHash()
    {
        var project = CreateSampleRelativeProject();
        var serializer = new JsonAhpProjectSerializer();

        using var stream = new MemoryStream();
        await serializer.SerializeEvaluatorPackageAsync(project, project.Evaluators[0], stream, TestContext.Current.CancellationToken);
        stream.Position = 0;

        var package = await serializer.DeserializeEvaluatorPackageAsync(stream, TestContext.Current.CancellationToken);

        Assert.Equal(project.Id, package.ProjectId);
        Assert.Equal(project.Title, package.ProjectTitle);
        Assert.Equal(project.ComputeStructureHash(), package.StructureHash);
        Assert.Equal(project.Evaluators[0].Id, package.Evaluator.Id);
    }

    [Fact]
    public async Task DeserializeProjectAsync_RejectsCorruptUnsupportedAndInvalidData()
    {
        var serializer = new JsonAhpProjectSerializer();

        using var badJson = new MemoryStream(Encoding.UTF8.GetBytes("{ not json"));
        var badEx = await Assert.ThrowsAsync<PersistenceException>(() =>
            serializer.DeserializeProjectAsync(badJson, TestContext.Current.CancellationToken));
        Assert.Equal(PersistenceErrorCode.InvalidJson, badEx.ErrorCode);

        using var badSchema = new MemoryStream(Encoding.UTF8.GetBytes("""{"schemaVersion":99,"structureHash":"abc","project":{}}"""));
        var schemaEx = await Assert.ThrowsAsync<PersistenceException>(() =>
            serializer.DeserializeProjectAsync(badSchema, TestContext.Current.CancellationToken));
        Assert.Equal(PersistenceErrorCode.UnsupportedSchemaVersion, schemaEx.ErrorCode);

        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var evalId = Guid.NewGuid();
        var negativeMatrixJson = $$"""
            {
              "schemaVersion": 1,
              "savedAtUtc": "2026-12-19T00:00:00Z",
              "structureHash": "abc",
              "project": {
                "id": "{{Guid.NewGuid()}}",
                "title": "Bad Matrix",
                "consistencyThreshold": 0.1,
                "criteria": [],
                "alternatives": [],
                "evaluators": [
                  {
                    "id": "{{evalId}}",
                    "name": "E1",
                    "weight": 1.0,
                    "criteriaMatrices": {
                      "00000000-0000-0000-0000-000000000000": {
                        "itemIds": ["{{id1}}", "{{id2}}"],
                        "entries": [{ "row": 0, "col": 1, "value": -3.0 }]
                      }
                    }
                  }
                ]
              }
            }
            """;

        using var badMatrixStream = new MemoryStream(Encoding.UTF8.GetBytes(negativeMatrixJson));
        var valEx = await Assert.ThrowsAsync<PersistenceException>(() =>
            serializer.DeserializeProjectAsync(badMatrixStream, TestContext.Current.CancellationToken));
        Assert.Equal(PersistenceErrorCode.ValidationFailed, valEx.ErrorCode);
    }

    private static AhpProject CreateSampleRelativeProject()
    {
        var c1 = new CriterionNode { Name = "Cost" };
        var c2 = new CriterionNode { Name = "Performance" };
        var s1 = new CriterionNode { Name = "Speed" };
        var s2 = new CriterionNode { Name = "Efficiency" };
        c2.Children.AddRange([s1, s2]);

        var a1 = new Alternative { Name = "Alpha" };
        var a2 = new Alternative { Name = "Beta" };

        var eval = new EvaluatorProfile { Name = "Lead" };
        var mRoot = new PairwiseMatrix([c1.Id, c2.Id]);
        mRoot.SetComparison(c1.Id, c2.Id, 0.5);
        eval.CriteriaMatrices[Guid.Empty] = mRoot;

        var mSub = new PairwiseMatrix([s1.Id, s2.Id]);
        mSub.SetComparison(s1.Id, s2.Id, 3.0);
        eval.CriteriaMatrices[c2.Id] = mSub;

        var mAlt = new PairwiseMatrix([a1.Id, a2.Id]);
        mAlt.SetComparison(a1.Id, a2.Id, 4.0);
        eval.AlternativeMatrices[c1.Id] = mAlt;
        eval.AlternativeMatrices[s1.Id] = mAlt.Clone();
        eval.AlternativeMatrices[s2.Id] = mAlt.Clone();

        return new AhpProject
        {
            Title = "Benchmark Study",
            Goal = "Select Best System",
            Criteria = [c1, c2],
            Alternatives = [a1, a2],
            Evaluators = [eval],
        };
    }
}
