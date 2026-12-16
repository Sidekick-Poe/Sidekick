using System.Runtime.Versioning;
using Sidekick.Common.Platform.Input;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Leaves the modifiers the user still holds out of simulated keys, see <see cref="RemoveHeldModifiers"/>. On KDE
/// Wayland, <see cref="KdeHotkeyService"/> keeps the hotkeys from the game. Elsewhere they also reach it: the global hook
/// can only watch keys, and X11 key grabs broke Esc and Space under Proton (#1401, #1402).
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxHotkeyBlocker(X11Connection x11, KdeShortcuts shortcuts) : IHotkeyBlocker
{
    private static readonly (string Name, uint Mask)[] ModifierMap =
    [
        ("Meta", Xlib.Mod4Mask),
        ("Ctrl", Xlib.ControlMask),
        ("Shift", Xlib.ShiftMask),
        ("Alt", Xlib.Mod1Mask),
    ];

    /// <summary>
    /// With XTest, a simulated modifier release also releases the modifier the user holds, so after a simulated Ctrl+C
    /// the hotkey pressed again with Ctrl still held, like Ctrl+D on the next item, arrives without Ctrl. Hotkeys KDE
    /// blocks are left out completely: sent to the game after a failed copy, they would run again instead.
    /// </summary>
    public IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes)
    {
        keyStrokes = keyStrokes.Where(stroke => !shortcuts.Registered.Contains(stroke)).ToList();
        var held = x11.GetHeldModifiers();
        var heldModifiers = ModifierMap.Where(modifier => (held & modifier.Mask) != 0).Select(modifier => modifier.Name).ToList();
        return HeldModifiers.Remove(keyStrokes, heldModifiers);
    }
}
