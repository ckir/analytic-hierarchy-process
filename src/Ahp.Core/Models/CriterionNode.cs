// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Represents a criterion or sub-criterion node within an AHP decision hierarchy tree.
/// </summary>
public sealed class CriterionNode
{
    /// <summary>
    /// Gets or sets the unique stable identifier of this criterion node.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the display name of this criterion.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional explanation of this criterion's meaning or evaluation guideline.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ordered child sub-criteria beneath this node.
    /// </summary>
    public List<CriterionNode> Children { get; set; } = [];

    /// <summary>
    /// Gets or sets the ordered rating intensities used when this node is a leaf in <see cref="EvaluationMode.Ratings"/> mode.
    /// </summary>
    public List<RatingIntensity> RatingIntensities { get; set; } = [];

    /// <summary>
    /// Gets a value indicating whether this criterion has no child sub-criteria.
    /// </summary>
    public bool IsLeaf => Children.Count == 0;

    /// <summary>
    /// Enumerates all leaf criteria rooted at this node in depth-first order.
    /// </summary>
    /// <returns>This node if it is a leaf; otherwise all descendant leaf criteria in depth-first order.</returns>
    public IEnumerable<CriterionNode> GetLeaves()
    {
        if (IsLeaf)
        {
            yield return this;
            yield break;
        }

        foreach (var child in Children)
        {
            foreach (var leaf in child.GetLeaves())
            {
                yield return leaf;
            }
        }
    }

    /// <summary>
    /// Enumerates this node followed by all descendants in pre-order depth-first traversal.
    /// </summary>
    /// <returns>A sequence containing this node and every descendant criterion node.</returns>
    public IEnumerable<CriterionNode> GetSelfAndDescendants()
    {
        yield return this;

        foreach (var child in Children)
        {
            foreach (var descendant in child.GetSelfAndDescendants())
            {
                yield return descendant;
            }
        }
    }
}
