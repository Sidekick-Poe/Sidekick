using System.Runtime.Versioning;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// The overlay opens without focus, and KDE keeps a focused fullscreen game above it unless the overlay is one of the
/// game's dialogs. A game in Proton's Wayland mode has no X11 window to be a dialog of, so the overlay becomes an
/// on-screen display instead.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxOverlayProvider(X11Connection x11, LinuxProcessProvider processProvider) : IOverlayProvider
{
    private volatile bool isBelowGame;

    /// <inheritdoc/>
    public bool IsGameAboveWindows => processProvider.IsWaylandGameInFocus;

    /// <summary>
    /// Gets a value indicating whether the game covers the overlay once it has focus again, since the user clicked the
    /// overlay or it opened while another window had focus. It stays open behind the game then.
    /// </summary>
    public bool IsBelowGame => isBelowGame;

    /// <inheritdoc/>
    public bool StackAboveGame(nint handle, string? handleDescriptor)
    {
        var isOnScreenDisplay = processProvider.IsWaylandGameInFocus;
        isBelowGame = IsCoveredByGame(isOnScreenDisplay, processProvider.GameWindow);

        var window = GetX11Window(handle, handleDescriptor);
        if (window == 0)
        {
            return false;
        }

        x11.SetTransientFor(window, processProvider.GameWindow);
        x11.SetOnScreenDisplay(window, isOnScreenDisplay);
        return isOnScreenDisplay;
    }

    /// <inheritdoc/>
    public void StackNormally(nint handle, string? handleDescriptor)
    {
        isBelowGame = true;
        var window = GetX11Window(handle, handleDescriptor);
        if (window != 0)
        {
            x11.SetOnScreenDisplay(window, false);
        }
    }

    /// <inheritdoc/>
    /// <remarks>On Wayland, the global hook has no mouse position and reports clicks at 0, 0.</remarks>
    public bool IsMousePositionKnown(int x, int y) => !(WaylandSession.IsActive && x == 0 && y == 0);

    /// <summary>
    /// The game covers the overlay once it has focus again, unless the overlay is an on-screen display or one of the game's
    /// dialogs. When it is neither, it opened while another window had focus.
    /// </summary>
    /// <param name="isOnScreenDisplay">Whether the overlay is an on-screen display, for a game in Proton's Wayland mode.</param>
    /// <param name="gameWindow">The game's X11 window, or 0 when the game has none or doesn't have focus.</param>
    internal static bool IsCoveredByGame(bool isOnScreenDisplay, nint gameWindow) => !isOnScreenDisplay && gameWindow == 0;

    private static nint GetX11Window(nint handle, string? handleDescriptor) => handleDescriptor == "XID" ? handle : 0;
}
