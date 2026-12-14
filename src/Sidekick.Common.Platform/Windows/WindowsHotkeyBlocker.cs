using System.Runtime.Versioning;
using Sidekick.Common.Platform.Input;

namespace Sidekick.Common.Platform.Windows;

/// <summary>
/// Does nothing: on Windows, simulated keys are sent unchanged.
/// </summary>
[SupportedOSPlatform(PlatformNames.Windows)]
public class WindowsHotkeyBlocker : IHotkeyBlocker
{
    /// <inheritdoc/>
    public IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes) => keyStrokes;
}
