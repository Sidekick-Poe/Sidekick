using System.Runtime.Versioning;
using Sidekick.Common.Platform.MacOS.AppKit;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// A fullscreen game has its own space, which only shows windows of other apps that ask for it. The overlay's Topmost
/// keeps it above the game there and in windowed mode.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
public class MacOSOverlayProvider(MacOSProcessProvider processProvider) : IOverlayProvider
{
    private const nint CanJoinAllSpaces = 1 << 0;

    private const nint FullScreenPrimary = 1 << 7;

    private const nint FullScreenAuxiliary = 1 << 8;

    /// <inheritdoc/>
    public bool IsGameAboveWindows => false;

    /// <inheritdoc/>
    public bool StackAboveGame(nint handle, string? handleDescriptor)
    {
        if (handleDescriptor == "NSWindow")
        {
            var behavior = ObjectiveC.Send(handle, ObjectiveC.GetSelector("collectionBehavior"));
            behavior = (behavior & ~FullScreenPrimary) | CanJoinAllSpaces | FullScreenAuxiliary;
            ObjectiveC.Send(handle, ObjectiveC.GetSelector("setCollectionBehavior:"), behavior);
        }

        return false;
    }

    /// <inheritdoc/>
    public void StackNormally(nint handle, string? handleDescriptor)
    {
    }

    /// <inheritdoc/>
    public void ReturnFocusToGame()
    {
        if (processProvider.GameProcessId != 0)
        {
            Workspace.Activate(processProvider.GameProcessId);
        }
    }

    /// <inheritdoc/>
    public bool IsMousePositionKnown(int x, int y) => true;
}
