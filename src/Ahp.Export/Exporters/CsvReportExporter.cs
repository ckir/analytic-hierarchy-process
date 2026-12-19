// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using System.Text;
using Ahp.Export.Models;
using Ahp.Localization;

namespace Ahp.Export.Exporters;

/// <summary>
/// Zero-dependency RFC-4180 CSV exporter emitting UTF-8 with BOM for clean Excel opening
/// across Latin, Greek, Cyrillic, and CJK scripts.
/// </summary>
public sealed class CsvReportExporter : IReportExporter
{
    private readonly ILocalizationService _localization;

    /// <summary>
    /// Initializes a new instance of the <see cref="CsvReportExporter"/> class.
    /// </summary>
    /// <param name="localization">Localization service supplying explicit-culture column headers.</param>
    public CsvReportExporter(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
    }

    /// <inheritdoc />
    public ExportFormat Format => ExportFormat.Csv;

    /// <inheritdoc />
    public string FileExtension => ".csv";

    /// <inheritdoc />
    public async Task ExportAsync(
        AhpReportDocument document,
        Stream output,
        ExportOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(options);

        var culture = options.Culture;
        var numberCulture = options.CsvUseInvariantNumbers ? CultureInfo.InvariantCulture : culture;
        var delimiter = options.CsvDelimiter;
        var sb = new StringBuilder();

        // Rankings section
        AppendRow(sb, delimiter,
        [
            _localization.Get(StringKeys.RankColumn, culture),
            _localization.Get(StringKeys.AlternativeColumn, culture),
            _localization.Get(StringKeys.GlobalScoreColumn, culture),
            _localization.Get(StringKeys.IdealizedScoreColumn, culture),
            .. document.LeafCriteria.Select(static l => l.Name),
        ]);

        foreach (var alt in document.Alternatives)
        {
            AppendRow(sb, delimiter,
            [
                alt.Rank.ToString(numberCulture),
                alt.Name,
                alt.GlobalScore.ToString("F6", numberCulture),
                alt.IdealizedScore.ToString("F6", numberCulture),
                .. document.LeafCriteria.Select(l => alt.LeafContributions.GetValueOrDefault(l.CriterionId).ToString("F6", numberCulture)),
            ]);
        }

        sb.Append("\r\n");

        // Criteria section
        AppendRow(sb, delimiter,
        [
            _localization.Get(StringKeys.CriterionColumn, culture),
            _localization.Get(StringKeys.LocalWeightColumn, culture),
            _localization.Get(StringKeys.GlobalWeightColumn, culture),
            _localization.Get(StringKeys.ConsistencyRatioLabel, culture),
        ]);

        foreach (var crit in document.Criteria)
        {
            AppendRow(sb, delimiter,
            [
                crit.Name,
                crit.LocalWeight.ToString("F6", numberCulture),
                crit.GlobalWeight.ToString("F6", numberCulture),
                crit.ConsistencyRatio.HasValue ? crit.ConsistencyRatio.Value.ToString("F6", numberCulture) : string.Empty,
            ]);
        }

        // Group evaluators section
        if (document.Evaluators.Count > 1)
        {
            sb.Append("\r\n");
            AppendRow(sb, delimiter,
            [
                _localization.Get(StringKeys.EvaluatorNameLabel, culture),
                _localization.Get(StringKeys.EvaluatorRoleLabel, culture),
                _localization.Get(StringKeys.EvaluatorWeightLabel, culture),
                _localization.Get(StringKeys.ConsistencyRatioLabel, culture),
            ]);

            foreach (var eval in document.Evaluators)
            {
                AppendRow(sb, delimiter,
                [
                    eval.Name,
                    eval.RoleOrNote,
                    eval.NormalizedWeight.ToString("F6", numberCulture),
                    eval.MaxConsistencyRatio.ToString("F6", numberCulture),
                ]);
            }
        }

        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var preamble = encoding.GetPreamble();
        var body = encoding.GetBytes(sb.ToString());
        await output.WriteAsync(preamble, cancellationToken).ConfigureAwait(false);
        await output.WriteAsync(body, cancellationToken).ConfigureAwait(false);
    }

    private static void AppendRow(StringBuilder sb, char delimiter, IReadOnlyList<string> fields)
    {
        for (var i = 0; i < fields.Count; i++)
        {
            if (i > 0)
            {
                sb.Append(delimiter);
            }

            sb.Append(EscapeField(fields[i], delimiter));
        }

        sb.Append("\r\n");
    }

    private static string EscapeField(string field, char delimiter)
    {
        if (field.Length == 0)
        {
            return string.Empty;
        }

        if (field.IndexOfAny([delimiter, '"', '\r', '\n']) < 0)
        {
            return field;
        }

        return $"\"{field.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }
}
