using Sidekick.Common.Platform.Linux.Wayland;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public sealed class WaylandSessionTests : IDisposable
{
    private const string FakeDisplay = "/proc/fake-display-to-prevent-wayland-initialization-by-gtk3";

    private readonly string runtimeDirectory = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(runtimeDirectory, true);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("wayland-0")]
    public void KeepsTheDisplayOfANormalStart(string? display)
    {
        CreateSocket("wayland-1");

        Assert.Equal(display, WaylandSession.FindDisplay(display, runtimeDirectory));
    }

    [Fact]
    public void KeepsAnExistingSocketPath()
    {
        CreateSocket("wayland-1");
        var display = CreateSocket("custom");

        Assert.Equal(display, WaylandSession.FindDisplay(display, runtimeDirectory));
    }

    [Fact]
    public void FindsTheRealDisplayAfterAnUpdate()
    {
        CreateSocket("wayland-1.lock");
        CreateSocket("wayland-1");

        Assert.Equal("wayland-1", WaylandSession.FindDisplay(FakeDisplay, runtimeDirectory));
    }

    [Fact]
    public void FindsNoDisplayOutsideAWaylandSession()
    {
        Assert.Null(WaylandSession.FindDisplay(FakeDisplay, runtimeDirectory));
        Assert.Null(WaylandSession.FindDisplay(FakeDisplay, null));
    }

    [Theory]
    [InlineData("KDE")]
    [InlineData("kde")]
    [InlineData("ubuntu:KDE")]
    [InlineData("KDE:GNOME")]
    public void DetectsKdeAmongTheDesktopNames(string desktops)
    {
        Assert.Equal(("wayland-0", true), WaylandSession.Detect(true, "wayland-0", desktops));
    }

    [Theory]
    [InlineData("GNOME")]
    [InlineData("")]
    [InlineData(null)]
    public void DoesNotDetectKdeForOtherDesktops(string? desktops)
    {
        Assert.Equal(("wayland-0", false), WaylandSession.Detect(true, "wayland-0", desktops));
    }

    [Fact]
    public void DetectsNoSessionOutsideLinuxOrWithoutADisplay()
    {
        Assert.Equal((null, false), WaylandSession.Detect(false, "wayland-0", "KDE"));
        Assert.Equal((null, false), WaylandSession.Detect(true, null, "KDE"));
        Assert.Equal((null, false), WaylandSession.Detect(true, "", "KDE"));
    }

    private string CreateSocket(string name)
    {
        var path = Path.Combine(runtimeDirectory, name);
        File.WriteAllText(path, string.Empty);
        return path;
    }
}
