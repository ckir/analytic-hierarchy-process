// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Persistence;

/// <summary>
/// Shared file format constants for AHP project and evaluator package persistence.
/// </summary>
public static class PersistenceConstants
{
    /// <summary>
    /// Current JSON schema version written for new project and evaluator files.
    /// </summary>
    public const int CurrentSchemaVersion = 1;

    /// <summary>
    /// Standard file extension for full AHP project files.
    /// </summary>
    public const string ProjectFileExtension = ".ahp.json";

    /// <summary>
    /// Standard file extension for individual evaluator judgment packages used in offline group merges.
    /// </summary>
    public const string EvaluatorFileExtension = ".ahp-eval.json";
}
