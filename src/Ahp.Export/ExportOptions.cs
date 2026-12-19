// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;

namespace Ahp.Export;

/// <summary>
/// Configuration options controlling report format, language, and CSV serialization behavior.
/// </summary>
/// <param name="Format">Target report output format.</param>
/// <param name="Culture">Explicit culture used for translated report labels and formatted numbers.</param>
/// <param name="CsvDelimiter">Field delimiter character used when <paramref name="Format"/> is <see cref="ExportFormat.Csv"/>.</param>
/// <param name="CsvUseInvariantNumbers">
/// When <see langword="true"/>, CSV numeric cells use invariant decimal formatting (<c>.</c>);
/// otherwise <paramref name="Culture"/> formatting is used.
/// </param>
public sealed record ExportOptions(
    ExportFormat Format,
    CultureInfo Culture,
    char CsvDelimiter = ',',
    bool CsvUseInvariantNumbers = true);
