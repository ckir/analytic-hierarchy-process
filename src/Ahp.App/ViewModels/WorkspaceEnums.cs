// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.App.ViewModels;

/// <summary>
/// Identifies the active section displayed in the main AHP workbench shell.
/// </summary>
public enum WorkspaceSection
{
    /// <summary>Goal, criteria/sub-criteria hierarchy, alternatives, and evaluation mode settings.</summary>
    Hierarchy,

    /// <summary>Group decision-making evaluators, aggregation method, consensus, and package import/export.</summary>
    Evaluators,

    /// <summary>Pairwise comparison sliders/matrix, consistency diagnostics, and Ratings assignment grid.</summary>
    Comparisons,

    /// <summary>Ranked alternatives, criteria weights breakdown, and priority/contribution vector charts.</summary>
    Results,

    /// <summary>Interactive one-way weight sensitivity analysis and exact rank-reversal crossovers.</summary>
    Sensitivity,
}

/// <summary>
/// Selects the visual theme variant applied across the Avalonia UI and embedded SkiaSharp charts.
/// </summary>
public enum AppThemeMode
{
    /// <summary>Follow the operating system light/dark preference.</summary>
    System,

    /// <summary>Always render in light mode.</summary>
    Light,

    /// <summary>Always render in dark mode.</summary>
    Dark,
}
