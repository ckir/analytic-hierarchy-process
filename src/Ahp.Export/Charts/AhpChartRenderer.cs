// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using Ahp.Core.Sensitivity;
using SkiaSharp;

namespace Ahp.Export.Charts;

/// <summary>
/// Shared SkiaSharp vector chart renderer used by both PDF report exports and Avalonia desktop views.
/// </summary>
public static class AhpChartRenderer
{
    /// <summary>
    /// Draws a horizontal bar chart displaying normalized alternative or criterion priority scores.
    /// </summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="bounds">Bounding rectangle reserved for the chart.</param>
    /// <param name="items">Ordered label/score pairs to render.</param>
    /// <param name="culture">Culture used to format percentage labels.</param>
    /// <param name="theme">Color theme preset.</param>
    /// <param name="title">Optional chart heading.</param>
    public static void DrawPriorityBarChart(
        SKCanvas canvas,
        SKRect bounds,
        IReadOnlyList<(string Label, double Score)> items,
        CultureInfo culture,
        ChartTheme theme,
        string? title = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(culture);
        ArgumentNullException.ThrowIfNull(theme);

        using var bgPaint = new SKPaint { Color = theme.Background, Style = SKPaintStyle.Fill };
        canvas.DrawRect(bounds, bgPaint);

        var top = bounds.Top + 12f;
        if (!string.IsNullOrWhiteSpace(title))
        {
            MultilingualTypefaceResolver.DrawText(canvas, title, bounds.Left + 12f, top + 12f, 11.5f, true, theme.TextPrimary);
            top += 26f;
        }

        if (items.Count == 0)
        {
            return;
        }

        var maxScore = Math.Max(0.01, items.Max(static x => x.Score));
        var labelAreaWidth = Math.Min(bounds.Width * 0.34f, 160f);
        var valueAreaWidth = 56f;
        var plotLeft = bounds.Left + labelAreaWidth + 16f;
        var plotRight = bounds.Right - valueAreaWidth - 16f;
        var plotWidth = Math.Max(40f, plotRight - plotLeft);
        var plotBottom = bounds.Bottom - 20f;
        var rowHeight = Math.Max(18f, (plotBottom - top) / items.Count);
        var barHeight = Math.Min(22f, rowHeight * 0.62f);

        using var gridPaint = new SKPaint { Color = theme.GridLine, StrokeWidth = 1f, IsAntialias = true };
        using var axisPaint = new SKPaint { Color = theme.AxisLine, StrokeWidth = 1f, IsAntialias = true };

        for (var tick = 0; tick <= 4; tick++)
        {
            var fraction = tick / 4f;
            var gx = plotLeft + (fraction * plotWidth);
            canvas.DrawLine(gx, top, gx, plotBottom, tick == 0 ? axisPaint : gridPaint);
            var tickLabel = (maxScore * fraction).ToString("P0", culture);
            MultilingualTypefaceResolver.DrawText(canvas, tickLabel, gx, plotBottom + 13f, 8.5f, false, theme.TextSecondary, SKTextAlign.Center);
        }

        for (var i = 0; i < items.Count; i++)
        {
            var (label, score) = items[i];
            var centerY = top + (i * rowHeight) + (rowHeight / 2f);
            var barTop = centerY - (barHeight / 2f);
            var barWidth = (float)(Math.Clamp(score / maxScore, 0.0, 1.0) * plotWidth);

            var displayLabel = TruncateToWidth(label, labelAreaWidth - 6f, 9.5f, false);
            MultilingualTypefaceResolver.DrawText(canvas, displayLabel, plotLeft - 8f, centerY + 3.5f, 9.5f, false, theme.TextPrimary, SKTextAlign.Right);

            var color = ChartTheme.SeriesPalette[i % ChartTheme.SeriesPalette.Count];
            using var barPaint = new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Fill };
            canvas.DrawRoundRect(new SKRect(plotLeft, barTop, plotLeft + Math.Max(1.5f, barWidth), barTop + barHeight), 3f, 3f, barPaint);

            var scoreText = score.ToString("P1", culture);
            MultilingualTypefaceResolver.DrawText(canvas, scoreText, plotLeft + barWidth + 6f, centerY + 3.5f, 9f, true, theme.TextPrimary);
        }
    }

    /// <summary>
    /// Draws a horizontal stacked bar chart showing each leaf criterion's contribution to each alternative's global score.
    /// </summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="bounds">Bounding rectangle reserved for the chart.</param>
    /// <param name="alternativeNames">Display names for each alternative row.</param>
    /// <param name="leafCriterionNames">Display names for each stacked leaf criterion segment.</param>
    /// <param name="contributionsByAlternative">Matrix of leaf contributions indexed by <c>[altIndex][leafIndex]</c>.</param>
    /// <param name="culture">Culture used to format numeric labels.</param>
    /// <param name="theme">Color theme preset.</param>
    /// <param name="title">Optional chart heading.</param>
    public static void DrawStackedContributionChart(
        SKCanvas canvas,
        SKRect bounds,
        IReadOnlyList<string> alternativeNames,
        IReadOnlyList<string> leafCriterionNames,
        IReadOnlyList<IReadOnlyList<double>> contributionsByAlternative,
        CultureInfo culture,
        ChartTheme theme,
        string? title = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(alternativeNames);
        ArgumentNullException.ThrowIfNull(leafCriterionNames);
        ArgumentNullException.ThrowIfNull(contributionsByAlternative);
        ArgumentNullException.ThrowIfNull(culture);
        ArgumentNullException.ThrowIfNull(theme);

        using var bgPaint = new SKPaint { Color = theme.Background, Style = SKPaintStyle.Fill };
        canvas.DrawRect(bounds, bgPaint);

        var top = bounds.Top + 12f;
        if (!string.IsNullOrWhiteSpace(title))
        {
            MultilingualTypefaceResolver.DrawText(canvas, title, bounds.Left + 12f, top + 12f, 11.5f, true, theme.TextPrimary);
            top += 24f;
        }

        if (alternativeNames.Count == 0 || leafCriterionNames.Count == 0)
        {
            return;
        }

        var legendHeight = DrawLegend(canvas, bounds.Left + 12f, top, bounds.Width - 24f, leafCriterionNames, theme);
        top += legendHeight + 8f;

        var maxTotal = Math.Max(0.01, contributionsByAlternative.Max(static row => row.Sum()));
        var labelAreaWidth = Math.Min(bounds.Width * 0.30f, 145f);
        var plotLeft = bounds.Left + labelAreaWidth + 16f;
        var plotRight = bounds.Right - 58f;
        var plotWidth = Math.Max(40f, plotRight - plotLeft);
        var plotBottom = bounds.Bottom - 20f;
        var rowHeight = Math.Max(18f, (plotBottom - top) / alternativeNames.Count);
        var barHeight = Math.Min(22f, rowHeight * 0.62f);

        using var gridPaint = new SKPaint { Color = theme.GridLine, StrokeWidth = 1f, IsAntialias = true };
        using var axisPaint = new SKPaint { Color = theme.AxisLine, StrokeWidth = 1f, IsAntialias = true };

        for (var tick = 0; tick <= 4; tick++)
        {
            var fraction = tick / 4f;
            var gx = plotLeft + (fraction * plotWidth);
            canvas.DrawLine(gx, top, gx, plotBottom, tick == 0 ? axisPaint : gridPaint);
            var tickLabel = (maxTotal * fraction).ToString("P0", culture);
            MultilingualTypefaceResolver.DrawText(canvas, tickLabel, gx, plotBottom + 13f, 8.5f, false, theme.TextSecondary, SKTextAlign.Center);
        }

        for (var a = 0; a < alternativeNames.Count; a++)
        {
            var centerY = top + (a * rowHeight) + (rowHeight / 2f);
            var barTop = centerY - (barHeight / 2f);
            var displayLabel = TruncateToWidth(alternativeNames[a], labelAreaWidth - 6f, 9.5f, false);
            MultilingualTypefaceResolver.DrawText(canvas, displayLabel, plotLeft - 8f, centerY + 3.5f, 9.5f, false, theme.TextPrimary, SKTextAlign.Right);

            var row = contributionsByAlternative[a];
            var cursorX = plotLeft;
            var total = 0.0;

            for (var c = 0; c < row.Count && c < leafCriterionNames.Count; c++)
            {
                var value = Math.Max(0.0, row[c]);
                total += value;
                var segWidth = (float)((value / maxTotal) * plotWidth);
                if (segWidth <= 0.2f)
                {
                    continue;
                }

                var color = ChartTheme.SeriesPalette[c % ChartTheme.SeriesPalette.Count];
                using var segPaint = new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Fill };
                canvas.DrawRect(new SKRect(cursorX, barTop, cursorX + segWidth, barTop + barHeight), segPaint);
                cursorX += segWidth;
            }

            MultilingualTypefaceResolver.DrawText(canvas, total.ToString("P1", culture), cursorX + 6f, centerY + 3.5f, 9f, true, theme.TextPrimary);
        }
    }

    /// <summary>
    /// Draws a one-way sensitivity line chart showing normalized alternative score curves across criterion weight <c>[0, 1]</c>,
    /// including baseline indicator, optional interactive weight indicator, and rank-reversal crossover markers.
    /// </summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="bounds">Bounding rectangle reserved for the chart.</param>
    /// <param name="sensitivity">Sensitivity sweep result produced by <c>Ahp.Core</c>.</param>
    /// <param name="alternativeNames">Display names keyed by alternative ID.</param>
    /// <param name="culture">Culture used to format axis percentage ticks.</param>
    /// <param name="theme">Color theme preset.</param>
    /// <param name="title">Optional chart heading.</param>
    /// <param name="activeWeightOverride">Optional interactive slider weight drawn as a highlighted vertical line.</param>
    public static void DrawSensitivityChart(
        SKCanvas canvas,
        SKRect bounds,
        SensitivityAnalysisResult sensitivity,
        IReadOnlyDictionary<Guid, string> alternativeNames,
        CultureInfo culture,
        ChartTheme theme,
        string? title = null,
        double? activeWeightOverride = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(sensitivity);
        ArgumentNullException.ThrowIfNull(alternativeNames);
        ArgumentNullException.ThrowIfNull(culture);
        ArgumentNullException.ThrowIfNull(theme);

        using var bgPaint = new SKPaint { Color = theme.Background, Style = SKPaintStyle.Fill };
        canvas.DrawRect(bounds, bgPaint);

        var top = bounds.Top + 12f;
        if (!string.IsNullOrWhiteSpace(title))
        {
            MultilingualTypefaceResolver.DrawText(canvas, title, bounds.Left + 12f, top + 12f, 11.5f, true, theme.TextPrimary);
            top += 24f;
        }

        if (sensitivity.CurvePoints.Count < 2)
        {
            return;
        }

        var altIds = sensitivity.CurvePoints[0].AlternativeScores.Keys.ToList();
        var altLabels = altIds.Select(id => alternativeNames.GetValueOrDefault(id, id.ToString("D"))).ToList();
        var legendHeight = DrawLegend(canvas, bounds.Left + 12f, top, bounds.Width - 24f, altLabels, theme);
        top += legendHeight + 10f;

        var plotLeft = bounds.Left + 46f;
        var plotRight = bounds.Right - 18f;
        var plotBottom = bounds.Bottom - 26f;
        var plotWidth = Math.Max(40f, plotRight - plotLeft);
        var plotHeight = Math.Max(40f, plotBottom - top);

        using var surfacePaint = new SKPaint { Color = theme.Surface, Style = SKPaintStyle.Fill };
        canvas.DrawRect(new SKRect(plotLeft, top, plotRight, plotBottom), surfacePaint);

        using var gridPaint = new SKPaint { Color = theme.GridLine, StrokeWidth = 1f, IsAntialias = true };
        using var axisPaint = new SKPaint { Color = theme.AxisLine, StrokeWidth = 1.1f, IsAntialias = true };

        for (var i = 0; i <= 4; i++)
        {
            var frac = i / 4f;
            var gx = plotLeft + (frac * plotWidth);
            var gy = plotBottom - (frac * plotHeight);

            canvas.DrawLine(gx, top, gx, plotBottom, i == 0 ? axisPaint : gridPaint);
            canvas.DrawLine(plotLeft, gy, plotRight, gy, i == 0 ? axisPaint : gridPaint);

            var pct = frac.ToString("P0", culture);
            MultilingualTypefaceResolver.DrawText(canvas, pct, gx, plotBottom + 14f, 8.5f, false, theme.TextSecondary, SKTextAlign.Center);
            MultilingualTypefaceResolver.DrawText(canvas, pct, plotLeft - 6f, gy + 3f, 8.5f, false, theme.TextSecondary, SKTextAlign.Right);
        }

        // Baseline vertical dashed line
        var baseX = plotLeft + ((float)Math.Clamp(sensitivity.BaselineLocalWeight, 0.0, 1.0) * plotWidth);
        using (var dashPaint = new SKPaint
        {
            Color = theme.TextSecondary,
            StrokeWidth = 1.2f,
            IsAntialias = true,
            PathEffect = SKPathEffect.CreateDash([4f, 4f], 0f),
        })
        {
            canvas.DrawLine(baseX, top, baseX, plotBottom, dashPaint);
        }

        // Optional interactive slider vertical highlight line
        if (activeWeightOverride.HasValue)
        {
            var activeX = plotLeft + ((float)Math.Clamp(activeWeightOverride.Value, 0.0, 1.0) * plotWidth);
            using var activePaint = new SKPaint { Color = theme.Accent, StrokeWidth = 1.8f, IsAntialias = true };
            canvas.DrawLine(activeX, top, activeX, plotBottom, activePaint);
        }

        // Plot one curve per alternative
        for (var a = 0; a < altIds.Count; a++)
        {
            var altId = altIds[a];
            var color = ChartTheme.SeriesPalette[a % ChartTheme.SeriesPalette.Count];
            using var path = new SKPath();

            for (var p = 0; p < sensitivity.CurvePoints.Count; p++)
            {
                var pt = sensitivity.CurvePoints[p];
                var px = plotLeft + ((float)Math.Clamp(pt.CriterionWeight, 0.0, 1.0) * plotWidth);
                var score = pt.AlternativeScores.GetValueOrDefault(altId);
                var py = plotBottom - ((float)Math.Clamp(score, 0.0, 1.0) * plotHeight);

                if (p == 0)
                {
                    path.MoveTo(px, py);
                }
                else
                {
                    path.LineTo(px, py);
                }
            }

            using var linePaint = new SKPaint
            {
                Color = color,
                StrokeWidth = 2.0f,
                Style = SKPaintStyle.Stroke,
                IsAntialias = true,
            };
            canvas.DrawPath(path, linePaint);
        }

        // Rank-reversal crossover markers
        using var markerFill = new SKPaint { Color = theme.Background, Style = SKPaintStyle.Fill, IsAntialias = true };
        using var markerStroke = new SKPaint { Color = theme.TextPrimary, StrokeWidth = 1.6f, Style = SKPaintStyle.Stroke, IsAntialias = true };

        foreach (var rev in sensitivity.RankReversalPoints)
        {
            var cx = plotLeft + ((float)Math.Clamp(rev.CriterionWeight, 0.0, 1.0) * plotWidth);
            var cy = plotBottom - ((float)Math.Clamp(rev.SharedScore, 0.0, 1.0) * plotHeight);
            canvas.DrawCircle(cx, cy, 4f, markerFill);
            canvas.DrawCircle(cx, cy, 4f, markerStroke);
        }
    }

    private static float DrawLegend(
        SKCanvas canvas,
        float startX,
        float startY,
        float maxWidth,
        IReadOnlyList<string> labels,
        ChartTheme theme)
    {
        var x = startX;
        var y = startY + 9f;
        var rowHeight = 14f;
        var rows = 1;

        for (var i = 0; i < labels.Count; i++)
        {
            var text = TruncateToWidth(labels[i], 130f, 8.5f, false);
            var itemWidth = 14f + MultilingualTypefaceResolver.MeasureWidth(text, 8.5f, false) + 12f;

            if (x > startX && x + itemWidth > startX + maxWidth)
            {
                x = startX;
                y += rowHeight;
                rows++;
            }

            var color = ChartTheme.SeriesPalette[i % ChartTheme.SeriesPalette.Count];
            using var swatchPaint = new SKPaint { Color = color, Style = SKPaintStyle.Fill, IsAntialias = true };
            canvas.DrawRoundRect(new SKRect(x, y - 7f, x + 9f, y + 1f), 2f, 2f, swatchPaint);
            MultilingualTypefaceResolver.DrawText(canvas, text, x + 13f, y, 8.5f, false, theme.TextSecondary);
            x += itemWidth;
        }

        return rows * rowHeight;
    }

    private static string TruncateToWidth(string text, float maxWidth, float fontSize, bool bold)
    {
        if (MultilingualTypefaceResolver.MeasureWidth(text, fontSize, bold) <= maxWidth)
        {
            return text;
        }

        const string ellipsis = "…";
        var length = text.Length;
        while (length > 1 && MultilingualTypefaceResolver.MeasureWidth(text[..length] + ellipsis, fontSize, bold) > maxWidth)
        {
            length--;
        }

        return text[..Math.Max(1, length)] + ellipsis;
    }
}
