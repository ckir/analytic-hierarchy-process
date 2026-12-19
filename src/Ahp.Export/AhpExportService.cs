// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Core.Sensitivity;
using Ahp.Export.Exporters;
using Ahp.Export.Models;
using Ahp.Localization;

namespace Ahp.Export;

/// <summary>
/// High-level facade coordinating report model construction and dispatch across all six built-in exporters.
/// </summary>
public sealed class AhpExportService
{
    private readonly ReportModelBuilder _modelBuilder;
    private readonly Dictionary<ExportFormat, IReportExporter> _exportersByFormat;

    /// <summary>
    /// Initializes a new instance of the <see cref="AhpExportService"/> class with default localization
    /// and sensitivity analysis services and all six built-in exporters registered.
    /// </summary>
    public AhpExportService()
        : this(new ResxLocalizationService(), new SensitivityAnalyzer())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AhpExportService"/> class using explicit dependencies.
    /// </summary>
    /// <param name="localization">Localization service used for explicit-culture report labels.</param>
    /// <param name="sensitivityAnalyzer">Sensitivity analyzer used for report sensitivity sections.</param>
    /// <exception cref="ArgumentNullException">Thrown when either argument is <see langword="null"/>.</exception>
    public AhpExportService(ILocalizationService localization, ISensitivityAnalyzer sensitivityAnalyzer)
    {
        ArgumentNullException.ThrowIfNull(localization);
        ArgumentNullException.ThrowIfNull(sensitivityAnalyzer);

        _modelBuilder = new ReportModelBuilder(localization, sensitivityAnalyzer);
        IReportExporter[] exporters =
        [
            new PdfReportExporter(localization),
            new JsonReportExporter(),
            new CsvReportExporter(localization),
            new ExcelReportExporter(localization),
            new MarkdownReportExporter(localization),
            new HtmlReportExporter(localization),
        ];

        Exporters = exporters;
        _exportersByFormat = exporters.ToDictionary(static e => e.Format);
    }

    /// <summary>
    /// Gets the ordered list of all registered report exporters.
    /// </summary>
    public IReadOnlyList<IReportExporter> Exporters { get; }

    /// <summary>
    /// Retrieves the exporter registered for the specified <see cref="ExportFormat"/>.
    /// </summary>
    /// <param name="format">Requested output format.</param>
    /// <returns>The matching <see cref="IReportExporter"/> implementation.</returns>
    /// <exception cref="NotSupportedException">Thrown if no exporter is registered for <paramref name="format"/>.</exception>
    public IReportExporter GetExporter(ExportFormat format)
    {
        if (_exportersByFormat.TryGetValue(format, out var exporter))
        {
            return exporter;
        }

        throw new NotSupportedException($"Export format '{format}' is not supported.");
    }

    /// <summary>
    /// Builds a localized <see cref="AhpReportDocument"/> and writes it to <paramref name="output"/>
    /// in the format requested by <paramref name="options"/>.
    /// </summary>
    /// <param name="project">Source AHP project.</param>
    /// <param name="result">Computed evaluation result snapshot.</param>
    /// <param name="output">Writable destination stream.</param>
    /// <param name="options">Target format, explicit export culture, and CSV formatting options.</param>
    /// <param name="sensitivities">Optional pre-computed sensitivity analyses.</param>
    /// <param name="cancellationToken">Token used to cancel the export operation.</param>
    /// <returns>A task representing the asynchronous export operation.</returns>
    public Task ExportAsync(
        AhpProject project,
        AhpEvaluationResult result,
        Stream output,
        ExportOptions options,
        IReadOnlyList<SensitivityAnalysisResult>? sensitivities = null,
        CancellationToken cancellationToken = default)
    {
        var document = _modelBuilder.Build(project, result, options, sensitivities);
        var exporter = GetExporter(options.Format);
        return exporter.ExportAsync(document, output, options, cancellationToken);
    }
}
