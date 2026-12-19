// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using Ahp.Core.Sensitivity;
using Ahp.Export.Charts;
using SkiaSharp;
using Xunit;

namespace Ahp.Export.Tests;

public sealed class ChartRendererTests
{
    [Fact]
    public void DrawCharts_RenderNonUniformBitmapsInLightAndDarkThemesWithMultilingualLabels()
    {
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();
        var idC = Guid.NewGuid();

        var bars = new List<(string Label, double Score)>
        {
            ("Alpha / Άλφα", 0.52),
            ("Beta / 選択", 0.31),
            ("Gamma / Выбор", 0.17),
        };

        var sensitivity = new SensitivityAnalysisResult(
            Guid.NewGuid(),
            "Cost / Κόστος",
            0.60,
            0.60,
            [
                new SensitivityPoint(0.0, new Dictionary<Guid, double> { [idA] = 0.2, [idB] = 0.5, [idC] = 0.3 }),
                new SensitivityPoint(0.5, new Dictionary<Guid, double> { [idA] = 0.5, [idB] = 0.3, [idC] = 0.2 }),
                new SensitivityPoint(1.0, new Dictionary<Guid, double> { [idA] = 0.8, [idB] = 0.1, [idC] = 0.1 }),
            ],
            [new RankReversalPoint(0.25, idA, idB, 0.35)]);

        var altNames = new Dictionary<Guid, string>
        {
            [idA] = "Alpha / Άλφα",
            [idB] = "Beta / 選択",
            [idC] = "Gamma / Выбор",
        };

        foreach (var theme in new[] { ChartTheme.Light, ChartTheme.Dark })
        {
            AssertDrawsContent(rect => canvas =>
                AhpChartRenderer.DrawPriorityBarChart(canvas, rect, bars, CultureInfo.GetCultureInfo("en"), theme, "Priorities"));

            AssertDrawsContent(rect => canvas =>
                AhpChartRenderer.DrawStackedContributionChart(
                    canvas,
                    rect,
                    ["Alpha", "Beta", "Gamma"],
                    ["Cost", "Quality"],
                    [[0.30, 0.22], [0.15, 0.16], [0.05, 0.12]],
                    CultureInfo.GetCultureInfo("el"),
                    theme,
                    "Contributions"));

            AssertDrawsContent(rect => canvas =>
                AhpChartRenderer.DrawSensitivityChart(
                    canvas,
                    rect,
                    sensitivity,
                    altNames,
                    CultureInfo.GetCultureInfo("ja"),
                    theme,
                    "Sensitivity",
                    activeWeightOverride: 0.4));
        }
    }

    private static void AssertDrawsContent(Func<SKRect, Action<SKCanvas>> drawFactory)
    {
        using var bitmap = new SKBitmap(800, 450);
        using var canvas = new SKCanvas(bitmap);
        var rect = new SKRect(0, 0, 800, 450);
        drawFactory(rect)(canvas);
        canvas.Flush();

        var firstPixel = bitmap.GetPixel(0, 0);
        var hasDifferentPixel = false;
        for (var y = 0; y < bitmap.Height && !hasDifferentPixel; y += 5)
        {
            for (var x = 0; x < bitmap.Width; x += 5)
            {
                if (bitmap.GetPixel(x, y) != firstPixel)
                {
                    hasDifferentPixel = true;
                    break;
                }
            }
        }

        Assert.True(hasDifferentPixel, "Expected chart renderer to draw visible non-uniform pixels.");
    }
}
