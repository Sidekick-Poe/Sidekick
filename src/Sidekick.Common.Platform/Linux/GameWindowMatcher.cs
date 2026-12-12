namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Recognizes the game window by its window class (the executable name, or the Steam app id under Steam's Proton), or
/// by its exact title. The same rules apply to X11 windows and to the windows KWin reports.
/// </summary>
public static class GameWindowMatcher
{
    /// <summary>
    /// The window class Wine gives to the game windows: the lowercase name of the executable, like
    /// "pathofexile_x64steam.exe". Matches the process names checked on Windows.
    /// </summary>
    private const string GameWindowClassPrefix = "pathofexile";

    /// <summary>
    /// The window classes Steam's Proton gives to the games instead, from their Steam app ids. A game in Proton's
    /// Wayland mode uses the same value as its Wayland app id.
    /// </summary>
    private static readonly HashSet<string> SteamGameWindowClasses = new(StringComparer.OrdinalIgnoreCase)
    {
        "steam_app_238960",
        "steam_app_2694490",
    };

    private static readonly HashSet<string> GameWindowTitles = new(StringComparer.Ordinal)
    {
        "Path of Exile",
        "Path of Exile 2",
    };

    /// <summary>
    /// Returns whether a window class, a window name or a title belongs to the game.
    /// </summary>
    public static bool IsGame(string? windowClass, string? windowName, string? title)
    {
        return IsGameWindowClass(windowClass) || IsGameWindowClass(windowName) || (title != null && GameWindowTitles.Contains(title));
    }

    private static bool IsGameWindowClass(string? windowClass)
    {
        if (windowClass == null)
        {
            return false;
        }

        return windowClass.StartsWith(GameWindowClassPrefix, StringComparison.OrdinalIgnoreCase) || SteamGameWindowClasses.Contains(windowClass);
    }
}
