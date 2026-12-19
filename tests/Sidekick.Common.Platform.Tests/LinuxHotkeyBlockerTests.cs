using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class LinuxHotkeyBlockerTests
{
    /// <summary>
    /// A chat command repeats Enter and Up. A set operation like Except would send each of them only once.
    /// </summary>
    [Fact]
    public void RemoveHeldModifiers_KeepsRepeatedStrokes()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        string[] chatCommand = ["Enter", "Ctrl+A", "Backspace", "Ctrl+V", "Enter", "Enter", "Up", "Up", "Esc"];

        Assert.Equal(chatCommand, LinuxHotkeyBlocker.RemoveHeldModifiers(chatCommand, ["Ctrl+D", "Alt+W"], 0));
    }

    /// <summary>
    /// After a failed copy, the hotkey is sent on to the game. KDE would catch it and run the hotkey again.
    /// </summary>
    [Fact]
    public void RemoveHeldModifiers_LeavesOutHotkeysKdeBlocks()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Empty(LinuxHotkeyBlocker.RemoveHeldModifiers(["Alt+W"], ["Ctrl+D", "Alt+W"], 0));
    }

    [Theory]
    [InlineData(1u << 2, "Ctrl+C", "C")] // Control
    [InlineData(1u << 0, "Shift+C", "C")] // Shift
    [InlineData(1u << 3, "Ctrl+Alt+C", "Ctrl+C")] // Mod1 is Alt
    [InlineData(1u << 6, "Meta+C", "C")] // Mod4 is Meta
    [InlineData(1u << 1, "Ctrl+C", "Ctrl+C")] // Lock is Caps Lock
    [InlineData(1u << 4, "Ctrl+C", "Ctrl+C")] // Mod2 is Num Lock
    public void RemoveHeldModifiers_ReadsTheX11ModifierMask(uint held, string stroke, string expected)
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        Assert.Equal([expected], LinuxHotkeyBlocker.RemoveHeldModifiers([stroke], [], held));
    }
}
