// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.Persistence;

/// <summary>
/// Portable single-evaluator judgment package (<c>.ahp-eval.json</c>) used for offline group merges.
/// </summary>
/// <param name="ProjectId">Identifier of the source project this evaluator package belongs to.</param>
/// <param name="ProjectTitle">Snapshot of the project title when the package was exported.</param>
/// <param name="StructureHash">Deterministic SHA-256 hierarchy digest used to detect structural drift on import.</param>
/// <param name="ExportedAtUtc">UTC timestamp indicating when the package was exported.</param>
/// <param name="Evaluator">Evaluator profile containing judgments and/or absolute ratings.</param>
public sealed record EvaluatorPackage(
    Guid ProjectId,
    string ProjectTitle,
    string StructureHash,
    DateTimeOffset ExportedAtUtc,
    EvaluatorProfile Evaluator);
