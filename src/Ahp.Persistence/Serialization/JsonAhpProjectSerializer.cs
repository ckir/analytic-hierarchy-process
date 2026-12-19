// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Text.Json;
using System.Text.Json.Serialization;
using Ahp.Core.Models;
using Ahp.Persistence.Schemas;

namespace Ahp.Persistence.Serialization;

/// <summary>
/// <see cref="System.Text.Json"/>-based serializer for schema-versioned <c>.ahp.json</c> project files
/// and <c>.ahp-eval.json</c> evaluator packages.
/// </summary>
public sealed class JsonAhpProjectSerializer : IAhpProjectSerializer
{
    private const double UnitTolerance = 1e-12;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <inheritdoc />
    public async Task SerializeProjectAsync(AhpProject project, Stream output, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(output);

        var envelope = new ProjectFileDocument
        {
            SchemaVersion = PersistenceConstants.CurrentSchemaVersion,
            SavedAtUtc = DateTimeOffset.UtcNow,
            StructureHash = project.ComputeStructureHash(),
            Project = ToProjectDto(project),
        };

        await JsonSerializer.SerializeAsync(output, envelope, SerializerOptions, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<AhpProject> DeserializeProjectAsync(Stream input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        ProjectFileDocument? envelope;
        try
        {
            envelope = await JsonSerializer.DeserializeAsync<ProjectFileDocument>(input, SerializerOptions, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new PersistenceException(PersistenceErrorCode.InvalidJson, "The project file contains invalid JSON.", ex);
        }

        if (envelope is null)
        {
            throw new PersistenceException(PersistenceErrorCode.InvalidJson, "The project file is empty or null.");
        }

        if (envelope.SchemaVersion != PersistenceConstants.CurrentSchemaVersion)
        {
            throw new PersistenceException(
                PersistenceErrorCode.UnsupportedSchemaVersion,
                $"Unsupported schema version {envelope.SchemaVersion}. Expected version {PersistenceConstants.CurrentSchemaVersion}.");
        }

        if (envelope.Project is null)
        {
            throw new PersistenceException(PersistenceErrorCode.ValidationFailed, "The project file is missing its 'project' payload.");
        }

        return FromProjectDto(envelope.Project);
    }

    /// <inheritdoc />
    public async Task SerializeEvaluatorPackageAsync(
        AhpProject project,
        EvaluatorProfile evaluator,
        Stream output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(evaluator);
        ArgumentNullException.ThrowIfNull(output);

        var envelope = new EvaluatorPackageDocument
        {
            SchemaVersion = PersistenceConstants.CurrentSchemaVersion,
            ExportedAtUtc = DateTimeOffset.UtcNow,
            ProjectId = project.Id,
            ProjectTitle = project.Title,
            StructureHash = project.ComputeStructureHash(),
            Evaluator = ToEvaluatorDto(evaluator),
        };

        await JsonSerializer.SerializeAsync(output, envelope, SerializerOptions, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<EvaluatorPackage> DeserializeEvaluatorPackageAsync(Stream input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        EvaluatorPackageDocument? envelope;
        try
        {
            envelope = await JsonSerializer.DeserializeAsync<EvaluatorPackageDocument>(input, SerializerOptions, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new PersistenceException(PersistenceErrorCode.InvalidJson, "The evaluator package contains invalid JSON.", ex);
        }

        if (envelope is null)
        {
            throw new PersistenceException(PersistenceErrorCode.InvalidJson, "The evaluator package is empty or null.");
        }

        if (envelope.SchemaVersion != PersistenceConstants.CurrentSchemaVersion)
        {
            throw new PersistenceException(
                PersistenceErrorCode.UnsupportedSchemaVersion,
                $"Unsupported evaluator package schema version {envelope.SchemaVersion}. Expected version {PersistenceConstants.CurrentSchemaVersion}.");
        }

        if (envelope.Evaluator is null)
        {
            throw new PersistenceException(PersistenceErrorCode.ValidationFailed, "The evaluator package is missing its 'evaluator' payload.");
        }

        if (string.IsNullOrWhiteSpace(envelope.StructureHash))
        {
            throw new PersistenceException(PersistenceErrorCode.ValidationFailed, "The evaluator package is missing its hierarchy structure hash.");
        }

        return new EvaluatorPackage(
            envelope.ProjectId,
            envelope.ProjectTitle,
            envelope.StructureHash,
            envelope.ExportedAtUtc,
            FromEvaluatorDto(envelope.Evaluator));
    }

    private static ProjectDto ToProjectDto(AhpProject project) => new()
    {
        Id = project.Id,
        Title = project.Title,
        Description = project.Description,
        Goal = project.Goal,
        EvaluationMode = project.EvaluationMode,
        PrioritizationMethod = project.PrioritizationMethod,
        SynthesisMode = project.SynthesisMode,
        GroupAggregationMethod = project.GroupAggregationMethod,
        ConsistencyThreshold = project.ConsistencyThreshold,
        Criteria = project.Criteria.Select(ToCriterionDto).ToList(),
        Alternatives = project.Alternatives.Select(static a => new AlternativeDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
        }).ToList(),
        Evaluators = project.Evaluators.Select(ToEvaluatorDto).ToList(),
    };

    private static CriterionNodeDto ToCriterionDto(CriterionNode node) => new()
    {
        Id = node.Id,
        Name = node.Name,
        Description = node.Description,
        Children = node.Children.Select(ToCriterionDto).ToList(),
        RatingIntensities = node.RatingIntensities.Select(static r => new RatingIntensityDto
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description,
        }).ToList(),
    };

    private static EvaluatorDto ToEvaluatorDto(EvaluatorProfile evaluator) => new()
    {
        Id = evaluator.Id,
        Name = evaluator.Name,
        RoleOrNote = evaluator.RoleOrNote,
        Weight = evaluator.Weight,
        CriteriaMatrices = ToMatrixDictionaryDto(evaluator.CriteriaMatrices),
        AlternativeMatrices = ToMatrixDictionaryDto(evaluator.AlternativeMatrices),
        RatingIntensityMatrices = ToMatrixDictionaryDto(evaluator.RatingIntensityMatrices),
        AlternativeRatings = evaluator.AlternativeRatings.ToDictionary(
            static kv => kv.Key.ToString("D"),
            static kv => kv.Value.ToDictionary(static inner => inner.Key.ToString("D"), static inner => inner.Value)),
    };

    private static Dictionary<string, PairwiseMatrixDto> ToMatrixDictionaryDto(Dictionary<Guid, PairwiseMatrix> matrices)
    {
        var result = new Dictionary<string, PairwiseMatrixDto>(matrices.Count);
        foreach (var (key, matrix) in matrices)
        {
            var entries = new List<MatrixEntryDto>();
            for (var i = 0; i < matrix.Order; i++)
            {
                for (var j = i + 1; j < matrix.Order; j++)
                {
                    var val = matrix[i, j];
                    if (Math.Abs(val - 1.0) > UnitTolerance)
                    {
                        entries.Add(new MatrixEntryDto { Row = i, Col = j, Value = val });
                    }
                }
            }

            result[key.ToString("D")] = new PairwiseMatrixDto
            {
                ItemIds = matrix.ItemIds.ToList(),
                Entries = entries,
            };
        }

        return result;
    }

    private static AhpProject FromProjectDto(ProjectDto dto)
    {
        if (!double.IsFinite(dto.ConsistencyThreshold) || dto.ConsistencyThreshold < 0.0)
        {
            throw new PersistenceException(
                PersistenceErrorCode.ValidationFailed,
                $"Consistency threshold must be finite and non-negative (got {dto.ConsistencyThreshold}).");
        }

        var criteria = dto.Criteria.Select(FromCriterionDto).ToList();
        ValidateUniqueIds(criteria.SelectMany(static c => c.GetSelfAndDescendants()).Select(static c => c.Id), "criterion");
        ValidateUniqueIds(dto.Alternatives.Select(static a => a.Id), "alternative");
        ValidateUniqueIds(dto.Evaluators.Select(static e => e.Id), "evaluator");

        return new AhpProject
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            Goal = dto.Goal,
            EvaluationMode = dto.EvaluationMode,
            PrioritizationMethod = dto.PrioritizationMethod,
            SynthesisMode = dto.SynthesisMode,
            GroupAggregationMethod = dto.GroupAggregationMethod,
            ConsistencyThreshold = dto.ConsistencyThreshold,
            Criteria = criteria,
            Alternatives = dto.Alternatives.Select(static a => new Alternative
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
            }).ToList(),
            Evaluators = dto.Evaluators.Select(FromEvaluatorDto).ToList(),
        };
    }

    private static CriterionNode FromCriterionDto(CriterionNodeDto dto)
    {
        ValidateUniqueIds(dto.RatingIntensities.Select(static r => r.Id), "rating intensity");
        return new CriterionNode
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Children = dto.Children.Select(FromCriterionDto).ToList(),
            RatingIntensities = dto.RatingIntensities.Select(static r => new RatingIntensity
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
            }).ToList(),
        };
    }

