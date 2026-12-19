namespace Sidekick.Common.Platform.Linux.Wayland;

/// <summary>
/// The names of the KDE shortcuts and the hotkey a pressed one belongs to. Kept out of <see cref="KdeShortcuts"/> so it can
/// be tested on the Windows CI.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose.
/// </remarks>
public static class KdeHotkeyActions
{
    /// <summary>
    /// The name of each shortcut, followed by its number.
    /// </summary>
    public const string ActionPrefix = "hotkey-";

    /// <summary>
    /// Gets the hotkey of a pressed shortcut, or null when it isn't registered anymore, like right after a release.
    /// </summary>
    /// <param name="action">The name of the pressed shortcut, like "hotkey-0".</param>
    /// <param name="hotkeys">The registered hotkeys.</param>
    internal static string? FindHotkey(string action, string[] hotkeys) =>
        int.TryParse(action.Replace(ActionPrefix, ""), out var index) && index < hotkeys.Length ? hotkeys[index] : null;
}
