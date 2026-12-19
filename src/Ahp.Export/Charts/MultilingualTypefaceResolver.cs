// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Collections.Concurrent;
using System.Text;
using Ahp.Localization.Fonts;
using SkiaSharp;

namespace Ahp.Export.Charts;

/// <summary>
/// Resolves embedded SIL OFL Noto Sans typefaces paired with system glyph-fallback typefaces
/// so Latin, Greek, Cyrillic, Turkish, Central European, and CJK scripts render without missing-glyph boxes.
/// </summary>
public static class MultilingualTypefaceResolver
{
    private static readonly Lazy<SKTypeface> RegularBase = new(static () => LoadEmbedded(EmbeddedFontAssets.OpenNotoSansRegularStream));
    private static readonly Lazy<SKTypeface> BoldBase = new(static () => LoadEmbedded(EmbeddedFontAssets.OpenNotoSansBoldStream));
    private static readonly ConcurrentDictionary<(int CodePoint, bool Bold), SKTypeface> FallbackCache = new();

    /// <summary>
    /// Gets the embedded Noto Sans Regular typeface.
    /// </summary>
    public static SKTypeface Regular => RegularBase.Value;

    /// <summary>
    /// Gets the embedded Noto Sans Bold typeface.
    /// </summary>
    public static SKTypeface Bold => BoldBase.Value;

