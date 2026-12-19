using System.Runtime.Versioning;
using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Common.Platform.Linux.Wayland;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

/// <summary>
/// Runs the clipboard with fake wl-copy and wl-paste scripts.
/// </summary>
public sealed class WaylandClipboardTests : IDisposable
{
    private const string AppImageVariable = "SIDEKICK_TEST_APPIMAGE_LIBRARIES";

    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("sidekick-clipboard-");

    public void Dispose() => folder.Delete(recursive: true);

    [Fact]
    public async Task SetText_GivesTheTextToWlCopy()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var clipboard = CreateClipboard("wl-copy", $"cat > '{folder.FullName}/copied'");

        await clipboard.SetText("Item Class: Boots\nRarity: Rare");

        Assert.Equal("Item Class: Boots\nRarity: Rare", await File.ReadAllTextAsync(Path.Combine(folder.FullName, "copied")));
    }

    /// <summary>
    /// The clipboard keeps the previous item then, so the price check must fail instead of showing that item.
    /// </summary>
    [Theory]
    [InlineData(10)]
    [InlineData(1_000_000)] // More than the pipe holds, so writing fails once wl-copy exited without reading.
    public async Task SetText_ThrowsWhenWlCopyFails(int length)
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var clipboard = CreateClipboard("wl-copy", "echo 'Failed to create temporary folder' >&2; exit 1");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => clipboard.SetText(new string('x', length)));
        Assert.Contains("exit code 1", exception.Message);
    }

    [Fact]
    public async Task SetText_ThrowsWhenWlCopyHangs()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var clipboard = CreateClipboard("wl-copy", "exec sleep 10");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => clipboard.SetText("text"));
        Assert.Contains("did not answer", exception.Message);
    }

    /// <summary>
    /// wl-copy and wl-paste come from the system, so they must not load the AppImage's older libraries.
    /// </summary>
    [Fact]
    public async Task SetText_StartsWlCopyWithoutTheAppImagesVariables()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        const string appDir = "/tmp/.mount_SidekiTest";
        var script = $"cat > /dev/null; env > '{folder.FullName}/environment'";
        Environment.SetEnvironmentVariable(AppImageVariable, $"{appDir}/usr/lib");
        try
        {
            await CreateClipboard("wl-copy", script).SetText("text");
            Assert.Contains($"{AppImageVariable}={appDir}/usr/lib", await ReadEnvironment());

            await CreateClipboard("wl-copy", script, appDir).SetText("text");
            Assert.DoesNotContain(await ReadEnvironment(), line => line.StartsWith(AppImageVariable + "=", StringComparison.Ordinal));
        }
        finally
        {
            Environment.SetEnvironmentVariable(AppImageVariable, null);
        }
    }

    [Fact]
    public async Task GetText_ReturnsTheTextOfWlPaste()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var clipboard = CreateClipboard("wl-paste", "printf 'Item Class: Boots'");

        Assert.Equal("Item Class: Boots", await clipboard.GetText());
    }

    [Theory]
    [InlineData("echo 'Nothing is copied' >&2; exit 1")]
    [InlineData("exec sleep 10")]
    public async Task GetText_IsNullWithoutText(string script)
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var clipboard = CreateClipboard("wl-paste", script);

        Assert.Null(await clipboard.GetText());
    }

    [SupportedOSPlatform(PlatformNames.Linux)]
    private WaylandClipboard CreateClipboard(string command, string script, string? appDir = null)
    {
        var path = Path.Combine(folder.FullName, command);
        File.WriteAllText(path, $"#!/bin/sh\n{script}\n");
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        return new WaylandClipboard(NullLogger<WaylandClipboard>.Instance) { CommandFolder = folder.FullName, AppDir = appDir };
    }

    private Task<string[]> ReadEnvironment() => File.ReadAllLinesAsync(Path.Combine(folder.FullName, "environment"));
}
