// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Ahp.App.Tests;
using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Ahp.App.Tests;

public sealed class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<global::Ahp.App.App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
    }
}
