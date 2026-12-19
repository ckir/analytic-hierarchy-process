// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using SkiaSharp;

namespace Ahp.Export.Charts;

/// <summary>
/// Color theme definition shared by SkiaSharp vector charts rendered in PDF reports and Avalonia desktop views.
/// </summary>
/// <param name="Background">Outer chart background fill color.</param>
/// <param name="Surface">Inner plot surface fill color.</param>
/// <param name="TextPrimary">Primary label and title color.</param>
/// <param name="TextSecondary">Muted axis tick and subtitle color.</param>
/// <param name="GridLine">Subtle background gridline color.</param>
/// <param name="AxisLine">Axis baseline color.</param>
/// <param name="Accent">Primary accent color used for single-series bars and active indicators.</param>
public sealed record ChartTheme(
    SKColor Background,
    SKColor Surface,
    SKColor TextPrimary,
    SKColor TextSecondary,
    SKColor GridLine,
    SKColor AxisLine,
    SKColor Accent)
{
    /// <summary>
    /// Light theme preset optimized for white PDF pages and light desktop UI surfaces.
    /// </summary>
    public static ChartTheme Light { get; } = new(
        Background: SKColors.White,
        Surface: new SKColor(248, 250, 252),
        TextPrimary: new SKColor(15, 23, 42),
        TextSecondary: new SKColor(71, 85, 105),
        GridLine: new SKColor(226, 232, 240),
        AxisLine: new SKColor(148, 163, 184),
        Accent: new SKColor(37, 99, 235));

    /// <summary>
    /// Dark theme preset optimized for dark desktop UI surfaces.
    /// </summary>
    public static ChartTheme Dark { get; } = new(
        Background: new SKColor(24, 28, 36),
        Surface: new SKColor(32, 37, 48),
        TextPrimary: new SKColor(241, 245, 249),
        TextSecondary: new SKColor(148, 163, 184),
        GridLine: new SKColor(51, 65, 85),
        AxisLine: new SKColor(100, 116, 139),
        Accent: new SKColor(96, 165, 250));

    /// <summary>
    /// Colorblind-friendly categorical palette used for multi-series charts (stacked bars and sensitivity curves).
    /// </summary>
    public static IReadOnlyList<SKColor> SeriesPalette { get; } =
    [
        new SKColor(37, 99, 235),   // Blue
        new SKColor(234, 88, 12),   // Orange
        new SKColor(5, 150, 105),   // Emerald
        new SKColor(124, 58, 237),  // Violet
        new SKColor(220, 38, 38),   // Red
        new SKColor(8, 145, 178),   // Cyan
        new SKColor(202, 138, 4),   // Amber
        new SKColor(219, 39, 119),  // Rose
        new SKColor(79, 70, 229),   // Indigo
        new SKColor(101, 163, 13),  // Lime
    ];
}
