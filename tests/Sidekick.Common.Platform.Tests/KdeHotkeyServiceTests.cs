using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.Linux.Wayland;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class KdeHotkeyServiceTests
{
    private const int CtrlD = 0x04000044;

    [Fact]
    public void GetKeys_BlocksSpaceWhileTheOverlayIsAboveTheGame()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var keys = KdeHotkeyService.GetKeys(["Space", "Ctrl+D"], _ => 0, isOverlayBelowGame: false);

        Assert.Equal("Space", keys[QtKeys.Space]);
    }

    /// <summary>
    /// Space would close an overlay the user can't see, and the character wouldn't dodge.
    /// </summary>
    [Fact]
    public void GetKeys_LeavesSpaceToTheGameWhenTheGameCoversTheOverlay()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var keys = KdeHotkeyService.GetKeys(["Space", "Ctrl+D"], _ => 0, isOverlayBelowGame: true);

        Assert.Equal([CtrlD], keys.Keys);
    }

    /// <summary>
    /// KDE goes by the symbol of the user's keyboard layout: on a French keyboard, the key in W's place is Z.
    /// </summary>
    [Fact]
    public void GetKeys_UsesTheKeyboardLayout()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var keys = KdeHotkeyService.GetKeys(["Alt+W"], keycode => keycode == 25 ? 'z' : 0u, isOverlayBelowGame: false);

        Assert.Equal("Alt+W", keys[0x0800005A]);
    }

    /// <summary>
    /// Two features can use the same key. Adding it twice would throw, and KDE would block no hotkey at all.
    /// </summary>
    [Fact]
    public void GetKeys_KeepsAKeyUsedTwiceOnce()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var keys = KdeHotkeyService.GetKeys(["Ctrl+D", "Ctrl+D"], _ => 0, isOverlayBelowGame: false);

        Assert.Equal("Ctrl+D", Assert.Single(keys).Value);
    }
}
