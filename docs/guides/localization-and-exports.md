<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Localization & Exports Guide

## Supported Languages (15)

The UI and all report exporters share the same 15 BCP-47 locales defined in `Ahp.Localization.SupportedCultures`:

| Code | Native Name | Script / Coverage |
|---|---|---|
| `en` | English (base / fallback) | Latin |
| `cs` | Čeština | Latin Extended |
| `de` | Deutsch | Latin Extended |
| `es` | Español | Latin Extended |
| `fr` | Français | Latin Extended |
| `it` | Italiano | Latin Extended |
| `pl` | Polski | Latin Extended |
| `pt-BR` | Português - Brasil | Latin Extended |
| `tr` | Türkçe | Latin Extended |
| `el` | Ελληνικά | Greek |
| `ru` | Русский | Cyrillic |
| `ja` | 日本語 | CJK (host OS fallback) |
| `ko` | 한국어 | CJK / Hangul (host OS fallback) |
| `zh-Hans` | 简体中文 | Simplified CJK (host OS fallback) |
| `zh-Hant` | 繁體中文 | Traditional CJK (host OS fallback) |

## How Localization Works

- **Pure resource compilation:** `src/Ahp.Localization/Resources/Strings.resx` and its 14 satellite `.resx` files contain **121** keys mirroring `StringKeys.cs`. Files are compiled as pure `<EmbeddedResource>` assets without Visual Studio Designer `.cs` code-generation so compiler XML-doc checks (`CS1591` + `TreatWarningsAsErrors`) remain clean.
- **Explicit-culture API:** `ILocalizationService` accepts an explicit `CultureInfo` on every lookup (`Get` / `Format`) rather than relying on `CultureInfo.CurrentUICulture`. This allows the UI language and the report export language to be chosen independently.
- **Live runtime UI switching:** `Ahp.App.Services.LocalizedStrings` wraps `ILocalizationService` and raises `PropertyChanged(string.Empty)` when the active culture changes, updating every compiled AXAML binding immediately without restarting.
- **Strict automated parity:** `Ahp.Localization.Tests` loads every satellite resource with `tryParents: false` to verify 100% key coverage (zero silent fallbacks to English) and identical `{0}`, `{1}`, … format placeholders across all 15 locales.

### Adding or Updating a Translation

1. Add any new key constant to `src/Ahp.Localization/StringKeys.cs` with an XML doc comment.
2. Add the English string entry to `src/Ahp.Localization/Resources/Strings.resx`.
3. Add the translated entry to all 14 satellite `Strings.<culture>.resx` files, preserving every format placeholder (`{0}`, `{1}`, …) verbatim.
4. Expose the property in `src/Ahp.App/Services/LocalizedStrings.cs` if bound from AXAML.
5. Run `dotnet test tests/Ahp.Localization.Tests` to confirm complete key and placeholder parity.

## Typography & CJK Font Strategy

To keep the repository and distributables compact while delivering crisp multilingual PDFs and charts:

- **Embedded fonts (SIL OFL 1.1):** `NotoSans-Regular.ttf` and `NotoSans-Bold.ttf` are embedded in `Ahp.Localization` (`Fonts/`), covering Latin, Extended Latin (Czech, German, Spanish, French, Italian, Polish, Portuguese, Turkish), Greek, and Cyrillic with zero system-font dependency.
- **CJK fallback:** `Ahp.Export.Charts.MultilingualTypefaceResolver` resolves East Asian characters (`ja`, `ko`, `zh-Hans`, `zh-Hant`) per rune via `SKFontManager.Default.MatchCharacter`, paired with CJK-aware line wrapping. This avoids bundling a ~20 MB CJK font collection in Git while still rendering East Asian scripts cleanly on machines with standard OS CJK fonts installed.

## Report Export Formats (6)

`AhpExportService` builds a localized `AhpReportDocument` via `ReportModelBuilder` and dispatches it to one of six `IReportExporter` implementations:

| Format | Extension | Engine / Notes |
|---|---|---|
| **PDF** | `.pdf` | `SkiaSharp` `SKDocument.CreatePdf` vector composer with multilingual text shaping and embedded vector charts (Priority Bar, Stacked Contributions, Sensitivity Curves). |
| **JSON** | `.json` | Camel-case, indented, invariant-number snapshot including `reportLanguage`, metadata, alternatives, criteria, matrices, evaluators, and sensitivity curves. |
| **CSV** | `.csv` | UTF-8 with BOM (Excel-friendly), RFC-4180 quoting, and selectable locale-aware or invariant numeric formatting. |
| **Excel** | `.xlsx` | `ClosedXML` 5-worksheet workbook (`Summary`, `Criteria`, `Matrices`, `Evaluators`, `Sensitivity`) with live `SUM`/`MAX` formulas on `Summary` and explicit calculated column widths (no `AdjustToContents()` dependency on headless Linux). |
| **Markdown** | `.md` | GitHub-Flavored Markdown tables plus an embedded Mermaid `flowchart TD` hierarchy diagram. |
| **HTML** | `.html` | Offline self-contained HTML5 report with inline SVG charts, clean light print styling, and XSS-escaped dynamic text. |
