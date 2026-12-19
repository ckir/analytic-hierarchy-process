// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Represents an ordered qualitative or quantitative rating intensity level under a leaf criterion
/// in <see cref="EvaluationMode.Ratings"/> (absolute measurement) mode.
/// </summary>
public sealed class RatingIntensity
{
    /// <summary>
    /// Gets or sets the unique stable identifier of this rating intensity.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the display name of this intensity (for example, <c>Excellent</c>, <c>Good</c>, or <c>Poor</c>).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional description defining when an alternative qualifies for this intensity.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
