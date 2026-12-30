namespace Sidekick.Common.Platform;

/// <summary>
/// Keeps the overlay above the game without taking the focus from it.
/// </summary>
public interface IOverlayProvider
{
    /// <summary>
    /// Gets a value indicating whether the focused game stays above normal windows. An overlay the user clicked is a normal
    /// window, which the game covers once it gets the focus back, so it must be shown again to stay above the game.
    /// </summary>
    bool IsGameAboveWindows { get; }

    /// <summary>
    /// Stacks the overlay above the game. Called right before the overlay is shown, since the window manager picks the
    /// stacking layer when a window is shown.
    /// </summary>
    /// <param name="handle">The overlay's native window handle.</param>
    /// <param name="handleDescriptor">The native handle descriptor as Avalonia reports it.</param>
    /// <returns>True when the window manager now keeps the overlay above the game and places it itself.</returns>
    bool StackAboveGame(nint handle, string? handleDescriptor);

    /// <summary>
    /// Makes the overlay a normal window again, which the user can move and resize. Called once the user clicked it.
    /// </summary>
    /// <param name="handle">The overlay's native window handle.</param>
    /// <param name="handleDescriptor">The native handle descriptor as Avalonia reports it.</param>
    void StackNormally(nint handle, string? handleDescriptor);

    /// <summary>
    /// Gives the focus back to the game. Called after a focused overlay closed, since macOS otherwise leaves the focus on
    /// Sidekick without a window. Windows and the Linux window managers do it themselves.
    /// </summary>
    void ReturnFocusToGame();

    /// <summary>
    /// Gets a value indicating whether the global hook knows where this click happened. A hook without the mouse position
    /// reports clicks at 0, 0.
    /// </summary>
    /// <param name="x">The click's x position from the global hook.</param>
    /// <param name="y">The click's y position from the global hook.</param>
    bool IsMousePositionKnown(int x, int y);
}
