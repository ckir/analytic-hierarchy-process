// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;

namespace Ahp.Localization;

/// <summary>
/// Provides explicit-culture lookup and formatting for localized strings, numbers, and Saaty scale labels
/// independent of the current thread UI culture.
/// </summary>
public interface ILocalizationService
{
    /// <summary>
    /// Gets the localized string for the specified resource key and culture.
    /// </summary>
    /// <param name="key">Strongly typed localization resource key.</param>
    /// <param name="culture">Target culture for translation lookup.</param>
    /// <returns>The localized string, falling back to English when unavailable.</returns>
    string Get(string key, CultureInfo culture);

    /// <summary>
    /// Gets and formats a localized string template using the specified culture and format arguments.
    /// </summary>
    /// <param name="key">Strongly typed localization resource key.</param>
    /// <param name="culture">Target culture for translation lookup and argument formatting.</param>
    /// <param name="args">Arguments substituted into the localized format template.</param>
    /// <returns>The formatted localized string.</returns>
    string Format(string key, CultureInfo culture, params object[] args);

    /// <summary>
    /// Formats a floating-point number using the specified culture and decimal precision.
    /// </summary>
    /// <param name="value">Numeric value to format.</param>
    /// <param name="culture">Culture supplying decimal and grouping separators.</param>
    /// <param name="decimals">Number of fractional digits (defaults to 4).</param>
    /// <returns>The culture-formatted numeric string.</returns>
    string FormatNumber(double value, CultureInfo culture, int decimals = 4);

    /// <summary>
    /// Formats a fractional ratio (<c>0.0..1.0</c>) as a percentage string using the specified culture.
    /// </summary>
    /// <param name="value">Ratio value where <c>1.0</c> equals 100%.</param>
    /// <param name="culture">Culture supplying decimal separator and percent formatting pattern.</param>
    /// <param name="decimals">Number of fractional digits (defaults to 2).</param>
    /// <returns>The culture-formatted percentage string.</returns>
    string FormatPercent(double value, CultureInfo culture, int decimals = 2);

    /// <summary>
    /// Returns the localized verbal description for an integer intensity on Thomas Saaty's 1–9 fundamental scale.
    /// </summary>
    /// <param name="intensity">Saaty intensity value from 1 to 9 inclusive.</param>
    /// <param name="culture">Target culture for the verbal label.</param>
    /// <returns>The localized verbal intensity label.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="intensity"/> is outside <c>[1, 9]</c>.</exception>
    string GetSaatyScaleLabel(int intensity, CultureInfo culture);
}
