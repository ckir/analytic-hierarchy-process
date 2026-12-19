<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Analytic Hierarchy Process (AHP) — Design Specification

**Status:** Validated Design (Ready for Implementation Planning)  
**Target Runtime:** .NET 11 (`net11.0`)  
**Platforms:** Windows, macOS, Linux (architected for future WebAssembly/browser target)  
**License:** PolyForm Noncommercial License 1.0.0  
**Copyright Holder:** Costas Kirgoussios  

---

## 1. Understanding Summary

- **What is being built:** A cross-platform `.NET 11` desktop application implementing Thomas Saaty's Analytic Hierarchy Process (AHP) as a **Full Decision Suite**: multi-level criteria/sub-criteria hierarchies, 1–9 pairwise comparisons, consistency analysis ($CI$, $CR$) with inconsistency guidance, priority synthesis, interactive sensitivity analysis, **Group Decision-Making** (offline multi-evaluator aggregation via geometric mean), and **Ratings (Absolute Measurement)** mode.
- **Why it exists:** To provide a rigorous, self-contained, multilingual, noncommercial decision-analysis workbench that turns complex multi-criteria decisions into transparent, auditable, shareable reports.
- **Target audience:** Researchers, students, educators, public-sector/nonprofit analysts, and individual decision-makers running structured single-user or multi-evaluator AHP studies across languages and operating systems.
- **Key constraints:**
  - **Runtime & Platforms:** `.NET 11`; v1 targets **Windows, macOS, and Linux**, with strict core/storage separation so a future **WebAssembly (WASM)** browser head can be added without rewriting core logic or UI views.
  - **Localization:** **15 languages** (`en` base/fallback + `cs`, `de`, `es`, `fr`, `it`, `ja`, `ko`, `pl`, `pt-BR`, `ru`, `tr`, `zh-Hans`, `zh-Hant`, `el`), live runtime UI switching without restart, and per-export report language override independent of the active UI language.
  - **Exports:** All 6 formats in v1 — **PDF, JSON, CSV, Excel (`.xlsx`), Markdown (`.md`), and standalone HTML** — with guaranteed multi-script Unicode/CJK/Greek/Cyrillic rendering.
  - **Collaboration & Privacy:** 100% offline, local-first; multi-evaluator projects plus export/import of individual evaluator judgment packages (`.ahp-eval.json`) merged locally.
  - **Licensing & Documentation:** **PolyForm Noncommercial License 1.0.0** (`Copyright Costas Kirgoussios`), strictly permissive OSI third-party dependencies, compiler-enforced XML doc comments (`CS1591`), Markdown architecture/math docs, and a **DocFX** static API documentation site ready for GitHub Pages.
- **Explicit non-goals (v1):** No cloud backend, user accounts, or real-time networked sync; no Analytic Network Process (ANP) feedback loops or fuzzy/interval AHP variants; no telemetry or commercial licensing/activation machinery.

---

## 2. Non-Functional Requirements & Explicit Assumptions

| Category | Requirement / Confirmed Assumption |
|---|---|
| **Performance** | All AHP calculations (eigenvector, RGMM, $CR/CI$, group aggregation, sensitivity sweeps) complete in **< 50 ms** for typical hierarchies; report exports (including multi-page PDF with vector charts) complete in **< 2 s**. |
| **Scale** | Hierarchies up to **5 levels deep**, up to **15 items per pairwise comparison group** (Saaty $RI$ table $n = 1..15$), up to **50 evaluators** in group mode, and **hundreds of alternatives** in Ratings (Absolute Measurement) mode. |
| **Security & Privacy** | 100% offline with zero network calls or telemetry; versioned JSON project/evaluator files validated strictly on load; no executable macros in Excel/HTML exports. |
| **Reliability & Integrity** | Atomic desktop file writes (temp file + replace); explicit `schemaVersion` for forward migration; deterministic floating-point math verified against published Thomas Saaty textbook benchmarks (tolerance $\le 10^{-6}$). |
| **Accessibility & UX** | Light/Dark/System themes, keyboard-navigable comparison matrices, color-and-label consistency indicators ($CR \le 0.10$), and full undo/redo for hierarchy and judgment edits. |
| **Maintenance & Licensing** | Modular clean architecture with compiler-enforced documentation (`CS1591` + `TreatWarningsAsErrors`), high automated test coverage, CI across Windows/macOS/Linux, and strictly permissive third-party dependencies (MIT, Apache-2.0, BSD, SIL OFL 1.1). |

