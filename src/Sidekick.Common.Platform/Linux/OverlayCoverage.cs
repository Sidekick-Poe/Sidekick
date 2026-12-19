namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Tells whether the game covers the overlay. Kept out of <see cref="LinuxOverlayProvider"/> so it can be tested on the Windows CI.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose.
/// </remarks>
public static class OverlayCoverage
{
    /// <summary>
    /// The game covers the overlay once it has focus again, unless the overlay is an on-screen display or one of the game's
    /// dialogs. When it is neither, it opened while another window had focus.
    /// </summary>
    /// <param name="isOnScreenDisplay">Whether the overlay is an on-screen display, for a game in Proton's Wayland mode.</param>
    /// <param name="gameWindow">The game's X11 window, or 0 when the game has none or doesn't have focus.</param>
    public static bool IsCoveredByGame(bool isOnScreenDisplay, nint gameWindow) => !isOnScreenDisplay && gameWindow == 0;
}
