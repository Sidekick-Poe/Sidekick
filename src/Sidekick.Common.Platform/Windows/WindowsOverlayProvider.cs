using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.Windows;

/// <summary>
/// Does nothing: on Windows, the overlay's Topmost keeps it above the game, and the global hook knows where clicks happen.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public class WindowsOverlayProvider : IOverlayProvider
{
    /// <inheritdoc/>
    public bool IsGameAboveWindows => false;

    /// <inheritdoc/>
    public bool StackAboveGame(nint handle, string? handleDescriptor) => false;

    /// <inheritdoc/>
    public void StackNormally(nint handle, string? handleDescriptor)
    {
    }

    /// <inheritdoc/>
    public void ReturnFocusToGame()
    {
    }

    /// <inheritdoc/>
    public bool IsMousePositionKnown(int x, int y) => true;
}