---

## 3. Decision Log

| # | Decision | Alternatives Considered | Rationale |
|---|---|---|---|
| **D1** | **Full Decision Suite** AHP scope (multi-level AHP, sensitivity analysis, group decision-making, Ratings mode) | Core AHP only; Classic + Sensitivity; Academic-only | Supports both relative pairwise comparisons and large-scale absolute measurement plus multi-evaluator studies in v1. |
| **D2** | **Windows, macOS, Linux** in v1, architected for future **WASM/browser** head | Win+macOS only; Desktop-only | Prevents coupling domain, export, or UI code to desktop-only OS file APIs. |
| **D3** | **6 export formats** in v1: PDF, JSON, CSV, Excel (`.xlsx`), Markdown (`.md`), HTML | PDF + JSON only | Covers archival, data interchange, spreadsheet modeling, technical docs, and standalone sharing. |
| **D4** | **15 languages** (`en` base + 14 locales), live UI switching + independent export language | 14 locales without `en`; UI-coupled export language | Provides clean fallback and lets analysts work in one locale while publishing reports in another. |
| **D5** | **100% offline, file-based** group collaboration (`.ahp.json` + `.ahp-eval.json`) | Single-machine only; Cloud server | Preserves privacy and zero-infrastructure deployment while enabling asynchronous group evaluation. |
| **D6** | **Principal Right Eigenvector** default + **RGMM** option; **Distributive & Ideal** synthesis; **AIJ & AIP** group aggregation | Eigenvector-only; AIJ-only | Faithful to Thomas Saaty's canonical theory while supporting widely used academic alternatives. |
| **D7** | **Full documentation stack**: `CS1591` XML docs + Markdown docs + PolyForm Noncommercial 1.0.0 (`Costas Kirgoussios`) + DocFX site | Public-only XML docs; no DocFX | Ensures long-term maintainability, math auditability, and publish-ready GitHub Pages docs. |
| **D8** | **Avalonia UI (MIT) + Modular Headless Core** (Approach A) | Blazor Hybrid (Photino.Blazor); Uno Platform | Pure C#/XAML, mature Win/macOS/Linux/WASM Skia rendering, zero webview quirks, low maintenance. |
| **D9** | **Strictly permissive OSI dependencies** (MIT / Apache-2.0 / BSD / SIL OFL 1.1) | QuestPDF Community License; FluentAssertions v8+ | Avoids revenue/public-sector license restrictions that would burden noncommercial/academic users. |
| **D10** | **`.resx` satellite assemblies** + explicit-culture `ILocalizationService` + bundled **SIL OFL Noto Sans & CJK fonts** | External JSON translation files; OS-only fonts | Built-in `.NET` fallback, compile-time key safety, independent report culture, and zero-tofu CJK/Greek/Cyrillic rendering. |
| **D11** | **SkiaSharp (`SKDocument.CreatePdf`, MIT)** with lean internal layout composer for PDF; **ClosedXML (MIT)** for `.xlsx`; zero-dep RFC-4180 CSV; inline-SVG HTML; `System.Text.Json` | QuestPDF; PDFsharp; CsvHelper | Pure MIT licensing, full HarfBuzz CJK shaping, WASM compatibility, and zero duplicate native binaries. |
| **D12** | **Shared SkiaSharp vector charts** (Priority Bars, Stacked Contributions, Sensitivity Curves) across Avalonia UI and PDF export | LiveCharts2; ScottPlot | YAGNI — only 3 chart types are needed; guarantees identical visuals in UI and PDF with zero extra dependency risk on `.NET 11`. |
| **D13** | **`xUnit` (Apache-2.0)** + `Avalonia.Headless.XUnit` with Saaty textbook benchmark tests ($\le 10^{-6}$) | MSTest; NUnit; FluentAssertions v8+ | Permissive licensing, strong Avalonia headless integration, and rigorous mathematical verification. |

---

## 4. Final Architecture & Detailed Design

### 4.1 Solution Structure

