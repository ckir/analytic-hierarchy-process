// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using System.Net;
using System.Text;
using Ahp.Core.Sensitivity;
using Ahp.Export.Models;
using Ahp.Localization;

namespace Ahp.Export.Exporters;

/// <summary>
/// Exports a self-contained offline single-file HTML5 report with embedded responsive CSS,
/// <c>@media print</c> styling, HTML-encoded user text, and inline vector SVG charts.
/// </summary>
public sealed class HtmlReportExporter : IReportExporter
{
    private static readonly string[] Palette =
    [
        "#2563eb", "#ea580c", "#059669", "#7c3aed", "#dc2626",
        "#0891b2", "#ca8a04", "#db2777", "#4f46e5", "#65a30d",
    ];

    private readonly ILocalizationService _localization;

    /// <summary>
    /// Initializes a new instance of the <see cref="HtmlReportExporter"/> class.
    /// </summary>
    /// <param name="localization">Localization service supplying explicit-culture headings and labels.</param>
    public HtmlReportExporter(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
    }

    /// <inheritdoc />
    public ExportFormat Format => ExportFormat.Html;

    /// <inheritdoc />
    public string FileExtension => ".html";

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
        var title = string.IsNullOrWhiteSpace(document.Title)
            ? _localization.Get(StringKeys.AppTitle, culture)
            : document.Title;

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.Append("<html lang=\"").Append(Encode(culture.Name)).AppendLine("\">");
        sb.AppendLine("<head>");
        sb.AppendLine("<meta charset=\"utf-8\">");
        sb.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        sb.Append("<title>").Append(Encode(title)).AppendLine("</title>");
        sb.AppendLine("""
<style>
  :root { --bg: #f8fafc; --card: #ffffff; --ink: #0f172a; --muted: #475569; --accent: #2563eb; --border: #cbd5e1; --ok: #059669; --warn: #dc2626; }
  body { font-family: "Noto Sans", system-ui, -apple-system, sans-serif; background: var(--bg); color: var(--ink); margin: 0; padding: 24px; line-height: 1.5; }
  main { max-width: 960px; margin: 0 auto; background: var(--card); border: 1px solid var(--border); border-radius: 10px; padding: 28px 32px; }
  h1 { color: var(--accent); margin: 0 0 6px; font-size: 1.7rem; }
  h2 { border-bottom: 1px solid var(--border); padding-bottom: 4px; margin-top: 28px; font-size: 1.2rem; }
  .meta { color: var(--muted); font-size: 0.9rem; margin-bottom: 16px; }
  .badge { display: inline-block; padding: 2px 8px; border-radius: 999px; font-size: 0.8rem; font-weight: 600; color: #fff; }
  .badge.ok { background: var(--ok); }
  .badge.warn { background: var(--warn); }
  table { width: 100%; border-collapse: collapse; margin: 12px 0; font-size: 0.9rem; }
  th, td { border: 1px solid var(--border); padding: 6px 10px; }
  th { background: #f1f5f9; text-align: left; }
  td.num, th.num { text-align: right; font-variant-numeric: tabular-nums; }
  svg { display: block; width: 100%; height: auto; margin: 14px 0; background: #fff; border: 1px solid var(--border); border-radius: 6px; }
  footer { margin-top: 28px; padding-top: 10px; border-top: 1px solid var(--border); color: var(--muted); font-size: 0.8rem; }
  @media print { body { background: #fff; padding: 0; } main { border: none; padding: 0; } }
</style>
""");
        sb.AppendLine("</head>");
        sb.AppendLine("<body><main>");
        sb.Append("<h1>").Append(Encode(title)).AppendLine("</h1>");
        if (!string.IsNullOrWhiteSpace(document.Goal))
        {
            sb.Append("<p><strong>").Append(Encode(_localization.Get(StringKeys.GoalLabel, culture))).Append(":</strong> ")
                .Append(Encode(document.Goal)).AppendLine("</p>");
        }

        var badgeClass = document.IsOverallConsistent ? "ok" : "warn";
        var statusText = _localization.Get(
            document.IsOverallConsistent ? StringKeys.StatusConsistent : StringKeys.StatusInconsistent,
            culture);
        sb.Append("<p class=\"meta\">")
            .Append(Encode(_localization.Format(StringKeys.ReportGeneratedOnFormat, culture, document.GeneratedAtUtc.ToString("g", culture))))
            .Append(" &middot; ")
            .Append(Encode(_localization.Get(StringKeys.ConsistencyRatioLabel, culture)))
            .Append(": ")
            .Append(Encode(_localization.FormatNumber(document.MaxConsistencyRatio, culture)))
            .Append(" <span class=\"badge ").Append(badgeClass).Append("\">").Append(Encode(statusText)).AppendLine("</span></p>");

