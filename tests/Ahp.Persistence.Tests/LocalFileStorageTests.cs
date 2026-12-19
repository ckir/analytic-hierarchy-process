// SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
// Copyright (c) 2026 Costas Kirgoussios

using System.Text;
using Xunit;

namespace Ahp.Persistence.Tests;

public sealed class LocalFileStorageTests
{
    [Fact]
    public async Task WriteAndReadAsync_AtomicallyPersistsAndLeavesNoTempFiles()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"ahp-storage-test-{Guid.NewGuid():N}");
        var targetFile = Path.Combine(tempDir, "nested", "study.ahp.json");
        var storage = new LocalFileStorage();

        try
        {
            using (var payload1 = new MemoryStream(Encoding.UTF8.GetBytes("{\"v\":1}")))
            {
                await storage.WriteAsync(targetFile, payload1, TestContext.Current.CancellationToken);
            }

            using (var payload2 = new MemoryStream(Encoding.UTF8.GetBytes("{\"v\":2}")))
            {
                await storage.WriteAsync(targetFile, payload2, TestContext.Current.CancellationToken);
            }

            await using var readStream = await storage.ReadAsync(targetFile, TestContext.Current.CancellationToken);
            using var reader = new StreamReader(readStream, Encoding.UTF8);
            var text = await reader.ReadToEndAsync(TestContext.Current.CancellationToken);

            Assert.Equal("{\"v\":2}", text);
            Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(targetFile)!, "*.tmp"));
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
