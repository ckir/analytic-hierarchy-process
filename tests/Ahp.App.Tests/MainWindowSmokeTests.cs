// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.App.ViewModels;
using Avalonia;
using Avalonia.Headless.XUnit;
using Xunit;

namespace Ahp.App.Tests;

public sealed class MainWindowSmokeTests
{
    [AvaloniaFact]
    public void MainWindow_OpensWithExpectedTitleAndNavigatesAllSections()
    {
        var vm = new MainViewModel();
        var window = new MainWindow(vm);
        try
        {
            window.Show();
            Assert.Contains("Analytic Hierarchy Process (AHP)", window.Title, StringComparison.Ordinal);

            foreach (var section in Enum.GetValues<WorkspaceSection>())
            {
                vm.Navigate(section);
                window.Measure(new Size(1360, 840));
                window.Arrange(new Rect(0, 0, 1360, 840));
                window.UpdateLayout();
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void MainWindow_SwitchesLanguageAndThemeLive()
    {
        var vm = new MainViewModel();
        var window = new MainWindow(vm);
        try
        {
            window.Show();

            vm.SetLanguage("el");
            Assert.Contains("Αναλυτική Ιεραρχική Διαδικασία (AHP)", window.Title, StringComparison.Ordinal);

            vm.SetLanguage("ja");
            Assert.Contains("階層分析法 (AHP)", window.Title, StringComparison.Ordinal);

            vm.SelectedThemeOption = vm.ThemeOptions.First(static o => o.Value == AppThemeMode.Dark);
            Assert.Equal(AppThemeMode.Dark, vm.SelectedThemeMode);

            vm.SelectedThemeOption = vm.ThemeOptions.First(static o => o.Value == AppThemeMode.Light);
            Assert.Equal(AppThemeMode.Light, vm.SelectedThemeMode);
        }
        finally
        {
            window.Close();
        }
    }
}
