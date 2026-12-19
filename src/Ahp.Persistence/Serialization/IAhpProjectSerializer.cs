// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Persistence.Serialization;

/// <summary>
/// Defines asynchronous stream-based serialization and deserialization contracts for AHP projects
/// and portable evaluator judgment packages.
/// </summary>
public interface IAhpProjectSerializer
{
    /// <summary>
    /// Serializes a full <see cref="AhpProject"/> into a versioned JSON stream.
    /// </summary>
    /// <param name="project">Project to serialize.</param>
    /// <param name="output">Writable destination stream.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous write.</param>
    /// <returns>A task representing the asynchronous serialization operation.</returns>
    Task SerializeProjectAsync(AhpProject project, Stream output, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deserializes and validates a versioned AHP project JSON stream.
    /// </summary>
    /// <param name="input">Readable source stream containing <c>.ahp.json</c> data.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous read.</param>
    /// <returns>The validated <see cref="AhpProject"/> instance.</returns>
    /// <exception cref="PersistenceException">Thrown when JSON is malformed, schema version is unsupported, or validation fails.</exception>
    Task<AhpProject> DeserializeProjectAsync(Stream input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Serializes a single evaluator's judgments as a portable <c>.ahp-eval.json</c> package bound to the project structure hash.
    /// </summary>
    /// <param name="project">Owning project supplying ID, title, and structure hash.</param>
    /// <param name="evaluator">Evaluator profile to export.</param>
    /// <param name="output">Writable destination stream.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous write.</param>
    /// <returns>A task representing the asynchronous serialization operation.</returns>
    Task SerializeEvaluatorPackageAsync(
        AhpProject project,
        EvaluatorProfile evaluator,
        Stream output,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deserializes and validates a portable <c>.ahp-eval.json</c> evaluator package stream.
    /// </summary>
    /// <param name="input">Readable source stream containing evaluator package JSON.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous read.</param>
    /// <returns>The validated <see cref="EvaluatorPackage"/> instance.</returns>
    /// <exception cref="PersistenceException">Thrown when JSON is malformed, schema version is unsupported, or validation fails.</exception>
    Task<EvaluatorPackage> DeserializeEvaluatorPackageAsync(Stream input, CancellationToken cancellationToken = default);
}
