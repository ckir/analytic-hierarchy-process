// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

namespace Ahp.Core.Models;

/// <summary>
/// Positive reciprocal pairwise comparison matrix enforcing <c>a[i,i] = 1</c> and <c>a[j,i] = 1 / a[i,j]</c>.
/// </summary>
public sealed class PairwiseMatrix
{
    private const double DiagonalTolerance = 1e-12;
    private const double ReciprocityTolerance = 1e-6;

    private readonly Guid[] _itemIds;
    private readonly Dictionary<Guid, int> _itemIndexMap;
    private readonly double[,] _values;

    /// <summary>
    /// Initializes a new identity reciprocal pairwise comparison matrix for the specified ordered items.
    /// </summary>
    /// <param name="itemIds">Ordered list of unique item identifiers represented by the matrix rows and columns.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="itemIds"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="itemIds"/> contains duplicate identifiers.</exception>
    public PairwiseMatrix(IReadOnlyList<Guid> itemIds)
    {
        ArgumentNullException.ThrowIfNull(itemIds);

        _itemIds = new Guid[itemIds.Count];
        _itemIndexMap = new Dictionary<Guid, int>(itemIds.Count);
        for (var i = 0; i < itemIds.Count; i++)
        {
            var id = itemIds[i];
            if (!_itemIndexMap.TryAdd(id, i))
            {
                throw new ArgumentException($"Duplicate item identifier '{id}' is not allowed in a pairwise matrix.", nameof(itemIds));
            }

            _itemIds[i] = id;
        }

        _values = new double[_itemIds.Length, _itemIds.Length];
        for (var i = 0; i < _itemIds.Length; i++)
        {
            for (var j = 0; j < _itemIds.Length; j++)
            {
                _values[i, j] = 1.0;
            }
        }
    }

    /// <summary>
    /// Gets the ordered list of item identifiers represented by this matrix.
    /// </summary>
    public IReadOnlyList<Guid> ItemIds => _itemIds;

    /// <summary>
    /// Gets the dimension (<c>n</c>) of this square matrix.
    /// </summary>
    public int Order => _itemIds.Length;

    /// <summary>
    /// Gets the pairwise comparison value comparing row item <paramref name="row"/> against column item <paramref name="col"/>.
    /// </summary>
    /// <param name="row">Zero-based row index.</param>
    /// <param name="col">Zero-based column index.</param>
    /// <returns>The positive pairwise ratio <c>a[row, col]</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when either index is outside <c>[0, Order)</c>.</exception>
    public double this[int row, int col]
    {
        get
        {
            ValidateIndex(row, nameof(row));
            ValidateIndex(col, nameof(col));
            return _values[row, col];
        }
    }

    /// <summary>
    /// Sets the comparison ratio comparing <paramref name="row"/> against <paramref name="col"/>
    /// and automatically updates its reciprocal entry <c>a[col, row] = 1 / value</c>.
    /// </summary>
    /// <param name="row">Zero-based row index.</param>
    /// <param name="col">Zero-based column index.</param>
    /// <param name="value">Strictly positive finite ratio. Diagonal entries must equal <c>1.0</c>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when either index is out of range, when <paramref name="value"/> is non-finite or non-positive,
    /// or when a diagonal entry differs from <c>1.0</c>.
    /// </exception>
    public void SetComparison(int row, int col, double value)
    {
        ValidateIndex(row, nameof(row));
        ValidateIndex(col, nameof(col));

        if (!double.IsFinite(value) || value <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Pairwise comparison values must be finite and strictly positive.");
        }

        if (row == col)
        {
            if (Math.Abs(value - 1.0) > DiagonalTolerance)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Diagonal entries of a reciprocal pairwise matrix must equal 1.0.");
            }

            _values[row, col] = 1.0;
            return;
        }

