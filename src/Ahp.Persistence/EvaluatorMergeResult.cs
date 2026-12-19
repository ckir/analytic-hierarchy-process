// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Persistence;

/// <summary>
/// Outcome returned by <see cref="GroupEvaluatorMerger.Merge"/> when importing an evaluator package into a project.
/// </summary>
/// <param name="Succeeded"><see langword="true"/> if the evaluator profile was merged successfully.</param>
/// <param name="ErrorCode">Structured failure reason when <paramref name="Succeeded"/> is <see langword="false"/>.</param>
/// <param name="Message">Diagnostic message describing the merge outcome.</param>
/// <param name="ReplacedExisting"><see langword="true"/> if an existing evaluator with the same ID was overwritten.</param>
public sealed record EvaluatorMergeResult(
    bool Succeeded,
    PersistenceErrorCode? ErrorCode,
    string Message,
    bool ReplacedExisting);
