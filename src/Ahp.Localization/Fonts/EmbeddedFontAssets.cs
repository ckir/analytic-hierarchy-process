// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Reflection;

namespace Ahp.Localization.Fonts;

/// <summary>
/// Provides access to embedded SIL OFL 1.1 Noto Sans TrueType font streams bundled with <c>Ahp.Localization</c>
/// for consistent Latin, Greek, Cyrillic, Turkish, and Central European rendering across desktop UI and PDF exports.
/// </summary>
public static class EmbeddedFontAssets
{
    private const string NotoSansRegularResourceName = "Ahp.Localization.Fonts.NotoSans-Regular.ttf";
    private const string NotoSansBoldResourceName = "Ahp.Localization.Fonts.NotoSans-Bold.ttf";

    /// <summary>
    /// Opens a readable stream for the embedded Noto Sans Regular TrueType font.
    /// </summary>
    /// <returns>A readable <see cref="Stream"/> positioned at the start of the font file.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the embedded font resource cannot be located.</exception>
    public static Stream OpenNotoSansRegularStream() => OpenManifestStream(NotoSansRegularResourceName);

    /// <summary>
    /// Opens a readable stream for the embedded Noto Sans Bold TrueType font.
    /// </summary>
    /// <returns>A readable <see cref="Stream"/> positioned at the start of the font file.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the embedded font resource cannot be located.</exception>
    public static Stream OpenNotoSansBoldStream() => OpenManifestStream(NotoSansBoldResourceName);

    private static Stream OpenManifestStream(string resourceName)
    {
        var assembly = typeof(EmbeddedFontAssets).GetTypeInfo().Assembly;
        return assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded font resource '{resourceName}' was not found in assembly '{assembly.FullName}'.");
    }
}
