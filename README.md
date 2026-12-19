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

The static site is generated in `docs/_site/` (git-ignored). On GitHub Pages (`.github/workflows/docs.yml`), the project landing site (`site/`) is published at `/` and the DocFX documentation & API reference (`docs/_site/`) is published at `/api/`.

## Release Packages (Windows & Linux)

Self-contained **.NET 11** installers and packages (no separate .NET runtime required) are built for both **Windows** and **Linux** and published together on version tags (`v*`) via [`.github/workflows/release.yml`](.github/workflows/release.yml) (manual runs supported via `workflow_dispatch`).

### Windows Installers (Inno Setup 7)

Built with **Inno Setup 7** (`SetupArchitecture=x64`, `modern dynamic` light/dark wizard, all 15 supported languages including Greek):

- **Prerequisites:** .NET 11 SDK (`11.0.x`) and **Inno Setup 7** (`winget install --id JRSoftware.InnoSetup.7`).
- **Build locally:**

```powershell
pwsh -NoProfile -File build/Build-Installers.ps1
```

Outputs in `artifacts/installers/` (git-ignored):

- `AhpWorkbench-<version>-win-x64-setup.exe`
- `AhpWorkbench-<version>-win-arm64-setup.exe`
- `SHA256SUMS.txt`

### Linux Packages (`.deb` & `.rpm`)

Built with `dpkg-deb` and `rpmbuild` for Debian/Ubuntu (`.deb`) and Fedora/RHEL/openSUSE (`.rpm`), installing under `/opt/ahp-workbench` with a `/usr/bin/ahp-workbench` symlink, desktop entry, and `hicolor` PNG icons (`16–256` px):

- **Prerequisites:** .NET 11 SDK (`11.0.x`), `dpkg-deb`, and `rpm` (`rpmbuild`).
- **Build locally:**

```bash
bash build/build-linux-packages.sh
```

Outputs in `artifacts/packages/` (git-ignored):

- `ahp-workbench_<version>_amd64.deb`
- `ahp-workbench_<version>_arm64.deb`
- `ahp-workbench-<version>-1.x86_64.rpm`
- `ahp-workbench-<version>-1.aarch64.rpm`
- `SHA256SUMS.txt`

GitHub Releases attach all six installers/packages alongside a unified `SHA256SUMS.txt`.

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
