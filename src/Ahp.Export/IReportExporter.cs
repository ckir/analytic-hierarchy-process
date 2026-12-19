// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Export.Models;

namespace Ahp.Export;

/// <summary>
/// Defines a format-specific exporter that writes an <see cref="AhpReportDocument"/> to an arbitrary output stream.
/// </summary>
public interface IReportExporter
{
    /// <summary>
    /// Gets the output format produced by this exporter.
    /// </summary>
    ExportFormat Format { get; }

    /// <summary>
    /// Gets the canonical file extension (including leading period) for this export format.
    /// </summary>
    string FileExtension { get; }

    /// <summary>
    /// Exports <paramref name="document"/> asynchronously to <paramref name="output"/> using the provided options.
    /// </summary>
    /// <param name="document">Format-agnostic localized report document to render.</param>
    /// <param name="output">Writable destination stream for the generated report bytes.</param>
    /// <param name="options">Format, localization, and delimiter options for this export.</param>
    /// <param name="cancellationToken">Token used to cancel the export operation.</param>
    /// <returns>A task representing the asynchronous export operation.</returns>
    Task ExportAsync(
        AhpReportDocument document,
        Stream output,
        ExportOptions options,
        CancellationToken cancellationToken = default);
}
