// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Text;
using ClosedXML.Excel;
using SkiaSharp;
using Xunit;

namespace Ahp.Export.Tests;

public sealed class ExportDependenciesSmokeTests
{
    [Fact]
    public void SkiaSharp_CreatePdf_WritesValidPdfHeader()
    {
        using var stream = new MemoryStream();
        using (var document = SKDocument.CreatePdf(stream))
        {
            using var canvas = document.BeginPage(595, 842);
            using var font = new SKFont(SKTypeface.Default, 18);
            using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
            canvas.DrawText("AHP .NET 11 PDF Smoke Test", 40, 80, SKTextAlign.Left, font, paint);
            document.EndPage();
            document.Close();
        }

        var bytes = stream.ToArray();
        Assert.True(bytes.Length > 100);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
    }

    [Fact]
    public void ClosedXml_Workbook_WritesValidXlsxHeader()
    {
        using var stream = new MemoryStream();
        using (var workbook = new XLWorkbook())
        {
            var sheet = workbook.Worksheets.Add("Summary");
            sheet.Cell(1, 1).Value = "AHP";
            sheet.Cell(1, 2).Value = 1.0;
            workbook.SaveAs(stream);
        }

        var bytes = stream.ToArray();
        Assert.True(bytes.Length > 100);
        Assert.Equal((byte)'P', bytes[0]);
        Assert.Equal((byte)'K', bytes[1]);
    }
}
