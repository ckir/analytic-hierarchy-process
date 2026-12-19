// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SkiaSharp;

namespace Ahp.App.Controls;

/// <summary>
/// Cross-platform Avalonia control that renders shared <see cref="SkiaSharp"/> vector charts
/// (identical to PDF report exports) into a DPI-aware <see cref="WriteableBitmap"/> buffer.
/// </summary>
public sealed class SkiaChartControl : Control
{
    /// <summary>
    /// Defines the <see cref="RenderCallback"/> styled property.
    /// </summary>
    public static readonly StyledProperty<Action<SKCanvas, SKRect>?> RenderCallbackProperty =
        AvaloniaProperty.Register<SkiaChartControl, Action<SKCanvas, SKRect>?>(nameof(RenderCallback));

    private WriteableBitmap? _bitmap;
    private int _bitmapWidth;
    private int _bitmapHeight;

    /// <summary>
    /// Initializes static members of the <see cref="SkiaChartControl"/> class.
    /// </summary>
    static SkiaChartControl()
    {
        AffectsRender<SkiaChartControl>(RenderCallbackProperty);
    }

    /// <summary>
    /// Gets or sets the callback invoked to render vector chart content into the logical control bounds.
    /// </summary>
    public Action<SKCanvas, SKRect>? RenderCallback
    {
        get => GetValue(RenderCallbackProperty);
        set => SetValue(RenderCallbackProperty, value);
    }

    /// <summary>
    /// Requests an immediate visual redraw of the chart.
    /// </summary>
    public void InvalidateChart() => InvalidateVisual();

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var callback = RenderCallback;
        if (callback is null || Bounds.Width < 4 || Bounds.Height < 4)
        {
            return;
        }

        var scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1.0;
        if (scaling <= 0.1)
        {
            scaling = 1.0;
        }

        var pixelWidth = Math.Max(4, (int)Math.Ceiling(Bounds.Width * scaling));
        var pixelHeight = Math.Max(4, (int)Math.Ceiling(Bounds.Height * scaling));

        EnsureBitmap(pixelWidth, pixelHeight, scaling);

        using (var fb = _bitmap!.Lock())
        {
            var info = new SKImageInfo(pixelWidth, pixelHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var surface = SKSurface.Create(info, fb.Address, fb.RowBytes);
            if (surface is null)
            {
                return;
            }

            var canvas = surface.Canvas;
            canvas.Clear(SKColors.Transparent);
            canvas.Scale((float)scaling);
            callback(canvas, new SKRect(0, 0, (float)Bounds.Width, (float)Bounds.Height));
            canvas.Flush();
        }

        context.DrawImage(
            _bitmap,
            new Rect(0, 0, pixelWidth, pixelHeight),
            new Rect(0, 0, Bounds.Width, Bounds.Height));
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _bitmap?.Dispose();
        _bitmap = null;
        _bitmapWidth = 0;
        _bitmapHeight = 0;
    }

    private void EnsureBitmap(int width, int height, double scaling)
    {
        if (_bitmap is not null && _bitmapWidth == width && _bitmapHeight == height)
        {
            return;
        }

        _bitmap?.Dispose();
        var dpi = new Vector(96.0 * scaling, 96.0 * scaling);
        _bitmap = new WriteableBitmap(new PixelSize(width, height), dpi, PixelFormat.Bgra8888, AlphaFormat.Premul);
        _bitmapWidth = width;
        _bitmapHeight = height;
    }
}
