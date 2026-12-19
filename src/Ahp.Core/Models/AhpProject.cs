// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Security.Cryptography;
using System.Text;

namespace Ahp.Core.Models;

/// <summary>
/// Root editable domain aggregate representing a complete Analytic Hierarchy Process (AHP) decision study.
/// </summary>
public sealed class AhpProject
{
    /// <summary>
    /// Gets or sets the unique stable identifier of this project.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the project title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional project description or background summary.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the top-level decision goal statement.
    /// </summary>
    public string Goal { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether alternatives are evaluated via pairwise comparisons or absolute ratings.
    /// </summary>
    public EvaluationMode EvaluationMode { get; set; } = EvaluationMode.Relative;

    /// <summary>
    /// Gets or sets the prioritization method used to solve pairwise comparison matrices.
    /// </summary>
    public PrioritizationMethod PrioritizationMethod { get; set; } = PrioritizationMethod.PrincipalEigenvector;

    /// <summary>
    /// Gets or sets the synthesis scaling mode applied across leaf criteria.
    /// </summary>
    public SynthesisMode SynthesisMode { get; set; } = SynthesisMode.Distributive;

    /// <summary>
    /// Gets or sets the aggregation method used when more than one evaluator is present.
    /// </summary>
    public GroupAggregationMethod GroupAggregationMethod { get; set; } = GroupAggregationMethod.AggregationOfIndividualJudgments;

    /// <summary>
    /// Gets or sets the acceptable upper bound for the Consistency Ratio (CR).
    /// </summary>
    public double ConsistencyThreshold { get; set; } = SaatyConstants.DefaultConsistencyThreshold;

    /// <summary>
    /// Gets or sets the ordered top-level criteria directly beneath the decision goal.
    /// </summary>
    public List<CriterionNode> Criteria { get; set; } = [];

    /// <summary>
    /// Gets or sets the ordered list of candidate alternatives being evaluated.
    /// </summary>
    public List<Alternative> Alternatives { get; set; } = [];

    /// <summary>
    /// Gets or sets the list of evaluator profiles contributing judgments or ratings to this project.
    /// </summary>
    public List<EvaluatorProfile> Evaluators { get; set; } = [];

    /// <summary>
    /// Returns all leaf criteria across the hierarchy in depth-first order.
    /// </summary>
    /// <returns>An ordered read-only list of leaf <see cref="CriterionNode"/> items.</returns>
    public IReadOnlyList<CriterionNode> GetLeafCriteria()
    {
        var leaves = new List<CriterionNode>();
        foreach (var root in Criteria)
        {
            leaves.AddRange(root.GetLeaves());
        }

        return leaves;
    }

    /// <summary>
    /// Computes a deterministic SHA-256 hex digest representing the hierarchy structure, evaluation mode,
    /// rating intensities, and alternatives.
    /// </summary>
    /// <returns>A lowercase hexadecimal SHA-256 hash string used to detect drift during offline evaluator merges.</returns>
    public string ComputeStructureHash()
    {
        var builder = new StringBuilder();
        builder.Append("mode:").Append(EvaluationMode).Append('\n');
        builder.Append("criteria:").Append(Criteria.Count).Append('\n');
        foreach (var criterion in Criteria)
        {
            AppendCriterionStructure(builder, criterion, 0);
        }

        builder.Append("alternatives:").Append(Alternatives.Count).Append('\n');
        foreach (var alternative in Alternatives)
        {
            builder.Append(alternative.Id.ToString("D"))
                .Append('|')
                .Append(alternative.Name.Length)
                .Append(':')
                .Append(alternative.Name)
                .Append('\n');
        }

        var bytes = Encoding.UTF8.GetBytes(builder.ToString());
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexStringLower(hash);
    }

    private static void AppendCriterionStructure(StringBuilder builder, CriterionNode node, int depth)
    {
        builder.Append("d").Append(depth)
            .Append('|').Append(node.Id.ToString("D"))
            .Append('|').Append(node.Name.Length).Append(':').Append(node.Name)
            .Append("|c:").Append(node.Children.Count)
            .Append("|r:").Append(node.RatingIntensities.Count)
            .Append('\n');

        foreach (var intensity in node.RatingIntensities)
        {
            builder.Append("ri|")
                .Append(intensity.Id.ToString("D"))
                .Append('|').Append(intensity.Name.Length).Append(':').Append(intensity.Name)
                .Append('\n');
        }

        foreach (var child in node.Children)
        {
            AppendCriterionStructure(builder, child, depth + 1);
        }
    }
}
