// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using Ahp.Localization.Fonts;
using Xunit;

namespace Ahp.Localization.Tests;

public sealed class LocalizationCompletenessTests
{
    private static readonly Regex PlaceholderRegex = new(@"\{\d+(?:[^}]*)\}", RegexOptions.Compiled);

    private static string[] GetAllStringKeys() =>
        typeof(StringKeys)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(static f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(static f => (string)f.GetRawConstantValue()!)
            .OrderBy(static k => k, StringComparer.Ordinal)
            .ToArray();

    [Fact]
    public void AllFifteenLocales_ContainCompleteKeysAndMatchingPlaceholdersWithoutFallback()
    {
        var keys = GetAllStringKeys();
        Assert.NotEmpty(keys);

        var resourceManager = new ResourceManager("Ahp.Localization.Resources.Strings", typeof(ResxLocalizationService).Assembly);
        var baseSet = resourceManager.GetResourceSet(CultureInfo.InvariantCulture, createIfNotExists: true, tryParents: false);
        Assert.NotNull(baseSet);

        var basePlaceholders = new Dictionary<string, string[]>(keys.Length, StringComparer.Ordinal);
        foreach (var key in keys)
        {
            var value = baseSet.GetString(key);
            Assert.False(string.IsNullOrWhiteSpace(value), $"Base (en) resource is missing or empty for key '{key}'.");
            basePlaceholders[key] = ExtractPlaceholders(value!);
        }

        foreach (var code in SupportedCultures.Codes)
        {
            if (string.Equals(code, SupportedCultures.DefaultCultureCode, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var culture = CultureInfo.GetCultureInfo(code);
            var set = resourceManager.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
            Assert.True(set is not null, $"Missing satellite ResourceSet for locale '{code}'.");

            foreach (var key in keys)
            {
                var localized = set!.GetString(key);
                Assert.True(!string.IsNullOrWhiteSpace(localized), $"Locale '{code}' is missing or empty for key '{key}'.");
                Assert.Equal(basePlaceholders[key], ExtractPlaceholders(localized!));
            }
        }
    }

    [Fact]
    public void ResxLocalizationService_ReturnsExplicitCultureStringsWithoutChangingCurrentUiCulture()
    {
        var originalUiCulture = CultureInfo.CurrentUICulture;
        var service = new ResxLocalizationService();

        var titles = new[]
        {
            service.Get(StringKeys.AppTitle, CultureInfo.GetCultureInfo("en")),
            service.Get(StringKeys.AppTitle, CultureInfo.GetCultureInfo("el")),
            service.Get(StringKeys.AppTitle, CultureInfo.GetCultureInfo("ja")),
            service.Get(StringKeys.AppTitle, CultureInfo.GetCultureInfo("de")),
            service.Get(StringKeys.AppTitle, CultureInfo.GetCultureInfo("ru")),
            service.Get(StringKeys.AppTitle, CultureInfo.GetCultureInfo("zh-Hans")),
        };

        Assert.Equal(titles.Length, titles.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(originalUiCulture, CultureInfo.CurrentUICulture);
    }

    [Fact]
    public void GetSaatyScaleLabel_CoversAllIntensitiesAndRejectsOutOfRange()
    {
        var service = new ResxLocalizationService();
        foreach (var culture in SupportedCultures.GetCultureInfos())
        {
            for (var intensity = 1; intensity <= 9; intensity++)
            {
                var label = service.GetSaatyScaleLabel(intensity, culture);
                Assert.False(string.IsNullOrWhiteSpace(label), $"Empty Saaty label {intensity} for {culture.Name}.");
            }
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetSaatyScaleLabel(0, CultureInfo.GetCultureInfo("en")));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.GetSaatyScaleLabel(10, CultureInfo.GetCultureInfo("en")));
    }

    [Fact]
    public void EmbeddedFontAssets_ProvideValidTrueTypeStreams()
    {
        AssertValidTtf(EmbeddedFontAssets.OpenNotoSansRegularStream);
        AssertValidTtf(EmbeddedFontAssets.OpenNotoSansBoldStream);
    }

    private static string[] ExtractPlaceholders(string template) =>
        PlaceholderRegex.Matches(template)
            .Select(static m => m.Value)
            .OrderBy(static p => p, StringComparer.Ordinal)
            .ToArray();

    private static void AssertValidTtf(Func<Stream> opener)
    {
        using var stream = opener();
        Assert.True(stream.Length > 100_000);
        Span<byte> header = stackalloc byte[4];
        Assert.Equal(4, stream.Read(header));
        // TrueType sfnt version header: 0x00 0x01 0x00 0x00
        Assert.Equal(0x00, header[0]);
        Assert.Equal(0x01, header[1]);
        Assert.Equal(0x00, header[2]);
        Assert.Equal(0x00, header[3]);
    }
}