    /// <summary>
    /// Measures the total rendered advance width of <paramref name="text"/> across all script fallback runs.
    /// </summary>
    /// <param name="text">Text string to measure.</param>
    /// <param name="fontSize">Font size in points or device-independent pixels.</param>
    /// <param name="bold"><see langword="true"/> to measure with bold weight.</param>
    /// <returns>Total advance width.</returns>
    public static float MeasureWidth(string text, float fontSize, bool bold = false)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0f;
        }

        var total = 0f;
        foreach (var (runText, typeface) in SplitIntoRuns(text, bold))
        {
            using var font = new SKFont(typeface, fontSize) { Subpixel = true };
            total += font.MeasureText(runText);
        }

        return total;
    }

    /// <summary>
    /// Draws multilingual text with per-rune typeface fallback and horizontal alignment.
    /// </summary>
    /// <param name="canvas">Target SkiaSharp canvas.</param>
    /// <param name="text">Text string to render.</param>
    /// <param name="x">Anchor X coordinate.</param>
    /// <param name="y">Baseline Y coordinate.</param>
    /// <param name="fontSize">Font size in points or device-independent pixels.</param>
    /// <param name="bold"><see langword="true"/> to render bold weight.</param>
    /// <param name="color">Text color.</param>
    /// <param name="align">Horizontal alignment relative to <paramref name="x"/>.</param>
    public static void DrawText(
        SKCanvas canvas,
        string text,
        float x,
        float y,
        float fontSize,
        bool bold,
        SKColor color,
        SKTextAlign align = SKTextAlign.Left)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var runs = SplitIntoRuns(text, bold);
        var drawX = x;
        if (align != SKTextAlign.Left)
        {
            var width = 0f;
            foreach (var (runText, typeface) in runs)
            {
                using var font = new SKFont(typeface, fontSize) { Subpixel = true };
                width += font.MeasureText(runText);
            }

            drawX = align == SKTextAlign.Right ? x - width : x - (width / 2f);
        }

        using var paint = new SKPaint
        {
            Color = color,
            IsAntialias = true,
            Style = SKPaintStyle.Fill,
        };

        foreach (var (runText, typeface) in runs)
        {
            using var font = new SKFont(typeface, fontSize) { Subpixel = true };
            canvas.DrawText(runText, drawX, y, SKTextAlign.Left, font, paint);
            drawX += font.MeasureText(runText);
        }
    }

    /// <summary>
    /// Wraps text into lines fitting within <paramref name="maxWidth"/>, supporting both whitespace-delimited
    /// scripts and unspaced CJK character wrapping.
    /// </summary>
    /// <param name="text">Input text (may contain explicit newline characters).</param>
    /// <param name="maxWidth">Maximum allowed line width.</param>
    /// <param name="fontSize">Font size used for width measurement.</param>
    /// <param name="bold"><see langword="true"/> to measure with bold weight.</param>
    /// <returns>Ordered list of wrapped text lines.</returns>
    public static IReadOnlyList<string> WrapText(string text, float maxWidth, float fontSize, bool bold = false)
    {
        if (string.IsNullOrEmpty(text))
        {
            return [string.Empty];
        }

        if (maxWidth <= 4f)
        {
            return [text];
        }

        var result = new List<string>();
        var paragraphs = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');

        foreach (var paragraph in paragraphs)
        {
            if (paragraph.Length == 0)
            {
                result.Add(string.Empty);
                continue;
            }

            if (MeasureWidth(paragraph, fontSize, bold) <= maxWidth)
            {
                result.Add(paragraph);
                continue;
            }

            var current = new StringBuilder();
            var tokens = TokenizeForWrap(paragraph);

            foreach (var token in tokens)
            {
                var candidate = current.Length == 0 ? token.TrimStart() : current + token;
                if (MeasureWidth(candidate, fontSize, bold) <= maxWidth)
                {
                    current.Clear();
                    current.Append(candidate);
                    continue;
                }

                if (current.Length > 0)
                {
                    result.Add(current.ToString().TrimEnd());
                    current.Clear();
                }

                var trimmed = token.TrimStart();
                if (MeasureWidth(trimmed, fontSize, bold) <= maxWidth)
                {
                    current.Append(trimmed);
                }
                else
                {
                    // Force-split a single very long token by rune.
                    foreach (var rune in trimmed.EnumerateRunes())
                    {
                        var ch = rune.ToString();
                        var test = current.ToString() + ch;
                        if (current.Length > 0 && MeasureWidth(test, fontSize, bold) > maxWidth)
                        {
                            result.Add(current.ToString());
                            current.Clear();
                        }

                        current.Append(ch);
                    }
                }
            }

            if (current.Length > 0)
            {
                result.Add(current.ToString().TrimEnd());
            }
        }

        return result;
    }

    private static List<string> TokenizeForWrap(string paragraph)
    {
        var tokens = new List<string>();
        var buffer = new StringBuilder();

        foreach (var rune in paragraph.EnumerateRunes())
        {
            if (IsCjkRune(rune.Value))
            {
                if (buffer.Length > 0)
                {
                    tokens.Add(buffer.ToString());
                    buffer.Clear();
                }

                tokens.Add(rune.ToString());
            }
            else if (Rune.IsWhiteSpace(rune))
            {
                buffer.Append(rune.ToString());
                tokens.Add(buffer.ToString());
                buffer.Clear();
            }
            else
            {
                buffer.Append(rune.ToString());
            }
        }

        if (buffer.Length > 0)
        {
            tokens.Add(buffer.ToString());
        }

        return tokens;
    }

    private static bool IsCjkRune(int codePoint) =>
        codePoint is (>= 0x3000 and <= 0x9FFF)
            or (>= 0xAC00 and <= 0xD7AF)
            or (>= 0xF900 and <= 0xFAFF)
            or (>= 0xFF00 and <= 0xFFEF)
            or (>= 0x20000 and <= 0x2A6DF);

    private static List<(string Text, SKTypeface Typeface)> SplitIntoRuns(string text, bool bold)
    {
        var runs = new List<(string, SKTypeface)>();
        var current = new StringBuilder();
        SKTypeface? currentTypeface = null;

        foreach (var rune in text.EnumerateRunes())
        {
            var resolved = ResolveTypeface(rune.Value, bold);
            if (currentTypeface is null)
            {
                currentTypeface = resolved;
                current.Append(rune.ToString());
            }
            else if (ReferenceEquals(currentTypeface, resolved))
            {
                current.Append(rune.ToString());
            }
            else
            {
                runs.Add((current.ToString(), currentTypeface));
                current.Clear();
                currentTypeface = resolved;
                current.Append(rune.ToString());
            }
        }

        if (current.Length > 0 && currentTypeface is not null)
        {
            runs.Add((current.ToString(), currentTypeface));
        }

        return runs;
    }

    private static SKTypeface ResolveTypeface(int codePoint, bool bold)
    {
        var primary = bold ? Bold : Regular;
        if (primary.ContainsGlyph(codePoint))
        {
            return primary;
        }

        return FallbackCache.GetOrAdd((codePoint, bold), key =>
        {
            var style = key.Bold ? SKFontStyle.Bold : SKFontStyle.Normal;
            var matched = SKFontManager.Default.MatchCharacter(null, style, null, key.CodePoint);
            return matched ?? (key.Bold ? Bold : Regular);
        });
    }

    private static SKTypeface LoadEmbedded(Func<Stream> streamOpener)
    {
        using var stream = streamOpener();
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        var data = SKData.CreateCopy(memory.ToArray());
        return SKTypeface.FromData(data)
            ?? SKTypeface.Default;
    }
}
