// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.App.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;

namespace Ahp.App;

/// <summary>
/// Primary desktop shell window hosting the AHP decision-analysis workbench.
/// </summary>
public partial class MainWindow : Window
{
    private MainViewModel? _viewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class with a default <see cref="MainViewModel"/>.
    /// </summary>
    public MainWindow()
        : this(new MainViewModel())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class bound to <paramref name="viewModel"/>.
    /// </summary>
    /// <param name="viewModel">Primary workbench ViewModel.</param>
    public MainWindow(MainViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        AttachViewModel(viewModel);
    }

    private void AttachViewModel(MainViewModel viewModel)
    {
        if (_viewModel is not null)
        {
            _viewModel.ThemeChanged -= OnThemeChanged;
        }

        _viewModel = viewModel;
        DataContext = viewModel;
        _viewModel.ThemeChanged += OnThemeChanged;
        ApplyTheme(viewModel.SelectedThemeMode);
    }

    private void OnThemeChanged(object? sender, AppThemeMode mode) => ApplyTheme(mode);

    private static void ApplyTheme(AppThemeMode mode)
    {
        if (Application.Current is null)
        {
            return;
        }

        Application.Current.RequestedThemeVariant = mode switch
        {
            AppThemeMode.Light => ThemeVariant.Light,
            AppThemeMode.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default,
        };
    }
}
