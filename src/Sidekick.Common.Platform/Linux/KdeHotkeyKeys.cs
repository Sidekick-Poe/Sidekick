using Sidekick.Common.Platform.Linux.Wayland;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Picks the Qt key codes of the hotkeys KDE blocks. Kept out of <see cref="KdeHotkeyService"/> so it can be tested on the Windows CI.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose.
/// </remarks>
public static class KdeHotkeyKeys
{
    /// <summary>
    /// Gets the Qt key codes of the hotkeys KDE can block. A key used by two hotkeys runs the first one.
    /// </summary>
    /// <param name="hotkeys">The hotkeys in use, like "Ctrl+D".</param>
    /// <param name="getKeySymbol">Gets the X11 symbol an X11 keycode has in the user's keyboard layout.</param>
    /// <param name="isOverlayBelowGame">Whether the game covers the open overlay.</param>
    internal static Dictionary<int, string> GetKeys(IEnumerable<string> hotkeys, Func<int, uint> getKeySymbol, bool isOverlayBelowGame)
    {
        var keys = new Dictionary<int, string>();
        foreach (var hotkey in hotkeys)
        {
            // Space would only close an overlay the user can't see when the game covers it, so the game keeps the key then.
            if (QtKeys.FromHotkey(hotkey, getKeySymbol) is { } key && !(key == QtKeys.Space && isOverlayBelowGame))
            {
                keys.TryAdd(key, hotkey);
            }
        }

        return keys;
    }
}
