// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Text;
using Ahp.Export.Models;
using Ahp.Localization;

namespace Ahp.Export.Exporters;

/// <summary>
/// Exports a GitHub-Flavored Markdown report featuring a Mermaid hierarchy flowchart,
/// localized priority/consistency tables, and sensitivity breakpoints.
/// </summary>
public sealed class MarkdownReportExporter : IReportExporter
{
    private readonly ILocalizationService _localization;

    /// <summary>
    /// Initializes a new instance of the <see cref="MarkdownReportExporter"/> class.
    /// </summary>
    /// <param name="localization">Localization service supplying explicit-culture headings and labels.</param>
    public MarkdownReportExporter(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
    }

    /// <inheritdoc />
    public ExportFormat Format => ExportFormat.Markdown;

    /// <inheritdoc />
    public string FileExtension => ".md";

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
        var sb = new StringBuilder();
        var title = string.IsNullOrWhiteSpace(document.Title)
            ? _localization.Get(StringKeys.AppTitle, culture)
            : document.Title;

        sb.Append("# ").AppendLine(title);
        sb.AppendLine();
        if (!string.IsNullOrWhiteSpace(document.Goal))
        {
            sb.Append("- **").Append(_localization.Get(StringKeys.GoalLabel, culture)).Append(":** ").AppendLine(document.Goal);
        }

        sb.Append("- ").AppendLine(_localization.Format(
            StringKeys.ReportGeneratedOnFormat,
            culture,
            document.GeneratedAtUtc.ToString("g", culture)));
        sb.Append("- **").Append(_localization.Get(StringKeys.ConsistencyRatioLabel, culture)).Append(":** ")
            .Append(_localization.FormatNumber(document.MaxConsistencyRatio, culture))
            .Append(" (")
            .Append(_localization.Get(document.IsOverallConsistent ? StringKeys.StatusConsistent : StringKeys.StatusInconsistent, culture))
            .AppendLine(")");
        sb.AppendLine();

        // Executive summary table
        sb.Append("## ").AppendLine(_localization.Get(StringKeys.ReportSectionSummary, culture));
        sb.AppendLine();
        sb.Append("| ")
            .Append(_localization.Get(StringKeys.RankColumn, culture)).Append(" | ")
            .Append(_localization.Get(StringKeys.AlternativeColumn, culture)).Append(" | ")
            .Append(_localization.Get(StringKeys.GlobalScoreColumn, culture)).Append(" | ")
            .Append(_localization.Get(StringKeys.IdealizedScoreColumn, culture)).AppendLine(" |");
        sb.AppendLine("| ---: | :--- | ---: | ---: |");
        foreach (var alt in document.Alternatives)
        {
            sb.Append("| ")
                .Append(alt.Rank.ToString(culture)).Append(" | ")
                .Append(EscapePipe(alt.Name)).Append(" | ")
                .Append(_localization.FormatPercent(alt.GlobalScore, culture)).Append(" | ")
                .Append(_localization.FormatNumber(alt.IdealizedScore, culture)).AppendLine(" |");
        }

        sb.AppendLine();

        // Hierarchy Mermaid diagram & table
        sb.Append("## ").AppendLine(_localization.Get(StringKeys.ReportSectionHierarchy, culture));
        sb.AppendLine();
        sb.AppendLine("```mermaid");
        sb.AppendLine("flowchart TD");
        var goalText = string.IsNullOrWhiteSpace(document.Goal) ? _localization.Get(StringKeys.GoalLabel, culture) : document.Goal;
        sb.Append("  GOAL[\"").Append(EscapeMermaid(goalText)).AppendLine("\"]");
        foreach (var crit in document.Criteria)
        {
            var nodeId = $"C_{crit.CriterionId:N}"[..10];
            var parentId = crit.ParentId.HasValue ? $"C_{crit.ParentId.Value:N}"[..10] : "GOAL";
            var weightLabel = _localization.FormatPercent(crit.GlobalWeight, culture);
            sb.Append("  ").Append(nodeId).Append("[\"").Append(EscapeMermaid($"{crit.Name} ({weightLabel})")).AppendLine("\"]");
            sb.Append("  ").Append(parentId).Append(" --> ").AppendLine(nodeId);
        }

        sb.AppendLine("```");
        sb.AppendLine();

        sb.Append("| ")
            .Append(_localization.Get(StringKeys.CriterionColumn, culture)).Append(" | ")
            .Append(_localization.Get(StringKeys.LocalWeightColumn, culture)).Append(" | ")
            .Append(_localization.Get(StringKeys.GlobalWeightColumn, culture)).Append(" | CR |");
        sb.AppendLine();
        sb.AppendLine("| :--- | ---: | ---: | ---: |");
        foreach (var crit in document.Criteria)
        {
            var prefix = crit.Depth > 0 ? new string('\u00A0', crit.Depth * 2) + "↳ " : string.Empty;
            var cr = crit.ConsistencyRatio.HasValue ? _localization.FormatNumber(crit.ConsistencyRatio.Value, culture) : "—";
            sb.Append("| ")
                .Append(EscapePipe(prefix + crit.Name)).Append(" | ")
                .Append(_localization.FormatPercent(crit.LocalWeight, culture)).Append(" | ")
                .Append(_localization.FormatPercent(crit.GlobalWeight, culture)).Append(" | ")
                .Append(cr).AppendLine(" |");
        }

