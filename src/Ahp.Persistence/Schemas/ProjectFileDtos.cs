// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Persistence.Schemas;

/// <summary>
/// Root versioned JSON envelope for full <c>.ahp.json</c> project files.
/// </summary>
internal sealed class ProjectFileDocument
{
    /// <summary>Gets or sets the persistence schema version.</summary>
    public int SchemaVersion { get; set; }

    /// <summary>Gets or sets the UTC timestamp when the document was saved.</summary>
    public DateTimeOffset SavedAtUtc { get; set; }

    /// <summary>Gets or sets the SHA-256 structure hash of the saved project.</summary>
    public string StructureHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the serialized project payload.</summary>
    public ProjectDto? Project { get; set; }
}

/// <summary>
/// Root versioned JSON envelope for <c>.ahp-eval.json</c> evaluator judgment packages.
/// </summary>
internal sealed class EvaluatorPackageDocument
{
    /// <summary>Gets or sets the persistence schema version.</summary>
    public int SchemaVersion { get; set; }

    /// <summary>Gets or sets the UTC timestamp when the package was exported.</summary>
    public DateTimeOffset ExportedAtUtc { get; set; }

    /// <summary>Gets or sets the owning project identifier.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the owning project title snapshot.</summary>
    public string ProjectTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the hierarchy SHA-256 hash recorded at export time.</summary>
    public string StructureHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the serialized evaluator profile.</summary>
    public EvaluatorDto? Evaluator { get; set; }
}

/// <summary>
/// JSON DTO representing an <see cref="AhpProject"/>.
/// </summary>
internal sealed class ProjectDto
{
    /// <summary>Gets or sets the project ID.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the project title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the project description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the decision goal.</summary>
    public string Goal { get; set; } = string.Empty;

    /// <summary>Gets or sets the evaluation mode.</summary>
    public EvaluationMode EvaluationMode { get; set; }

    /// <summary>Gets or sets the prioritization method.</summary>
    public PrioritizationMethod PrioritizationMethod { get; set; }

    /// <summary>Gets or sets the synthesis mode.</summary>
    public SynthesisMode SynthesisMode { get; set; }

    /// <summary>Gets or sets the group aggregation method.</summary>
    public GroupAggregationMethod GroupAggregationMethod { get; set; }

    /// <summary>Gets or sets the acceptable Consistency Ratio threshold.</summary>
    public double ConsistencyThreshold { get; set; }

    /// <summary>Gets or sets top-level criteria nodes.</summary>
    public List<CriterionNodeDto> Criteria { get; set; } = [];

    /// <summary>Gets or sets candidate alternatives.</summary>
    public List<AlternativeDto> Alternatives { get; set; } = [];

    /// <summary>Gets or sets evaluator profiles.</summary>
    public List<EvaluatorDto> Evaluators { get; set; } = [];
}

/// <summary>
/// JSON DTO representing a <see cref="CriterionNode"/>.
/// </summary>
internal sealed class CriterionNodeDto
{
    /// <summary>Gets or sets the criterion ID.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the criterion name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the criterion description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets child sub-criteria nodes.</summary>
    public List<CriterionNodeDto> Children { get; set; } = [];

    /// <summary>Gets or sets rating intensity definitions.</summary>
    public List<RatingIntensityDto> RatingIntensities { get; set; } = [];
}

/// <summary>
/// JSON DTO representing a <see cref="RatingIntensity"/>.
/// </summary>
internal sealed class RatingIntensityDto
{
    /// <summary>Gets or sets the intensity ID.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the intensity name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the intensity description.</summary>
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// JSON DTO representing an <see cref="Alternative"/>.
/// </summary>
internal sealed class AlternativeDto
{
    /// <summary>Gets or sets the alternative ID.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the alternative name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the alternative description.</summary>
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// JSON DTO representing an <see cref="EvaluatorProfile"/>.
/// </summary>
internal sealed class EvaluatorDto
{
    /// <summary>Gets or sets the evaluator ID.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the evaluator name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the evaluator role or note.</summary>
    public string RoleOrNote { get; set; } = string.Empty;

    /// <summary>Gets or sets the evaluator weight.</summary>
    public double Weight { get; set; } = 1.0;

    /// <summary>Gets or sets criteria comparison matrices keyed by parent ID string.</summary>
    public Dictionary<string, PairwiseMatrixDto> CriteriaMatrices { get; set; } = [];

    /// <summary>Gets or sets alternative comparison matrices keyed by leaf criterion ID string.</summary>
    public Dictionary<string, PairwiseMatrixDto> AlternativeMatrices { get; set; } = [];

    /// <summary>Gets or sets rating intensity matrices keyed by leaf criterion ID string.</summary>
    public Dictionary<string, PairwiseMatrixDto> RatingIntensityMatrices { get; set; } = [];

    /// <summary>Gets or sets assigned rating intensity IDs keyed by leaf criterion ID and alternative ID.</summary>
    public Dictionary<string, Dictionary<string, Guid>> AlternativeRatings { get; set; } = [];
}

/// <summary>
/// Compact JSON DTO representing a positive reciprocal <see cref="PairwiseMatrix"/> via its upper triangle.
/// </summary>
internal sealed class PairwiseMatrixDto
{
    /// <summary>Gets or sets ordered item identifiers.</summary>
    public List<Guid> ItemIds { get; set; } = [];

    /// <summary>Gets or sets non-unit upper-triangle comparison entries.</summary>
    public List<MatrixEntryDto> Entries { get; set; } = [];
}

/// <summary>
/// Represents a single upper-triangle pairwise comparison cell.
/// </summary>
internal sealed class MatrixEntryDto
{
    /// <summary>Gets or sets zero-based row index.</summary>
    public int Row { get; set; }

    /// <summary>Gets or sets zero-based column index.</summary>
    public int Col { get; set; }

    /// <summary>Gets or sets strictly positive finite comparison value.</summary>
    public double Value { get; set; }
}
