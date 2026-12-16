using Sidekick.Common.Platform.Linux.Wayland;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class QtKeysTests
{
    [Theory]
    [InlineData("Ctrl+D", 0x04000044)]
    [InlineData("Alt+W", 0x08000057)]
    [InlineData("Alt+F", 0x08000046)]
    [InlineData("Meta+D", 0x10000044)]
    [InlineData("Ctrl+Shift+D", 0x06000044)]
    [InlineData("Ctrl+Alt+D", 0x0C000044)]
    [InlineData("Alt+1", 0x08000031)]
    [InlineData("Ctrl+F5", 0x05000034)]
    [InlineData("Space", 0x20)]
    [InlineData("Ctrl+Space", 0x04000020)]
    [InlineData("Alt+Space", 0x08000020)]
    public void BlocksCombinationsAndSpace(string hotkey, int expected) => Assert.Equal(expected, QtKeys.FromHotkey(hotkey, _ => 0));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Esc")]
    [InlineData("F5")]
    [InlineData("Q")]
    [InlineData("1")]
    [InlineData("Shift+D")]
    [InlineData("Shift+Space")]
    [InlineData("Ctrl+F")]
    [InlineData("Ctrl+C")]
    [InlineData("Ctrl+Shift+C")]
    [InlineData("Ctrl+Alt+F")]
    [InlineData("Ctrl+Shift+1")]
    [InlineData("Ctrl+F25")]
    [InlineData("Ctrl+Enter")]
    [InlineData("Ctrl+Num+")]
    public void LeavesOtherKeysToTheGame(string? hotkey) => Assert.Null(QtKeys.FromHotkey(hotkey, _ => 0));

    [Theory]
    [InlineData("Alt+W", 25, 'z', 0x0800005A)]
    [InlineData("Ctrl+D", 40, 'd', 0x04000044)]
    [InlineData("Ctrl+1", 10, '&', 0x04000026)]
    [InlineData("Ctrl+2", 11, 'é', 0x040000C9)]
    [InlineData("Ctrl+D", 40, 0x6d7, 0x04000044)]
    public void UsesTheSymbolOfTheKeyboardLayout(string hotkey, int keycode, uint symbol, int expected) =>
        Assert.Equal(expected, QtKeys.FromHotkey(hotkey, code => code == keycode ? symbol : 0));
}