```text
Ahp.slnx
├── Directory.Build.props       # net11.0, Nullable=enable, CS1591, TreatWarningsAsErrors, Copyright
├── Directory.Packages.props    # Central Package Management (permissive licenses only)
├── LICENSE                     # PolyForm Noncommercial License 1.0.0 (Costas Kirgoussios)
├── THIRD-PARTY-NOTICES.md      # Attribution for MIT / Apache-2.0 / BSD / SIL OFL packages & fonts
├── src/
│   ├── Ahp.Core/               # Pure .NET 11 domain, Saaty math engine, group AIJ/AIP, sensitivity
│   ├── Ahp.Localization/       # 15-language .resx + StringKeys + explicit-culture ILocalizationService
│   ├── Ahp.Persistence/        # Versioned .ahp.json / .ahp-eval.json codecs, validation, IFileStorage
│   ├── Ahp.Export/             # ReportModelBuilder + 6 IReportExporter implementations + Skia vector charts
│   ├── Ahp.App/                # Shared Avalonia UI views, MVVM ViewModels, themes, undo/redo
│   └── Ahp.Desktop/            # Thin Win/macOS/Linux host (wires native storage, icon, startup)
├── tests/
│   ├── Ahp.Core.Tests/         # Saaty textbook reference cases, RGMM, Ideal/Distributive, AIJ/AIP, edge cases
│   ├── Ahp.Localization.Tests/ # 15-locale key completeness, non-empty check, placeholder parity
│   ├── Ahp.Export.Tests/       # All 6 exporters, round-trip JSON, XLSX formulas, multi-script PDF tests
│   └── Ahp.App.Tests/          # ViewModel undo/redo & Avalonia.Headless UI tests
└── docs/
    ├── docfx.json              # Static API + conceptual documentation generator for GitHub Pages
    ├── design/                 # Validated design specifications
    ├── architecture/           # Layer boundaries, WASM seam, extensibility guides
    └── math/                   # Saaty AHP mathematical reference (eigenvector, RI, AIJ/AIP, Ratings)
```

**Dependency direction (strictly acyclic):**  
`Ahp.Desktop` → `Ahp.App` → (`Ahp.Core`, `Ahp.Localization`, `Ahp.Persistence`, `Ahp.Export`)  
`Ahp.Export` → (`Ahp.Core`, `Ahp.Localization`)  
`Ahp.Persistence` → `Ahp.Core`  
`Ahp.Core` & `Ahp.Localization` → *zero internal dependencies*.

---

### 4.2 Domain Model & Saaty Math Engine (`Ahp.Core`)