        sb.AppendLine();

        // Matrices
        if (document.Matrices.Count > 0)
        {
            sb.Append("## ").AppendLine(_localization.Get(StringKeys.ReportSectionMatrices, culture));
            sb.AppendLine();
            foreach (var section in document.Matrices)
            {
                sb.Append("### ").AppendLine(section.Title);
                sb.AppendLine();
                sb.Append("| |");
                foreach (var label in section.ItemLabels)
                {
                    sb.Append(' ').Append(EscapePipe(label)).Append(" |");
                }

                sb.Append(' ').Append(_localization.Get(StringKeys.LocalWeightColumn, culture)).AppendLine(" |");
                sb.Append("| :--- |");
                for (var i = 0; i <= section.ItemLabels.Count; i++)
                {
                    sb.Append(" ---: |");
                }

                sb.AppendLine();
                for (var r = 0; r < section.ItemLabels.Count; r++)
                {
                    sb.Append("| ").Append(EscapePipe(section.ItemLabels[r])).Append(" |");
                    for (var c = 0; c < section.ItemLabels.Count; c++)
                    {
                        sb.Append(' ').Append(_localization.FormatNumber(section.Values[r, c], culture, 3)).Append(" |");
                    }

                    sb.Append(' ').Append(_localization.FormatPercent(section.Result.Weights[r], culture)).AppendLine(" |");
                }

                sb.AppendLine();
                if (!section.Result.IsConsistent && section.Result.TopInconsistencies.Count > 0)
                {
                    foreach (var s in section.Result.TopInconsistencies.Take(3))
                    {
                        sb.Append("- ").AppendLine(_localization.Format(
                            StringKeys.InconsistencySuggestionFormat,
                            culture,
                            section.ItemLabels[s.RowIndex],
                            section.ItemLabels[s.ColumnIndex],
                            _localization.FormatNumber(s.CurrentValue, culture, 2),
                            _localization.FormatNumber(s.IdealConsistentValue, culture, 2),
                            _localization.FormatNumber(s.DeviationRatio, culture, 2)));
                    }

                    sb.AppendLine();
                }
            }
        }

        // Group section
        if (document.Evaluators.Count > 1)
        {
            sb.Append("## ").AppendLine(_localization.Get(StringKeys.ReportSectionGroup, culture));
            sb.AppendLine();
            sb.Append("- **").Append(_localization.Get(StringKeys.GroupConsensusLabel, culture)).Append(":** ")
                .AppendLine(_localization.FormatPercent(document.GroupConsensusIndex, culture));
            sb.AppendLine();
            sb.Append("| ")
                .Append(_localization.Get(StringKeys.EvaluatorNameLabel, culture)).Append(" | ")
                .Append(_localization.Get(StringKeys.EvaluatorWeightLabel, culture)).Append(" | CR |");
            sb.AppendLine();
            sb.AppendLine("| :--- | ---: | ---: |");
            foreach (var eval in document.Evaluators)
            {
                sb.Append("| ")
                    .Append(EscapePipe(eval.Name)).Append(" | ")
                    .Append(_localization.FormatPercent(eval.NormalizedWeight, culture)).Append(" | ")
                    .Append(_localization.FormatNumber(eval.MaxConsistencyRatio, culture)).AppendLine(" |");
            }

            sb.AppendLine();
        }

        // Sensitivity section
        if (document.SensitivityAnalyses.Count > 0)
        {
            sb.Append("## ").AppendLine(_localization.Get(StringKeys.ReportSectionSensitivity, culture));
            sb.AppendLine();
            var altNames = document.Alternatives.ToDictionary(static a => a.AlternativeId, static a => a.Name);
            foreach (var analysis in document.SensitivityAnalyses)
            {
                sb.Append("### ").AppendLine(analysis.TargetCriterionName);
                sb.AppendLine();
                if (analysis.RankReversalPoints.Count == 0)
                {
                    sb.AppendLine(_localization.Get(StringKeys.SensitivityNoCrossovers, culture));
                }
                else
                {
                    foreach (var rev in analysis.RankReversalPoints)
                    {
                        sb.Append("- ").AppendLine(_localization.Format(
                            StringKeys.SensitivityCrossoverFormat,
                            culture,
                            altNames.GetValueOrDefault(rev.AlternativeAId, rev.AlternativeAId.ToString("D")),
                            altNames.GetValueOrDefault(rev.AlternativeBId, rev.AlternativeBId.ToString("D")),
                            _localization.FormatPercent(rev.CriterionWeight, culture),
                            _localization.FormatPercent(rev.SharedScore, culture)));
                    }
                }

                sb.AppendLine();
            }
        }

        sb.AppendLine("---");
        sb.Append('*').Append(document.FooterNotice).AppendLine("*");

        var bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(sb.ToString());
        await output.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
    }

    private static string EscapePipe(string text) => text.Replace("|", "\\|", StringComparison.Ordinal);

    private static string EscapeMermaid(string text) =>
        text.Replace("\"", "'", StringComparison.Ordinal)
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal);
}
