// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Persistence;

/// <summary>
/// Stable error codes returned or thrown by AHP persistence serialization and group merge operations.
/// </summary>
public enum PersistenceErrorCode
{
    /// <summary>
    /// Input stream does not contain well-formed JSON matching the expected structure.
    /// </summary>
    InvalidJson,

    /// <summary>
    /// Document declares a schema version not supported by this application build.
    /// </summary>
    UnsupportedSchemaVersion,

    /// <summary>
    /// Deserialized data violates domain or matrix integrity constraints.
    /// </summary>
    ValidationFailed,

    /// <summary>
    /// Evaluator package belongs to a different project identifier.
    /// </summary>
    ProjectIdMismatch,

    /// <summary>
    /// Evaluator package hierarchy structure hash does not match the target project.
    /// </summary>
    StructureHashMismatch,

    /// <summary>
    /// Target project already contains an evaluator with the same identifier and overwrite was disabled.
    /// </summary>
    DuplicateEvaluatorId,
}
