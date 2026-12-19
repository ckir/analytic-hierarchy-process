// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Represents a candidate decision option (alternative) evaluated against the AHP hierarchy.
/// </summary>
public sealed class Alternative
{
    /// <summary>
    /// Gets or sets the unique stable identifier of this alternative.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the display name of this alternative.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets an optional description providing context for this alternative.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