    private static EvaluatorProfile FromEvaluatorDto(EvaluatorDto dto)
    {
        if (!double.IsFinite(dto.Weight) || dto.Weight <= 0.0)
        {
            throw new PersistenceException(
                PersistenceErrorCode.ValidationFailed,
                $"Evaluator '{dto.Name}' weight must be finite and strictly positive (got {dto.Weight}).");
        }

        return new EvaluatorProfile
        {
            Id = dto.Id,
            Name = dto.Name,
            RoleOrNote = dto.RoleOrNote,
            Weight = dto.Weight,
            CriteriaMatrices = FromMatrixDictionaryDto(dto.CriteriaMatrices),
            AlternativeMatrices = FromMatrixDictionaryDto(dto.AlternativeMatrices),
            RatingIntensityMatrices = FromMatrixDictionaryDto(dto.RatingIntensityMatrices),
            AlternativeRatings = FromRatingsDictionaryDto(dto.AlternativeRatings),
        };
    }

    private static Dictionary<Guid, PairwiseMatrix> FromMatrixDictionaryDto(Dictionary<string, PairwiseMatrixDto> source)
    {
        var result = new Dictionary<Guid, PairwiseMatrix>(source.Count);
        foreach (var (keyText, matrixDto) in source)
        {
            if (!Guid.TryParse(keyText, out var ownerId))
            {
                throw new PersistenceException(PersistenceErrorCode.ValidationFailed, $"Invalid matrix owner GUID '{keyText}'.");
            }

            ValidateUniqueIds(matrixDto.ItemIds, "matrix item");

            var matrix = new PairwiseMatrix(matrixDto.ItemIds);
            foreach (var entry in matrixDto.Entries)
            {
                if (entry.Row < 0 || entry.Row >= matrix.Order || entry.Col <= entry.Row || entry.Col >= matrix.Order)
                {
                    throw new PersistenceException(
                        PersistenceErrorCode.ValidationFailed,
                        $"Invalid upper-triangle matrix coordinates ({entry.Row}, {entry.Col}) for order {matrix.Order}.");
                }

                if (!double.IsFinite(entry.Value) || entry.Value <= 0.0)
                {
                    throw new PersistenceException(
                        PersistenceErrorCode.ValidationFailed,
                        $"Matrix entry ({entry.Row}, {entry.Col}) must be finite and strictly positive (got {entry.Value}).");
                }

                matrix.SetComparison(entry.Row, entry.Col, entry.Value);
            }

            result[ownerId] = matrix;
        }

        return result;
    }

