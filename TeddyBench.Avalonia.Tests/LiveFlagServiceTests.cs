using System;
using System.IO;
using System.Threading.Tasks;
using TeddyBench.Avalonia.Services;
using Xunit;

namespace TeddyBench.Avalonia.Tests;

/// <summary>
/// Tests for LiveFlagService (DOS Hidden attribute / LIVE flag handling).
/// On macOS the hidden state is stored in the UF_HIDDEN st_flags bit, which
/// APFS also supports, so these round-trip tests work on a temp file without
/// needing a FAT-formatted SD card.
/// </summary>
public class LiveFlagServiceTests : IDisposable
{
    private readonly string _tempFile;
    private readonly LiveFlagService _service = new();

    public LiveFlagServiceTests()
    {
        _tempFile = Path.GetTempFileName();
    }

    public void Dispose()
    {
        try
        {
            File.Delete(_tempFile);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    [Fact]
    public void SetHiddenAttribute_ShouldSetAndClearLiveFlag()
    {
        if (OperatingSystem.IsLinux())
        {
            Console.WriteLine("Test: Skipping - requires fatattr and a FAT filesystem on Linux");
            return;
        }

        Assert.False(_service.GetHiddenAttribute(_tempFile));

        Assert.True(_service.SetHiddenAttribute(_tempFile, true));
        Assert.True(_service.GetHiddenAttribute(_tempFile));

        Assert.True(_service.SetHiddenAttribute(_tempFile, false));
        Assert.False(_service.GetHiddenAttribute(_tempFile));
    }

    [Fact]
    public async Task GetHiddenAttributeAsync_ShouldMatchSyncResult()
    {
        if (OperatingSystem.IsLinux())
        {
            Console.WriteLine("Test: Skipping - requires fatattr and a FAT filesystem on Linux");
            return;
        }

        Assert.False(await _service.GetHiddenAttributeAsync(_tempFile));

        Assert.True(_service.SetHiddenAttribute(_tempFile, true));
        Assert.True(await _service.GetHiddenAttributeAsync(_tempFile));
    }

    [Fact]
    public void GetHiddenAttribute_MissingFile_ShouldReturnFalse()
    {
        Assert.False(_service.GetHiddenAttribute(Path.Combine(Path.GetTempPath(), "does-not-exist-" + Guid.NewGuid())));
    }
}
