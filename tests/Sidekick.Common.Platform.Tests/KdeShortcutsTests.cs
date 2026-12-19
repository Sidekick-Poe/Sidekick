using Sidekick.Common.Platform.Linux.Wayland;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class KdeShortcutsTests
{
    [Theory]
    [InlineData(0, "Ctrl+D")]
    [InlineData(1, "Alt+W")]
    public void FindHotkey_FindsTheRegisteredHotkey(int index, string expected)
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Equal(expected, KdeShortcuts.FindHotkey(KdeShortcuts.ActionPrefix + index, ["Ctrl+D", "Alt+W"]));
    }

    /// <summary>
    /// A press can arrive right after the hotkeys changed, or for a name another Sidekick left. Throwing would close the
    /// connection to KDE, and no hotkey would run anymore.
    /// </summary>
    [Theory]
    [InlineData(2)]
    [InlineData(11)] // The last of the twelve names.
    public void FindHotkey_IgnoresShortcutsThatAreNotRegistered(int index)
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Null(KdeShortcuts.FindHotkey(KdeShortcuts.ActionPrefix + index, ["Ctrl+D", "Alt+W"]));
    }

    [Fact]
    public void FindHotkey_FindsNothingAfterARelease()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Null(KdeShortcuts.FindHotkey(KdeShortcuts.ActionPrefix + 0, []));
    }

    [Fact]
    public void FindHotkey_IgnoresOtherNames()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Null(KdeShortcuts.FindHotkey("show-desktop", ["Ctrl+D"]));
    }
}