- **Immutable Results vs. Mutable Editing State:** `AhpProject` represents editable project definitions; `IAhpCalculator` produces immutable `AhpEvaluationResult` snapshots.
- **Hierarchy & Evaluation Modes:**
  - `AhpProject` contains a root `Goal`, an arbitrarily nested tree of `CriterionNode` items, an ordered list of `Alternative` items, and an `EvaluationMode`:
    - **Relative (Pairwise):** Alternatives are compared pairwise beneath every leaf criterion.
    - **Ratings (Absolute Measurement):** Each leaf criterion defines ordered `RatingIntensity` levels (e.g., *Excellent → Poor*) whose weights are derived via a pairwise matrix and **idealized** ($w'_k = w_k / \max_j w_j$). Each alternative selects one intensity per leaf criterion, scaling cleanly to hundreds of alternatives.
- **Pairwise Matrix (`PairwiseMatrix`):** Enforces strictly positive reciprocity ($a_{ji} = 1/a_{ij}$, $a_{ii} = 1$) across Saaty's 1–9 fundamental scale and reciprocals (plus optional exact decimal entry).
- **Prioritization Methods:**
  - **Principal Right Eigenvector (Default):** Power iteration to convergence tolerance `1e-10` (max 1,000 iterations), yielding normalized priority vector $w$ and principal eigenvalue $\lambda_{\max}$.
  - **Row Geometric Mean Method (RGMM, Selectable):** $v_i = (\prod_j a_{ij})^{1/n}$, normalized to sum to 1.
- **Consistency Diagnostics & Advisor:**
  - Computes $CI = (\lambda_{\max} - n)/(n - 1)$ and $CR = CI / RI(n)$ using Saaty's standard Random Index table for $n = 1..15$ ($CR = 0$ for $n \le 2$).
  - Flags $CR > 0.10$ and ranks the top inconsistent pairs $(i,j)$ maximizing $\max(a_{ij} w_j / w_i,\; w_i / (a_{ij} w_j))$, displaying the ideal consistent ratio $w_i/w_j$.
- **Synthesis Modes:** Supports **Distributive** (local weights sum to 1) and **Ideal** (local weights divided by max alternative weight per criterion, mitigating rank reversal).
- **Group Decision-Making:** Supports multiple weighted `Evaluator` profiles ($\sum \alpha_k = 1$) with:
  - **AIJ (Aggregation of Individual Judgments):** Weighted geometric mean of pairwise entries $\bar{a}_{ij} = \prod_k (a_{ij}^{(k)})^{\alpha_k}$.
  - **AIP (Aggregation of Individual Priorities):** Weighted geometric or arithmetic mean of individually synthesized priority vectors.
  - **Consensus Metric:** Inter-evaluator dispersion / Shannon-based or geometric-standard-deviation consensus score.
- **Sensitivity Analysis:** Sweeps any criterion's weight $w_c \in [0, 1]$ while proportionally rescaling sibling weights, computing alternative score functions and exact **rank-reversal crossover points**.

---

### 4.3 Localization & Multilingual Typography (`Ahp.Localization`)

- **Supported Cultures (15):** `en` (base/fallback), `cs`, `de`, `es`, `fr`, `it`, `ja`, `ko`, `pl`, `pt-BR`, `ru`, `tr`, `zh-Hans`, `zh-Hant`, `el`.
- **Resource Architecture:** Compiled `.resx` satellite assemblies paired with a strongly typed `StringKeys` class.
- **Explicit-Culture API:** `ILocalizationService.Get(string key, CultureInfo culture)` and `Format(string key, CultureInfo culture, params object[] args)`.
  - **UI:** Wrapped by an observable `LocalizationContext` and Avalonia `{loc:Tr Key}` markup extension for instant runtime language switching without restart.
  - **Exports:** Receives `ExportOptions.Culture` explicitly so reports can be generated in any of the 15 languages independently of the UI language.
- **Typography:** Bundles **SIL OFL 1.1** Noto Sans (Latin, Greek, Cyrillic, Turkish, Central European) plus compact Noto Sans CJK Regular/Bold fonts for zero missing-glyph boxes (`□`) across all OSes and exported PDFs.

---

### 4.4 Export Pipeline & Persistence (`Ahp.Export` & `Ahp.Persistence`)

- **Shared Report Model:** `ReportModelBuilder` builds a localized `AhpReportDocument` consumed by six `IReportExporter` implementations:
  1. **PDF (`.pdf`):** `SkiaSharp` (`SKDocument.CreatePdf`, MIT) + lean internal `PdfDocumentComposer` (headings, paragraphs, auto-paginating tables, bundled Noto fonts, embedded vector charts).
  2. **JSON (`.json`):** `System.Text.Json` with invariant numeric values, full results, CR diagnostics, sensitivity curves, and schema version.
  3. **CSV (`.csv`):** Zero-dependency RFC-4180 writer with UTF-8 BOM and configurable delimiter/decimal style.
  4. **Excel (`.xlsx`):** `ClosedXML` (MIT) multi-sheet workbook (*Summary & Ranking*, *Criteria Weights*, *Pairwise Matrices / Ratings*, *Group Evaluators*, *Sensitivity*) including live synthesis formulas.
  5. **Markdown (`.md`):** GitHub-Flavored Markdown with Mermaid hierarchy diagram, priority/CR tables, and sensitivity breakpoints.
  6. **HTML (`.html`):** Offline self-contained HTML5 + inline CSS + `@media print` + inline vector **SVG** charts.
- **Persistence:**
  - `.ahp.json` (`schemaVersion: 1`): Full project state; atomic temp-file-and-replace writes on desktop behind `IFileStorage` stream abstraction.
  - `.ahp-eval.json` (`schemaVersion: 1`): Single-evaluator judgment package carrying `projectId` and a deterministic **hierarchy structure hash** to detect structural drift before group merge.

---

### 4.5 UI / UX, Data Flow & Error Handling (`Ahp.App` & `Ahp.Desktop`)

- **Workspace Shell:** Top toolbar (File, Undo/Redo, Evaluator selector, Method/Synthesis settings, Language picker, Light/Dark/System theme, Export) + left workflow rail:
  1. **Hierarchy** (goal, nested criteria tree, alternatives, Relative vs. Ratings toggle)
  2. **Evaluators (Group)** (weights, AIJ/AIP, `.ahp-eval.json` import/export, consensus)
  3. **Comparisons / Ratings** (dual Saaty 9–1–9 slider list + keyboard-navigable $n \times n$ matrix, live $CR$ badge + Inconsistency Advisor; intensity scale + rating grid in Ratings mode)
  4. **Results & Synthesis** (rankings, local/global breakdown, priority & stacked contribution charts)
  5. **Sensitivity Analysis** (criterion picker, live weight slider, interactive curve chart with crossover markers)
- **Data Flow:** Reversible commands via `UndoRedoManager` → mutate `AhpProject` → synchronous pure recomputation in `Ahp.Core` → immutable `AhpEvaluationResult` projected to MVVM ViewModels.
- **Error Handling & Edge Cases:** Incomplete hierarchies, $n \le 2$ matrices ($CR = 0$), and $n > 15$ warnings (recommending Ratings mode) render localized inline guidance without crashing; dirty-state checks guard against unsaved data loss.

---

### 4.6 Testing, Documentation & CI

- **Tests (`xUnit`, Apache-2.0):**
  - `Ahp.Core.Tests`: Published Saaty textbook benchmarks ($\le 10^{-6}$ tolerance), RGMM, Ideal vs. Distributive, Ratings mode, AIJ/AIP invariants, sensitivity crossovers, $n = 1, 2, 15$ boundaries.
  - `Ahp.Localization.Tests`: 100% key parity, non-empty values, and matching format placeholders across all 15 `.resx` locales.
  - `Ahp.Export.Tests`: Atomic save, schema error handling, `.ahp-eval.json` hash mismatch, JSON round-trip, XLSX formulas, CSV/MD/HTML checks, and multi-script PDF generation (`en`, `el`, `ru`, `ja`, `ko`, `zh-Hans`, `zh-Hant`).
  - `Ahp.App.Tests`: ViewModel undo/redo + `Avalonia.Headless.XUnit` live language/theme/matrix tests.
- **Documentation & CI:** Compiler-enforced XML docs (`CS1591` + `TreatWarningsAsErrors`), SPDX headers (`PolyForm-Noncommercial-1.0.0`, `Costas Kirgoussios`), `THIRD-PARTY-NOTICES.md`, DocFX site (`docs/docfx.json`), and GitHub Actions workflows for Windows/macOS/Linux build+test and GitHub Pages doc publishing.

---

## 5. Key Risks & Mitigations

| Risk | Impact | Mitigation |
|---|---|---|
| **`.NET 11` package compatibility** (Avalonia, ClosedXML, SkiaSharp, DocFX) | Build or runtime friction on newly released SDK | Validate full package restore and build on `net11.0` in Milestone 0 scaffolding; pin versions centrally in `Directory.Packages.props`. |
| **Bundled CJK font bundle size vs. zero-tofu rendering** | Larger desktop/WASM artifact size | Use compact SIL OFL Noto Sans + CJK Regular/Bold font assets verified with SkiaSharp across `ja`, `ko`, `zh-Hans`, `zh-Hant`; monitor release size. |
| **Internal SkiaSharp PDF layout complexity** | Over-engineering a custom layout engine | Restrict `PdfDocumentComposer` strictly to 4 primitives (heading, paragraph, auto-paginating table, vector chart) — YAGNI. |
| **Translation nuance across 14 non-English locales** | Inconsistent AHP mathematical terminology | Author consistent AHP domain glossaries per locale, enforce automated key/placeholder parity tests, and document a contributor translation guide. |
| **Hierarchy drift during offline `.ahp-eval.json` group merge** | Misaligned pairwise judgments on import | Embed a deterministic structure hash + stable GUID node IDs; block silent merges and present clear localized mismatch diagnostics. |
