// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Globalization;
using System.Text;
using Ahp.App.Services;
using Ahp.App.ViewModels;
using Ahp.Core.Engine;
using Ahp.Core.Models;
using Ahp.Core.Sensitivity;
using Ahp.Export;
using Ahp.Localization;
using Ahp.Persistence.Serialization;
using Xunit;

namespace Ahp.App.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public void Constructor_LoadsSampleProjectWithConsistentResults()
    {
        var vm = CreateViewModel();

        Assert.Equal("Cloud Platform Selection", vm.ProjectTitle);
        Assert.Equal(4, vm.CriteriaRows.Count); // Cost, Quality, Reliability, Features
        Assert.Equal(3, vm.AlternativeRows.Count);
        Assert.Equal(2, vm.EvaluatorRows.Count);
        Assert.Equal(3, vm.RankedAlternativeRows.Count);
        Assert.True(vm.IsOverallConsistent);
        Assert.False(vm.IsDirty);
    }

    [Fact]
    public void HierarchyEdits_RecalculateAndSupportUndoRedo()
    {
        var vm = CreateViewModel();
        var initialCritCount = vm.CriteriaRows.Count;
        var initialAltCount = vm.AlternativeRows.Count;

        vm.CriterionNameInput = "Security";
        vm.AddCriterion();
        Assert.Equal(initialCritCount + 1, vm.CriteriaRows.Count);
        Assert.True(vm.CanUndo);
        Assert.True(vm.IsDirty);

        vm.AlternativeNameInput = "Cloud Delta";
        vm.AddAlternative();
        Assert.Equal(initialAltCount + 1, vm.AlternativeRows.Count);
        Assert.Equal(initialAltCount + 1, vm.RankedAlternativeRows.Count);

        vm.Undo();
        Assert.Equal(initialAltCount, vm.AlternativeRows.Count);
        Assert.True(vm.CanRedo);

        vm.Undo();
        Assert.Equal(initialCritCount, vm.CriteriaRows.Count);

        vm.Redo();
        Assert.Equal(initialCritCount + 1, vm.CriteriaRows.Count);
    }

    [Fact]
    public void PairwiseSliderAndAdvisor_UpdateMatrixConsistency()
    {
        var vm = CreateViewModel();

        // Select the Cost alternative matrix (3x3) where perturbation creates CR > 0.
        var costAltTarget = vm.MatrixTargetOptions.First(static m => m.Key.Scope == MatrixScope.Alternatives && m.Label.Contains("Cost", StringComparison.Ordinal));
        vm.SelectedMatrixTarget = costAltTarget;
        Assert.Equal(3, vm.SliderRows.Count);

        // Create a strongly inconsistent 3x3 judgment: A >> B (9), B >> C (9), C >> A (9).
        vm.SliderRows[0].SliderPosition = -8; // A 9x B
        vm.SliderRows[2].SliderPosition = -8; // B 9x C
        vm.SliderRows[1].SliderPosition = 8;  // C 9x A

        Assert.False(vm.IsActiveMatrixConsistent);
        Assert.True(vm.HasInconsistencySuggestions);

        var crBefore = vm.EvaluationResult.MatrixResults[costAltTarget.Key].ConsistencyRatio;
        vm.ApplyInconsistencySuggestion(vm.InconsistencyItems[0]);
        var crAfter = vm.EvaluationResult.MatrixResults[costAltTarget.Key].ConsistencyRatio;
        Assert.True(crAfter < crBefore, $"Expected CR to decrease after advisor suggestion ({crBefore} -> {crAfter}).");
    }

    [Fact]
    public void SetLanguage_UpdatesLocalizedStringsImmediatelyWithoutChangingCurrentUiCulture()
    {
        var originalUiCulture = CultureInfo.CurrentUICulture;
        var vm = CreateViewModel();
        var enTitle = vm.Loc.AppTitle;

        vm.SetLanguage("el");
        var elTitle = vm.Loc.AppTitle;
        Assert.NotEqual(enTitle, elTitle);
        Assert.Contains(elTitle, vm.WindowTitle, StringComparison.Ordinal);

        vm.SetLanguage("ja");
        var jaTitle = vm.Loc.AppTitle;
        Assert.NotEqual(elTitle, jaTitle);
        Assert.Contains(jaTitle, vm.WindowTitle, StringComparison.Ordinal);

        Assert.Equal(originalUiCulture, CultureInfo.CurrentUICulture);
    }

    [Fact]
    public void RatingsMode_SupportsAddingIntensitiesAndAssigningAlternativeRatings()
    {
        var vm = CreateViewModel();
        vm.SelectedEvaluationModeOption = vm.EvaluationModeOptions.First(static o => o.Value == EvaluationMode.Ratings);

        Assert.True(vm.IsRatingsMode);
        Assert.Contains(vm.MatrixTargetOptions, static m => m.Key.Scope == MatrixScope.RatingIntensities);

        var leafTarget = vm.MatrixTargetOptions.First(static m => m.Key.Scope == MatrixScope.RatingIntensities);
        vm.SelectedMatrixTarget = leafTarget;
        Assert.True(vm.ShowRatingAssignments);
        Assert.Equal(3, vm.RatingAssignmentRows.Count);

        var leafRow = vm.CriteriaRows.First(static c => c.IsLeaf);
        vm.SelectedCriterion = leafRow;
        var initialIntensities = vm.IntensityRows.Count;
        vm.IntensityNameInput = "Outstanding";
        vm.AddIntensity();
        Assert.Equal(initialIntensities + 1, vm.IntensityRows.Count);
    }

    [Fact]
    public async Task SaveOpenExportAndGroupMerge_WorkThroughDialogService()
    {
        var fakeDialogs = new FakeDialogService();
        var vm = CreateViewModel(fakeDialogs);

        // Save and reopen project
        await vm.SaveProjectAsync();
        Assert.NotNull(fakeDialogs.LastSavedBytes);
        Assert.False(vm.IsDirty);

        vm.NewProject();
        Assert.Equal("New AHP Study", vm.ProjectTitle);

        fakeDialogs.NextOpenBytes = fakeDialogs.LastSavedBytes;
        await vm.OpenProjectAsync();
        Assert.Equal("Cloud Platform Selection", vm.ProjectTitle);

        // Export Greek PDF while UI stays in English
        vm.SetLanguage("en");
        vm.SelectedExportLanguage = vm.LanguageOptions.First(static l => l.Code == "el");
        vm.SelectedExportFormatOption = vm.ExportFormatOptions.First(static f => f.Value == ExportFormat.Pdf);
        await vm.ExportReportAsync();

        Assert.NotNull(fakeDialogs.LastExportedBytes);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(fakeDialogs.LastExportedBytes!, 0, 5));
        Assert.Equal("en", vm.Loc.CurrentCultureCode);

        // Export evaluator package and re-import cleanly
        await vm.ExportEvaluatorPackageAsync();
        fakeDialogs.NextOpenBytes = fakeDialogs.LastSavedBytes; // reuse slot check via evaluator buffer
        fakeDialogs.NextOpenBytes = fakeDialogs.LastEvaluatorBytes;
        await vm.ImportEvaluatorPackageAsync();
        Assert.False(vm.IsStatusError);

        // Drift hierarchy -> import should fail with mismatch error
        vm.AddAlternative();
        fakeDialogs.NextOpenBytes = fakeDialogs.LastEvaluatorBytes;
        await vm.ImportEvaluatorPackageAsync();
        Assert.True(vm.IsStatusError);
    }

    private static MainViewModel CreateViewModel(IWorkbenchDialogService? dialogService = null) => new(
        new AhpCalculator(),
        new SensitivityAnalyzer(),
        new ResxLocalizationService(),
        new JsonAhpProjectSerializer(),
        new AhpExportService(),
        dialogService ?? new FakeDialogService());

    private sealed class FakeDialogService : IWorkbenchDialogService
    {
        public byte[]? LastSavedBytes { get; private set; }
        public byte[]? LastEvaluatorBytes { get; private set; }
        public byte[]? LastExportedBytes { get; private set; }
        public byte[]? NextOpenBytes { get; set; }

        public Task<Stream?> OpenProjectFileAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(NextOpenBytes is null ? null : new MemoryStream(NextOpenBytes));

        public Task<Stream?> SaveProjectFileAsync(string suggestedFileName, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(new CaptureStream(bytes => LastSavedBytes = bytes));

        public Task<Stream?> OpenEvaluatorPackageAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(NextOpenBytes is null ? null : new MemoryStream(NextOpenBytes));

        public Task<Stream?> SaveEvaluatorPackageAsync(string suggestedFileName, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(new CaptureStream(bytes => LastEvaluatorBytes = bytes));

        public Task<Stream?> SaveExportFileAsync(string suggestedFileName, string extension, string formatName, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream?>(new CaptureStream(bytes => LastExportedBytes = bytes));
    }

    private sealed class CaptureStream(Action<byte[]> onDispose) : MemoryStream
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                onDispose(ToArray());
            }

            base.Dispose(disposing);
        }
    }
}
