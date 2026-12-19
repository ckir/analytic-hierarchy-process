<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Workbench User Guide

This guide walks through the cross-platform AHP desktop workbench (`Ahp.Desktop`) from creating a model to offline group collaboration, sensitivity analysis, and multilingual report export.

## Quick Start

From the repository root, launch the desktop application with the .NET 11 SDK:

```bash
dotnet run --project src/Ahp.Desktop
```

A new session loads a ready-to-explore multi-level sample study (*Cloud Platform Selection*) so you can inspect comparisons, charts, consistency diagnostics, and sensitivity curves immediately.

### Windows Installation

Prebuilt **self-contained Windows installers** built with Inno Setup 7 are published on GitHub Releases for both `win-x64` and `win-arm64` (`AhpWorkbench-<version>-win-x64-setup.exe` and `AhpWorkbench-<version>-win-arm64-setup.exe`, alongside `SHA256SUMS.txt`):

- **No separate .NET runtime required** (bundles the .NET 11 runtime).
- **Per-user or all-users install** selectable during setup (defaults to per-user, no administrator rights required).
- **15 installer languages** matching the workbench UI (`en`, `cs`, `de`, `es`, `fr`, `it`, `ja`, `ko`, `pl`, `pt-BR`, `ru`, `tr`, `zh-Hans`, `zh-Hant`, and `el`).

### Linux Installation (`.deb` & `.rpm`)

Prebuilt **self-contained Linux packages** are published on GitHub Releases alongside the Windows installers and require no separate .NET runtime:

```bash
# Debian / Ubuntu (x64; substitute arm64 for ARM64)
sudo apt install ./ahp-workbench_<version>_amd64.deb

# Fedora / RHEL / Rocky / AlmaLinux (x64; substitute aarch64 for ARM64)
sudo dnf install ./ahp-workbench-<version>-1.x86_64.rpm
```

Packages install into `/opt/ahp-workbench`, register `/usr/bin/ahp-workbench`, and add a desktop launcher with multi-resolution `hicolor` icons.

## Workspace Anatomy

- **Top Toolbar:**
  - **File & History:** *New*, *Open* (`.ahp.json`), *Save* (`.ahp.json`), *Undo*, and *Redo* (50-snapshot history).
  - **Active Evaluator:** switches which evaluator profile's pairwise matrices and ratings you are currently editing.
  - **UI Language:** live runtime switching across all 15 supported languages without restarting.
  - **Theme:** toggles *Light* and *Dark* themes (charts re-render using the matching palette).
  - **Export Controls:** choose any of the 6 output formats and an **independent export language**, then click *Export*.
- **Left Navigation Rail:** switches between the 5 workflow sections (*Hierarchy*, *Evaluators*, *Comparisons*, *Results*, and *Sensitivity*).
- **Bottom Status Bar:** displays the latest action status, the **Group Consensus ($S^*$)** percentage, and the overall **Consistency Ratio (`CR`)** badge (green when $CR \le 0.10$, warning when inconsistent).

### Keyboard Shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl+Z` | Undo last project edit |
| `Ctrl+Y` | Redo undone edit |
| `Ctrl+S` | Save project (`.ahp.json`) |

## Workflow Sections

### 1. Hierarchy

Define the decision structure:

- Set the **project title**, **decision goal**, and optional description.
- Add top-level criteria and nested sub-criteria to form an arbitrary multi-level tree.
- Add or remove candidate **alternatives**.
- Choose the **Evaluation Mode**:
  - **Relative (Pairwise):** compare alternatives directly against one another under every leaf criterion.
  - **Ratings (Absolute Measurement):** define idealized intensity levels (for example, *Excellent*, *Good*, *Fair*, *Poor*) on each leaf criterion so large numbers of alternatives can be scored without $O(m^2)$ pairwise comparisons.

### 2. Evaluators & Group Decision-Making

Manage multi-evaluator studies completely offline:

- Add multiple evaluators and assign strictly positive relative **weights** (normalized automatically during evaluation).
- Switch the active evaluator in the top toolbar to enter judgments for each participant separately.
- Select the **Group Aggregation Method**:
  - **AIJ** (Aggregation of Individual Judgments — weighted geometric mean of matrices).
  - **AIP (Geometric)** (weighted geometric mean of individual priorities).
  - **AIP (Arithmetic)** (weighted arithmetic mean of individual priorities).
- **Offline `.ahp-eval.json` workflow:**
  1. Distribute the master `.ahp.json` project file to participants.
  2. Each participant enters their judgments and exports an `.ahp-eval.json` package.
  3. The facilitator merges received packages back into the master project.
  4. `GroupEvaluatorMerger` verifies both `ProjectId` and the SHA-256 `StructureHash` so mismatched hierarchies cannot silently corrupt a group study.

### 3. Comparisons

Enter judgments for the selected matrix:

- In **Pairwise** mode, use the interactive Saaty **1–9 sliders** or review the live reciprocal matrix grid.
- Diagnostics update continuously: **$\lambda_{\max}$**, **$CI$**, **$RI$**, and **$CR$**.
- When a matrix exceeds the consistency threshold ($CR > 0.10$), the **Inconsistency Advisor** lists the highest-deviation pairs alongside their implied consistent ratios so you can inspect and apply suggested adjustments in one click.
- In **Ratings** mode, assign an intensity level from each dropdown across the alternatives-by-criteria grid.

### 4. Results

Inspect synthesized rankings and diagnostics:

- Switch between **Principal Right Eigenvector** and **Row Geometric Mean (RGMM)** prioritization.
- Switch between **Distributive** and **Ideal** synthesis (Ideal mode protects against Belton & Gear rank reversal).
- Review the ranked alternatives table showing global scores, idealized scores, and per-leaf contributions.
- Inspect the live vector **Priority Bar** and **Stacked Contributions** charts (rendered by the same SkiaSharp engine used in PDF reports).
- Review the consistency summary across every matrix in the hierarchy.

### 5. Sensitivity

Test the robustness of the ranking:

- Select any top-level or nested criterion to sweep its local weight from `0%` to `100%`.
- Observe the real-time affine score curves across all alternatives with the baseline weight marker.
- Check the **Rank-Reversal Crossovers** list for exact analytical crossover weights ($t^*$) and tied normalized scores where two alternatives swap rank.
