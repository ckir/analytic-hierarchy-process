// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Persistence;

/// <summary>
/// Exception thrown when loading, validating, or saving an AHP project or evaluator package fails.
/// </summary>
public sealed class PersistenceException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PersistenceException"/> class.
    /// </summary>
    /// <param name="errorCode">Machine-readable persistence failure classification.</param>
    /// <param name="message">Human-readable diagnostic description of the failure.</param>
    /// <param name="innerException">Optional underlying exception that caused this failure.</param>
    public PersistenceException(PersistenceErrorCode errorCode, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Gets the structured error code classifying this failure.
    /// </summary>
    public PersistenceErrorCode ErrorCode { get; }
}
