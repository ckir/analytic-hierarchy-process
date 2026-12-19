// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Persistence;

/// <summary>
/// Abstracts asynchronous stream-based persistence so desktop and future WebAssembly hosts share identical codecs.
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Opens a readable stream for the specified logical path or identifier.
    /// </summary>
    /// <param name="location">Platform-specific path or storage handle identifier.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous open operation.</param>
    /// <returns>A readable stream containing the stored file bytes.</returns>
    Task<Stream> ReadAsync(string location, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes all content from <paramref name="content"/> to the specified logical path or identifier.
    /// </summary>
    /// <param name="location">Platform-specific destination path or storage handle identifier.</param>
    /// <param name="content">Stream positioned at the beginning of the bytes to persist.</param>
    /// <param name="cancellationToken">Token used to cancel the asynchronous write operation.</param>
    /// <returns>A task representing the asynchronous write operation.</returns>
    Task WriteAsync(string location, Stream content, CancellationToken cancellationToken = default);
}
