namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// Turns Sidekick's hotkey texts, like "Ctrl+D", into Qt key codes for KDE's global shortcuts.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so it can be tested on the Windows CI.
/// </remarks>
public static class QtKeys
{
    /// <summary>
    /// The Qt key code of Space, the only single key KDE may block.
    /// </summary>
    public const int Space = 0x20;

    private const int Shift = 0x02000000;

    private const int Ctrl = 0x04000000;

    private const int FirstFunctionKey = 0x01000030;

    /// <summary>
    /// Sidekick names the keys by their place on a US keyboard. These are the X11 keycodes of those places.
    /// </summary>
    private static readonly (string Keys, int FirstKeycode)[] KeyRows =
    [
        ("1234567890", 10),
        ("QWERTYUIOP", 24),
        ("ASDFGHJKL", 38),
        ("ZXCVBNM", 52),
    ];

    private static readonly Dictionary<string, int> Modifiers = new()
    {
        ["Ctrl"] = Ctrl,
        ["Alt"] = 0x08000000,
        ["Meta"] = 0x10000000,
        ["Shift"] = Shift,
    };

    /// <summary>
    /// Sidekick sends these to the game with Ctrl. A modifier the user still holds is added to them, so no combination
    /// with Ctrl is blocked: KDE would catch Sidekick's own key.
    /// </summary>
    private static readonly HashSet<string> SentKeys = ["A", "C", "F", "V"];

    /// <summary>
    /// Gets the Qt key code of a hotkey KDE can block, or null when the hotkey must keep reaching the game. Single
    /// keys are left to the game, except Space, the default close key: by default, KDE doesn't pass it to the hook while a
    /// native Wayland game has focus.
    /// </summary>
    /// <param name="hotkey">The hotkey, like "Ctrl+D".</param>
    /// <param name="getKeySymbol">Gets the X11 symbol an X11 keycode has in the user's keyboard layout. KDE goes by the
    /// symbol, so on a French keyboard Alt+W must become Alt+Z.</param>
    public static int? FromHotkey(string? hotkey, Func<int, uint> getKeySymbol)
    {
        if (string.IsNullOrEmpty(hotkey))
        {
            return null;
        }

        var parts = hotkey.Split('+');
        var modifiers = 0;
        foreach (var part in parts[..^1])
        {
            if (!Modifiers.TryGetValue(part, out var modifier))
            {
                return null;
            }

            modifiers |= modifier;
        }

        var key = parts[^1];
        if ((modifiers == 0 && key != "Space") || modifiers == Shift || ((modifiers & Ctrl) != 0 && SentKeys.Contains(key)))
        {
            return null;
        }

        if (key == "Space")
        {
            return modifiers | Space;
        }

        var row = KeyRows.FirstOrDefault(row => key.Length == 1 && row.Keys.Contains(key));
        if (row.Keys != null)
        {
            if (char.IsAsciiDigit(key[0]) && (modifiers & Shift) != 0)
            {
                return null;
            }

            // Latin-1 symbols have the same codes in Qt. For other scripts, like Cyrillic, KDE looks for the key in the
            // user's Latin layout. Without one it never blocks the key, so the game still receives it.
            var symbol = getKeySymbol(row.FirstKeycode + row.Keys.IndexOf(key[0]));
            return modifiers | (symbol is > 0x20 and <= 0xff ? char.ToUpperInvariant((char)symbol) : key[0]);
        }

        if (key.Length > 1 && key[0] == 'F' && int.TryParse(key[1..], out var number) && number is >= 1 and <= 24)
        {
            return modifiers | (FirstFunctionKey + number - 1);
        }

        return null;
    }
}
