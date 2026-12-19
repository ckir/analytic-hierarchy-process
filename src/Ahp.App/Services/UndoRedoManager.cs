// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;

namespace Ahp.App.Services;

/// <summary>
/// Bounded snapshot-based undo/redo history manager for <see cref="AhpProject"/> edits.
/// </summary>
public sealed class UndoRedoManager
{
    private readonly int _maxDepth;
    private readonly LinkedList<AhpProject> _undoStack = new();
    private readonly Stack<AhpProject> _redoStack = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="UndoRedoManager"/> class.
    /// </summary>
    /// <param name="maxDepth">Maximum number of undo snapshots retained (defaults to 50).</param>
    public UndoRedoManager(int maxDepth = 50)
    {
        if (maxDepth < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDepth), maxDepth, "Undo history depth must be at least 1.");
        }

        _maxDepth = maxDepth;
    }

    /// <summary>
    /// Gets a value indicating whether at least one undo snapshot is available.
    /// </summary>
    public bool CanUndo => _undoStack.Count > 0;

    /// <summary>
    /// Gets a value indicating whether at least one redo snapshot is available.
    /// </summary>
    public bool CanRedo => _redoStack.Count > 0;

    /// <summary>
    /// Records a deep clone of <paramref name="beforeEdit"/> prior to mutating the active project
    /// and clears the redo stack.
    /// </summary>
    /// <param name="beforeEdit">Project state immediately before the edit is applied.</param>
    public void RecordState(AhpProject beforeEdit)
    {
        ArgumentNullException.ThrowIfNull(beforeEdit);

        _undoStack.AddLast(ProjectCloner.Clone(beforeEdit));
        while (_undoStack.Count > _maxDepth)
        {
            _undoStack.RemoveFirst();
        }

        _redoStack.Clear();
    }

    /// <summary>
    /// Pops the most recent undo snapshot and pushes a clone of <paramref name="current"/> onto the redo stack.
    /// </summary>
    /// <param name="current">Current project state before undoing.</param>
    /// <returns>The restored project snapshot, or <see langword="null"/> if nothing can be undone.</returns>
    public AhpProject? Undo(AhpProject current)
    {
        ArgumentNullException.ThrowIfNull(current);

        if (_undoStack.Last is null)
        {
            return null;
        }

        var previous = _undoStack.Last.Value;
        _undoStack.RemoveLast();
        _redoStack.Push(ProjectCloner.Clone(current));
        return ProjectCloner.Clone(previous);
    }

    /// <summary>
    /// Pops the most recent redo snapshot and pushes a clone of <paramref name="current"/> onto the undo stack.
    /// </summary>
    /// <param name="current">Current project state before redoing.</param>
    /// <returns>The restored project snapshot, or <see langword="null"/> if nothing can be redone.</returns>
    public AhpProject? Redo(AhpProject current)
    {
        ArgumentNullException.ThrowIfNull(current);

        if (_redoStack.Count == 0)
        {
            return null;
        }

        var next = _redoStack.Pop();
        _undoStack.AddLast(ProjectCloner.Clone(current));
        return ProjectCloner.Clone(next);
    }

    /// <summary>
    /// Clears both undo and redo stacks.
    /// </summary>
    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();
    }
}
