// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;

namespace Ahp.Localization;

/// <summary>
/// Defines the 15 languages supported by the AHP application and report exporters.
/// </summary>
public static class SupportedCultures
{
    /// <summary>
    /// Default base and fallback BCP-47 culture code.
    /// </summary>
    public const string DefaultCultureCode = "en";

    private static readonly Dictionary<string, string> NativeDisplayNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = "English (en)",
        ["cs"] = "Čeština (cs)",
        ["de"] = "Deutsch (de)",
        ["es"] = "Español (es)",
        ["fr"] = "Français (fr)",
        ["it"] = "Italiano (it)",
        ["ja"] = "日本語 (ja)",
        ["ko"] = "한국어 (ko)",
        ["pl"] = "Polski (pl)",
        ["pt-BR"] = "Português - Brasil (pt-BR)",
        ["ru"] = "Русский (ru)",
        ["tr"] = "Türkçe (tr)",
        ["zh-Hans"] = "简体中文 (zh-Hans)",
        ["zh-Hant"] = "繁體中文 (zh-Hant)",
        ["el"] = "Ελληνικά (el)",
    };

    /// <summary>
    /// Ordered list of all supported BCP-47 culture codes (English base plus 14 additional locales).
    /// </summary>
    public static IReadOnlyList<string> Codes { get; } =
    [
        "en",
        "cs",
        "de",
        "es",
        "fr",
        "it",
        "ja",
        "ko",
        "pl",
        "pt-BR",
        "ru",
        "tr",
        "zh-Hans",
        "zh-Hant",
        "el",
    ];

    /// <summary>
    /// Resolves all supported culture codes into read-only <see cref="CultureInfo"/> instances.
    /// </summary>
    /// <returns>An ordered read-only list of <see cref="CultureInfo"/> instances matching <see cref="Codes"/>.</returns>
    public static IReadOnlyList<CultureInfo> GetCultureInfos()
    {
        var cultures = new CultureInfo[Codes.Count];
        for (var i = 0; i < Codes.Count; i++)
        {
            cultures[i] = CultureInfo.GetCultureInfo(Codes[i]);
        }

        return cultures;
    }

    /// <summary>
    /// Returns the human-readable native display name paired with the BCP-47 code for a supported culture.
    /// </summary>
    /// <param name="code">BCP-47 culture code.</param>
    /// <returns>Native display name (for example, <c>Ελληνικά (el)</c>), or the culture's system native name if unrecognized.</returns>
    public static string GetDisplayName(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        if (NativeDisplayNames.TryGetValue(code, out var displayName))
        {
            return displayName;
        }

        var culture = CultureInfo.GetCultureInfo(code);
        return $"{culture.NativeName} ({culture.Name})";
    }
}