        _values[row, col] = value;
        _values[col, row] = 1.0 / value;
    }

    /// <summary>
    /// Sets the comparison ratio between two items identified by their stable identifiers
    /// and automatically updates the reciprocal entry.
    /// </summary>
    /// <param name="leftItemId">Identifier of the row item.</param>
    /// <param name="rightItemId">Identifier of the column item.</param>
    /// <param name="value">Strictly positive finite comparison ratio.</param>
    /// <exception cref="KeyNotFoundException">Thrown when either item identifier is not present in this matrix.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> violates matrix constraints.</exception>
    public void SetComparison(Guid leftItemId, Guid rightItemId, double value)
    {
        var row = GetItemIndex(leftItemId, nameof(leftItemId));
        var col = GetItemIndex(rightItemId, nameof(rightItemId));
        SetComparison(row, col, value);
    }

    /// <summary>
    /// Gets the comparison ratio comparing <paramref name="leftItemId"/> against <paramref name="rightItemId"/>.
    /// </summary>
    /// <param name="leftItemId">Identifier of the row item.</param>
    /// <param name="rightItemId">Identifier of the column item.</param>
    /// <returns>The positive comparison ratio <c>a[left, right]</c>.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when either item identifier is not present in this matrix.</exception>
    public double GetComparison(Guid leftItemId, Guid rightItemId)
    {
        var row = GetItemIndex(leftItemId, nameof(leftItemId));
        var col = GetItemIndex(rightItemId, nameof(rightItemId));
        return _values[row, col];
    }

    /// <summary>
    /// Creates an independent deep copy of this matrix.
    /// </summary>
    /// <returns>A new <see cref="PairwiseMatrix"/> with identical item IDs and comparison values.</returns>
    public PairwiseMatrix Clone()
    {
        var copy = new PairwiseMatrix(_itemIds);
        for (var i = 0; i < _itemIds.Length; i++)
        {
            for (var j = 0; j < _itemIds.Length; j++)
            {
                copy._values[i, j] = _values[i, j];
            }
        }

        return copy;
    }

    /// <summary>
    /// Creates a new identity matrix (all entries equal to <c>1.0</c>) for the specified items.
    /// </summary>
    /// <param name="itemIds">Ordered unique item identifiers.</param>
    /// <returns>An identity <see cref="PairwiseMatrix"/>.</returns>
    public static PairwiseMatrix CreateIdentity(IReadOnlyList<Guid> itemIds)
    {
        return new PairwiseMatrix(itemIds);
    }

    /// <summary>
    /// Constructs a validated reciprocal pairwise comparison matrix from raw numeric entries.
    /// </summary>
    /// <param name="itemIds">Ordered unique item identifiers.</param>
    /// <param name="values">Square matrix of strictly positive reciprocal values matching <paramref name="itemIds"/> count.</param>
    /// <returns>A validated <see cref="PairwiseMatrix"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="itemIds"/> or <paramref name="values"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when dimensions do not match, any entry is non-positive/non-finite, diagonal entries differ from 1,
    /// or off-diagonal entries violate reciprocity (<c>|a[i,j] * a[j,i] - 1| &gt; 1e-6</c>).
    /// </exception>
    public static PairwiseMatrix FromValues(IReadOnlyList<Guid> itemIds, double[,] values)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        ArgumentNullException.ThrowIfNull(values);

        var n = itemIds.Count;
        if (values.GetLength(0) != n || values.GetLength(1) != n)
        {
            throw new ArgumentException($"Matrix values must be a {n}x{n} square array matching itemIds count.", nameof(values));
        }

        var matrix = new PairwiseMatrix(itemIds);
        for (var i = 0; i < n; i++)
        {
            for (var j = 0; j < n; j++)
            {
                var v = values[i, j];
                if (!double.IsFinite(v) || v <= 0.0)
                {
                    throw new ArgumentException($"Matrix entry [{i}, {j}] must be finite and strictly positive (got {v}).", nameof(values));
                }

                if (i == j && Math.Abs(v - 1.0) > ReciprocityTolerance)
                {
                    throw new ArgumentException($"Diagonal entry [{i}, {i}] must equal 1.0 (got {v}).", nameof(values));
                }
            }
        }

        for (var i = 0; i < n; i++)
        {
            for (var j = i + 1; j < n; j++)
            {
                var product = values[i, j] * values[j, i];
                if (Math.Abs(product - 1.0) > ReciprocityTolerance)
                {
                    throw new ArgumentException(
                        $"Entries [{i}, {j}] ({values[i, j]}) and [{j}, {i}] ({values[j, i]}) violate reciprocity.",
                        nameof(values));
                }

                matrix._values[i, j] = values[i, j];
                matrix._values[j, i] = values[j, i];
            }
        }

        return matrix;
    }

    private void ValidateIndex(int index, string paramName)
    {
        if (index < 0 || index >= _itemIds.Length)
        {
            throw new ArgumentOutOfRangeException(paramName, index, $"Index must be between 0 and {_itemIds.Length - 1}.");
        }
    }

    private int GetItemIndex(Guid itemId, string paramName)
    {
        if (!_itemIndexMap.TryGetValue(itemId, out var index))
        {
            throw new KeyNotFoundException($"Item identifier '{itemId}' (parameter '{paramName}') was not found in this matrix.");
        }

        return index;
    }
}
