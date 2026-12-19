// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Export.Models;
using Ahp.Localization;
using ClosedXML.Excel;

namespace Ahp.Export.Exporters;

/// <summary>
/// Exports a styled multi-sheet Excel (<c>.xlsx</c>) workbook via ClosedXML with live synthesis formulas
/// and explicit calculated column widths (avoiding headless Linux font-measurement dependencies).
/// </summary>
public sealed class ExcelReportExporter : IReportExporter
{
    private readonly ILocalizationService _localization;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExcelReportExporter"/> class.
    /// </summary>
    /// <param name="localization">Localization service supplying explicit-culture headings and labels.</param>
    public ExcelReportExporter(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
    }

    /// <inheritdoc />
    public ExportFormat Format => ExportFormat.Excel;

    /// <inheritdoc />
    public string FileExtension => ".xlsx";

    /// <inheritdoc />
    public Task ExportAsync(
        AhpReportDocument document,
        Stream output,
        ExportOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(options);
        cancellationToken.ThrowIfCancellationRequested();

        var culture = options.Culture;
        using var workbook = new XLWorkbook();

        BuildSummarySheet(workbook.Worksheets.Add("Summary"), document, culture);
        BuildCriteriaSheet(workbook.Worksheets.Add("Criteria"), document, culture);
        BuildMatricesSheet(workbook.Worksheets.Add("Matrices"), document, culture);
        BuildEvaluatorsSheet(workbook.Worksheets.Add("Evaluators"), document, culture);
        BuildSensitivitySheet(workbook.Worksheets.Add("Sensitivity"), document, culture);

        workbook.SaveAs(output);
        return Task.CompletedTask;
    }

    private void BuildSummarySheet(IXLWorksheet sheet, AhpReportDocument document, System.Globalization.CultureInfo culture)
    {
        sheet.Cell(1, 1).Value = string.IsNullOrWhiteSpace(document.Title)
            ? _localization.Get(StringKeys.AppTitle, culture)
            : document.Title;
        sheet.Cell(1, 1).Style.Font.Bold = true;
        sheet.Cell(1, 1).Style.Font.FontSize = 14;

        sheet.Cell(2, 1).Value = _localization.Get(StringKeys.GoalLabel, culture);
        sheet.Cell(2, 2).Value = document.Goal;
        sheet.Cell(3, 1).Value = _localization.Get(StringKeys.ConsistencyRatioLabel, culture);
        sheet.Cell(3, 2).Value = document.MaxConsistencyRatio;
        sheet.Cell(3, 2).Style.NumberFormat.Format = "0.0000";

        var headerRow = 5;
        sheet.Cell(headerRow, 1).Value = _localization.Get(StringKeys.RankColumn, culture);
        sheet.Cell(headerRow, 2).Value = _localization.Get(StringKeys.AlternativeColumn, culture);
        sheet.Cell(headerRow, 3).Value = _localization.Get(StringKeys.GlobalScoreColumn, culture);
        sheet.Cell(headerRow, 4).Value = _localization.Get(StringKeys.IdealizedScoreColumn, culture);

        var firstLeafCol = 5;
        for (var l = 0; l < document.LeafCriteria.Count; l++)
        {
            sheet.Cell(headerRow, firstLeafCol + l).Value = document.LeafCriteria[l].Name;
        }

        var lastLeafCol = firstLeafCol + Math.Max(0, document.LeafCriteria.Count - 1);
        var lastCol = Math.Max(4, lastLeafCol);
        StyleHeaderRange(sheet.Range(headerRow, 1, headerRow, lastCol));

        var firstDataRow = headerRow + 1;
        var lastDataRow = headerRow + document.Alternatives.Count;

        for (var i = 0; i < document.Alternatives.Count; i++)
        {
            var r = firstDataRow + i;
            var alt = document.Alternatives[i];
            sheet.Cell(r, 1).Value = alt.Rank;
            sheet.Cell(r, 2).Value = alt.Name;

            if (document.LeafCriteria.Count > 0)
            {
                for (var l = 0; l < document.LeafCriteria.Count; l++)
                {
                    var cell = sheet.Cell(r, firstLeafCol + l);
                    cell.Value = alt.LeafContributions.GetValueOrDefault(document.LeafCriteria[l].CriterionId);
                    cell.Style.NumberFormat.Format = "0.0000";
                }

                var startAddr = sheet.Cell(r, firstLeafCol).Address.ToStringRelative();
                var endAddr = sheet.Cell(r, lastLeafCol).Address.ToStringRelative();
                sheet.Cell(r, 3).FormulaA1 = $"SUM({startAddr}:{endAddr})";
            }
            else
            {
                sheet.Cell(r, 3).Value = alt.GlobalScore;
            }

            sheet.Cell(r, 3).Style.NumberFormat.Format = "0.00%";

            var scoreAddr = sheet.Cell(r, 3).Address.ToStringRelative();
            var rangeStart = sheet.Cell(firstDataRow, 3).Address.ToStringFixed();
            var rangeEnd = sheet.Cell(lastDataRow, 3).Address.ToStringFixed();
            sheet.Cell(r, 4).FormulaA1 = $"IF(MAX({rangeStart}:{rangeEnd})>0,{scoreAddr}/MAX({rangeStart}:{rangeEnd}),0)";
            sheet.Cell(r, 4).Style.NumberFormat.Format = "0.0000";
        }

        ApplyCalculatedColumnWidths(sheet, lastCol);
    }