        // Summary & Inline SVG Priority Bar Chart
        sb.Append("<h2>").Append(Encode(_localization.Get(StringKeys.ReportSectionSummary, culture))).AppendLine("</h2>");
        if (document.Alternatives.Count > 0)
        {
            sb.AppendLine("<table><thead><tr>");
            sb.Append("<th class=\"num\">").Append(Encode(_localization.Get(StringKeys.RankColumn, culture))).Append("</th>");
            sb.Append("<th>").Append(Encode(_localization.Get(StringKeys.AlternativeColumn, culture))).Append("</th>");
            sb.Append("<th class=\"num\">").Append(Encode(_localization.Get(StringKeys.GlobalScoreColumn, culture))).Append("</th>");
            sb.Append("<th class=\"num\">").Append(Encode(_localization.Get(StringKeys.IdealizedScoreColumn, culture))).Append("</th>");
            sb.AppendLine("</tr></thead><tbody>");
            foreach (var alt in document.Alternatives)
            {
                sb.Append("<tr>")
                    .Append("<td class=\"num\">").Append(Encode(alt.Rank.ToString(culture))).Append("</td>")
                    .Append("<td>").Append(Encode(alt.Name)).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(_localization.FormatPercent(alt.GlobalScore, culture))).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(_localization.FormatNumber(alt.IdealizedScore, culture))).Append("</td>")
                    .AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
            AppendPriorityBarSvg(sb, document.Alternatives, culture);
        }

        // Criteria
        sb.Append("<h2>").Append(Encode(_localization.Get(StringKeys.ReportSectionHierarchy, culture))).AppendLine("</h2>");
        if (document.Criteria.Count > 0)
        {
            sb.AppendLine("<table><thead><tr>");
            sb.Append("<th>").Append(Encode(_localization.Get(StringKeys.CriterionColumn, culture))).Append("</th>");
            sb.Append("<th class=\"num\">").Append(Encode(_localization.Get(StringKeys.LocalWeightColumn, culture))).Append("</th>");
            sb.Append("<th class=\"num\">").Append(Encode(_localization.Get(StringKeys.GlobalWeightColumn, culture))).Append("</th>");
            sb.Append("<th class=\"num\">CR</th>");
            sb.AppendLine("</tr></thead><tbody>");
            foreach (var crit in document.Criteria)
            {
                var padPx = crit.Depth * 18;
                var cr = crit.ConsistencyRatio.HasValue ? _localization.FormatNumber(crit.ConsistencyRatio.Value, culture) : "—";
                sb.Append("<tr>")
                    .Append($"<td style=\"padding-left:{10 + padPx}px\">").Append(Encode(crit.Name)).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(_localization.FormatPercent(crit.LocalWeight, culture))).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(_localization.FormatPercent(crit.GlobalWeight, culture))).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(cr)).Append("</td>")
                    .AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
        }

        // Evaluators
        if (document.Evaluators.Count > 1)
        {
            sb.Append("<h2>").Append(Encode(_localization.Get(StringKeys.ReportSectionGroup, culture))).AppendLine("</h2>");
            sb.Append("<p><strong>").Append(Encode(_localization.Get(StringKeys.GroupConsensusLabel, culture))).Append(":</strong> ")
                .Append(Encode(_localization.FormatPercent(document.GroupConsensusIndex, culture))).AppendLine("</p>");
            sb.AppendLine("<table><thead><tr>");
            sb.Append("<th>").Append(Encode(_localization.Get(StringKeys.EvaluatorNameLabel, culture))).Append("</th>");
            sb.Append("<th class=\"num\">").Append(Encode(_localization.Get(StringKeys.EvaluatorWeightLabel, culture))).Append("</th>");
            sb.Append("<th class=\"num\">CR</th>");
            sb.AppendLine("</tr></thead><tbody>");
            foreach (var eval in document.Evaluators)
            {
                sb.Append("<tr>")
                    .Append("<td>").Append(Encode(eval.Name)).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(_localization.FormatPercent(eval.NormalizedWeight, culture))).Append("</td>")
                    .Append("<td class=\"num\">").Append(Encode(_localization.FormatNumber(eval.MaxConsistencyRatio, culture))).Append("</td>")
                    .AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
        }

        // Sensitivity inline SVGs
        if (document.SensitivityAnalyses.Count > 0)
        {
            sb.Append("<h2>").Append(Encode(_localization.Get(StringKeys.ReportSectionSensitivity, culture))).AppendLine("</h2>");
            var altNames = document.Alternatives.ToDictionary(static a => a.AlternativeId, static a => a.Name);
            foreach (var analysis in document.SensitivityAnalyses)
            {
                sb.Append("<h3>").Append(Encode(analysis.TargetCriterionName)).AppendLine("</h3>");
                AppendSensitivitySvg(sb, analysis, altNames, culture);
            }
        }

        sb.Append("<footer>").Append(Encode(document.FooterNotice)).AppendLine("</footer>");
        sb.AppendLine("</main></body></html>");

        var bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(sb.ToString());
        await output.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
    }

    private void AppendPriorityBarSvg(StringBuilder sb, IReadOnlyList<ReportAlternativeRow> alternatives, CultureInfo culture)
    {
        const double width = 760;
        const double rowH = 30;
        var height = 24 + (alternatives.Count * rowH);
        var maxScore = Math.Max(0.01, alternatives.Max(static a => a.GlobalScore));

        sb.AppendFormat(CultureInfo.InvariantCulture, "<svg viewBox=\"0 0 {0} {1}\" role=\"img\" aria-label=\"{2}\">",
            width, height, Encode(_localization.Get(StringKeys.GlobalScoreColumn, culture)));

        for (var i = 0; i < alternatives.Count; i++)
        {
            var alt = alternatives[i];
            var y = 14 + (i * rowH);
            var barW = Math.Max(2.0, (alt.GlobalScore / maxScore) * 440.0);
            var color = Palette[i % Palette.Length];

            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<text x=\"210\" y=\"{0:F1}\" text-anchor=\"end\" font-size=\"12\" fill=\"#0f172a\">{1}</text>",
                y + 15, Encode(alt.Name));
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<rect x=\"222\" y=\"{0:F1}\" width=\"{1:F1}\" height=\"20\" rx=\"3\" fill=\"{2}\" />",
                y, barW, color);
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<text x=\"{0:F1}\" y=\"{1:F1}\" font-size=\"11.5\" font-weight=\"600\" fill=\"#0f172a\">{2}</text>",
                230 + barW, y + 15, Encode(_localization.FormatPercent(alt.GlobalScore, culture)));
        }

        sb.AppendLine("</svg>");
    }

    private static void AppendSensitivitySvg(
        StringBuilder sb,
        SensitivityAnalysisResult analysis,
        IReadOnlyDictionary<Guid, string> altNames,
        CultureInfo culture)
    {
        if (analysis.CurvePoints.Count < 2)
        {
            return;
        }

        const double width = 760;
        const double height = 260;
        const double left = 56;
        const double right = 736;
        const double top = 28;
        const double bottom = 224;
        var plotW = right - left;
        var plotH = bottom - top;

        sb.AppendFormat(CultureInfo.InvariantCulture, "<svg viewBox=\"0 0 {0} {1}\" role=\"img\" aria-label=\"{2}\">",
            width, height, Encode(analysis.TargetCriterionName));
        sb.AppendFormat(CultureInfo.InvariantCulture,
            "<rect x=\"{0}\" y=\"{1}\" width=\"{2}\" height=\"{3}\" fill=\"#f8fafc\" stroke=\"#cbd5e1\" />",
            left, top, plotW, plotH);

        // Baseline vertical dashed line
        var baseX = left + (Math.Clamp(analysis.BaselineLocalWeight, 0.0, 1.0) * plotW);
        sb.AppendFormat(CultureInfo.InvariantCulture,
            "<line x1=\"{0:F1}\" y1=\"{1}\" x2=\"{0:F1}\" y2=\"{2}\" stroke=\"#64748b\" stroke-dasharray=\"4,4\" />",
            baseX, top, bottom);

        var altIds = analysis.CurvePoints[0].AlternativeScores.Keys.ToList();
        for (var a = 0; a < altIds.Count; a++)
        {
            var id = altIds[a];
            var color = Palette[a % Palette.Length];
            var pts = new StringBuilder();
            for (var p = 0; p < analysis.CurvePoints.Count; p++)
            {
                var pt = analysis.CurvePoints[p];
                var px = left + (Math.Clamp(pt.CriterionWeight, 0.0, 1.0) * plotW);
                var py = bottom - (Math.Clamp(pt.AlternativeScores.GetValueOrDefault(id), 0.0, 1.0) * plotH);
                if (p > 0)
                {
                    pts.Append(' ');
                }

                pts.AppendFormat(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", px, py);
            }

            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<polyline fill=\"none\" stroke=\"{0}\" stroke-width=\"2\" points=\"{1}\" />",
                color, pts);

            var labelX = left + (a * 120);
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<rect x=\"{0}\" y=\"8\" width=\"10\" height=\"10\" rx=\"2\" fill=\"{1}\" />",
                labelX, color);
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<text x=\"{0}\" y=\"17\" font-size=\"11\" fill=\"#475569\">{1}</text>",
                labelX + 14, Encode(altNames.GetValueOrDefault(id, id.ToString("D"))));
        }

        foreach (var rev in analysis.RankReversalPoints)
        {
            var cx = left + (Math.Clamp(rev.CriterionWeight, 0.0, 1.0) * plotW);
            var cy = bottom - (Math.Clamp(rev.SharedScore, 0.0, 1.0) * plotH);
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "<circle cx=\"{0:F1}\" cy=\"{1:F1}\" r=\"4\" fill=\"#ffffff\" stroke=\"#0f172a\" stroke-width=\"1.5\" />",
                cx, cy);
        }

        sb.AppendFormat(CultureInfo.InvariantCulture,
            "<text x=\"{0}\" y=\"246\" font-size=\"11\" fill=\"#475569\">{1}</text>",
            left, Encode(0.0.ToString("P0", culture)));
        sb.AppendFormat(CultureInfo.InvariantCulture,
            "<text x=\"{0}\" y=\"246\" text-anchor=\"end\" font-size=\"11\" fill=\"#475569\">{1}</text>",
            right, Encode(1.0.ToString("P0", culture)));
        sb.AppendLine("</svg>");
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
