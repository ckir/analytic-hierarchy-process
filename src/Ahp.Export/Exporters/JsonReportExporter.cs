// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Text.Json;
using System.Text.Json.Serialization;
using Ahp.Export.Models;

namespace Ahp.Export.Exporters;

/// <summary>
/// Exports a structured, invariant-number JSON representation of an <see cref="AhpReportDocument"/>.
/// </summary>
public sealed class JsonReportExporter : IReportExporter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <inheritdoc />
    public ExportFormat Format => ExportFormat.Json;

    /// <inheritdoc />
    public string FileExtension => ".json";

    /// <inheritdoc />
    public async Task ExportAsync(
        AhpReportDocument document,
        Stream output,
        ExportOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(options);

        var payload = new
        {
            reportLanguage = options.Culture.Name,
            document.Title,
            document.Goal,
            document.Description,
            document.GeneratedAtUtc,
            document.EvaluationMode,
            document.PrioritizationMethod,
            document.SynthesisMode,
            document.GroupAggregationMethod,
            document.ConsistencyThreshold,
            document.MaxConsistencyRatio,
            document.IsOverallConsistent,
            document.GroupConsensusIndex,
            alternatives = document.Alternatives,
            criteria = document.Criteria,
            matrices = document.Matrices.Select(static m => new
            {
                scope = m.Key.Scope,
                ownerId = m.Key.OwnerId,
                m.Title,
                m.ItemLabels,
                values = ToJagged(m.Values),
                m.Result.Weights,
                m.Result.IdealizedWeights,
                m.Result.LambdaMax,
                m.Result.ConsistencyIndex,
                m.Result.RandomIndex,
                m.Result.ConsistencyRatio,
                m.Result.IsConsistent,
                m.Result.TopInconsistencies,
            }),
            evaluators = document.Evaluators,
            sensitivityAnalyses = document.SensitivityAnalyses,
            validationIssues = document.ValidationIssues,
            document.FooterNotice,
        };

        await JsonSerializer.SerializeAsync(output, payload, SerializerOptions, cancellationToken).ConfigureAwait(false);
    }

    private static double[][] ToJagged(double[,] matrix)
    {
        var rows = matrix.GetLength(0);
        var cols = matrix.GetLength(1);
        var jagged = new double[rows][];
        for (var r = 0; r < rows; r++)
        {
            var row = new double[cols];
            for (var c = 0; c < cols; c++)
            {
                row[c] = matrix[r, c];
            }

            jagged[r] = row;
        }

        return jagged;
    }
}
