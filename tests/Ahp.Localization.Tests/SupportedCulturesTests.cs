// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using Xunit;

namespace Ahp.Localization.Tests;

public sealed class SupportedCulturesTests
{
    [Fact]
    public void Codes_ContainsAllFifteenExpectedLocales()
    {
        string[] expected =
        [
            "en", "cs", "de", "es", "fr", "it", "ja", "ko",
            "pl", "pt-BR", "ru", "tr", "zh-Hans", "zh-Hant", "el",
        ];

        Assert.Equal(15, SupportedCultures.Codes.Count);
        Assert.Equal(expected, SupportedCultures.Codes);
        Assert.Equal(SupportedCultures.Codes.Count, SupportedCultures.Codes.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void GetCultureInfos_ResolvesAllSupportedCultures()
    {
        var cultures = SupportedCultures.GetCultureInfos();

        Assert.Equal(SupportedCultures.Codes.Count, cultures.Count);
        Assert.All(cultures, culture =>
        {
            Assert.NotNull(culture);
            Assert.False(string.IsNullOrWhiteSpace(culture.Name));
            Assert.Equal(CultureInfo.GetCultureInfo(culture.Name).Name, culture.Name);
        });
    }
}
