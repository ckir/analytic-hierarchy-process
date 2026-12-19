// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using Avalonia;

namespace Ahp.Desktop;

/// <summary>
/// Desktop entry point for the cross-platform AHP application.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Starts the desktop application with the classic Avalonia desktop lifetime.
    /// </summary>
    /// <param name="args">Command-line arguments passed to the process.</param>
    [STAThread]
    public static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>
    /// Builds and configures the Avalonia <see cref="AppBuilder"/> for desktop platforms.
    /// </summary>
    /// <returns>A configured <see cref="AppBuilder"/> instance.</returns>
    /// <remarks>Used by both runtime startup and the Avalonia XAML designer.</remarks>
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<global::Ahp.App.App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
    }
}
