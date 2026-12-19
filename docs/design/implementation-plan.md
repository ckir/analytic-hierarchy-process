<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Implementation Plan

This roadmap breaks [ahp-design-specification.md](ahp-design-specification.md) into six incremental milestones.

## Milestones

| Milestone | Scope | Key Exit Criteria |
|---|---|---|
| **M0 — Setup & Verification** | Solution scaffold (`Ahp.slnx`), PolyForm Noncommercial 1.0.0 `LICENSE`, `THIRD-PARTY-NOTICES.md`, `Directory.Build.props` (`net11.0`, `CS1591`, warnings-as-errors), `Directory.Packages.props`, DocFX config, CI workflows, and `.NET 11` smoke tests. | Clean `restore`, `build --configuration Release`, and `test --configuration Release` across all 4 test projects including `SkiaSharp` PDF, `ClosedXML` `.xlsx`, and `Avalonia.Headless.XUnit`. |
| **M1 — `Ahp.Core` Math Engine** | Domain models (`AhpProject`, `CriterionNode`, `Alternative`, `PairwiseMatrix`, `RatingIntensity`, `Evaluator`), Principal Right Eigenvector & RGMM solvers, $CI$/$CR$ & Inconsistency Advisor, Distributive & Ideal synthesis, Ratings mode, AIJ/AIP group aggregation & consensus, and sensitivity analysis with exact rank-reversal crossovers. | Published Thomas Saaty textbook benchmark tests pass within `1e-6`, plus edge cases ($n = 1, 2, 15$). |
| **M2 — `Ahp.Localization` & `Ahp.Persistence`** | All 15 `.resx` resource files (`en` + 14 locales), strongly typed `StringKeys`, explicit-culture `ILocalizationService`, bundled SIL OFL Noto Sans & CJK fonts, schema-versioned `.ahp.json` / `.ahp-eval.json` codecs, hierarchy structure hash verification, and atomic desktop `IFileStorage`. | 100% key and format-placeholder parity across all 15 locales; round-trip and hash-mismatch tests green. |
| **M3 — `Ahp.Export` Pipeline & Vector Charts** | `ReportModelBuilder`, shared `SkiaSharp` vector charts (Priority Bars, Stacked Contributions, Sensitivity Curves), and all 6 `IReportExporter` implementations (PDF, JSON, CSV, Excel `.xlsx` with live formulas, Markdown with Mermaid, standalone HTML with inline SVG). | All 6 exporters verified, including multi-script PDF generation (`en`, `el`, `ru`, `ja`, `ko`, `zh-Hans`, `zh-Hant`). |
| **M4 — `Ahp.App` & `Ahp.Desktop` UI** | Avalonia shell, top toolbar, 5-step workflow rail (Hierarchy, Evaluators, Comparisons/Ratings, Results, Sensitivity), live language switching (`{loc:Tr Key}`), Light/Dark/System themes, keyboard-navigable matrices, `UndoRedoManager`, and dirty-state guards. | Headless Avalonia UI tests and manual cross-platform walkthrough pass with zero warnings. |
| **M5 — Docs, DocFX & Release Polish** | Conceptual documentation (architecture guide, Saaty math reference, translation guide), full DocFX build verification, GitHub Pages publishing check, and release packaging notes. | Zero broken DocFX links, clean CI matrix on Windows, macOS, and Linux. |
