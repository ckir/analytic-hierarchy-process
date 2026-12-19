// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.App.Services;

/// <summary>
/// Abstracts platform file open/save dialogs as asynchronous stream factories so ViewModels remain
/// completely independent of desktop <c>System.IO.File</c> APIs and future WebAssembly hosts can plug in directly.
/// </summary>
public interface IWorkbenchDialogService
{
    /// <summary>Opens a readable stream for an existing <c>.ahp.json</c> project file, or <see langword="null"/> if cancelled.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Readable stream or <see langword="null"/>.</returns>
    Task<Stream?> OpenProjectFileAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens a writable stream for saving an <c>.ahp.json</c> project file, or <see langword="null"/> if cancelled.</summary>
    /// <param name="suggestedFileName">Default file name shown in the dialog.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Writable stream or <see langword="null"/>.</returns>
    Task<Stream?> SaveProjectFileAsync(string suggestedFileName, CancellationToken cancellationToken = default);

    /// <summary>Opens a readable stream for an <c>.ahp-eval.json</c> evaluator package, or <see langword="null"/> if cancelled.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Readable stream or <see langword="null"/>.</returns>
    Task<Stream?> OpenEvaluatorPackageAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens a writable stream for exporting an <c>.ahp-eval.json</c> evaluator package, or <see langword="null"/> if cancelled.</summary>
    /// <param name="suggestedFileName">Default file name shown in the dialog.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Writable stream or <see langword="null"/>.</returns>
    Task<Stream?> SaveEvaluatorPackageAsync(string suggestedFileName, CancellationToken cancellationToken = default);

    /// <summary>Opens a writable stream for exporting a formatted report, or <see langword="null"/> if cancelled.</summary>
    /// <param name="suggestedFileName">Default file name shown in the dialog.</param>
    /// <param name="extension">File extension including leading dot (for example, <c>.pdf</c>).</param>
    /// <param name="formatName">Human-readable format filter label.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Writable stream or <see langword="null"/>.</returns>
    Task<Stream?> SaveExportFileAsync(
        string suggestedFileName,
        string extension,
        string formatName,
        CancellationToken cancellationToken = default);
}