    private static Dictionary<Guid, Dictionary<Guid, Guid>> FromRatingsDictionaryDto(
        Dictionary<string, Dictionary<string, Guid>> source)
    {
        var result = new Dictionary<Guid, Dictionary<Guid, Guid>>(source.Count);
        foreach (var (leafText, altMap) in source)
        {
            if (!Guid.TryParse(leafText, out var leafId))
            {
                throw new PersistenceException(PersistenceErrorCode.ValidationFailed, $"Invalid rating leaf criterion GUID '{leafText}'.");
            }

            var parsedInner = new Dictionary<Guid, Guid>(altMap.Count);
            foreach (var (altText, intensityId) in altMap)
            {
                if (!Guid.TryParse(altText, out var altId))
                {
                    throw new PersistenceException(PersistenceErrorCode.ValidationFailed, $"Invalid rating alternative GUID '{altText}'.");
                }

                parsedInner[altId] = intensityId;
            }

            result[leafId] = parsedInner;
        }

        return result;
    }

    private static void ValidateUniqueIds(IEnumerable<Guid> ids, string entityKind)
    {
        var seen = new HashSet<Guid>();
        foreach (var id in ids)
        {
            if (!seen.Add(id))
            {
                throw new PersistenceException(
                    PersistenceErrorCode.ValidationFailed,
                    $"Duplicate {entityKind} identifier '{id}' detected.");
            }
        }
    }
}
