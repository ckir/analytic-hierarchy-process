// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.App.ViewModels;
using Avalonia.Controls;

namespace Ahp.App.Views;

/// <summary>
/// View presenting synthesized alternative rankings, criteria weights, and shared SkiaSharp vector charts.
/// </summary>
public partial class ResultsView : UserControl
{
    private MainViewModel? _attachedViewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="ResultsView"/> class.
    /// </summary>
    public ResultsView()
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
            PriorityChart.RenderCallback = _attachedViewModel.RenderPriorityBarChart;
            ContributionChart.RenderCallback = _attachedViewModel.RenderStackedContributionChart;
            _attachedViewModel.ChartsInvalidated += OnChartsInvalidated;
            OnChartsInvalidated(this, EventArgs.Empty);
        }
        else
        {
            PriorityChart.RenderCallback = null;
            ContributionChart.RenderCallback = null;
        }
    }

    private void OnChartsInvalidated(object? sender, EventArgs e)
    {
        PriorityChart.InvalidateChart();
        ContributionChart.InvalidateChart();
    }
}
