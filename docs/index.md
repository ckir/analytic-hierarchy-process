<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Analytic Hierarchy Process (AHP) Documentation

[&larr; Back to AHP Workbench Home](https://ckir.github.io/analytic-hierarchy-process/)

Welcome to the documentation for the cross-platform **.NET 11** Analytic Hierarchy Process (Thomas L. Saaty) desktop decision-analysis suite.

## Guides

- [Workbench User Guide](guides/user-guide.md) — walkthrough of all 5 workbench sections, keyboard shortcuts, and offline group `.ahp-eval.json` collaboration.
- [Localization & Exports Guide](guides/localization-and-exports.md) — 15-language `.resx` catalog, embedded Noto Sans + CJK fallback, and all 6 report export formats.

## Architecture & Mathematics

- [Architecture Overview](architecture/overview.md) — layer boundaries, dependency graph, WebAssembly readiness seams, and extensibility interfaces.
- [Saaty AHP Mathematical Reference](math/saaty-ahp-reference.md) — Principal Eigenvector, RGMM, consistency diagnostics ($RI$ up to $n=15$), Inconsistency Advisor, Distributive vs. Ideal synthesis, Ratings mode, AIJ/AIP, consensus index, and exact sensitivity crossovers.

## Design & API Reference

- [Design Specification](design/ahp-design-specification.md) — v1 requirements, architectural decisions, and risk log.
- [Implementation Plan](design/implementation-plan.md) — milestone roadmap (M0–M5).
- [API Reference](api/index.md) — XML-documented public API reference generated via DocFX.

## License

Copyright (c) 2026 Costas Kirgoussios.  
Licensed under the **PolyForm Noncommercial License 1.0.0**. See the repository root `LICENSE` and `THIRD-PARTY-NOTICES.md` files for full licensing terms.
