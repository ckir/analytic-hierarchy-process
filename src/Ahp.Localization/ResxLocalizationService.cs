// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using System.Resources;

namespace Ahp.Localization;

/// <summary>
/// <see cref="ResourceManager"/>-backed implementation of <see cref="ILocalizationService"/> providing
/// explicit-culture string lookups across all 15 supported languages with English fallback.
/// </summary>
public sealed class ResxLocalizationService : ILocalizationService
{
    private const string BaseResourceName = "Ahp.Localization.Resources.Strings";
    private readonly ResourceManager _resourceManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="ResxLocalizationService"/> class.
    /// </summary>
    public ResxLocalizationService()
    {
        _resourceManager = new ResourceManager(BaseResourceName, typeof(ResxLocalizationService).Assembly);
    }

    /// <summary>
    /// Gets the underlying <see cref="ResourceManager"/> used for satellite resource resolution.
    /// </summary>
    internal ResourceManager ResourceManager => _resourceManager;

    /// <inheritdoc />
    public string Get(string key, CultureInfo culture)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(culture);

        var value = _resourceManager.GetString(key, culture);
        return !string.IsNullOrEmpty(value) ? value : key;
    }

    /// <inheritdoc />
    public string Format(string key, CultureInfo culture, params object[] args)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(culture);
        ArgumentNullException.ThrowIfNull(args);

        var template = Get(key, culture);
        return string.Format(culture, template, args);
    }

    /// <inheritdoc />
    public string FormatNumber(double value, CultureInfo culture, int decimals = 4)
    {
        ArgumentNullException.ThrowIfNull(culture);

        if (decimals < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(decimals), decimals, "Decimal precision must be non-negative.");
        }

        return value.ToString($"F{decimals}", culture);
    }

    /// <inheritdoc />
    public string FormatPercent(double value, CultureInfo culture, int decimals = 2)
    {
        ArgumentNullException.ThrowIfNull(culture);

        if (decimals < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(decimals), decimals, "Decimal precision must be non-negative.");
        }

        return value.ToString($"P{decimals}", culture);
    }

    /// <inheritdoc />
    public string GetSaatyScaleLabel(int intensity, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        var key = intensity switch
        {
            1 => StringKeys.SaatyScale1,
            2 => StringKeys.SaatyScale2,
            3 => StringKeys.SaatyScale3,
            4 => StringKeys.SaatyScale4,
            5 => StringKeys.SaatyScale5,
            6 => StringKeys.SaatyScale6,
            7 => StringKeys.SaatyScale7,
            8 => StringKeys.SaatyScale8,
            9 => StringKeys.SaatyScale9,
            _ => throw new ArgumentOutOfRangeException(nameof(intensity), intensity, "Saaty scale intensity must be between 1 and 9."),
        };

        return Get(key, culture);
    }
}
