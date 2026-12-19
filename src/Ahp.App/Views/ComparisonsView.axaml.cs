// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.App.ViewModels;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Ahp.App.Views;

/// <summary>
/// View hosting the dual Slider / Matrix pairwise comparison editors, live Consistency Ratio badge,
/// Inconsistency Advisor, and absolute Ratings assignment grid.
/// </summary>
public partial class ComparisonsView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ComparisonsView"/> class.
    /// </summary>
    public ComparisonsView()
    {
        InitializeComponent();
    }

    private void OnMatrixCellLostFocus(object? sender, RoutedEventArgs e)
    {
        if (sender is TextBox { DataContext: MatrixCellViewModel cell })
        {
            cell.Commit();
        }
    }
}
