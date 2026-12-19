// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using System.Text;
using System.Text.Json;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using ClosedXML.Excel;
using Xunit;

namespace Ahp.Export.Tests;

public sealed class ReportExportTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("el")]
    [InlineData("ru")]
    [InlineData("ja")]
    [InlineData("ko")]
    [InlineData("zh-Hans")]
    [InlineData("zh-Hant")]
    public async Task ExportPdf_SucceedsAcrossSevenScriptsAndRespectsExplicitCulture(string cultureCode)
    {
        var originalUiCulture = CultureInfo.CurrentUICulture;
        var (project, result) = CreateSampleStudy("AHP — Επιλογή / Выбор / 選択 / 선택 / 选择");
        var service = new AhpExportService();
        var options = new ExportOptions(ExportFormat.Pdf, CultureInfo.GetCultureInfo(cultureCode));

        using var stream = new MemoryStream();
        await service.ExportAsync(project, result, stream, options, cancellationToken: TestContext.Current.CancellationToken);

        var bytes = stream.ToArray();
        Assert.True(bytes.Length > 2000, $"Expected substantial PDF output for {cultureCode}, got {bytes.Length} bytes.");
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
        var tail = Encoding.ASCII.GetString(bytes, Math.Max(0, bytes.Length - 64), Math.Min(64, bytes.Length));
        Assert.Contains("%%EOF", tail, StringComparison.Ordinal);
        Assert.Equal(originalUiCulture, CultureInfo.CurrentUICulture);
    }

    [Fact]
    public async Task ExportJson_ProducesValidStructuredJsonWithInvariantNumbers()
    {
        var (project, result) = CreateSampleStudy("JSON Study");
        var service = new AhpExportService();
        var options = new ExportOptions(ExportFormat.Json, CultureInfo.GetCultureInfo("de"));

        using var stream = new MemoryStream();
        await service.ExportAsync(project, result, stream, options, cancellationToken: TestContext.Current.CancellationToken);
        stream.Position = 0;

        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: TestContext.Current.CancellationToken);
        var root = doc.RootElement;
        Assert.Equal("de", root.GetProperty("reportLanguage").GetString());
        Assert.Equal("JSON Study", root.GetProperty("title").GetString());
        Assert.Equal(3, root.GetProperty("alternatives").GetArrayLength());
        Assert.True(root.GetProperty("criteria").GetArrayLength() >= 4);
        Assert.True(root.GetProperty("matrices").GetArrayLength() >= 1);
        Assert.True(root.GetProperty("sensitivityAnalyses").GetArrayLength() >= 1);

        // Numeric scores must remain valid JSON numbers regardless of German locale.
        var firstScore = root.GetProperty("alternatives")[0].GetProperty("globalScore").GetDouble();
        Assert.InRange(firstScore, 0.0, 1.0);
    }

    [Fact]
    public async Task ExportCsv_EmitsUtf8BomRfc4180EscapingAndLocaleModes()
    {
        var (project, result) = CreateSampleStudy("CSV Study");
        var service = new AhpExportService();

        using var invariantStream = new MemoryStream();
        await service.ExportAsync(
            project,
            result,
            invariantStream,
            new ExportOptions(ExportFormat.Csv, CultureInfo.GetCultureInfo("en"), CsvDelimiter: ',', CsvUseInvariantNumbers: true),
            cancellationToken: TestContext.Current.CancellationToken);

        var bytes = invariantStream.ToArray();
        Assert.True(bytes.Length >= 3);
        Assert.Equal(0xEF, bytes[0]);
        Assert.Equal(0xBB, bytes[1]);
        Assert.Equal(0xBF, bytes[2]);

        var invariantText = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        Assert.Contains("\"Option A, \"\"Pro\"\"\"", invariantText, StringComparison.Ordinal);
        Assert.Contains(".", invariantText, StringComparison.Ordinal);

        using var germanStream = new MemoryStream();
        await service.ExportAsync(
            project,
            result,
            germanStream,
            new ExportOptions(ExportFormat.Csv, CultureInfo.GetCultureInfo("de"), CsvDelimiter: ';', CsvUseInvariantNumbers: false),
            cancellationToken: TestContext.Current.CancellationToken);

        var deBytes = germanStream.ToArray();
        var deText = Encoding.UTF8.GetString(deBytes, 3, deBytes.Length - 3);
        Assert.Contains(';', deText);
    }

    [Fact]
    public async Task ExportExcel_CreatesMultiSheetWorkbookWithLiveFormulas()
    {
        var (project, result) = CreateSampleStudy("Excel Study");
        var service = new AhpExportService();

        using var stream = new MemoryStream();
        await service.ExportAsync(
            project,
            result,
            stream,
            new ExportOptions(ExportFormat.Excel, CultureInfo.GetCultureInfo("en")),
            cancellationToken: TestContext.Current.CancellationToken);

        stream.Position = 0;
        using var workbook = new XLWorkbook(stream);
        Assert.Equal(5, workbook.Worksheets.Count);
        Assert.True(workbook.Worksheets.Contains("Summary"));
        Assert.True(workbook.Worksheets.Contains("Criteria"));
        Assert.True(workbook.Worksheets.Contains("Matrices"));
        Assert.True(workbook.Worksheets.Contains("Evaluators"));
        Assert.True(workbook.Worksheets.Contains("Sensitivity"));

        var summary = workbook.Worksheet("Summary");
        Assert.True(summary.Cell(6, 3).HasFormula);
        Assert.True(summary.Cell(6, 4).HasFormula);
        Assert.Contains("SUM(", summary.Cell(6, 3).FormulaA1, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ExportMarkdown_ContainsMermaidDiagramAndLocalizedTables()
    {
        var (project, result) = CreateSampleStudy("Μελέτη AHP");
        var service = new AhpExportService();

        using var stream = new MemoryStream();
        await service.ExportAsync(
            project,
            result,
            stream,
            new ExportOptions(ExportFormat.Markdown, CultureInfo.GetCultureInfo("el")),
            cancellationToken: TestContext.Current.CancellationToken);

        var text = Encoding.UTF8.GetString(stream.ToArray());
        Assert.Contains("```mermaid", text, StringComparison.Ordinal);
        Assert.Contains("flowchart TD", text, StringComparison.Ordinal);
        Assert.Contains("Συνοπτική παρουσίαση", text, StringComparison.Ordinal);
        Assert.Contains("Ανάλυση ευαισθησίας", text, StringComparison.Ordinal);
        Assert.Contains("| ---:", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExportHtml_IsSelfContainedOfflineContainsInlineSvgAndEscapesHtml()
    {
        var (project, result) = CreateSampleStudy("<script>alert(1)</script> — Επιλογή");
        var service = new AhpExportService();

        using var stream = new MemoryStream();
        await service.ExportAsync(
            project,
            result,
            stream,
            new ExportOptions(ExportFormat.Html, CultureInfo.GetCultureInfo("el")),
            cancellationToken: TestContext.Current.CancellationToken);

        var html = Encoding.UTF8.GetString(stream.ToArray());
        Assert.StartsWith("<!DOCTYPE html>", html, StringComparison.Ordinal);
        Assert.Contains("lang=\"el\"", html, StringComparison.Ordinal);
        Assert.Contains("<svg", html, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script>", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("href=\"http", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("src=\"http", html, StringComparison.OrdinalIgnoreCase);
    }

    private static (AhpProject Project, AhpEvaluationResult Result) CreateSampleStudy(string title)
    {
        var cost = new CriterionNode { Name = "Cost" };
        var quality = new CriterionNode { Name = "Quality" };
        var reliability = new CriterionNode { Name = "Reliability" };
        var features = new CriterionNode { Name = "Features" };
        quality.Children.AddRange([reliability, features]);

        var a1 = new Alternative { Name = "Option A, \"Pro\"" };
        var a2 = new Alternative { Name = "Option B" };
        var a3 = new Alternative { Name = "Option C" };

        var eval1 = new EvaluatorProfile { Name = "Alice", RoleOrNote = "Lead", Weight = 2.0 };
        var mRoot1 = new PairwiseMatrix([cost.Id, quality.Id]);
        mRoot1.SetComparison(cost.Id, quality.Id, 2.0);
        eval1.CriteriaMatrices[Guid.Empty] = mRoot1;

        var mSub1 = new PairwiseMatrix([reliability.Id, features.Id]);
        mSub1.SetComparison(reliability.Id, features.Id, 3.0);
        eval1.CriteriaMatrices[quality.Id] = mSub1;

        var mCost1 = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mCost1.SetComparison(a1.Id, a2.Id, 5.0);
        mCost1.SetComparison(a1.Id, a3.Id, 7.0);
        eval1.AlternativeMatrices[cost.Id] = mCost1;

        var mRel1 = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mRel1.SetComparison(a2.Id, a1.Id, 4.0);
        mRel1.SetComparison(a2.Id, a3.Id, 6.0);
        eval1.AlternativeMatrices[reliability.Id] = mRel1;

        var mFeat1 = new PairwiseMatrix([a1.Id, a2.Id, a3.Id]);
        mFeat1.SetComparison(a3.Id, a1.Id, 3.0);
        mFeat1.SetComparison(a3.Id, a2.Id, 2.0);
        eval1.AlternativeMatrices[features.Id] = mFeat1;

        var eval2 = new EvaluatorProfile { Name = "Bob", RoleOrNote = "Reviewer", Weight = 1.0 };
        var mRoot2 = new PairwiseMatrix([cost.Id, quality.Id]);
        mRoot2.SetComparison(quality.Id, cost.Id, 2.0);
        eval2.CriteriaMatrices[Guid.Empty] = mRoot2;
        eval2.CriteriaMatrices[quality.Id] = mSub1.Clone();
        eval2.AlternativeMatrices[cost.Id] = mCost1.Clone();
        eval2.AlternativeMatrices[reliability.Id] = mRel1.Clone();
        eval2.AlternativeMatrices[features.Id] = mFeat1.Clone();

        var project = new AhpProject
        {
            Title = title,
            Description = "Automated export verification project.",
            Goal = "Select the optimal platform",
            Criteria = [cost, quality],
            Alternatives = [a1, a2, a3],
            Evaluators = [eval1, eval2],
        };

        var result = new AhpCalculator().Evaluate(project);
        return (project, result);
    }
}