    private void BuildCriteriaSheet(IXLWorksheet sheet, AhpReportDocument document, System.Globalization.CultureInfo culture)
    {
        sheet.Cell(1, 1).Value = _localization.Get(StringKeys.CriterionColumn, culture);
        sheet.Cell(1, 2).Value = _localization.Get(StringKeys.LocalWeightColumn, culture);
        sheet.Cell(1, 3).Value = _localization.Get(StringKeys.GlobalWeightColumn, culture);
        sheet.Cell(1, 4).Value = _localization.Get(StringKeys.ConsistencyRatioLabel, culture);
        sheet.Cell(1, 5).Value = _localization.Get(StringKeys.StatusConsistent, culture);
        StyleHeaderRange(sheet.Range(1, 1, 1, 5));

        for (var i = 0; i < document.Criteria.Count; i++)
        {
            var r = i + 2;
            var crit = document.Criteria[i];
            sheet.Cell(r, 1).Value = $"{new string(' ', crit.Depth * 2)}{crit.Name}";
            sheet.Cell(r, 2).Value = crit.LocalWeight;
            sheet.Cell(r, 2).Style.NumberFormat.Format = "0.00%";
            sheet.Cell(r, 3).Value = crit.GlobalWeight;
            sheet.Cell(r, 3).Style.NumberFormat.Format = "0.00%";
            if (crit.ConsistencyRatio.HasValue)
            {
                sheet.Cell(r, 4).Value = crit.ConsistencyRatio.Value;
                sheet.Cell(r, 4).Style.NumberFormat.Format = "0.0000";
            }

            if (crit.IsConsistent.HasValue)
            {
                sheet.Cell(r, 5).Value = _localization.Get(
                    crit.IsConsistent.Value ? StringKeys.StatusConsistent : StringKeys.StatusInconsistent,
                    culture);
            }
        }

        ApplyCalculatedColumnWidths(sheet, 5);
    }

    private void BuildMatricesSheet(IXLWorksheet sheet, AhpReportDocument document, System.Globalization.CultureInfo culture)
    {
        var row = 1;
        var maxCols = 2;

        foreach (var section in document.Matrices)
        {
            sheet.Cell(row, 1).Value = section.Title;
            sheet.Cell(row, 1).Style.Font.Bold = true;
            row++;

            var n = section.ItemLabels.Count;
            maxCols = Math.Max(maxCols, n + 2);

            for (var c = 0; c < n; c++)
            {
                sheet.Cell(row, c + 2).Value = section.ItemLabels[c];
            }

            sheet.Cell(row, n + 2).Value = _localization.Get(StringKeys.LocalWeightColumn, culture);
            StyleHeaderRange(sheet.Range(row, 1, row, n + 2));
            row++;

            for (var r = 0; r < n; r++)
            {
                sheet.Cell(row, 1).Value = section.ItemLabels[r];
                for (var c = 0; c < n; c++)
                {
                    var cell = sheet.Cell(row, c + 2);
                    cell.Value = section.Values[r, c];
                    cell.Style.NumberFormat.Format = "0.000";
                }

                var wCell = sheet.Cell(row, n + 2);
                wCell.Value = section.Result.Weights[r];
                wCell.Style.NumberFormat.Format = "0.00%";
                row++;
            }

            sheet.Cell(row, 1).Value = $"λmax = {section.Result.LambdaMax:F4} | CI = {section.Result.ConsistencyIndex:F4} | RI = {section.Result.RandomIndex:F2} | CR = {section.Result.ConsistencyRatio:F4}";
            row += 2;
        }

        ApplyCalculatedColumnWidths(sheet, maxCols);
    }

