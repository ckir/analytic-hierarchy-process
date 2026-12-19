<!-- SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0 -->
<!-- Copyright (c) 2026 Costas Kirgoussios -->

# Third-Party Notices

This project uses the following permissively licensed third-party libraries and assets. All third-party components remain the property of their respective copyright holders and are distributed under their own license terms.

## NuGet Packages

| Component | License | Purpose | Upstream |
|---|---|---|---|
| **Avalonia UI** (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`, `Avalonia.Headless.XUnit`) | MIT License | Cross-platform desktop & future WebAssembly UI framework | https://github.com/AvaloniaUI/Avalonia |
| **CommunityToolkit.Mvvm** | MIT License | MVVM base classes, commands, and source generators | https://github.com/CommunityToolkit/dotnet |
| **SkiaSharp** & **HarfBuzzSharp** (`SkiaSharp`, `SkiaSharp.HarfBuzz`, `SkiaSharp.NativeAssets.Linux`, `HarfBuzzSharp.NativeAssets.Linux`) | MIT License | Vector charts, PDF generation (`SKDocument.CreatePdf`), Linux fontconfig native runtime, and multilingual text shaping | https://github.com/mono/SkiaSharp |
| **ClosedXML** | MIT License | Excel (`.xlsx`) workbook export with live formulas | https://github.com/ClosedXML/ClosedXML |
| **xUnit.net** (`xunit.v3`, `xunit.runner.visualstudio`) | Apache License 2.0 | Automated unit, integration, and headless UI testing | https://github.com/xunit/xunit |
| **Microsoft.NET.Test.Sdk** | MIT License | .NET test host and runner integration | https://github.com/microsoft/vstest |

## Bundled Typography Assets

| Component | License | Purpose | Upstream |
|---|---|---|---|
| **Noto Sans** (`src/Ahp.Localization/Fonts/NotoSans-Regular.ttf`, `NotoSans-Bold.ttf`) | SIL Open Font License 1.1 (OFL-1.1 — full text at `src/Ahp.Localization/Fonts/OFL.txt`) | Embedded Latin, Extended Latin, Turkish, Central European, Greek, and Cyrillic rendering (UI charts & PDF reports) | https://github.com/notofonts |

> **CJK Script Note:** Japanese (`ja`), Korean (`ko`), Simplified Chinese (`zh-Hans`), and Traditional Chinese (`zh-Hant`) glyphs are resolved dynamically from installed host OS system fonts via SkiaSharp (`SKFontManager.Default.MatchCharacter`) rather than bundling a ~20 MB CJK font collection in the repository.

## Documentation & Packaging Tooling (Build-Time Only)

| Component | License | Purpose | Upstream |
|---|---|---|---|
| **DocFX** | MIT License | Static API and conceptual documentation site generator | https://github.com/dotnet/docfx |
| **Inno Setup 7** | Inno Setup License (Jordan Russell) | Windows installer compiler (`ISCC.exe`) for self-contained `win-x64` and `win-arm64` setups | https://jrsoftware.org/isinfo.php |
