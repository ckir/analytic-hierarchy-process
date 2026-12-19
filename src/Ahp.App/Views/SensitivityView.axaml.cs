// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.App.ViewModels;
using Avalonia.Controls;

namespace Ahp.App.Views;

/// <summary>
/// View providing interactive one-way criterion weight sensitivity analysis and exact rank-reversal crossovers.
/// </summary>
public partial class SensitivityView : UserControl
{
    private MainViewModel? _attachedViewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="SensitivityView"/> class.
    /// </summary>
    public SensitivityView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (_attachedViewModel is not null)
        {
            _attachedViewModel.ChartsInvalidated -= OnChartsInvalidated;
        }

        _attachedViewModel = DataContext as MainViewModel;
        if (_attachedViewModel is not null)
        {
            SensitivityChart.RenderCallback = _attachedViewModel.RenderSensitivityChart;
            _attachedViewModel.ChartsInvalidated += OnChartsInvalidated;
            OnChartsInvalidated(this, EventArgs.Empty);
        }
        else
        {
            SensitivityChart.RenderCallback = null;
        }
    }

    private void OnChartsInvalidated(object? sender, EventArgs e) => SensitivityChart.InvalidateChart();
}