    private void BuildEvaluatorsSheet(IXLWorksheet sheet, AhpReportDocument document, System.Globalization.CultureInfo culture)
    {
        sheet.Cell(1, 1).Value = _localization.Get(StringKeys.GroupConsensusLabel, culture);
        sheet.Cell(1, 2).Value = document.GroupConsensusIndex;
        sheet.Cell(1, 2).Style.NumberFormat.Format = "0.00%";

        var headerRow = 3;
        sheet.Cell(headerRow, 1).Value = _localization.Get(StringKeys.EvaluatorNameLabel, culture);
        sheet.Cell(headerRow, 2).Value = _localization.Get(StringKeys.EvaluatorRoleLabel, culture);
        sheet.Cell(headerRow, 3).Value = _localization.Get(StringKeys.EvaluatorWeightLabel, culture);
        sheet.Cell(headerRow, 4).Value = _localization.Get(StringKeys.ConsistencyRatioLabel, culture);
        StyleHeaderRange(sheet.Range(headerRow, 1, headerRow, 4));

        for (var i = 0; i < document.Evaluators.Count; i++)
        {
            var r = headerRow + 1 + i;
            var eval = document.Evaluators[i];
            sheet.Cell(r, 1).Value = eval.Name;
            sheet.Cell(r, 2).Value = eval.RoleOrNote;
            sheet.Cell(r, 3).Value = eval.NormalizedWeight;
            sheet.Cell(r, 3).Style.NumberFormat.Format = "0.00%";
            sheet.Cell(r, 4).Value = eval.MaxConsistencyRatio;
            sheet.Cell(r, 4).Style.NumberFormat.Format = "0.0000";
        }

        ApplyCalculatedColumnWidths(sheet, 4);
    }

    private void BuildSensitivitySheet(IXLWorksheet sheet, AhpReportDocument document, System.Globalization.CultureInfo culture)
    {
        var row = 1;
        var altNames = document.Alternatives.ToDictionary(static a => a.AlternativeId, static a => a.Name);
        var maxCols = 4;

        foreach (var analysis in document.SensitivityAnalyses)
        {
            sheet.Cell(row, 1).Value = $"{_localization.Get(StringKeys.SensitivityTargetCriterionLabel, culture)}: {analysis.TargetCriterionName}";
            sheet.Cell(row, 1).Style.Font.Bold = true;
            row++;

            sheet.Cell(row, 1).Value = _localization.Get(StringKeys.SensitivityWeightLabel, culture);
            for (var a = 0; a < document.Alternatives.Count; a++)
            {
                sheet.Cell(row, a + 2).Value = document.Alternatives[a].Name;
            }

            maxCols = Math.Max(maxCols, document.Alternatives.Count + 1);
            StyleHeaderRange(sheet.Range(row, 1, row, document.Alternatives.Count + 1));
            row++;

            foreach (var pt in analysis.CurvePoints)
            {
                sheet.Cell(row, 1).Value = pt.CriterionWeight;
                sheet.Cell(row, 1).Style.NumberFormat.Format = "0.00%";
                for (var a = 0; a < document.Alternatives.Count; a++)
                {
                    var cell = sheet.Cell(row, a + 2);
                    cell.Value = pt.AlternativeScores.GetValueOrDefault(document.Alternatives[a].AlternativeId);
                    cell.Style.NumberFormat.Format = "0.00%";
                }

                row++;
            }

            if (analysis.RankReversalPoints.Count > 0)
            {
                sheet.Cell(row, 1).Value = _localization.Get(StringKeys.SensitivityCrossoversTitle, culture);
                sheet.Cell(row, 1).Style.Font.Bold = true;
                row++;
                foreach (var rev in analysis.RankReversalPoints)
                {
                    sheet.Cell(row, 1).Value = _localization.Format(
                        StringKeys.SensitivityCrossoverFormat,
                        culture,
                        altNames.GetValueOrDefault(rev.AlternativeAId, rev.AlternativeAId.ToString("D")),
                        altNames.GetValueOrDefault(rev.AlternativeBId, rev.AlternativeBId.ToString("D")),
                        _localization.FormatPercent(rev.CriterionWeight, culture),
                        _localization.FormatPercent(rev.SharedScore, culture));
                    row++;
                }
            }

            row++;
        }

        ApplyCalculatedColumnWidths(sheet, maxCols);
    }

    private static void StyleHeaderRange(IXLRange range)
    {
        range.Style.Font.Bold = true;
        range.Style.Fill.BackgroundColor = XLColor.FromArgb(241, 245, 249);
        range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        range.Style.Border.BottomBorderColor = XLColor.FromArgb(148, 163, 184);
    }

    private static void ApplyCalculatedColumnWidths(IXLWorksheet sheet, int columnCount)
    {
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 1;
        for (var col = 1; col <= columnCount; col++)
        {
            var maxLen = 10;
            for (var row = 1; row <= Math.Min(lastRow, 200); row++)
            {
                var cell = sheet.Cell(row, col);
                if (!cell.HasFormula)
                {
                    var len = cell.GetString().Length;
                    if (len > maxLen)
                    {
                        maxLen = len;
                    }
                }
            }

            sheet.Column(col).Width = Math.Clamp(maxLen + 4, 12, 44);
        }
    }
}
