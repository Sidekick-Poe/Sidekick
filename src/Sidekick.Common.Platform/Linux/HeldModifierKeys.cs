namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Leaves out the hotkeys KDE blocks, then the modifiers the user holds, from the strokes about to be simulated.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so it can be tested on the Windows CI. The masks are the X11
/// values <see cref="LinuxHotkeyBlocker"/> reads.
/// </remarks>
public static class HeldModifierKeys
{
    /// <summary>X11 modifier masks, the same values as in the X11 headers.</summary>
    public const uint ShiftMask = 1 << 0;

    /// <summary>X11 modifier mask of Ctrl.</summary>
    public const uint ControlMask = 1 << 2;

    /// <summary>X11 modifier mask of Alt.</summary>
    public const uint Mod1Mask = 1 << 3;

    /// <summary>X11 modifier mask of Meta.</summary>
    public const uint Mod4Mask = 1 << 6;

    private static readonly (string Name, uint Mask)[] ModifierMap =
    [
        ("Meta", Mod4Mask),
        ("Ctrl", ControlMask),
        ("Shift", ShiftMask),
        ("Alt", Mod1Mask),
    ];

    /// <summary>
    /// Leaves out the hotkeys KDE blocks, then the held modifiers every stroke uses.
    /// </summary>
    /// <param name="keyStrokes">The strokes about to be simulated, like "Ctrl+C".</param>
    /// <param name="blockedHotkeys">The hotkeys KDE blocks.</param>
    /// <param name="held">The X11 modifier mask of the keys the user holds.</param>
    public static IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes, IReadOnlyCollection<string> blockedHotkeys, uint held)
    {
        keyStrokes = keyStrokes.Where(stroke => !blockedHotkeys.Contains(stroke)).ToList();
        var heldModifiers = ModifierMap.Where(modifier => (held & modifier.Mask) != 0).Select(modifier => modifier.Name).ToList();
        return HeldModifiers.Remove(keyStrokes, heldModifiers);
    }
}
