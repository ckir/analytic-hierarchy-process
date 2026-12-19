// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Ahp.App.ViewModels;

/// <summary>
/// Non-generic display contract enabling compiled XAML bindings on combo-box option templates.
/// </summary>
public interface IChoiceOption
{
    /// <summary>Gets the localized display label for this option.</summary>
    string Label { get; }
}

/// <summary>
/// Represents one selectable language option in the UI or report-language dropdown.
/// </summary>
/// <param name="Code">BCP-47 culture code.</param>
/// <param name="DisplayName">Native language display name paired with its code.</param>
public sealed record LanguageOption(string Code, string DisplayName);

/// <summary>
/// Observable combo-box item pairing a strongly typed enum value with a dynamically localizable label.
/// </summary>
/// <typeparam name="T">Option value type.</typeparam>
public sealed partial class ChoiceOption<T> : ObservableObject, IChoiceOption
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChoiceOption{T}"/> class.
    /// </summary>
    /// <param name="value">Underlying typed value.</param>
    /// <param name="label">Initial localized display label.</param>
    public ChoiceOption(T value, string label)
    {
        Value = value;
        _label = label;
    }

    /// <summary>
    /// Gets the strongly typed value represented by this option.
    /// </summary>
    public T Value { get; }

    /// <summary>
    /// Backing field for the localized display label.
    /// </summary>
    [ObservableProperty]
    private string _label;
}

/// <summary>
/// Selectable pairwise comparison matrix entry shown in the Comparisons view dropdown.
/// </summary>
/// <param name="Key">Composite matrix scope/owner key.</param>
/// <param name="Label">Localized human-readable label for this matrix.</param>
public sealed record MatrixTargetOption(MatrixKey Key, string Label);
