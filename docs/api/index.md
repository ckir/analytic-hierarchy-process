<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# API Reference

Browse the complete XML-documented public API surface of all six `src/` assemblies using the left navigation menu:

- **Ahp.Core** — domain models, Saaty pairwise comparison solvers (`PrincipalEigenvector` & `RGMM`), consistency diagnostics, group aggregation (`AIJ` / `AIP`), consensus index, Ratings mode, and analytical sensitivity analysis.
- **Ahp.Localization** — 15-culture resource catalog (`SupportedCultures`, `StringKeys`, `ILocalizationService`) and embedded `Noto Sans` font assets.
- **Ahp.Persistence** — versioned `.ahp.json` and `.ahp-eval.json` codecs, `IFileStorage`, and `GroupEvaluatorMerger`.
- **Ahp.Export** — `AhpExportService`, report models, shared SkiaSharp `AhpChartRenderer`, `MultilingualTypefaceResolver`, and all 6 exporters (`PDF`, `JSON`, `CSV`, `Excel`, `Markdown`, `HTML`).
- **Ahp.App** — shared Avalonia 12 views, compiled-binding MVVM ViewModels, `SkiaChartControl`, `LocalizedStrings`, and `IWorkbenchDialogService`.
- **Ahp.Desktop** — thin Windows, macOS, and Linux desktop entry point.
