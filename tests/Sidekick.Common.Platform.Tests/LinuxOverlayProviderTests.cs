using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class LinuxOverlayProviderTests
{
    [Theory]
    [InlineData(true, 0, false)] // A game in Proton's Wayland mode: the overlay is an on-screen display.
    [InlineData(false, 0x3a00007, false)] // A game through XWayland: the overlay is one of its dialogs.
    [InlineData(false, 0, true)] // Another window had focus when the overlay opened.
    public void IsCoveredByGame_OnlyWhenTheOverlayIsNotStackedAboveTheGame(bool isOnScreenDisplay, int gameWindow, bool expected)
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Equal(expected, LinuxOverlayProvider.IsCoveredByGame(isOnScreenDisplay, gameWindow));
    }
}
