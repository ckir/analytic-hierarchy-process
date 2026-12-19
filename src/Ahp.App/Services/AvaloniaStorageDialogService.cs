// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace Ahp.App.Services;

/// <summary>
/// Cross-platform <see cref="IWorkbenchDialogService"/> backed by Avalonia's <see cref="IStorageProvider"/>,
/// compatible with Windows, macOS, Linux, and future WebAssembly browser hosts.
/// </summary>
public sealed class AvaloniaStorageDialogService : IWorkbenchDialogService
{
    private readonly Func<TopLevel?> _topLevelProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="AvaloniaStorageDialogService"/> class.
    /// </summary>
    /// <param name="topLevelProvider">Delegate returning the active Avalonia <see cref="TopLevel"/> window or view.</param>
    public AvaloniaStorageDialogService(Func<TopLevel?> topLevelProvider)
    {
        ArgumentNullException.ThrowIfNull(topLevelProvider);
        _topLevelProvider = topLevelProvider;
    }

    /// <inheritdoc />
    public Task<Stream?> OpenProjectFileAsync(CancellationToken cancellationToken = default) =>
        OpenFileAsync("AHP Project (*.ahp.json)", ["*.ahp.json", "*.json"]);

    /// <inheritdoc />
    public Task<Stream?> SaveProjectFileAsync(string suggestedFileName, CancellationToken cancellationToken = default) =>
        SaveFileAsync(suggestedFileName, "ahp.json", "AHP Project (*.ahp.json)", ["*.ahp.json"]);

    /// <inheritdoc />
    public Task<Stream?> OpenEvaluatorPackageAsync(CancellationToken cancellationToken = default) =>
        OpenFileAsync("AHP Evaluator Package (*.ahp-eval.json)", ["*.ahp-eval.json", "*.json"]);

    /// <inheritdoc />
    public Task<Stream?> SaveEvaluatorPackageAsync(string suggestedFileName, CancellationToken cancellationToken = default) =>
        SaveFileAsync(suggestedFileName, "ahp-eval.json", "AHP Evaluator Package (*.ahp-eval.json)", ["*.ahp-eval.json"]);

    /// <inheritdoc />
    public Task<Stream?> SaveExportFileAsync(
        string suggestedFileName,
        string extension,
        string formatName,
        CancellationToken cancellationToken = default)
    {
        var cleanExt = extension.TrimStart('.');
        return SaveFileAsync(suggestedFileName, cleanExt, formatName, [$"*.{cleanExt}"]);
    }

    private async Task<Stream?> OpenFileAsync(string filterName, string[] patterns)
    {
        var provider = _topLevelProvider()?.StorageProvider;
        if (provider is null)
        {
            return null;
        }

        var files = await provider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType(filterName) { Patterns = patterns },
            ],
        });

        return files.Count > 0 ? await files[0].OpenReadAsync() : null;
    }

    private async Task<Stream?> SaveFileAsync(string suggestedFileName, string defaultExtension, string filterName, string[] patterns)
    {
        var provider = _topLevelProvider()?.StorageProvider;
        if (provider is null)
        {
            return null;
        }

        var file = await provider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            SuggestedFileName = suggestedFileName,
            DefaultExtension = defaultExtension,
            ShowOverwritePrompt = true,
            FileTypeChoices =
            [
                new FilePickerFileType(filterName) { Patterns = patterns },
            ],
        });

        return file is not null ? await file.OpenWriteAsync() : null;
    }
}
