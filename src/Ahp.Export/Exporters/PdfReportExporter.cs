// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Export.Charts;
using Ahp.Export.Models;
using Ahp.Localization;
using SkiaSharp;

namespace Ahp.Export.Exporters;

/// <summary>
/// Exports a formatted, multilingual vector PDF report using SkiaSharp (<c>SKDocument.CreatePdf</c>)
/// with embedded Noto Sans typography, auto-paginating tables, and vector charts.
/// </summary>
public sealed class PdfReportExporter : IReportExporter
{
    private readonly ILocalizationService _localization;

    /// <summary>
    /// Initializes a new instance of the <see cref="PdfReportExporter"/> class.
    /// </summary>
    /// <param name="localization">Localization service supplying explicit-culture headings and labels.</param>
    public PdfReportExporter(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
    }

    /// <inheritdoc />
    public ExportFormat Format => ExportFormat.Pdf;

    /// <inheritdoc />
    public string FileExtension => ".pdf";

    /// <inheritdoc />
    public Task ExportAsync(
        AhpReportDocument document,
        Stream output,
        ExportOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(options);
        cancellationToken.ThrowIfCancellationRequested();

        var culture = options.Culture;
        using var pdf = SKDocument.CreatePdf(output)
            ?? throw new InvalidOperationException("SkiaSharp failed to initialize the PDF document stream.");

        var composer = new PdfDocumentComposer(pdf, document.FooterNotice);
        try
        {
            var title = string.IsNullOrWhiteSpace(document.Title)
                ? _localization.Get(StringKeys.AppTitle, culture)
                : document.Title;

            composer.DrawHeading(title, 1);

            if (!string.IsNullOrWhiteSpace(document.Goal))
            {
                composer.DrawParagraph($"{_localization.Get(StringKeys.GoalLabel, culture)}: {document.Goal}");
            }

            if (!string.IsNullOrWhiteSpace(document.Description))
            {
                composer.DrawParagraph(document.Description, muted: true);
            }

            var generated = _localization.Format(
                StringKeys.ReportGeneratedOnFormat,
                culture,
                document.GeneratedAtUtc.ToString("g", culture));
            var consistencyText = document.IsOverallConsistent
                ? _localization.Get(StringKeys.StatusConsistent, culture)
                : _localization.Get(StringKeys.StatusInconsistent, culture);
            composer.DrawParagraph(
                $"{generated}  |  {_localization.Get(StringKeys.ConsistencyRatioLabel, culture)}: " +
                $"{_localization.FormatNumber(document.MaxConsistencyRatio, culture)} ({consistencyText})",
                muted: true);

            // Section 1: Executive Summary
            composer.DrawHeading(_localization.Get(StringKeys.ReportSectionSummary, culture), 2);
            if (document.Alternatives.Count > 0)
            {
                var rankRows = document.Alternatives
                    .Select(a => (IReadOnlyList<string>)
                    [
                        a.Rank.ToString(culture),
                        a.Name,
                        _localization.FormatPercent(a.GlobalScore, culture),
                        _localization.FormatNumber(a.IdealizedScore, culture),
                    ])
                    .ToList();

                composer.DrawTable(
                    [
                        _localization.Get(StringKeys.RankColumn, culture),
                        _localization.Get(StringKeys.AlternativeColumn, culture),
                        _localization.Get(StringKeys.GlobalScoreColumn, culture),
                        _localization.Get(StringKeys.IdealizedScoreColumn, culture),
                    ],
                    rankRows,
                    [0.10f, 0.44f, 0.23f, 0.23f],
                    [true, false, true, true]);

                var barItems = document.Alternatives
                    .Select(static a => (a.Name, a.GlobalScore))
                    .ToList();
                var barHeight = Math.Clamp(72f + (barItems.Count * 28f), 140f, 280f);
                composer.DrawChart(barHeight, (canvas, rect) =>
                    AhpChartRenderer.DrawPriorityBarChart(
                        canvas,
                        rect,
                        barItems,
                        culture,
                        ChartTheme.Light,
                        _localization.Get(StringKeys.GlobalScoreColumn, culture)));

                if (document.LeafCriteria.Count > 0)
                {
                    var altNames = document.Alternatives.Select(static a => a.Name).ToList();
                    var leafNames = document.LeafCriteria.Select(static c => c.Name).ToList();
                    var contribMatrix = document.Alternatives
                        .Select(a => (IReadOnlyList<double>)document.LeafCriteria
                            .Select(l => a.LeafContributions.GetValueOrDefault(l.CriterionId))
                            .ToList())
                        .ToList();

                    var stackHeight = Math.Clamp(92f + (altNames.Count * 28f), 160f, 300f);
                    composer.DrawChart(stackHeight, (canvas, rect) =>
                        AhpChartRenderer.DrawStackedContributionChart(
                            canvas,
                            rect,
                            altNames,
                            leafNames,
                            contribMatrix,
                            culture,
                            ChartTheme.Light,
                            _localization.Get(StringKeys.CriteriaContributionsTitle, culture)));
                }
            }

            // Section 2: Hierarchy & Weights
            cancellationToken.ThrowIfCancellationRequested();
            composer.DrawHeading(_localization.Get(StringKeys.ReportSectionHierarchy, culture), 2);
            if (document.Criteria.Count > 0)
            {
                var critRows = document.Criteria
                    .Select(c =>
                    {
                        var indent = new string(' ', c.Depth * 3);
                        var crText = c.ConsistencyRatio.HasValue
                            ? _localization.FormatNumber(c.ConsistencyRatio.Value, culture)
                            : "—";
                        var statusText = c.IsConsistent.HasValue
                            ? _localization.Get(c.IsConsistent.Value ? StringKeys.StatusConsistent : StringKeys.StatusInconsistent, culture)
                            : "—";
                        return (IReadOnlyList<string>)
                        [
                            $"{indent}{c.Name}",
                            _localization.FormatPercent(c.LocalWeight, culture),
                            _localization.FormatPercent(c.GlobalWeight, culture),
                            crText,
                            statusText,
                        ];
                    })
                    .ToList();

                composer.DrawTable(
                    [
                        _localization.Get(StringKeys.CriterionColumn, culture),
                        _localization.Get(StringKeys.LocalWeightColumn, culture),
                        _localization.Get(StringKeys.GlobalWeightColumn, culture),
                        "CR",
                        _localization.Get(StringKeys.StatusConsistent, culture),
                    ],
                    critRows,
                    [0.36f, 0.16f, 0.16f, 0.14f, 0.18f],
                    [false, true, true, true, false]);
            }

            // Section 3: Pairwise Matrices & Diagnostics
            if (document.Matrices.Count > 0)
            {
                composer.DrawHeading(_localization.Get(StringKeys.ReportSectionMatrices, culture), 2);
                foreach (var section in document.Matrices)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    composer.DrawHeading(section.Title, 3);

                    var n = section.ItemLabels.Count;
                    var headers = new List<string>(n + 2) { string.Empty };
                    headers.AddRange(section.ItemLabels);
                    headers.Add(_localization.Get(StringKeys.LocalWeightColumn, culture));

                    var weights = new float[n + 2];
                    weights[0] = 1.6f;
                    var rightAlign = new bool[n + 2];
                    for (var c = 0; c < n; c++)
                    {
                        weights[c + 1] = 1f;
                        rightAlign[c + 1] = true;
                    }

                    weights[n + 1] = 1.15f;
                    rightAlign[n + 1] = true;

                    var rows = new List<IReadOnlyList<string>>(n);
                    for (var r = 0; r < n; r++)
                    {
                        var cells = new List<string>(n + 2) { section.ItemLabels[r] };
                        for (var c = 0; c < n; c++)
                        {
                            cells.Add(_localization.FormatNumber(section.Values[r, c], culture, 3));
                        }

                        cells.Add(_localization.FormatPercent(section.Result.Weights[r], culture));
                        rows.Add(cells);
                    }

                    composer.DrawTable(headers, rows, weights, rightAlign);

                    var status = _localization.Get(
                        section.Result.IsConsistent ? StringKeys.StatusConsistent : StringKeys.StatusInconsistent,
                        culture);
                    composer.DrawParagraph(
                        $"λmax = {_localization.FormatNumber(section.Result.LambdaMax, culture)}  |  " +
                        $"CI = {_localization.FormatNumber(section.Result.ConsistencyIndex, culture)}  |  " +
                        $"RI = {_localization.FormatNumber(section.Result.RandomIndex, culture, 2)}  |  " +
                        $"CR = {_localization.FormatNumber(section.Result.ConsistencyRatio, culture)} ({status})",
                        muted: true);

                    if (!section.Result.IsConsistent && section.Result.TopInconsistencies.Count > 0)
                    {
                        foreach (var suggestion in section.Result.TopInconsistencies.Take(3))
                        {
                            var line = _localization.Format(
                                StringKeys.InconsistencySuggestionFormat,
                                culture,
                                section.ItemLabels[suggestion.RowIndex],
                                section.ItemLabels[suggestion.ColumnIndex],
                                _localization.FormatNumber(suggestion.CurrentValue, culture, 2),
                                _localization.FormatNumber(suggestion.IdealConsistentValue, culture, 2),
                                _localization.FormatNumber(suggestion.DeviationRatio, culture, 2));
                            composer.DrawParagraph($"• {line}", muted: true);
                        }
                    }
                }
            }

            // Section 4: Group Evaluators
            if (document.Evaluators.Count > 1)
            {
                composer.DrawHeading(_localization.Get(StringKeys.ReportSectionGroup, culture), 2);
                composer.DrawParagraph(
                    $"{_localization.Get(StringKeys.GroupConsensusLabel, culture)}: {_localization.FormatPercent(document.GroupConsensusIndex, culture)}");

                var evalRows = document.Evaluators
                    .Select(e => (IReadOnlyList<string>)
                    [
                        e.Name,
                        string.IsNullOrWhiteSpace(e.RoleOrNote) ? "—" : e.RoleOrNote,
                        _localization.FormatPercent(e.NormalizedWeight, culture),
                        _localization.FormatNumber(e.MaxConsistencyRatio, culture),
                        _localization.Get(e.IsOverallConsistent ? StringKeys.StatusConsistent : StringKeys.StatusInconsistent, culture),
                    ])
                    .ToList();

                composer.DrawTable(
                    [
                        _localization.Get(StringKeys.EvaluatorNameLabel, culture),
                        _localization.Get(StringKeys.EvaluatorRoleLabel, culture),
                        _localization.Get(StringKeys.EvaluatorWeightLabel, culture),
                        "CR",
                        _localization.Get(StringKeys.StatusConsistent, culture),
                    ],
                    evalRows,
                    [0.24f, 0.24f, 0.16f, 0.16f, 0.20f],
                    [false, false, true, true, false]);
            }

            // Section 5: Sensitivity Analysis
            if (document.SensitivityAnalyses.Count > 0)
            {
                composer.DrawHeading(_localization.Get(StringKeys.ReportSectionSensitivity, culture), 2);
                var altNames = document.Alternatives.ToDictionary(static a => a.AlternativeId, static a => a.Name);

                foreach (var analysis in document.SensitivityAnalyses)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    composer.DrawChart(220f, (canvas, rect) =>
                        AhpChartRenderer.DrawSensitivityChart(
                            canvas,
                            rect,
                            analysis,
                            altNames,
                            culture,
                            ChartTheme.Light,
                            $"{_localization.Get(StringKeys.SensitivityTargetCriterionLabel, culture)}: {analysis.TargetCriterionName}"));

                    if (analysis.RankReversalPoints.Count == 0)
                    {
                        composer.DrawParagraph(_localization.Get(StringKeys.SensitivityNoCrossovers, culture), muted: true);
                    }
                    else
                    {
                        foreach (var rev in analysis.RankReversalPoints)
                        {
                            var line = _localization.Format(
                                StringKeys.SensitivityCrossoverFormat,
                                culture,
                                altNames.GetValueOrDefault(rev.AlternativeAId, rev.AlternativeAId.ToString("D")),
                                altNames.GetValueOrDefault(rev.AlternativeBId, rev.AlternativeBId.ToString("D")),
                                _localization.FormatPercent(rev.CriterionWeight, culture),
                                _localization.FormatPercent(rev.SharedScore, culture));
                            composer.DrawParagraph($"• {line}", muted: true);
                        }
                    }
                }
            }
        }
        finally
        {
            composer.Finish();
            pdf.Close();
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Minimal four-primitive PDF page layout composer (heading, paragraph, auto-paginating table, vector chart).
    /// </summary>
    private sealed class PdfDocumentComposer
    {
        private const float PageWidth = 595f;
        private const float PageHeight = 842f;
        private const float Margin = 42f;
        private const float FooterReserve = 28f;
        private const float ContentWidth = PageWidth - (2f * Margin);
        private const float ContentBottom = PageHeight - Margin - FooterReserve;

        private static readonly SKColor TextPrimary = new(15, 23, 42);
        private static readonly SKColor TextMuted = new(71, 85, 105);
        private static readonly SKColor Accent = new(37, 99, 235);
        private static readonly SKColor HeaderFill = new(241, 245, 249);
        private static readonly SKColor BorderColor = new(203, 213, 225);

        private readonly SKDocument _document;
        private readonly string _footerNotice;
        private SKCanvas? _canvas;
        private float _cursorY;
        private int _pageNumber;

        public PdfDocumentComposer(SKDocument document, string footerNotice)
        {
            _document = document;
            _footerNotice = footerNotice;
            StartNewPage();
        }

        public void DrawHeading(string text, int level)
        {
            var (fontSize, spaceBefore, spaceAfter) = level switch
            {
                1 => (18f, 0f, 10f),
                2 => (13f, 16f, 6f),
                _ => (10.5f, 11f, 4f),
            };

            EnsureSpace(spaceBefore + fontSize + spaceAfter + 12f);
            _cursorY += spaceBefore;

            var lines = MultilingualTypefaceResolver.WrapText(text, ContentWidth, fontSize, bold: true);
            foreach (var line in lines)
            {
                EnsureSpace(fontSize * 1.35f);
                MultilingualTypefaceResolver.DrawText(_canvas!, line, Margin, _cursorY + fontSize, fontSize, true, level == 1 ? Accent : TextPrimary);
                _cursorY += fontSize * 1.3f;
            }

            if (level <= 2)
            {
                using var rulePaint = new SKPaint { Color = level == 1 ? Accent : BorderColor, StrokeWidth = level == 1 ? 1.5f : 0.75f };
                _canvas!.DrawLine(Margin, _cursorY + 2f, Margin + ContentWidth, _cursorY + 2f, rulePaint);
                _cursorY += 4f;
            }

            _cursorY += spaceAfter;
        }

        public void DrawParagraph(string text, bool muted = false)
        {
            const float fontSize = 9.5f;
            const float lineHeight = 13.5f;
            var color = muted ? TextMuted : TextPrimary;
            var lines = MultilingualTypefaceResolver.WrapText(text, ContentWidth, fontSize, bold: false);

            foreach (var line in lines)
            {
                EnsureSpace(lineHeight);
                MultilingualTypefaceResolver.DrawText(_canvas!, line, Margin, _cursorY + fontSize, fontSize, false, color);
                _cursorY += lineHeight;
            }

            _cursorY += 4f;
        }

        public void DrawTable(
            IReadOnlyList<string> headers,
            IReadOnlyList<IReadOnlyList<string>> rows,
            float[] columnWeights,
            bool[]? rightAlign = null)
        {
            var colCount = headers.Count;
            var weightSum = columnWeights.Sum();
            var colWidths = columnWeights.Select(w => ContentWidth * (w / weightSum)).ToArray();

            const float fontSize = 8.2f;
            const float lineHeight = 11f;
            const float cellPadX = 5f;
            const float cellPadY = 4f;

            void RenderHeader()
            {
                var headerHeight = ComputeRowHeight(headers, colWidths, fontSize, lineHeight, cellPadX, cellPadY, bold: true);
                EnsureSpace(headerHeight + 4f);
                DrawRow(headers, colWidths, headerHeight, fontSize, lineHeight, cellPadX, cellPadY, bold: true, HeaderFill, rightAlign);
            }

            RenderHeader();

            for (var r = 0; r < rows.Count; r++)
            {
                var row = rows[r];
                var rowHeight = ComputeRowHeight(row, colWidths, fontSize, lineHeight, cellPadX, cellPadY, bold: false);
                if (_cursorY + rowHeight > ContentBottom)
                {
                    StartNewPage();
                    RenderHeader();
                }

                var fill = r % 2 == 1 ? new SKColor(248, 250, 252) : SKColors.White;
                DrawRow(row, colWidths, rowHeight, fontSize, lineHeight, cellPadX, cellPadY, bold: false, fill, rightAlign);
            }

            _cursorY += 8f;
        }

        public void DrawChart(float height, Action<SKCanvas, SKRect> renderChart)
        {
            EnsureSpace(height + 8f);
            var rect = new SKRect(Margin, _cursorY, Margin + ContentWidth, _cursorY + height);
            using var borderPaint = new SKPaint { Color = BorderColor, StrokeWidth = 0.6f, Style = SKPaintStyle.Stroke };
            renderChart(_canvas!, rect);
            _canvas!.DrawRect(rect, borderPaint);
            _cursorY += height + 10f;
        }

        public void Finish()
        {
            if (_canvas is not null)
            {
                DrawFooter();
                _document.EndPage();
                _canvas.Dispose();
                _canvas = null;
            }
        }

        private void EnsureSpace(float requiredHeight)
        {
            if (_cursorY + requiredHeight > ContentBottom)
            {
                StartNewPage();
            }
        }

        private void StartNewPage()
        {
            if (_canvas is not null)
            {
                DrawFooter();
                _document.EndPage();
                _canvas.Dispose();
            }

            _pageNumber++;
            _canvas = _document.BeginPage(PageWidth, PageHeight);
            _cursorY = Margin;
        }

        private void DrawFooter()
        {
            var footerY = PageHeight - Margin + 8f;
            using var rulePaint = new SKPaint { Color = BorderColor, StrokeWidth = 0.5f };
            _canvas!.DrawLine(Margin, footerY - 12f, Margin + ContentWidth, footerY - 12f, rulePaint);
            MultilingualTypefaceResolver.DrawText(_canvas, _footerNotice, Margin, footerY, 7.2f, false, TextMuted);
            MultilingualTypefaceResolver.DrawText(_canvas, _pageNumber.ToString(System.Globalization.CultureInfo.InvariantCulture), Margin + ContentWidth, footerY, 7.5f, false, TextMuted, SKTextAlign.Right);
        }

        private static float ComputeRowHeight(
            IReadOnlyList<string> cells,
            float[] colWidths,
            float fontSize,
            float lineHeight,
            float padX,
            float padY,
            bool bold)
        {
            var maxLines = 1;
            for (var c = 0; c < cells.Count; c++)
            {
                var lines = MultilingualTypefaceResolver.WrapText(cells[c], Math.Max(10f, colWidths[c] - (2f * padX)), fontSize, bold);
                if (lines.Count > maxLines)
                {
                    maxLines = lines.Count;
                }
            }

            return (maxLines * lineHeight) + (2f * padY);
        }

        private void DrawRow(
            IReadOnlyList<string> cells,
            float[] colWidths,
            float rowHeight,
            float fontSize,
            float lineHeight,
            float padX,
            float padY,
            bool bold,
            SKColor fillColor,
            bool[]? rightAlign)
        {
            using var fillPaint = new SKPaint { Color = fillColor, Style = SKPaintStyle.Fill };
            using var borderPaint = new SKPaint { Color = BorderColor, StrokeWidth = 0.5f, Style = SKPaintStyle.Stroke };

            var x = Margin;
            for (var c = 0; c < cells.Count; c++)
            {
                var w = colWidths[c];
                var cellRect = new SKRect(x, _cursorY, x + w, _cursorY + rowHeight);
                _canvas!.DrawRect(cellRect, fillPaint);
                _canvas.DrawRect(cellRect, borderPaint);

                var lines = MultilingualTypefaceResolver.WrapText(cells[c], Math.Max(10f, w - (2f * padX)), fontSize, bold);
                var alignRight = rightAlign is not null && c < rightAlign.Length && rightAlign[c];
                var lineY = _cursorY + padY + fontSize;
                foreach (var line in lines)
                {
                    var textX = alignRight ? x + w - padX : x + padX;
                    var align = alignRight ? SKTextAlign.Right : SKTextAlign.Left;
                    MultilingualTypefaceResolver.DrawText(_canvas, line, textX, lineY, fontSize, bold, TextPrimary, align);
                    lineY += lineHeight;
                }

                x += w;
            }

            _cursorY += rowHeight;
        }
    }
}
