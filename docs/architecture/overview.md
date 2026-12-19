<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Architecture Overview

The **Analytic Hierarchy Process (AHP)** solution is organized as a strictly layered, acyclic **.NET 11** codebase designed for cross-platform desktop execution today (Windows, macOS, and Linux) and seamless **WebAssembly (WASM)** browser hosting in the future.

## Solution Layout

| Project | Role | Internal Dependencies |
|---|---|---|
| `src/Ahp.Core` | Pure domain models, Saaty eigenvector & RGMM solvers, consistency diagnostics, AIJ/AIP group aggregation, consensus index, Ratings idealization, and analytical sensitivity engine. | *(none)* |
| `src/Ahp.Localization` | 15-language `.resx` resource catalog (`121` string keys), explicit-culture `ILocalizationService` API, and embedded SIL OFL 1.1 `Noto Sans` Regular/Bold fonts. | *(none)* |
| `src/Ahp.Persistence` | Versioned `.ahp.json` / `.ahp-eval.json` codecs (`schemaVersion: 1`), `IFileStorage` abstraction, atomic desktop storage, and offline evaluator merging with SHA-256 `StructureHash` validation. | `Ahp.Core` |
| `src/Ahp.Export` | Shared `AhpChartRenderer` (SkiaSharp), `MultilingualTypefaceResolver`, report model builder, and 6 exporters (`PDF`, `JSON`, `CSV`, `Excel`, `Markdown`, `HTML`). | `Ahp.Core`, `Ahp.Localization` |
| `src/Ahp.App` | Shared Avalonia 12 UI views, compiled-binding MVVM ViewModels, undo/redo snapshot manager, `SkiaChartControl`, and `IWorkbenchDialogService`. | `Ahp.Core`, `Ahp.Localization`, `Ahp.Persistence`, `Ahp.Export` |
| `src/Ahp.Desktop` | Thin executable entry point hosting `Ahp.App` on Windows, macOS, and Linux via `Avalonia.Desktop`. | `Ahp.App` |

### Test Projects

| Project | Coverage Focus |
|---|---|
| `tests/Ahp.Core.Tests` | Saaty 3×3/4×4 eigenvector proofs, RGMM equivalence, Belton & Gear rank-reversal checks, Ratings mode, AIJ/AIP/consensus, and exact sensitivity crossovers. |
| `tests/Ahp.Localization.Tests` | 100% key and format-placeholder parity across all 15 `.resx` locales with `tryParents: false`. |
| `tests/Ahp.Persistence.Tests` | Round-trip serialization, atomic storage, schema versioning, and group merge drift detection. |
| `tests/Ahp.Export.Tests` | All 6 report exporters including multilingual PDF rendering across Latin, Greek, Cyrillic, and CJK scripts. |
| `tests/Ahp.App.Tests` | ViewModel workflows, undo/redo, live language switching, and headless Avalonia smoke tests across all 5 views. |

## Dependency Graph

```mermaid
flowchart TD
    Desktop["Ahp.Desktop (Win / macOS / Linux Host)"]
    App["Ahp.App (Shared Avalonia UI & ViewModels)"]
    Export["Ahp.Export (6 Exporters & SkiaSharp Charts)"]
    Persistence["Ahp.Persistence (JSON Codecs & Group Merge)"]
    Core["Ahp.Core (Pure .NET 11 AHP Engine)"]
    Localization["Ahp.Localization (15 Locales & Noto Sans)"]

    Desktop --> App
    App --> Core
    App --> Localization
    App --> Persistence
    App --> Export
    Export --> Core
    Export --> Localization
    Persistence --> Core
```

## WebAssembly (WASM) Readiness Seams

The desktop host is deliberately thin so a future `Ahp.Browser` target can reuse `Ahp.Core`, `Ahp.Localization`, `Ahp.Persistence`, `Ahp.Export`, and `Ahp.App` without rewriting domain logic, exports, or XAML views:

1. **Zero direct filesystem access in `Ahp.App`:** ViewModels never call `System.IO.File`. All open, save, evaluator-package, and report-export operations flow through `IWorkbenchDialogService` as asynchronous `Stream` factories. Its default implementation, `AvaloniaStorageDialogService`, delegates to Avalonia's cross-platform `IStorageProvider` (which maps natively to OS dialogs on desktop and browser file APIs in WASM).
2. **Storage abstraction in `Ahp.Persistence`:** Disk persistence is isolated behind `IFileStorage`. The desktop implementation (`LocalFileStorage`) writes via a temporary file and atomic `File.Move`, while non-disk hosts can supply an in-memory or IndexedDB-backed implementation.
3. **Unified vector chart rendering:** `Ahp.App.Controls.SkiaChartControl` invokes the exact same `Ahp.Export.Charts.AhpChartRenderer` routines used by PDF export, rendering directly into a DPI-aware `WriteableBitmap`. Live workbench charts and exported PDF charts remain visually identical across desktop and browser targets.
4. **Explicit-culture localization & exports:** Neither `Ahp.Localization` nor `Ahp.Export` relies on global `CultureInfo.CurrentUICulture`. Reports can be exported in any of the 15 supported languages independently of the active UI language.

## Key Extensibility Interfaces

| Interface | Project | Purpose |
|---|---|---|
| `IAhpCalculator` | `Ahp.Core.Engine` | Evaluates an `AhpProject` (criteria weights, synthesis, consistency diagnostics, group aggregation). |
| `ISensitivityAnalyzer` | `Ahp.Core.Sensitivity` | Computes one-way sensitivity curves and exact rank-reversal crossover points. |
| `ILocalizationService` | `Ahp.Localization` | Resolves localized strings and formatted messages for an explicit `CultureInfo`. |
| `IAhpProjectSerializer` | `Ahp.Persistence.Serialization` | Serializes and deserializes `.ahp.json` projects and `.ahp-eval.json` packages over streams. |
| `IFileStorage` | `Ahp.Persistence` | Abstracts asynchronous read/write storage operations outside the UI layer. |
| `IReportExporter` | `Ahp.Export` | Plugin contract implemented by PDF, JSON, CSV, Excel, Markdown, and HTML exporters. |
| `IWorkbenchDialogService` | `Ahp.App.Services` | Asynchronous stream-based open/save dialog contract consumed by `MainViewModel`. |

## Engineering Guardrails

- **Documentation enforced by the compiler:** `Directory.Build.props` sets `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`, `<GenerateDocumentationFile>true</GenerateDocumentationFile>`, and `<EnableNETAnalyzers>true</EnableNETAnalyzers>`. Missing XML doc comments (`CS1591`) fail the build across every `src/` project.
- **Deterministic, central dependencies:** Package versions are pinned once in `Directory.Packages.props` with `<Deterministic>true</Deterministic>`.
- **License boundary:** Every source file carries `SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0` (`Copyright (c) 2026 Costas Kirgoussios`). All runtime, font, and test dependencies are restricted to permissive OSI/font licenses (MIT, Apache-2.0, and SIL OFL 1.1).
