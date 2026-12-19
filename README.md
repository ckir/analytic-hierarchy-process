<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Analytic Hierarchy Process (AHP)

A cross-platform **.NET 11** desktop workbench implementing Thomas L. Saaty's **Analytic Hierarchy Process (AHP)** as a full decision-analysis suite.

## Features

- **Classic Multi-Level AHP:** Arbitrary criteria/sub-criteria trees, Saaty 1–9 pairwise comparisons, Principal Right Eigenvector (default) and Row Geometric Mean Method (RGMM), Distributive & Ideal synthesis.
- **Consistency Diagnostics:** $\lambda_{\max}$, $CI$, $CR$ (Saaty $RI$ table up to $n = 15$), and an Inconsistency Advisor highlighting the top 5 highest-deviation pairs with one-click suggestions.
- **Ratings (Absolute Measurement) Mode:** Idealized intensity scales for evaluating large numbers of alternatives without $O(m^2)$ pairwise comparisons.
- **Group Decision-Making (100% Offline):** Multiple weighted evaluators in one `.ahp.json` project plus import/export of `.ahp-eval.json` packages merged locally via **AIJ** or **AIP** (geometric/arithmetic), Goepel/Jost Shannon-entropy consensus index ($S^*$), and SHA-256 `StructureHash` mismatch protection.
- **Interactive Sensitivity Analysis:** Real-time one-way criterion weight sweeps with exact analytical rank-reversal crossover points.
- **Multilingual Reports & Exports (6 Formats):** Export to **PDF (`.pdf`), JSON (`.json`), CSV (`.csv`), Excel (`.xlsx`), Markdown (`.md`), and standalone HTML (`.html`)** in any supported language independently of the active UI language.

## Supported Languages (15)

`en` (base/fallback), `cs`, `de`, `es`, `fr`, `it`, `ja`, `ko`, `pl`, `pt-BR`, `ru`, `tr`, `zh-Hans`, `zh-Hant`, `el`.

Runtime UI switching works live without restart, backed by embedded **Noto Sans** (SIL OFL 1.1) and automatic host OS CJK font fallback via SkiaSharp.

## Architecture Overview

```text
src/
├── Ahp.Core/           # Pure .NET 11 domain models & Saaty math engine
├── Ahp.Localization/   # 15-language .resx catalog (121 keys) & embedded Noto Sans fonts
├── Ahp.Persistence/    # Versioned .ahp.json / .ahp-eval.json codecs & IFileStorage
├── Ahp.Export/         # Shared SkiaSharp vector charts & 6-format report exporters
├── Ahp.App/            # Shared Avalonia 12 UI views & MVVM ViewModels (future WASM-ready)
└── Ahp.Desktop/        # Thin Windows, macOS, and Linux desktop host
tests/
├── Ahp.Core.Tests/
├── Ahp.Localization.Tests/
├── Ahp.Persistence.Tests/
├── Ahp.Export.Tests/
└── Ahp.App.Tests/
```

## Run Desktop App

Requires **.NET 11 SDK** (`11.0.x`).

```bash
dotnet run --project src/Ahp.Desktop
```

## Build & Test

```bash
dotnet restore Ahp.slnx
dotnet build Ahp.slnx --configuration Release --no-restore
dotnet test Ahp.slnx --configuration Release --no-build --verbosity normal
```

## Build Documentation Locally

Requires **DocFX** (`dotnet tool install -g docfx`):

```bash
docfx docs/docfx.json
```

The static site is generated in `docs/_site/` (git-ignored) and published via GitHub Pages (`.github/workflows/docs.yml`).

## Release Publishing

```bash
# Windows (x64)
dotnet publish src/Ahp.Desktop/Ahp.Desktop.csproj -c Release -r win-x64 --self-contained false

# macOS (Apple Silicon)
dotnet publish src/Ahp.Desktop/Ahp.Desktop.csproj -c Release -r osx-arm64 --self-contained false

# Linux (x64)
dotnet publish src/Ahp.Desktop/Ahp.Desktop.csproj -c Release -r linux-x64 --self-contained false
```

## Documentation

- [Workbench User Guide](docs/guides/user-guide.md)
- [Localization & Exports Guide](docs/guides/localization-and-exports.md)
- [Architecture Overview](docs/architecture/overview.md)
- [Saaty AHP Mathematical Reference](docs/math/saaty-ahp-reference.md)
- [Design Specification](docs/design/ahp-design-specification.md)
- [Implementation Plan](docs/design/implementation-plan.md)
- [Third-Party Notices](THIRD-PARTY-NOTICES.md)

## License

Copyright (c) 2026 Costas Kirgoussios.  
Licensed under the **PolyForm Noncommercial License 1.0.0** — see [LICENSE](LICENSE) for full terms.
