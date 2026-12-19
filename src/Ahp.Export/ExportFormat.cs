// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Export;

/// <summary>
/// Supported output formats for AHP analysis reports.
/// </summary>
public enum ExportFormat
{
    /// <summary>Formatted vector PDF document with embedded multilingual fonts and charts.</summary>
    Pdf,

    /// <summary>Structured invariant-culture JSON export.</summary>
    Json,

    /// <summary>RFC-4180 CSV tabular export with UTF-8 BOM.</summary>
    Csv,

    /// <summary>Multi-sheet Excel (<c>.xlsx</c>) workbook with live synthesis formulas.</summary>
    Excel,

    /// <summary>GitHub-Flavored Markdown report with Mermaid hierarchy diagram.</summary>
    Markdown,

    /// <summary>Self-contained offline HTML5 report with inline SVG charts.</summary>
    Html,
}
